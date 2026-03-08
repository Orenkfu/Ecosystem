using UnityEngine;
using UnityEngine.InputSystem;

namespace Ecosystem.Rendering
{
    /// <summary>
    /// Free-fly camera controller (new Input System).
    ///
    /// Controls:
    ///   Right mouse (hold)  — look around
    ///   WASD                — move horizontally (ground-parallel, ignores pitch)
    ///   Q / E               — move down / up
    ///   Mouse scroll        — dolly forward / back along look direction
    ///   Left Shift          — speed boost
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed      = 25f;
        [SerializeField] private float fastMultiplier = 3f;
        [SerializeField] private float scrollSpeed    = 40f;

        [Header("Look")]
        [SerializeField] private float mouseSensitivity = 0.15f;
        [SerializeField] private float minPitch         = -80f;
        [SerializeField] private float maxPitch         =  80f;

        private float _yaw;
        private float _pitch;

        private void Start()
        {
            _yaw   = transform.eulerAngles.y;
            _pitch = transform.eulerAngles.x;
        }

        private void Update()
        {
            HandleLook();
            HandleMove();
        }

        private void HandleLook()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;

            if (!mouse.rightButton.isPressed)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible   = true;
                return;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible   = false;

            Vector2 delta = mouse.delta.ReadValue();
            _yaw   += delta.x * mouseSensitivity;
            _pitch -= delta.y * mouseSensitivity;
            _pitch  = Mathf.Clamp(_pitch, minPitch, maxPitch);

            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        private void HandleMove()
        {
            var keyboard = Keyboard.current;
            var mouse    = Mouse.current;
            if (keyboard == null) return;

            // Flat forward/right so WASD moves parallel to ground regardless of pitch
            Vector3 flat = transform.forward;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.001f) flat = Vector3.forward;
            Vector3 forward = flat.normalized;
            Vector3 right   = transform.right; right.y = 0f; right.Normalize();

            Vector3 dir = Vector3.zero;
            if (keyboard.wKey.isPressed) dir += forward;
            if (keyboard.sKey.isPressed) dir -= forward;
            if (keyboard.aKey.isPressed) dir -= right;
            if (keyboard.dKey.isPressed) dir += right;
            if (keyboard.eKey.isPressed) dir += Vector3.up;
            if (keyboard.qKey.isPressed) dir -= Vector3.up;

            if (dir.sqrMagnitude > 0.001f)
            {
                float speed = moveSpeed * (keyboard.leftShiftKey.isPressed ? fastMultiplier : 1f);
                transform.position += dir.normalized * speed * Time.deltaTime;
            }

            if (mouse != null)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.001f)
                    transform.position += transform.forward * (scroll * scrollSpeed * Time.deltaTime);
            }
        }
    }
}
