using UnityEngine;

namespace WildForge.World
{
    public sealed class LegacySpriteBillboard : MonoBehaviour
    {
        private Camera _camera;

        private void LateUpdate()
        {
            if (_camera == null) _camera = Camera.main;
            if (_camera == null) return;
            var direction = _camera.transform.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < .0001f) return;
            transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        }
    }
}
