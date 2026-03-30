using Construcotrs_Varnell_Bridget;
using System;

namespace Constructors_Varnell_Bridget
{
    class Program
    {
        static void Main(string[] args)
        {
            //Create a Games object using the constructor with parameters
            Games myGame = new Games("Red Dead Redemption", "M for Mature");
            //Display information about myGame
            Console.WriteLine($"My favorite game is {myGame.title} and it is a {myGame.genre} game!");
            //Create a Game object using the default constructor
            Games myOtherGame = new Games();
            //Display information about myOtheGame
            Console.WriteLine($"My other favorite game is {myOtherGame.title} and it is a {myOtherGame.genre} game!");
        }
    }
}