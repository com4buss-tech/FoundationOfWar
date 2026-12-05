using UnityEngine;

namespace FoundationsOfWar.World
{
    /// <summary>
    /// Classic RTS camera: WASD or screen-edge pan, mouse wheel zoom, Q/E or middle-mouse rotate.
    /// Uses the legacy Input Manager so the project needs no extra input package yet.
    /// </summary>
    public class RtsCamera : MonoBehaviour
    {
        public float panSpeed = 60f;
        public float edgePanBorder = 8f;
        public bool edgePan = true;
        public float rotateSpeed = 90f;
        public float zoomSpeed = 25f;
        public float minDistance = 15f;
        public float maxDistance = 220f;
        public float pitchNear = 35f;
        public float pitchFar = 65f;

        Transform _cam;
        float _distance = 90f;
        float _targetDistance = 90f;
        float _yaw;

        void Awake()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                cam = new GameObject("Main Camera").AddComponent<Camera>();
                cam.tag = "MainCamera";
            }
            cam.farClipPlane = 2000f;
            _cam = cam.transform;
            _cam.SetParent(transform, false);
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;

            var move = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            if (edgePan && Application.isFocused)
            {
                var m = Input.mousePosition;
                if (m.x <= edgePanBorder) move.x -= 1f;
                if (m.x >= Screen.width - edgePanBorder) move.x += 1f;
                if (m.y <= edgePanBorder) move.z -= 1f;
                if (m.y >= Screen.height - edgePanBorder) move.z += 1f;
            }
            move = Vector3.ClampMagnitude(move, 1f);
            float speedScale = Mathf.Lerp(0.5f, 2f, Mathf.InverseLerp(minDistance, maxDistance, _distance));
            transform.position += Quaternion.Euler(0f, _yaw, 0f) * move * (panSpeed * speedScale * dt);

            float limit = TerrainHeight.Size * 0.5f;
            var p = transform.position;
            p.x = Mathf.Clamp(p.x, -limit, limit);
            p.z = Mathf.Clamp(p.z, -limit, limit);
            p.y = TerrainHeight.Sample(new Unity.Mathematics.float2(p.x, p.z));
            transform.position = p;

            if (Input.GetKey(KeyCode.Q)) _yaw += rotateSpeed * dt;
            if (Input.GetKey(KeyCode.E)) _yaw -= rotateSpeed * dt;
            if (Input.GetMouseButton(2)) _yaw += Input.GetAxis("Mouse X") * rotateSpeed * 0.05f;

            _targetDistance = Mathf.Clamp(_targetDistance - Input.mouseScrollDelta.y * zoomSpeed, minDistance, maxDistance);
            _distance = Mathf.Lerp(_distance, _targetDistance, 1f - Mathf.Exp(-10f * dt));

            float pitch = Mathf.Lerp(pitchNear, pitchFar, Mathf.InverseLerp(minDistance, maxDistance, _distance));
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            _cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            _cam.localPosition = _cam.localRotation * new Vector3(0f, 0f, -_distance);
        }
    }
}
