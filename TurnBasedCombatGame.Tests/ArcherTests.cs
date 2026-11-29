using CET2007_Assignment___Turn_Based_Combat;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace TurnBasedCombatGame.Tests
{
    [TestClass]
    public class ArcherTests
    {
        //Take Damage Tests
        [TestMethod]
        public void TakeDamage_NormalDamage_ReturnsExpectedHealth()
        {
            Archer archer = new Archer();
            archer.TakeDamage(50);
            Assert.AreEqual(110, archer.Health);
        }

        [TestMethod]
        public void TakeDamage_DamageExceedsHealth_ReturnsZeroHealth()
        {
            Archer archer = new Archer();
            archer.TakeDamage(300);
            Assert.AreEqual(0, archer.Health);
        }

        [TestMethod]
        public void TakeDamage_ZeroDamage_ReturnsExpectedHealth()
        {
            Archer archer = new Archer();
            archer.TakeDamage(0);
            Assert.AreEqual(160, archer.Health);
        }

        [TestMethod]
        public void TakeDamage_NegativeDamage_ReturnsExpectedHealth()
        {
            Archer archer = new Archer();
            archer.TakeDamage(-20);
            //Should be 160 because if damage is negative it should go to 0 damage instead
            Assert.AreEqual(160, archer.Health);
        }

        //Defend Test
        [TestMethod]
        public void Defend_ReturnsDefendTrue()
        {
            Archer archer = new Archer();
            bool defendTest = archer.Defend();
            Assert.IsTrue(defendTest);
        }

        //Comparison Tests
        [TestMethod]
        public void CompareTo_LastAlphabetically_ReturnsExpectedValue()
        {
            Archer archer = new Archer();
            Mage mage = new Mage();
            int numValue = archer.CompareTo(mage);
            Assert.AreEqual(1, numValue);
        }

        //Does not need to test First Alphabetically since the pre-assigned class
        //character names prevent Archer from ever being first or earlier alphabetically

        [TestMethod]
        public void CompareTo_SameAlphabetically_ReturnsExpectedValue()
        {
            Archer archer1 = new Archer();
            Archer archer2 = new Archer();
            int numValue = archer1.CompareTo(archer2);
            Assert.AreEqual(0, numValue);
        }

        //Attack Value Tests
        [TestMethod]
        public void BasicAttack_ReturnsExpectedAttack()
        {
            Archer archer = new Archer();
            int Attack = archer.BasicAttack();
            Assert.AreEqual(30, Attack);
        }

        [TestMethod]
        public void Skill_ReturnsExpectedAttack()
        {
            Archer archer = new Archer();
            int SkillAttack = archer.Skill();
            Assert.AreEqual(45, SkillAttack);
        }
    }
}
