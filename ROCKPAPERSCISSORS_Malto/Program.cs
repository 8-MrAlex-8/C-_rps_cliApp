using System;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Security.Policy;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace ROCKPAPERSCISSORS_Malto
{
    public class Player
    {
        protected int healthPoints;
        protected char choice;

        public int HealthPoints
        {
            get { return healthPoints; }
            set { healthPoints = value; }
        }

        public char Choice
        {
            get { return choice; }
            set { choice = value; }
        }
    }

    public class Human:Player
    {
        private int potionCount;
        private string playerName;

        public int Potions
        {
            get { return potionCount; }
            set { potionCount = value; }
        }

        public string Name
        {
            get { return playerName; }
            set { playerName = value; }
        }
    
    }

    public class Computer:Player
    {
        private string botDifficulty;

        public string Difficulty
        {
            get { return botDifficulty; }
            set { botDifficulty = value; }
        }

        private static Random random = new Random();

        public char ComputerChoice(Computer computer, char ch)
        {
            List<char> list = new List<char>();

            // [EASY]:  Computer slightly more likely to pick MATCHING choice (33.33% -> 35% (or 7/20))
            //          Computer slightly more likely to pick LOSING choice (33.33% -> 35% (or 7/20))

            if (computer.Difficulty == "EASY")
                list = new List<char> 
                { ch, GetLosingChoice(ch), GetLosingChoice(ch), ch, GetWinningChoice(ch), ch, ch, GetWinningChoice(ch), GetWinningChoice(ch),
                  GetLosingChoice(ch), ch, GetLosingChoice(ch), GetLosingChoice(ch), ch, GetWinningChoice(ch), GetLosingChoice(ch),
                  ch, GetWinningChoice(ch), GetLosingChoice(ch), GetWinningChoice(ch) };

            // [MEDIUM] : Choices are all equally likely 
            else if (computer.Difficulty == "MEDIUM")
                list = new List<char> { 'R', 'P', 'S' };

            // [HARD]: Computer slightly more likely to pick WINNING choice (33% -> 40%)
            else if (computer.Difficulty == "HARD")
                list = new List<char> { GetWinningChoice(ch), ch, GetLosingChoice(ch), GetWinningChoice(ch)};

            int index = random.Next(list.Count);
            char computerChoice = list[index];

            return computerChoice;
        }

        private char GetLosingChoice(char humanChoice)
        {
            if (humanChoice == 'R') return 'S';
            if (humanChoice == 'P') return 'R';
            return 'P';
        }

        private char GetWinningChoice(char humanChoice)
        {
            if (humanChoice == 'R') return 'P';
            if (humanChoice == 'P') return 'S';
            return 'R';
        }
    }

    internal class Program
    {
       
        private static int CheckWinner(char humanChoice, char compChoice)
        {
            // Human perspective: Winning Combinations
            Dictionary<char, char> winConditions = new Dictionary<char, char>() {
                {'R', 'S'},
                {'S', 'P'},
                {'P', 'R'},
            };

            if (humanChoice == compChoice) { TieMessage(); return 0; }                      //tied game

            else if (winConditions[humanChoice] == compChoice) { WinMessage(); return 1; }  //player wins

            else { LoseMessage(); return -1; }                                              //player loses
        }

        static void TieMessage() {
            Console.Write("   TIED GAME!"); Thread.Sleep(800);
            Console.Write("\n\n   You're both safe. "); Thread.Sleep(1000);
            Console.Write("For now."); Thread.Sleep(500);
        }

        static void WinMessage() {
            Console.Write("   PLAYER WINS!"); Thread.Sleep(800);
            Console.Write("\n\n   COMPUTER loses a health point."); Thread.Sleep(500);
        }

        static void LoseMessage() {
            Console.Write("   COMPUTER WINS!"); Thread.Sleep(800);
            Console.Write("\n\n   PLAYER loses a health point."); Thread.Sleep(500);
        }

        static void EllipsisLoading() {
            for (int i = 0; i < 3; i++) {
                Console.Write(".");
                Thread.Sleep(500);
            }
        }

        static void PrintHP(int humanHP, int computerHP)
        {
            Console.Write("   HUMAN HP: ");
            for (int i = 0; i < humanHP; i++) {
                Console.Write("+ ");
                Thread.Sleep(500);
            }

            Console.Write("\n   COMPUTER HP: ");
            for (int i = 0; i < computerHP; i++) {
                Console.Write("+ ");
                Thread.Sleep(500);
            }

            Console.Write("\n\n");
        }

        static void ScrollPrintMedium(string str)
        {
            Console.Write("   ");
            foreach (char c in str) {
                Console.Write(c);
                Thread.Sleep(75);
            }
            Thread.Sleep(1250);
            Console.Write("\n\n");
        }

        static void ScrollPrintFast(string str)
        {
            Console.Write("   ");
            foreach (char c in str) {
                Console.Write(c);
                Thread.Sleep(45);
            }
            Thread.Sleep(1250);
            Console.Write("\n\n");
        }

        static void PressAnyKey()
        {
            Console.Write("\n");
            Console.CursorVisible = false;
            PrintCenter("[ Press any key to continue... ]");
            Console.ReadKey();
            Console.Clear();
        }

        static void PrintCenter(string str) { Console.WriteLine(String.Format("{0," + ((Console.WindowWidth / 2) + (str.Length / 2)) + "}", str)); }

        static void PrintDifficulties() {
            Console.Write("   SELECT DIFFICULTY:"); Thread.Sleep(3000);

            Console.WriteLine("\n\n   [1. EASY]");
            Console.WriteLine("\t   - Player has 3 HP and 1 potion. Computer remains at 3 HP.");                                //accounted for
            Console.WriteLine("\t   - Resurrect roll with 33.33% success rate guaranteed if player dies without potion.");      //accounted for
            Console.WriteLine("\t   - Resurrect odds increased if player dies with potion (50% -> 60%).");                      //accounted for
            Console.WriteLine("\t   - Computer slightly more likely to pick MATCHING choice (33.33% -> 35%).");                 //accounted for
            Console.Write("\t   - Computer slightly more likely to pick LOSING choice (33.33% -> 35%).");                       //accounted for
            Thread.Sleep(2500);

            Console.Write("\n");
            Console.WriteLine("\n   [2. MEDIUM]");
            Console.WriteLine("\t   - Original Rules. Player has 3 HP and 1 Potion. Computer has 3HP.");                        //accounted for
            Console.WriteLine("\t   - 50% Resurrect odds with potion. ");                                                       //accounted for
            Console.WriteLine("\t   - 0% Resurrect odds without potion.");                                                      //accounted for
            Console.Write("\t   - Computer choice odds aren't affected.");                                                      //accounted for
            Thread.Sleep(2500);

            Console.Write("\n");
            Console.WriteLine("\n   [3. HARD]");
            Console.WriteLine("\t   - Computer has 5 HP.");                                                                     //accounted for
            Console.WriteLine("\t   - Player has 4 HP and 3 potions.");                                                         //accounted for
            Console.WriteLine("\t   - Potion used for healing has 20% chance to fail.");                                        //accounted for
            Console.WriteLine("\t   - Potion used for resurrecting has decreased efficiency (50% -> 40%)");                     //accounted for
            Console.Write("\t   - Computer slightly more likely to pick WINNING choice (33% -> 40%) \n\n");                     //accounted for
            Thread.Sleep(2500);
        }

        static void GameSetup(Human human, Computer computer)
        {
            char choice;
            List<char> list = new List<char>() { '1', '2', '3' };

            try { 
                Console.WriteLine("\n");
                
                Console.Write("   Hello! Before we start with the game, I would like to thank you for taking the time to test this out. ");
                Console.Write("\n   It took some work to make this, especially with the game settings and narratives I've included. ");
                Console.Write("\n   I hope the game is worth your while.");
                Console.Write("\n   May you enjoy it, and have a marvelous day! ");
                Console.Write("\n   - Alex ");
                Thread.Sleep(3000);
                
                Console.WriteLine("\n");

                PrintDifficulties();

                do {
                    Console.Write("   Choice: ");
                    choice = Console.ReadKey().KeyChar; 

                    // ".Keychar;" strictly forces a one-character input. Naturally, strings aren't considered, exception-wise,
                    // but user can't input strings anyway because it cuts short after first character input. 

                    if (list.Contains(choice)) {
                        switch(choice) {
                            case '1':
                                human.HealthPoints = 3; 
                                human.Potions = 1; 
                                computer.HealthPoints = 3;
                                computer.Difficulty = "EASY";
                                break;
                            case '2':
                                human.HealthPoints = 3;
                                human.Potions = 1;
                                computer.HealthPoints = 3;
                                computer.Difficulty = "MEDIUM";
                                break;
                            case '3':
                                computer.HealthPoints = 5;
                                human.HealthPoints = 4;
                                human.Potions = 3;
                                computer.Difficulty = "HARD";
                                break;
                        }
                    }

                    else
                        Console.WriteLine("\n   Invalid choice. Please input 1, 2, or 3.\n");

                } while (!list.Contains(choice));

            } catch (Exception ex) { Console.Write("\n   " + ex.Message + " \n"); }
        
            finally { PressAnyKey(); }

        }

        static void IntroScript(Human human, Computer computer) {
            Console.WriteLine("\n");
            
            ScrollPrintMedium("Greetings, mortal. ");
            ScrollPrintFast("You have been selected to participate in a game of life or death. ");
            ScrollPrintFast("You will be fighting against my greatest, Ælexander, in a game of...");
            ScrollPrintMedium("ROCK, PAPER, SCISSORS! ");
            ScrollPrintFast($"You will have {human.HealthPoints} hit points. ");
            ScrollPrintFast($"Ælexander will have {computer.HealthPoints} hit points. ");

            PrintHP(human.HealthPoints, computer.HealthPoints);

            ScrollPrintFast("Whoever first gets their opponent's health down to 0, wins. ");
            ScrollPrintFast($"As you are but a pawn compared to my machine, I will give you {human.Potions} health potion. ");
            ScrollPrintMedium($">>> Obtained [HEALTH POTION] ({human.Potions})!");
            ScrollPrintFast("Before anything else, speak your name, mortal. ");
            Console.Write("   >>>   ");

            //At the beginning of the game, the program shall ask the user for their name. 
            string name = Console.ReadLine();
            human.Name = name;

            Console.Write("\n"); ScrollPrintMedium("...Interesting.");
            Console.WriteLine($"   Well, {name}, ready or not--LET THE GAMES BEGIN!\n"); Thread.Sleep(1200);
            Console.Write("\n\n");
            
            PressAnyKey();
        }

        static bool HPisFull (Human human, Computer computer) 
        {
            bool diffNotHardFullHP  = (computer.Difficulty != "HARD" && human.HealthPoints == 3);
            bool diffHardFullHP     = (computer.Difficulty == "HARD" && human.HealthPoints == 4);
            
            return (diffNotHardFullHP || diffHardFullHP);
        }

        static void GameDefeatMsg() {
            ScrollPrintMedium(">>> YOU HAVE BEEN DEFEATED BY Ælexander.");
            ScrollPrintMedium("HAHAHAHA! I told you--he's my greatest! What else did you expect?!");
            ScrollPrintFast(">>> GAME OVER.");
        }

        static void ResurrectMsg(string name)
        {
            ScrollPrintMedium("No, not yet.");
            ScrollPrintMedium("...");
            ScrollPrintMedium("I'M NOT DONE YET!");
            ScrollPrintFast($">>> {name} has shown resolve and has resurrected!");
        }

        static void HumanUsePotion(Human human, Computer computer)
        {

            /* POTION MECHANICS: Voluntary Use */
            // !!! Fourth input option only for the player to use a health potion.

            // human has full health
            if (HPisFull(human, computer)) {
                Console.Write("\n\n   >>>");
                ScrollPrintFast($"{human.Name}'s HP is full!");
            }

            // human has taken damage
            else {

                // but human has no potion
                if (human.Potions == 0) {
                    Console.Write("\n\n   >>>");
                    ScrollPrintFast($"{human.Name} is out of item [HEALTH POTION].");
                }

                // and human has potion
                else {
                    Console.Write("\n\n>>>");
                    ScrollPrintFast($"{human.Name} chose to use the [HEALTH POTION].");   // prompt appears regardless of difficulty

                    // healing has no risk of failure if difficulty is easy or medium.
                    if (computer.Difficulty != "HARD") {
                        ScrollPrintFast($">>>   {human.Name}'s HP has been restored!");

                        // Potion restores 1 HP for the player.
                        human.HealthPoints++;
                    }

                    else if (computer.Difficulty == "HARD") {
                        //for HARD difficulty: Potion has 20% chance to fail. (roll for success)
                        Random random = new Random();
                        List<int> healSuccess = new List<int>() { 1, 0, 1, 1, 1 };
                        int index = random.Next(healSuccess.Count);
                        int result = healSuccess[index];

                        if (result == 0)
                            ScrollPrintFast($">>> The potion flask broke in battle! {human.Name} was not able to restore health.");

                        else if (result == 1) {
                            ScrollPrintFast($">>>   {human.Name}'s HP has been restored!");
                            human.HealthPoints++;
                        }
                    }

                    human.Potions--;    // human loses potion whether healing is successful or failed.
                }
            }
        }

        static void Main(string[] args)
        {
            Human human = new Human();
            Computer computer = new Computer();
            int roundNo = 1;

            try {
                GameSetup(human, computer);
                IntroScript(human, computer);

                do { 
                    List<char> list = new List<char> { 'R', 'P', 'S', 'H' };

                    /* TURN COMMENCE */

                    do {
                        Console.Clear();

                        Console.Write("\n");

                        PrintCenter("====================================");

                        if (human.HealthPoints == 1 && computer.HealthPoints == 1)
                            PrintCenter($"SUDDEN DEATH");

                        else
                            PrintCenter($"ROUND {roundNo}");

                        PrintCenter("====================================");


                        //Potion tip only comes up if the player needs and still has it.

                        if (human.Potions > 0 && !HPisFull(human, computer))
                             Console.Write("\n\n   [TIP: Input 'H' to use the [POTION] in your inventory!]");

                        Console.Write("\n\n");

                        //During each turn, player provides input.
                        ScrollPrintFast("Rock (R), Paper (P), or Scissors (S)? ");
                        Console.Write("   >>>   ");

                        char humanChoice = Console.ReadKey().KeyChar;   //same strategy on KeyChar applies.
                        human.Choice = Char.ToUpper(humanChoice);

                        if (!list.Contains(human.Choice)) {
                            Console.WriteLine("\n\n   Invalid choice. Please input R, P, S or H."); PressAnyKey();
                        }

                    } while (!list.Contains(human.Choice));

                    if (human.Choice == 'H')
                        HumanUsePotion(human, computer);                                            

                    // Potion use forces PC to skip the turn.
                    else { 
                        //After player input, computer randomly chooses its option.
                        Console.Write("\n\n   Computer is making a choice"); EllipsisLoading();

                        char compChoice = computer.ComputerChoice(computer, human.Choice);                                
                        computer.Choice = Char.ToUpper(compChoice);

                        /* DISPLAY RESULT */

                        Thread.Sleep(300); Console.Write("\n\n   RESULT: "); Thread.Sleep(1000);

                        // Choices of player & computer
                        Console.Write($"\n\n   Human Choice: {human.Choice} "); Thread.Sleep(1000);
                        Console.Write($"\n   Computer Choice: {computer.Choice} "); Thread.Sleep(800);
                        Console.Write("\n\n");

                        // Player win/loss ([HUMAN] WIN: 1; DRAW: 0; LOSE: -1)
                        int gameStatus = CheckWinner(human.Choice, computer.Choice);

                        if (gameStatus == 1) { computer.HealthPoints--; }       // Human win
                        else if (gameStatus == -1) { human.HealthPoints--; }    // Human lose

                        Console.Write("\n\n");
                    }

                    PrintHP(human.HealthPoints, computer.HealthPoints);   // Display remaining HP         

                    Console.WriteLine("   The game continues..."); PressAnyKey();

                    roundNo++;

                    /* POTION MECHANICS: Involuntary Use */
                    // If player has 1 HP and PC makes winning choice, 50% chance for the potion to be used as long
                    // as it is still in player's inventory.

                    // if human dies and has potion:
                    if (human.HealthPoints == 0 && human.Potions > 0) {
                        Random random = new Random();
                        List<int> resurrect = new List<int>();

                        switch (computer.Difficulty) {
                            case "EASY":    resurrect = new List<int> { 0, 1, 1, 0, 1, 0, 0, 1, 1, 1 }; break;   // [EASY]: 60% resurrect odds
                            case "MEDIUM":  resurrect = new List<int> { 0, 1, 0, 1, 0, 1, 0, 1, 0, 1 }; break;   // [MEDIUM]: 50% resurrect odds
                            case "HARD":    resurrect = new List<int> { 0, 0, 1, 0, 1, 1, 0, 1, 0, 0 }; break;   // [HARD]: 40% resurrect odds
                        }

                        int index   = random.Next(resurrect.Count);
                        int result  = resurrect[index];
                        
                        Console.Write("\n\n");
                        ScrollPrintMedium("...");

                        // human does not resurrect
                        if (result == 0) { GameDefeatMsg(); break; }

                        // human resurrects and uses up a potion
                        else if (result == 1) {
                            ResurrectMsg(human.Name);
                            human.HealthPoints++;
                            human.Potions--;
                        }

                        PressAnyKey();

                    }

                    // special condition on EASY difficulty: 33% resurrect odds on player death despite having no potions:
                    else if (human.HealthPoints == 0 && human.Potions == 0 && computer.Difficulty == "EASY")
                    {
                        //[EASY]: Resurrect roll with 33.33% success rate guaranteed if player dies without potion.

                        Random random = new Random();
                        List<int> resurrect = new List<int>() { 1, 0, 0 };

                        int index   = random.Next(resurrect.Count);
                        int result  = resurrect[index];

                        if (result == 0) { GameDefeatMsg(); break; }   // resurrect fail

                        else if (result == 1) {                 // resurrect success
                            ResurrectMsg(human.Name);
                            human.HealthPoints++;
                        }

                        PressAnyKey();
                    }

                    // if computer dies:
                    else if (computer.HealthPoints == 0) {
                        Console.Write("\n\n");
                        ScrollPrintMedium("SYSTEM FAILURE!");
                        ScrollPrintMedium("ⱧɄ₥₳₦ Ⱨ₳₴ ₩Ø₦");
                        ScrollPrintMedium("HꓵWⱯИ HⱯƧ MOИ----------------------");
                        ScrollPrintFast("HUMAN HAS WON.");
                        ScrollPrintMedium("...!!!");
                        ScrollPrintMedium(">>> Ælexander has self-destructed!");
                        ScrollPrintMedium($">>> {human.Name} HAS DEFEATED Ælexander!");
                        ScrollPrintMedium("T-this can't be...!");
                        ScrollPrintMedium("NOOOOOOOOOO!!!");
                        ScrollPrintMedium($">>> {human.Name} has taken victory over the Overlord! Congratulations!");
                        PressAnyKey(); break;
                    }

                } while (human.HealthPoints != 0 && computer.HealthPoints != 0);    // Game goes on until either player dies.
            }
            catch (Exception ex) { Console.Write("\n\n   " + ex.Message + " "); PressAnyKey(); }
        }
    }
}

// NOTE: You may think that the situation where a player dies should be outside the do-while loop,
// however, since resurrection is viable in this game, it needs to be inside the do-while loop for
// the flow to remain properly working (i.e., goes back to the round count/game prompt). If the programmer
// puts those situations outside the loop, the game may prematurely exit despite successful resurrection.