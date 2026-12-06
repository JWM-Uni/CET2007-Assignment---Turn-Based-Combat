# CET2007 Assignment - Turn Based Combat

## Purpose of the Code

This code was created to meet the Game Character and Battle System scenario (Scenario 1) for the CET 2007 Assignment. The goal was to simulate a turn-based battle system where the player can manage a selection of characters, and select to either start the battle, search for a character, sort the characters, view character information, or exit. Each of the 3 character types has their own base stats, names, and a custom skill unique to them. 

When the battle is started, the player chooses one of the 3 characters to play as and it put against an enemy that has it's own stats and name. On their turn, the player can choose from one of the following: attack, defend, skill, view character info, or quit. The corresponding action is then performed and then enemy then takes their turn. As specified, the enemy performs only basic attacks (this could be expanded upon with future development). The battle then ends and the result of the battle is outputted when either the player's character or the enemy are reduced to 0 health, or the player quits the game.

Character Data/Their Battle Stats are saved and loading using a JSON file called "characterData.json", and the actions taken throughout the battle are logged in a text file called "log.txt". User inputs are handled appropriately when actions are made, and the file saving/loading has error-handling to ensure that the data will still be accessible.

## Prerequisites

Visual Studio 2026

## Instructions for running the program

Open the .slx file to load the program into Visual Studio

Run the program

Follow the prompts displayed in the console

## How to view the log and character data

In the same directory as the .slx, open the folder with the project name

Open the bin folder

Open the Debug folder

The log is the text file titled 'log.txt', and the character data is stored in the json file titled 'characterData.json'

-----
## Design choices for the Character Hierarchy explained

In this section, I will discuss the design choices I made for the Character Hierarchy of classes and explain why certain decisions were made.

### Combatant Class

The Combatant Class is the parent class in the character hierarchy. It is an abstract class because it is not intended to be instantiated, only used as a base class for the player and enemy characters. 

I decided to design it this way because both the player and enemy characters share some common properties and methods that I could include in the same class, like ID, Name, Type, Health, and Attack, which prevents me duplicating properties in multiple classes.

It also includes an abstract method called TakeDamage so that custom messages can be used in the subclasses for the player or enemy.

###  PlayerCombatant Class

The PlayerCombatant class inherits from the Combatant class, and is the parent class of Knight, Archer, and Mage. It is an abstract class because it is not intended to be instantiated, only used as an intermediary class to include some specific features for the player's characters.

I decided to design it this way because the player's characters have access to some actions that the enemy character does not need, like defending and using skills, so the properties and methods exclusive to players are not shared with the enemy characters.

It also implements the IComparable interface, allowing the characters to be sorted in the  CharacterFactory's list by name with the built-in Sort method.

It also includes JsonPolymorphism, which I implemented to ensure that when the character data is serialised and deserialised, it is able to differentiate which of PlayerCombatant's child classes the data belongs to, and format it as the correct object.

### IComparable Interface

IComparable is implemented by PlayerCombatant, allowing the built-in Sort method in sort character lists by name. It includes the method CompareTo so that it is required to be implemented by any class for the comparison criteria.

### Knight, Archer, and Mage Classes

Knight, Archer, and Mage are all child classes of PlayerCombatant. They are separated into different classes due to requiring different implementations of the abstract Skill method to fit the character type. 

For Knight, the skill is a slash doing extra damage. 

For Archer, it's a sharpened arrow doing bonus damage. 

For Mage, it's a heal that heals the player's health but does no damage. 

I designed the hierarchy for characters to be modular because it allows for a new character type to be added at any point in the future by adding a class and having it inherit from PlayerCombatant, with the only extra step being to implement their own custom version of the Skill method.

### EnemyCombatant Class

The EnemyCombatant class is a child class of Combatant. The TakeDamage abstract method is implemented in it's own way to include a custom damage taking message.

I decided to design it this way because it allows me to create any number of enemies with different stats by simply changing the stats in the constructor, should I expand this project in the future.

-----
## Design choices for the Game's Management and Operation explained

In this section, I will discuss the design choices behind the rest of the classes that are used to manage and operate the game and it's features, and explain why certain decisions were made.

### Logger Class

Logger is used to manage the logging of information and actions that the player and program take during the runtime of the game. 

I chose to use the Singleton design pattern to ensure that only one instance of the Logger class exists across the entire program. This allows other areas of the program to access the same instance for logging.

