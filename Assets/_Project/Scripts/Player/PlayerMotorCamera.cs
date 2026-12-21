using UnityEngine;

namespace WildForge.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotorCamera : MonoBehaviour
    {
        [Header("Movement")]
        [Min(0.1f)] public float moveSpeed = 5f;
        [Min(0.1f)] public float gravity = 22f;
        [Min(0.1f)] public float jumpHeight = 1.1f;
        [Header("Camera")]
        public Camera playerCamera;
        [Min(0.1f)] public float lookSensitivity = 2f;
        public float thirdPersonDistance = 4.2f;
        public float firstPersonHeight = 1.62f;
        public float thirdPersonHeight = 1.55f;
        private CharacterController _controller;
        private float _verticalVelocity;
        private float _yaw;
        private float _pitch = 12f;
        private bool _firstPerson = true;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (playerCamera == null)
            {
                var cameraObject = new GameObject("PlayerCamera");
                playerCamera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void Update()
        {
            ReadLook();
            ReadMovement();
            if (Input.GetKeyDown(KeyCode.V)) _firstPerson = !_firstPerson;
            if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
            if (Input.GetMouseButtonDown(0)) Cursor.lockState = CursorLockMode.Locked;
        }

        private void LateUpdate()
        {
            if (playerCamera == null) return;
            var pivot = transform.position + Vector3.up * (_firstPerson ? firstPersonHeight : thirdPersonHeight);
            var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            playerCamera.transform.rotation = rotation;
            playerCamera.transform.position = _firstPerson ? pivot : pivot - rotation * Vector3.forward * thirdPersonDistance;
        }

        private void ReadLook()
        {
            if (Cursor.lockState != CursorLockMode.Locked) return;
            _yaw += Input.GetAxis("Mouse X") * lookSensitivity;
            _pitch = Mathf.Clamp(_pitch - Input.GetAxis("Mouse Y") * lookSensitivity, -75f, 80f);
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
        }

        private void ReadMovement()
        {
            var input = Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
            var direction = (transform.right * input.x + transform.forward * input.y) * moveSpeed;
            if (_controller.isGrounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
            if (_controller.isGrounded && Input.GetButtonDown("Jump"))
                _verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);
            _verticalVelocity -= gravity * Time.deltaTime;
            direction.y = _verticalVelocity;
            _controller.Move(direction * Time.deltaTime);
        }
    }
}