using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using CET2007_Assignment___Turn_Based_Combat;

namespace TurnBasedCombatGame.Tests
{
    [TestClass]
    public class KnightTests
    {
        //Take Damage Tests
        [TestMethod]
        public void TakeDamage_NormalDamage_ReturnsExpectedHealth()
        {
            Knight knight = new Knight();
            knight.TakeDamage(50);
            Assert.AreEqual(150, knight.Health);
        }

        [TestMethod]
        public void TakeDamage_DamageExceedsHealth_ReturnsZeroHealth()
        {
            Knight knight = new Knight();
            knight.TakeDamage(300);
            Assert.AreEqual(0, knight.Health);
        }

        [TestMethod]
        public void TakeDamage_ZeroDamage_ReturnsExpectedHealth()
        {
            Knight knight = new Knight();
            knight.TakeDamage(0);
            Assert.AreEqual(200, knight.Health);
        }

        [TestMethod]
        public void TakeDamage_NegativeDamage_ReturnsExpectedHealth()
        {
            Knight knight = new Knight();
            knight.TakeDamage(-20);
            //Should be 200 because if damage is negative it should go to 0 damage instead
            Assert.AreEqual(200, knight.Health);
        }

        //Defend Test
        [TestMethod]
        public void Defend_ReturnsDefendTrue()
        {
            Knight knight = new Knight();
            bool defendTest = knight.Defend();
            Assert.IsTrue(defendTest);
        }

        //Comparison Tests
        [TestMethod]
        public void CompareTo_FirstAlphabetically_ReturnsExpectedValue()
        {
            Knight knight = new Knight();
            Mage mage = new Mage();
            int numValue = knight.CompareTo(mage);
            Assert.AreEqual(-1, numValue);
        }

        //Does not need to test Last Alphabetically since the pre-assigned class
        //character names prevent Knight from ever being second or later alphabetically

        [TestMethod]
        public void CompareTo_SameAlphabetically_ReturnsExpectedValue()
        {
            Knight knight1 = new Knight();
            Knight knight2 = new Knight();
            int numValue = knight1.CompareTo(knight2);
            Assert.AreEqual(0, numValue);
        }

        //Attack Value Tests
        [TestMethod]
        public void BasicAttack_ReturnsExpectedAttack()
        {
            Knight knight = new Knight();
            int Attack = knight.BasicAttack();
            Assert.AreEqual(25, Attack);
        }

        [TestMethod]
        public void Skill_ReturnsExpectedAttack()
        {
            Knight knight = new Knight();
            int SkillAttack = knight.Skill();
            Assert.AreEqual(35, SkillAttack);
        }
    }
}
