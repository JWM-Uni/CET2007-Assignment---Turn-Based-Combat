using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using CET2007_Assignment___Turn_Based_Combat;

namespace TurnBasedCombatGame.Tests
{
    [TestClass]
    public class GameManagerTests
    {
        //Error Handling Tests
        [TestMethod]
        public void RunGame_NoPlayerOrEnemyAssigned_ThrowsInvalidGameStateException()
        {
            GameManager testGame = new GameManager();
            Assert.ThrowsException<InvalidGameStateException>(() => testGame.RunGame());
        }

        [TestMethod]
        public void NotifyDamageCalculation_NoObserver_ThrowsObserverNotSubscribedException()
        {
            GameManager testGame = new GameManager();
            Assert.ThrowsException<ObserverNotSubscribedException>(() => testGame.NotifyDamageCalculation(20, 10));
        }

        [TestMethod]
        public void NotifyDamageCalculation_NegativeAttackOrDefence_ThrowsInvalidDamageValuesException()
        {
            GameManager testGame = new GameManager();
            AttackObserver testObserver = new AttackObserver();
            testGame.SubscribeToObserver(testObserver);
            Assert.ThrowsException<InvalidDamageValuesException>(() => testGame.NotifyDamageCalculation(-10, 20));
        }
    }
}
