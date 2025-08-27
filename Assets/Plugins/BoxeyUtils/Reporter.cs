using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace BoxeyUtils {
    public class Reporter {
        private const int maxReports = 7;

        public enum LogLevel {
            debug,    // Unity: Log
            warning,  // Unity: Warning
            error,    // Unity: Error, Assert
            critical  // Unity: Exception
        }

        private readonly object _lock = new();
        private readonly string _reportsFolder;
        private readonly string _fileName;
        private readonly LogLevel _logLevel;
        private readonly bool _autoUpdate;
        private readonly List<string> _reports;

        public Reporter(bool autoUpdate = false, LogLevel level = LogLevel.debug) {
            _reportsFolder = Path.Combine(Application.persistentDataPath, "Reports");
            _fileName = $"Report({DateTime.Now:dd-hh-mmtt})";
            _logLevel = level;
            _autoUpdate = autoUpdate;
            _reports = new List<string>();

            SaveReport();
            Application.logMessageReceived += OnDebugLog;

            if (Application.isEditor) AddReport("Game running in editor!");
            AddReport("Game version: " + Application.version);
            DeleteOldFiles();
        }

        public void OpenReportFile() {
            AddReport("Opened report file");
            var fullPath = Path.Combine(_reportsFolder, $"{_fileName}.rpt");

            var startInfo = new ProcessStartInfo("notepad.exe", fullPath) {
                CreateNoWindow = true,
                UseShellExecute = true
            };

            Process.Start(startInfo);
        }
        
        public void OnQuit(params string[] finalLogs) {
            foreach (var log in finalLogs) {
                if (!string.IsNullOrWhiteSpace(log)) {
                    AddReport(log);
                }
            }

            AddReport("Game Closed!");
            SaveReport();
            Application.logMessageReceived -= OnDebugLog;
        }
        private void OnDebugLog(string logString, string stackTrace, LogType type) {
            if (!Application.isPlaying) return;

            var level = MapLogTypeToLevel(type);
            if (level < _logLevel) return;

            if (logString.Contains("[Hidden]") ||
                logString.Contains("Dereferencing") ||
                logString.Contains("Shader warning")) return;

            var report = type == LogType.Log 
                ? logString 
                : $"[{type}] {logString}";

            if (type == LogType.Exception) {
                report += stackTrace;
            }

            AddReport(report);
        }

        private static LogLevel MapLogTypeToLevel(LogType type) {
            return type switch {
                LogType.Exception => LogLevel.critical,
                LogType.Error => LogLevel.error,
                LogType.Assert => LogLevel.error,
                LogType.Warning => LogLevel.warning,
                _ => LogLevel.debug
            };
        }
        private void DeleteOldFiles() {
            try {
                var files = new DirectoryInfo(_reportsFolder)
                    .GetFiles()
                    .OrderBy(f => f.CreationTime)
                    .ToList();

                var filesToDelete = files.Take(Math.Max(0, files.Count - maxReports)).ToList();

                if (filesToDelete.Count == 0) return;

                AddReport("Trying to delete old reports");

                foreach (var file in filesToDelete) {
                    File.Delete(file.FullName);
                }

                AddReport($"Removed {filesToDelete.Count} old reports");
            } catch (Exception ex) {
                Debug.LogError("Error deleting reports: " + ex.Message);
            }
        }

        private void SaveReport() {
            if (Application.platform == RuntimePlatform.WebGLPlayer) return;

            if (!Directory.Exists(_reportsFolder)) {
                Directory.CreateDirectory(_reportsFolder);
            }

            var fullPath = Path.Combine(_reportsFolder, $"{_fileName}.rpt");

            lock (_lock) {
                if (!File.Exists(fullPath)) {
                    File.Create(fullPath).Close();
                }

                File.WriteAllLines(fullPath, _reports);
            }
        }
        private void AddReport(string report) {
            lock (_lock) {
                if (!string.IsNullOrWhiteSpace(report)) {
                    _reports.Add($"[{DateTime.Now:hh:mm:ss tt}] {report}");
                }

                if (_autoUpdate) {
                    SaveReport();
                }
            }
        }
    }
}
