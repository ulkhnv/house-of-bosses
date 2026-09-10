using HouseOfBosses.Core;
using UnityEngine;
using UnityEngine.UI;

namespace HouseOfBosses.UI
{
    public sealed class BattleHud : MonoBehaviour
    {
        [SerializeField] private HouseOfBosses.Gameplay.TrainingBoss boss;
        public void ConfigureBoss(HouseOfBosses.Gameplay.TrainingBoss value) => boss = value;
        [SerializeField] private Text controlsLabel;
        [SerializeField] private Text healthLabel;
        public void ConfigureControls(Text controls) => controlsLabel = controls;
        [SerializeField] private Text stateLabel;
        [SerializeField] private Text pauseLabel;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button restartButton;

        public Button PauseButton => pauseButton;
        public Button RestartButton => restartButton;

        public void Configure(Text health, Text state, Text pauseText, Button pause, Button restart)
        {
            healthLabel = health;
            stateLabel = state;
            pauseLabel = pauseText;
            pauseButton = pause;
            restartButton = restart;
        }

        public void Render(BattleSession session)
        {
            healthLabel.text = $"Игрок: {session.PlayerHealth}/{session.PlayerMaxHealth}   •   Босс: {session.BossHealth}/{session.BossMaxHealth}";
            switch (session.State)
            {
                case BattleState.Running:
                    stateLabel.text = boss == null ? "Готовься к броску" : boss.Phase switch
                    {
                        HouseOfBosses.Gameplay.ThrowPhase.Aiming => "Босс целится — продолжай движение",
                        HouseOfBosses.Gameplay.ThrowPhase.Locked => "Цель зафиксирована — выйди из круга!",
                        HouseOfBosses.Gameplay.ThrowPhase.Flight => "Предмет летит — держись вне круга!",
                        HouseOfBosses.Gameplay.ThrowPhase.Impact => boss.LastImpactHit ? "Попадание!" : "Уклонение!",
                        _ => boss.LastImpactHit ? "Попадание: центр героя был в круге" : "Передышка — готовься к броску"
                    };
                    break;
                case BattleState.Paused: stateLabel.text = "Пауза — нажми «Продолжить»"; break;
                case BattleState.Won: stateLabel.text = "Победа! Можно начать новый бой"; break;
                case BattleState.Lost: stateLabel.text = "Поражение — попробуй двигаться раньше"; break;
                default: stateLabel.text = "Подготовка"; break;
            }
            restartButton.gameObject.SetActive(!session.IsRunning);
            if (controlsLabel != null)
            {
                controlsLabel.gameObject.SetActive(session.IsRunning);
                controlsLabel.text = Application.isMobilePlatform
                    ? "Веди пальцем здесь — герой движется" : "Тяни мышью · WASD / стрелки";
            }
            pauseLabel.text = session.State == BattleState.Paused ? "Продолжить" : "Пауза";
            pauseButton.interactable = session.State == BattleState.Running || session.State == BattleState.Paused;
        }
    }
}
