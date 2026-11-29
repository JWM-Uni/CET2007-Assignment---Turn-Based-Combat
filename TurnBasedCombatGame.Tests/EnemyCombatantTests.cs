using CET2007_Assignment___Turn_Based_Combat;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace TurnBasedCombatGame.Tests
{
    [TestClass]
    public class EnemyCombatantTests
    {
        //Take Damage Tests
        [TestMethod]
        public void TakeDamage_NormalDamage_ReturnsExpectedHealth()
        {
            EnemyCombatant enemy = new EnemyCombatant();
            enemy.TakeDamage(30);
            Assert.AreEqual(120, enemy.Health);
        }

        [TestMethod]
        public void TakeDamage_DamageExceedsHealth_ReturnsZeroHealth()
        {
            EnemyCombatant enemy = new EnemyCombatant();
            enemy.TakeDamage(300);
            Assert.AreEqual(0, enemy.Health);
        }

        [TestMethod]
        public void TakeDamage_ZeroDamage_ReturnsExpectedHealth()
        {
            EnemyCombatant enemy = new EnemyCombatant();
            enemy.TakeDamage(0);
            Assert.AreEqual(150, enemy.Health);
        }

        [TestMethod]
        public void TakeDamage_NegativeDamage_ReturnsExpectedHealth()
        {
            EnemyCombatant enemy = new EnemyCombatant();
            enemy.TakeDamage(-20);
            //Should be 150 because if damage is negative it should go to 0 damage instead
            Assert.AreEqual(150, enemy.Health);
        }

        //Attack Value Tests
        [TestMethod]
        public void BasicAttack_ReturnsExpectedAttack()
        {
            EnemyCombatant enemy = new EnemyCombatant();
            int Attack = enemy.BasicAttack();
            Assert.AreEqual(30, Attack);
        }
    }
}
