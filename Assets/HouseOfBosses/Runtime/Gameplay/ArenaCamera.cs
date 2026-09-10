using UnityEngine;

namespace HouseOfBosses.Gameplay
{
    [RequireComponent(typeof(Camera))]
    public sealed class ArenaCamera : MonoBehaviour
    {
        [SerializeField] private RectTransform viewport;
        private Camera view;
        private readonly Vector3[] corners = new Vector3[4];
        public void Configure(RectTransform area) => viewport = area;
        private void Awake() => view = GetComponent<Camera>();
        private void LateUpdate()
        {
            if (viewport != null && Screen.width > 0 && Screen.height > 0)
            {
                viewport.GetWorldCorners(corners);
                view.rect = new Rect(corners[0].x / Screen.width, corners[0].y / Screen.height,
                    (corners[2].x - corners[0].x) / Screen.width,
                    (corners[2].y - corners[0].y) / Screen.height);
            }
            // Include warning circles even when their center is at a movement boundary.
            view.orthographicSize = Mathf.Max(6.4f, 5.65f / Mathf.Max(0.1f, view.aspect));
        }
    }
}
