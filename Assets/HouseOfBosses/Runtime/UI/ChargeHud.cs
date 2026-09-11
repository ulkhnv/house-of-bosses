using HouseOfBosses.Bootstrap;
using HouseOfBosses.Core;
using HouseOfBosses.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfBosses.UI
{
    public sealed class ChargeHud : MonoBehaviour
    {
        [SerializeField] private BattleBootstrap battle;
        [SerializeField] private PlayerAutoAttack weapon;
        [SerializeField] private Button toggle;
        [SerializeField] private Text toggleLabel;
        [SerializeField] private Text chargeLabel;
        [SerializeField] private RectTransform fill;
        [SerializeField] private GameObject bar;
        [SerializeField] private LineRenderer ring;

        public void Configure(BattleBootstrap bootstrap, PlayerAutoAttack attack, Button button,
            Text buttonText, Text label, RectTransform progress, GameObject background, LineRenderer circle)
        {
            battle = bootstrap; weapon = attack; toggle = button; toggleLabel = buttonText;
            chargeLabel = label; fill = progress; bar = background; ring = circle;
        }
        private void Start() => toggle.onClick.AddListener(Toggle);
        private void Toggle() => weapon.SetChargeEnabled(!weapon.ChargeEnabled);
        private void Update()
        {
            if (battle.Session == null) return;
            bool active = battle.Session.IsRunning;
            bool paused = battle.Session.State == BattleState.Paused;
            toggle.gameObject.SetActive(!active);
            toggleLabel.text = weapon.ChargeEnabled ? "Заряд: ВКЛ · переключить" : "Заряд: ВЫКЛ · переключить";
            bar.SetActive(active && weapon.ChargeEnabled);
            chargeLabel.gameObject.SetActive(active && weapon.ChargeEnabled);
            chargeLabel.text = weapon.IsCoolingDown ? "Перезарядка…" : weapon.ChargeProgress > 0f
                ? "Заряжаю… движение отменит" : "Остановись для сильного выстрела";
            fill.anchorMax = new Vector2(Mathf.Clamp01(weapon.ChargeProgress), 1f);
            ring.enabled = (active || paused) && weapon.ChargeEnabled && weapon.ChargeProgress > 0f;
            if (!ring.enabled) return;
            ring.transform.position = new Vector3(weapon.transform.position.x, .08f, weapon.transform.position.z);
            int points = Mathf.Max(2, Mathf.CeilToInt(weapon.ChargeProgress * 48f));
            ring.positionCount = points;
            for (int i = 0; i < points; i++)
            {
                float angle = -Mathf.PI * .5f + i / 47f * Mathf.PI * 2f;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * .55f);
            }
        }
        private void OnDestroy() { if (toggle != null) toggle.onClick.RemoveListener(Toggle); }
    }
}
