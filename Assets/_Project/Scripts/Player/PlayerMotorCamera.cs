using UnityEngine;
using WildForge.Input;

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
        private Transform _cameraPivot;
        private Renderer[] _bodyRenderers;
        public bool IsFirstPerson => _firstPerson;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _bodyRenderers = GetComponentsInChildren<Renderer>();
            _cameraPivot = new GameObject("CameraPivot").transform;
            _cameraPivot.SetParent(transform, false);
            if (playerCamera == null)
            {
                var cameraObject = new GameObject("PlayerCamera");
                cameraObject.transform.SetParent(transform, false);
                playerCamera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void Update()
        {
            ReadLook();
            ReadMovement();
            if (UnityEngine.Input.GetKeyDown(KeyCode.V) || MobileTouchControls.CameraTogglePressed) _firstPerson = !_firstPerson;
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
            if (UnityEngine.Input.GetMouseButtonDown(0)) Cursor.lockState = CursorLockMode.Locked;
        }

        private void LateUpdate()
        {
            if (playerCamera == null) return;
            if (_bodyRenderers != null) foreach (var body in _bodyRenderers) if (body != null) body.enabled = !_firstPerson;
            _cameraPivot.position = transform.position + Vector3.up * (_firstPerson ? firstPersonHeight : thirdPersonHeight);
            var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            var desired = _firstPerson ? _cameraPivot.position : _cameraPivot.position - rotation * Vector3.forward * thirdPersonDistance;
            if (!_firstPerson)
            {
                var ray = desired - _cameraPivot.position;
                if (Physics.SphereCast(_cameraPivot.position, 0.18f, ray.normalized, out var hit, ray.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    desired = _cameraPivot.position + ray.normalized * Mathf.Max(0.15f, hit.distance - 0.18f);
            }
            playerCamera.transform.SetPositionAndRotation(desired, rotation);
        }

        private void ReadLook()
        {
            if (Application.isMobilePlatform)
            {
                var delta = MobileTouchControls.LookDelta;
                _yaw += delta.x;
                _pitch = Mathf.Clamp(_pitch - delta.y, -75f, 80f);
            }
            else if (Cursor.lockState == CursorLockMode.Locked)
            {
                _yaw += UnityEngine.Input.GetAxis("Mouse X") * lookSensitivity;
                _pitch = Mathf.Clamp(_pitch - UnityEngine.Input.GetAxis("Mouse Y") * lookSensitivity, -75f, 80f);
            }
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
        }

        private void ReadMovement()
        {
            var input = Application.isMobilePlatform ? MobileTouchControls.Move :
                new Vector2(
                    (UnityEngine.Input.GetKey(KeyCode.D) ? 1f : 0f) - (UnityEngine.Input.GetKey(KeyCode.A) ? 1f : 0f),
                    (UnityEngine.Input.GetKey(KeyCode.W) ? 1f : 0f) - (UnityEngine.Input.GetKey(KeyCode.S) ? 1f : 0f)
                );
            input = Vector2.ClampMagnitude(input, 1f);
            var direction = (transform.right * input.x + transform.forward * input.y) * moveSpeed;
            if (_controller.isGrounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
            var jumpPressed = Application.isMobilePlatform
                ? MobileTouchControls.JumpPressed
                : UnityEngine.Input.GetKeyDown(KeyCode.Space);
            if (_controller.isGrounded && jumpPressed)
            {
                var vitals = GetComponent<WildForge.Survival.SurvivalVitals>();
                if (vitals == null || vitals.SpendEnergy(8f))
                    _verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);
            }
            _verticalVelocity -= gravity * Time.deltaTime;
            direction.y = _verticalVelocity;
            _controller.Move(direction * Time.deltaTime);
        }
    }
}