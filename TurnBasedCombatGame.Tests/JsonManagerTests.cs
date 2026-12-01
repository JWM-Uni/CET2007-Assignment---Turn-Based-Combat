using CET2007_Assignment___Turn_Based_Combat;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace TurnBasedCombatGame.Tests
{
    [TestClass]
    public class JsonManagerTests
    {
        [TestMethod]
        public void LoadCharacterData_ReturnsListOfCharacterData()
        {
            JsonManager jsonLoader = new JsonManager();
            List<PlayerCombatant> tempList = new List<PlayerCombatant>();
            Knight tempKnight = new Knight();
            Archer tempArcher = new Archer();
            Mage tempMage = new Mage();
            tempList.Add(tempKnight);
            tempList.Add(tempArcher);
            tempList.Add(tempMage);
            jsonLoader.SaveCharacterData(tempList);
            List<PlayerCombatant> testList = jsonLoader.LoadCharacterData();
            Assert.AreEqual(3, testList.Count);
        }
    }
}
