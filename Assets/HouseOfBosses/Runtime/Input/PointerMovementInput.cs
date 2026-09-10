using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace HouseOfBosses.Input
{
    // Full-screen UI surface below HUD controls: one captured pointer, floating stick.
    public sealed class PointerMovementInput : MonoBehaviour,
        IPointerDownHandler, IDragHandler, IPointerUpHandler, IInitializePotentialDragHandler
    {
        [SerializeField, Min(1f)] private float stickRadius = 62f;
        [SerializeField, Range(0f, 0.5f)] private float deadZone = 0.1f;
        [SerializeField] private HouseOfBosses.UI.JoystickGraphic visual;

        public void Configure(HouseOfBosses.UI.JoystickGraphic graphic)
        {
            visual = graphic;
            stickRadius = 62f;
        }

        public void OnInitializePotentialDrag(PointerEventData data) => data.useDragThreshold = false;
        private void OnApplicationFocus(bool focused) { if (!focused) ClearPointer(); }
        private void OnApplicationPause(bool paused) { if (paused) ClearPointer(); }
        private InputAction keyboard;
        private Canvas canvas;
        private int? activePointer;
        private Vector2 origin;
        private Vector2 pointerDirection;
        private bool interactionEnabled;

        public Vector2 Direction
        {
            get
            {
                if (!interactionEnabled) return Vector2.zero;
                Vector2 keys = keyboard?.ReadValue<Vector2>() ?? Vector2.zero;
                return keys.sqrMagnitude > 0f ? Vector2.ClampMagnitude(keys, 1f) : pointerDirection;
            }
        }

        private void Awake()
        {
            canvas = GetComponentInParent<Canvas>();
            keyboard = new InputAction("Move", InputActionType.Value);
            keyboard.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            keyboard.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        }

        private void OnEnable() => keyboard?.Enable();
        private void OnDisable()
        {
            keyboard?.Disable();
            ClearPointer();
        }
        private void OnDestroy() => keyboard?.Dispose();

        public void SetInteractionEnabled(bool value)
        {
            interactionEnabled = value;
            if (!value) ClearPointer();
        }

        public void OnPointerDown(PointerEventData data)
        {
            if (!interactionEnabled || activePointer.HasValue ||
                data.button != PointerEventData.InputButton.Left) return;
            activePointer = data.pointerId;
            origin = data.position;
            pointerDirection = Vector2.zero;
            visual?.Show(origin, Vector2.zero, stickRadius);
        }

        public void OnDrag(PointerEventData data)
        {
            if (!interactionEnabled || activePointer != data.pointerId) return;
            float scale = canvas != null ? canvas.scaleFactor : 1f;
            float radius = stickRadius * Mathf.Max(0.01f, scale);
            Vector2 delta = data.position - origin;
            if (delta.magnitude > radius)
            {
                origin = data.position - delta.normalized * radius;
                delta = data.position - origin;
            }
            Vector2 raw = delta / radius;
            float strength = Mathf.Clamp01((raw.magnitude - deadZone) / (1f - deadZone));
            pointerDirection = raw.normalized * strength;
            visual?.Show(origin, delta / Mathf.Max(0.01f, scale), stickRadius);
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (activePointer == data.pointerId) ClearPointer();
        }

        private void ClearPointer()
        {
            visual?.Hide();
            activePointer = null;
            pointerDirection = Vector2.zero;
        }
    }
}
