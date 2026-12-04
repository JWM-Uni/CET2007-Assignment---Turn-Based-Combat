using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CET2007_Assignment___Turn_Based_Combat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Creates a game manager
            GameManager gameManager = new GameManager();

            //Opens the menu and lets the player choose options or start the game
            string startOrExit = gameManager.GameMenu();

            //If start game (1) was the output of GameMenu, runs the game, otherwise the program ends
            if (startOrExit == "1")
            {
                try
                {
                    gameManager.RunGame();
                }
                catch (InvalidGameStateException ex) //Handles exceptions caused by a missing assignment of the player or enemy
                {
                    Console.WriteLine("Game State Error: " + ex);
                    Logger.GetInstance().Log("Game State Error: " + ex);
                    Console.WriteLine("Please restart the game.");
                }
                catch (ObserverNotSubscribedException ex) //Handles exceptions caused by a missing subscription to the observer
                {
                    Console.WriteLine("Observer Subscription Error: " + ex);
                    Logger.GetInstance().Log("Observer Subscription Error: " + ex);
                    Console.WriteLine("Please restart the game.");
                }
                catch (InvalidDamageValuesException ex) //Handles exceptions caused by negative damage values being passed to the damage calculator
                {
                    Console.WriteLine("Invalid Damage Values Error: " + ex);
                    Logger.GetInstance().Log("Invalid Damage Values Error: " + ex);
                    Console.WriteLine("Please restart the game.");
                }
                catch (Exception ex) //Handles any other exceptions that may occur during the game
                {
                    Console.WriteLine("Error: " + ex);
                    Logger.GetInstance().Log("Error: " + ex);
                }
            }
            else { }
        }
    }
}
