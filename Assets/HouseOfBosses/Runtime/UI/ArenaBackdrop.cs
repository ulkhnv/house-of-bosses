using UnityEngine;
using UnityEngine.UI;

namespace HouseOfBosses.UI
{
    // Opaque UI outside the camera viewport, including unsafe screen edges.
    public sealed class ArenaBackdrop : MaskableGraphic
    {
        [SerializeField] private RectTransform viewport;
        private readonly Vector3[] corners = new Vector3[4];
        private Rect opening;
        public void Configure(RectTransform area) => viewport = area;
        private void LateUpdate()
        {
            if (viewport == null) return;
            viewport.GetWorldCorners(corners);
            Vector2 min = rectTransform.InverseTransformPoint(corners[0]);
            Vector2 max = rectTransform.InverseTransformPoint(corners[2]);
            Rect next = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            if (next == opening) return;
            opening = next;
            SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect full = rectTransform.rect;
            Quad(mesh, full.xMin, full.yMin, full.xMax, opening.yMin);
            Quad(mesh, full.xMin, opening.yMax, full.xMax, full.yMax);
            Quad(mesh, full.xMin, opening.yMin, opening.xMin, opening.yMax);
            Quad(mesh, opening.xMax, opening.yMin, full.xMax, opening.yMax);
        }
        private void Quad(VertexHelper mesh, float x0, float y0, float x1, float y1)
        {
            int start = mesh.currentVertCount;
            mesh.AddVert(new Vector2(x0, y0), color, Vector2.zero);
            mesh.AddVert(new Vector2(x0, y1), color, Vector2.zero);
            mesh.AddVert(new Vector2(x1, y1), color, Vector2.zero);
            mesh.AddVert(new Vector2(x1, y0), color, Vector2.zero);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }
    }
}
