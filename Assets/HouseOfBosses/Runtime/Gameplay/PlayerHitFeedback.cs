using HouseOfBosses.Core;
using UnityEngine;

namespace HouseOfBosses.Gameplay
{
    [RequireComponent(typeof(Renderer))]
    public sealed class PlayerHitFeedback : MonoBehaviour
    {
        [SerializeField] private Renderer visualBody;
        public void ConfigureBody(Renderer renderer) => visualBody = renderer;
        private BattleSession session;
        private Renderer body;
        private MaterialPropertyBlock properties;
        private float protection;
        private float remaining;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        public bool IsProtected => remaining > 0f;

        public void Initialize(BattleSession battle, float duration)
        {
            session = battle;
            protection = duration;
            body = visualBody != null ? visualBody : GetComponent<Renderer>();
            properties = new MaterialPropertyBlock();
            ResetFeedback();
        }
        public bool TryHit(int damage)
        {
            if (session == null || !session.IsRunning || IsProtected || damage <= 0) return false;
            remaining = protection;
            properties.SetColor(BaseColor, new Color(1f, .65f, .45f));
            body.SetPropertyBlock(properties);
            session.DamagePlayer(damage);
            return true;
        }
        public void ResetFeedback()
        {
            remaining = 0f;
            if (body != null) body.SetPropertyBlock(null);
        }
        private void Update()
        {
            if (session == null || !session.IsRunning || !IsProtected) return;
            remaining = Mathf.Max(0f, remaining - Time.deltaTime);
            if (!IsProtected) ResetFeedback();
        }
    }
}