It also logs the exact time an action was taken, and can reset the log when the program is ran for the next game.

### JsonManager Class

The JsonManager class is used to manage the saving and loading of character data to a JSON file through serialising and deserialising. 

I initially included the saving and loading directly in the CharacterFactory class, but decided to separate them and put the JSON parts in their own class to keep in line with responsibility principles and separation of concerns. It also helps to encapsulate and protect file access, since it is the only class that will be accessing the JSON directly.

Because Knight, Archer, and Mage are subclasses of PlayerCombatant, I needed to include JSON polymorphism to allow them to be saved and loaded as their individual classes within the lists.

### CharacterFactory Class

CharacterFactory allows the player to select their choice of character for use in the game, and creates the character for them. I chose to use the Factory design pattern for this class to separate the creation and selection of the player character from the main game's logic, so that it can be handled independently. 

It manages the character data list, allowing the player to search for characters, view character information, sort the list by ID or Name, and save and load the data in from and to the list.

I chose to group up these methods because they are all relevant to the character creation and selection process, allowing the other classes to use this class for managing the character data.

### AttackObserver Class + IDamageObserver Interface

AttackObserver is the class responsible for calculating the amount of damage a character receives when attacked. It also implements the IDamageObserver interface, which requires the OnDamageCalculation method to be implemented.

I chose to use the Observer design pattern for this class to separate the damage calculation from the main game's logic. I did this by having the GameManager class notify this observer when a calculation is required.

I also chose to use the IDamageObserver interface here to allow other observers to be created if I were to develop this further, that may track the total amount of damage done for a statistics output or something similar.

### GameManager Class

GameManager is a class that is responsible for overseeing and managing the operation of the game, bringing together several different classes. 

It includes the selected player character, the enemy character, and the damage observer, as well as the GameMenu and RunGame methods.

GameMenu creates a CharacterFactory object, then loads the character data and outputs a menu of pre-game options to the player. These options include starting the game, searching for a character, sorting the character list, viewing all character information, or exiting the system.

RunGame controls the turn based process for combat. Each turn the player is allowed to choose their actions, then it carries out the enemy's basic attack for the turn, and this continues until either character is loses all their health, or the player quits. The outcome and results of the battle are then outputted.

I chose to design it this way because it allows me to create a central system that controls the game, while keeping individual responsibilities within the separate classes.

### Custom Error Classes

InvalidGameStateException is an error I created that is thrown when either the player or the enemy remains unassigned when RunGame is called. I chose to design it this way to handle the characters being unassigned.

ObserverNotSubscribedException is an error I created that is thrown when the observer has not been subscribed to when NotifyDamageCalculation is called. I chose to design it this way to handle any issues that may occur in a scenario where the damage calculation is called for before an observer was assigned.

InvalidDamageValuesException is an error I created that is thrown when negative attack or defence values are passed into NotifyDamageCalculation. I chose to design it this way to handle scenarios that shouldn't be able to occur, as a negative attack or defence value should not happen within the game's runtime.

NegativeDamageTakenException is an error I created that is thrown when a negative amount of damage is passed into the TakeDamage. I chose to design it this way to handle negative integers so that they wouldn't add health to the character and instead throw an error as it shouldn't be possible to deal a negative amount of damage within the game.

-----
## General Comments on my Design and Design Choices

The game logs any actions taken by the player and enemy, as well as the turn count, and the outcomes of the game using the single instance of the Logger class.

I tried to focus on keeping data encapsulated and separating methods into different classes based on responsibilities. Most of the properties are private set properties meaning they can only be viewed by external classes, not modified. I initially had the JSON operations within the CharacterFactory but to protect data access, I moved all JSON operations into the JsonManager class to ensure only one class had direct access to the JSON file and to separate the responsibilities which the CharacterFactory did not need. Likewise, the Logger class is the only class to be able to directly access the TXT file that contains the runtime log.

The design choices I made were to ensure that the program would be expandable in future should I develop it further. Each class was designed to be modular and easy to expand, so that it would be easy to implement new features without impeding or breaking the rest of the program. For example, adding a new character type for the player simply requires adding a new class that inherits from PlayerCombatant and has a unique skill implementation.

All design choices were also made to follow the specification for the Assignment, aiming to meet each of the code implementation requirements, as well as to follow the capabilities explained in the Turn-Based Game scenario.
