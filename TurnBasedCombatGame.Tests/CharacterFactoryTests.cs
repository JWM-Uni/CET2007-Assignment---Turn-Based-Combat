using CET2007_Assignment___Turn_Based_Combat;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace TurnBasedCombatGame.Tests
{
    [TestClass]
    public class CharacterFactoryTests
    {
        //Searching Tests
        [TestMethod]
        public void SearchCharacter_Knight_ReturnsConfirmation()
        {
            CharacterFactory factory = new CharacterFactory();
            factory.LoadData();
            //Adds a console output to track console writes
            StringWriter output = new StringWriter();
            Console.SetOut(output);
            //Adds a console input to simulate the player's search choice
            Console.SetIn(new StringReader("Knight"));
            factory.SearchCharacter();
            //Index not required to be checked as it varies based on list sorting
            Assert.IsTrue(output.ToString().Contains("Knight exists and was found at index"));
        }

        [TestMethod]
        public void SearchCharacter_Archer_ReturnsConfirmation()
        {
            CharacterFactory factory = new CharacterFactory();
            factory.LoadData();
            //Adds a console output to track console writes
            StringWriter output = new StringWriter();
            Console.SetOut(output);
            //Adds a console input to simulate the player's search choice
            Console.SetIn(new StringReader("Archer"));
            factory.SearchCharacter();
            //Index not required to be checked as it varies based on list sorting
            Assert.IsTrue(output.ToString().Contains("Archer exists and was found at index"));
        }

        [TestMethod]
        public void SearchCharacter_Mage_ReturnsConfirmation()
        {
            CharacterFactory factory = new CharacterFactory();
            factory.LoadData();
            //Adds a console output to track console writes
            StringWriter output = new StringWriter();
            Console.SetOut(output);
            //Adds a console input to simulate the player's search choice
            Console.SetIn(new StringReader("Mage"));
            factory.SearchCharacter();
            //Index not required to be checked as it varies based on list sorting
            Assert.IsTrue(output.ToString().Contains("Mage exists and was found at index"));
        }

        [TestMethod]
        public void SearchCharacter_DifferentCasing_ReturnsConfirmation()
        {
            CharacterFactory factory = new CharacterFactory();
            factory.LoadData();
            //Adds a console output to track console writes
            StringWriter output = new StringWriter();
            Console.SetOut(output);
            //Adds a console input to simulate the player's search choice
            Console.SetIn(new StringReader("mage"));
            factory.SearchCharacter();
            //Index not required to be checked as it varies based on list sorting
            Assert.IsTrue(output.ToString().Contains("mage exists and was found at index"));
        }

        [TestMethod]
        public void SearchCharacter_InvalidInput_ReturnsNotFoundMessage()
        {
            CharacterFactory factory = new CharacterFactory();
            factory.LoadData();
            //Adds a console output to track console writes
            StringWriter output = new StringWriter();
            Console.SetOut(output);
            //Adds a console input to simulate the player's search choice
            Console.SetIn(new StringReader("Warrior"));
            factory.SearchCharacter();
            //Index not required to be checked as it varies based on list sorting
            Assert.IsTrue(output.ToString().Contains("Character type not found in list."));
        }

        //Creating Characters Tests
        [TestMethod]
        public void CreateCharacter_Knight_ReturnsKnightObject()
        {
            CharacterFactory factory = new CharacterFactory();
            factory.LoadData();
            //Adds a console input to simulate the player's creation choice
            Console.SetIn(new StringReader("Knight"));
            PlayerCombatant testPlayer = factory.CreateCharacter();
            Assert.IsInstanceOfType(testPlayer, typeof(Knight));
        }

        [TestMethod]
        public void CreateCharacter_Archer_ReturnsArcherObject()
        {
            CharacterFactory factory = new CharacterFactory();
            factory.LoadData();
            //Adds a console input to simulate the player's creation choice
            Console.SetIn(new StringReader("Archer"));
            PlayerCombatant testPlayer = factory.CreateCharacter();
            Assert.IsInstanceOfType(testPlayer, typeof(Archer));
        }

        [TestMethod]
        public void CreateCharacter_Mage_ReturnsMageObject()
        {
            CharacterFactory factory = new CharacterFactory();
            factory.LoadData();
            //Adds a console input to simulate the player's creation choice
            Console.SetIn(new StringReader("Mage"));
            PlayerCombatant testPlayer = factory.CreateCharacter();
            Assert.IsInstanceOfType(testPlayer, typeof(Mage));
        }

        //No need to test if it returns an invalid object because validation within
        //the method prevents it from returning anything but 1 of the 3 valid classes
    }
}
