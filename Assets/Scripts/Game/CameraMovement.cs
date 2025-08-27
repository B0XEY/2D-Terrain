
using BoxeyUtils.Attributes;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

namespace Game {
    public class CameraMovement : MonoBehaviour {
        [Header("Game"), Line] 
        private Camera _camera;
        [SerializeField] private Rigidbody player;
        [SerializeField] private float smoothTime;
        
        
        [Header("Settings"), Line] 
        [SerializeField] private Vector2Int cameraZoom = new Vector2Int(10, 40);
        [SerializeField] private float moveSpeed = 1;
        [SerializeField] private bool inverseLook = false;
        [SerializeField] private float mouseLookSpeed = 25;
        [SerializeField] private float mouseScrollSpeed = 1;

        private void Start() {
            _camera = BoxeyUtils.HelperFunctions.GetCamera;
        }


        private void Update() {
            /*
            var moveXInput = Input.GetAxis("Horizontal");
            var moveYInput = Input.GetAxis("Vertical");

            var speed = (_camera.orthographicSize / cameraZoom.y);
            
            var movement = (transform.forward * (moveYInput * moveSpeed * speed) + transform.right * (moveXInput * moveSpeed * speed)) * (moveSpeed * Time.deltaTime);
            transform.position += movement;
            */
            var scrollInput = -Input.GetAxis("Mouse ScrollWheel");
            _camera.fieldOfView = Mathf.Clamp(_camera.fieldOfView + (scrollInput * mouseScrollSpeed), cameraZoom.x, cameraZoom.y);
            
            var mouseXInput = Input.GetAxis("Mouse X") * (inverseLook ?  -1 : 1);
            var mouseYInput = Input.GetAxis("Mouse Y") * (inverseLook ?  -1 : 1);
            if (Input.GetMouseButton(1)) {
                var rotationAmount = (mouseXInput * 10) * mouseLookSpeed;
                var rotation = Quaternion.Euler(0, rotationAmount * Time.deltaTime, 0);
                transform.forward = rotation * transform.forward;
            }
        }

        private void LateUpdate() {
            var velocity = player.velocity;
            transform.position = Vector3.SmoothDamp(transform.position, player.position, ref velocity, smoothTime * Time.deltaTime);
        }
    }
}
