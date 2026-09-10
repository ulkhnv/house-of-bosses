using UnityEngine;
using UnityEngine.UI;

namespace HouseOfBosses.UI
{
    // Geometry only: no texture allocation or per-frame object creation.
    public sealed class JoystickGraphic : MaskableGraphic
    {
        [SerializeField] private Graphic idleHint;
        public void Configure(Graphic hint) => idleHint = hint;
        private Vector2 knob;
        private float radius;
        public void Show(Vector2 screenOrigin, Vector2 offset, float size)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)rectTransform.parent, screenOrigin, null, out Vector2 local);
            rectTransform.localPosition = local;
            radius = size;
            knob = offset;
            if (idleHint != null) idleHint.enabled = false;
            enabled = true;
            SetVerticesDirty();
        }
        public void Hide()
        {
            enabled = false;
            if (idleHint != null) idleHint.enabled = true;
        }
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Disc(mesh, Vector2.zero, radius, new Color(0.7f, 0.9f, 0.9f, 0.18f));
            Disc(mesh, knob, radius * 0.32f, new Color(0.4f, 0.95f, 0.9f, 0.85f));
        }
        private static void Disc(VertexHelper mesh, Vector2 center, float size, Color tint)
        {
            const int segments = 40;
            int first = mesh.currentVertCount;
            mesh.AddVert(center, tint, Vector2.zero);
            for (int i = 0; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                mesh.AddVert(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * size, tint, Vector2.zero);
                if (i > 0) mesh.AddTriangle(first, first + i, first + i + 1);
            }
        }
    }
}
