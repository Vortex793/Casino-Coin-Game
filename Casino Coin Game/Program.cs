using System.Data;

namespace Casino_Coin_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random generator = new Random();
            int score = 3, coinFlip;
            string result, choice;

            Console.WriteLine("Welcome to the coin flip casino game!");
            Console.WriteLine("You will be asked heads or tails or if you want to quit");
            Console.WriteLine("You start with 3 points");
            Console.WriteLine("---------------------------------------------------------");
            Console.Write("Press ENTER to continue: ");
            Console.ReadKey();
            Console.Clear();
            
            while (score > 0)
            {
                Console.WriteLine("You have " + score + " points");     //Displays points
                Console.WriteLine("Pick Heads, Tails, or quit (also h or t)");
                Console.Write(": ");                                    //User input
                choice = Console.ReadLine().ToLower();
                Console.Clear();

                if (choice == "quit")           //If the user quits 
                {
                    Console.WriteLine("You finished with " + score + " points.");
                    break;
                }
                else if (choice == "heads" || choice == "h" || choice == "tails" || choice == "t")        //If the coin lands on heads or tails
                {
                    coinFlip = generator.Next(1, 3);


                    if (coinFlip == 1)
                    {
                        result = "heads";

                    }
                    else
                    {
                        result = "tails";
                    }

                    Console.WriteLine("The coin landed on " + result + ".");
                    

                    if (choice == result)
                    {
                        Console.WriteLine("Your guess is correct (+1 point).");
                        ++score;
                    }
                    else
                    {
                        
                        Console.WriteLine("Your guess is incorrect (-1 point).");
                        --score;
                    }
                    Console.WriteLine("---------------------");


                }
                else
                {
                    Console.WriteLine("invalid choice, choose: heads, tails or quit.");         //Invalid choice is entered
                }

                if (score == 0)                             //If the user looses all points
                {
                    Console.Clear();
                    Console.WriteLine("Out of points :(");
                }
            }
        }
    }
}
