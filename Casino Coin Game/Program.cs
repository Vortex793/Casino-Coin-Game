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
                Console.WriteLine("You have " + score + " points");
                Console.WriteLine("Pick one of the 3");
                Console.WriteLine("Heads, Tails, quit");

                choice = Console.ReadLine().ToLower();
                Console.Clear();

                if (choice == "quit")
                {
                    Console.WriteLine("You finished with " + score + " points.");
                    break;
                }
                else if (choice == "heads" || choice == "tails")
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
                    Console.WriteLine("---------------------");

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
                    
           
                    
                }
                else
                {
                    Console.WriteLine("invalid choice, choose: heads, tails or quit.");
                }

                if (score == 0)
                {
                    Console.WriteLine("Out of points :(");
                    Console.WriteLine();
                    Console.Write("Press ENTER to end the program");
                }
            }
        }
    }
}
