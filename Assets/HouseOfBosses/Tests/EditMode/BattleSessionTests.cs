using System;
using HouseOfBosses.Core;
using NUnit.Framework;

namespace HouseOfBosses.Tests
{
    public sealed class BattleSessionTests
    {
        [TestCase(0)]
        [TestCase(-5)]
        public void HealthRejectsNonPositiveMaximum(int maximum)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(maximum));
        }

        [Test]
        public void OverkillClampsHealthAndCannotDamageAgain()
        {
            var health = new Health(3);
            Assert.That(health.Damage(int.MaxValue), Is.True);
            Assert.That(health.Current, Is.Zero);
            Assert.That(health.Damage(1), Is.False);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void InvalidDamageIsRejected(int damage)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(3).Damage(damage));
        }

        [Test]
        public void ReadyAndPausedSessionsRejectCombat()
        {
            var session = new BattleSession(5, 10);
            Assert.That(session.DamagePlayer(2), Is.False);
            Assert.That(session.Resume(), Is.False);
            Assert.That(session.Start(), Is.True);
            Assert.That(session.Start(), Is.False);
            session.Pause();
            Assert.That(session.DamageBoss(10), Is.False);
            Assert.That(session.DamagePlayer(5), Is.False);
            Assert.That(session.PlayerHealth, Is.EqualTo(5));
            Assert.That(session.BossHealth, Is.EqualTo(10));
            Assert.That(session.Resume(), Is.True);
            Assert.That(session.DamageBoss(1), Is.True);
        }

        [TestCase(true, BattleState.Won)]
        [TestCase(false, BattleState.Lost)]
        public void TerminalOutcomeCannotBeOverwritten(bool defeatBoss, BattleState expected)
        {
            var session = new BattleSession(5, 10);
            session.Start();
            if (defeatBoss) session.DamageBoss(10);
            else session.DamagePlayer(5);
            Assert.That(session.State, Is.EqualTo(expected));
            Assert.That(session.DamageBoss(99), Is.False);
            Assert.That(session.DamagePlayer(99), Is.False);
            Assert.That(session.Pause(), Is.False);
            Assert.That(session.Resume(), Is.False);
            Assert.That(session.State, Is.EqualTo(expected));
        }

        [Test]
        public void RestartRestoresBothHealthPoolsAndRunningState()
        {
            var session = new BattleSession(5, 10);
            session.Start();
            session.DamageBoss(4);
            session.DamagePlayer(5);
            session.Restart();
            Assert.That(session.State, Is.EqualTo(BattleState.Running));
            Assert.That(session.PlayerHealth, Is.EqualTo(5));
            Assert.That(session.BossHealth, Is.EqualTo(10));
        }

        [Test]
        public void LethalDamagePublishesOnlyFinalConsistentState()
        {
            var session = new BattleSession(5, 10);
            session.Start();
            int changes = 0;
            session.Changed += () =>
            {
                changes++;
                Assert.That(session.BossHealth, Is.Zero);
                Assert.That(session.State, Is.EqualTo(BattleState.Won));
            };
            session.DamageBoss(10);
            session.DamageBoss(10);
            Assert.That(changes, Is.EqualTo(1));
        }
    }
}
