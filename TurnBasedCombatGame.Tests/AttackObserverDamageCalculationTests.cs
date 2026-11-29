using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using CET2007_Assignment___Turn_Based_Combat;

namespace TurnBasedCombatGame.Tests
{
    [TestClass]
    public class AttackObserverDamageCalculationTests
    {
        [TestMethod]
        public void DamageCalculation_NoDefence_ReturnsExpectedDamage()
        {
            AttackObserver damageCalc = new AttackObserver();
            damageCalc.OnDamageCalculation(20, 0);
            Assert.AreEqual(20, damageCalc.ActualDamage);
        }

        [TestMethod]
        public void DamageCalculation_WithDefence_ReturnsExpectedDamage()
        {
            AttackObserver damageCalc = new AttackObserver();
            damageCalc.OnDamageCalculation(35, 20);
            Assert.AreEqual(15, damageCalc.ActualDamage);
        }

        [TestMethod]
        public void DamageCalculation_NegativeDamage_ReturnsZeroDamage()
        {
            AttackObserver damageCalc = new AttackObserver();
            damageCalc.OnDamageCalculation(10, 25);
            Assert.AreEqual(0, damageCalc.ActualDamage);
        }

        [TestMethod]
        public void DamageCalculation_ZeroAttackZeroDefence_ReturnsZeroDamage()
        {
            AttackObserver damageCalc = new AttackObserver();
            damageCalc.OnDamageCalculation(0, 0);
            Assert.AreEqual(0, damageCalc.ActualDamage);
        }

        [TestMethod]
        public void DamageCalculation_EqualAttackDefence_ReturnsZeroDamage()
        {
            AttackObserver damageCalc = new AttackObserver();
            damageCalc.OnDamageCalculation(20, 20);
            Assert.AreEqual(0, damageCalc.ActualDamage);
        }

        [TestMethod]
        public void DamageCalculation_HighAttack_ReturnsExpectedDamage()
        {
            AttackObserver damageCalc = new AttackObserver();
            damageCalc.OnDamageCalculation(1000, 20);
            Assert.AreEqual(980, damageCalc.ActualDamage);
        }

        [TestMethod]
        public void DamageCalculation_HighDefence_ReturnsZeroDamage()
        {
            AttackObserver damageCalc = new AttackObserver();
            damageCalc.OnDamageCalculation(20, 1000);
            Assert.AreEqual(0, damageCalc.ActualDamage);
        }
    }
}
