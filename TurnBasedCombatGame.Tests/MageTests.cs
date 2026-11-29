using CET2007_Assignment___Turn_Based_Combat;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace TurnBasedCombatGame.Tests
{
    [TestClass]
    public class MageTests
    {
        //Take Damage Tests
        [TestMethod]
        public void TakeDamage_NormalDamage_ReturnsExpectedHealth()
        {
            Mage mage = new Mage();
            mage.TakeDamage(40);
            Assert.AreEqual(80, mage.Health);
        }

        [TestMethod]
        public void TakeDamage_DamageExceedsHealth_ReturnsZeroHealth()
        {
            Mage mage = new Mage();
            mage.TakeDamage(300);
            Assert.AreEqual(0, mage.Health);
        }

        [TestMethod]
        public void TakeDamage_ZeroDamage_ReturnsExpectedHealth()
        {
            Mage mage = new Mage();
            mage.TakeDamage(0);
            Assert.AreEqual(120, mage.Health);
        }

        [TestMethod]
        public void TakeDamage_NegativeDamage_ReturnsExpectedHealth()
        {
            Mage mage = new Mage();
            mage.TakeDamage(-20);
            //Should be 120 because if damage is negative it should go to 0 damage instead
            Assert.AreEqual(120, mage.Health);
        }

        //Defend Test
        [TestMethod]
        public void Defend_ReturnsDefendTrue()
        {
            Mage mage = new Mage();
            bool defendTest = mage.Defend();
            Assert.IsTrue(defendTest);
        }

        //Comparison Tests
        [TestMethod]
        public void CompareTo_FirstAlphabetically_ReturnsExpectedValue()
        {
            Mage mage = new Mage();
            Archer archer = new Archer();
            int numValue = mage.CompareTo(archer);
            Assert.AreEqual(-1, numValue);
        }

        [TestMethod]
        public void CompareTo_LastAlphabetically_ReturnsExpectedValue()
        {
            Mage mage = new Mage();
            Knight knight = new Knight();
            int numValue = mage.CompareTo(knight);
            Assert.AreEqual(1, numValue);
        }

        [TestMethod]
        public void CompareTo_SameAlphabetically_ReturnsExpectedValue()
        {
            Mage mage1 = new Mage();
            Mage mage2 = new Mage();
            int numValue = mage1.CompareTo(mage2);
            Assert.AreEqual(0, numValue);
        }

        //Attack Value Tests
        [TestMethod]
        public void BasicAttack_ReturnsExpectedAttack()
        {
            Mage mage = new Mage();
            int Attack = mage.BasicAttack();
            Assert.AreEqual(15, Attack);
        }

        //Healing Value Tests
        [TestMethod]
        public void Skill_ReturnsExpectedHealth()
        {
            Mage mage = new Mage();
            mage.Health = 10;
            mage.Skill();
            Assert.AreEqual(50, mage.Health);
        }

        [TestMethod]
        public void Skill_ExceedsOriginalHeath_ReturnsOriginalHealth()
        {
            Mage mage = new Mage();
            mage.Skill();
            Assert.AreEqual(120, mage.Health);
        }
    }
}
