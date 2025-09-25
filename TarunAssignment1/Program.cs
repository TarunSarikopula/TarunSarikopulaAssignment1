using System;

namespace VirtualPet
{
    class Pet
    {
        public string Name { get; private set; }
        public string Type { get; private set; }

        private int hunger;
        private int happiness;
        private int health;

        private const int MIN_STAT = 1;
        private const int MAX_STAT = 10;

        private Random rng = new Random();

        public Pet(string type, string name)
        {
            Type = type;
            Name = name;

            hunger = 4;
            happiness = 6;
            health = 7;
        }

        public int Hunger => hunger;
        public int Happiness => happiness;
        public int Health => health;

        public void Feed()
        {
            Console.WriteLine($"\nYou feed {Name} the {Type}.");
            if (hunger <= 2)
            {
                Console.WriteLine($"{Name} is not very hungry and eats only a little.");
                ChangeStat(ref hunger, -1);
            }
            else
            {
                ChangeStat(ref hunger, -3);
                ChangeStat(ref health, +1);
                ChangeStat(ref happiness, +1);
                Console.WriteLine($"{Name} happily munches the food!");
            }
            ReportIfSpecial();
        }

        public void Play()
        {
            Console.WriteLine($"\nYou try to play with {Name}.");
            if (hunger >= 8)
            {
                Console.WriteLine($"{Name} is too hungry and refuses to play right now.");
                ChangeStat(ref health, -1);
            }
            else
            {
                ChangeStat(ref happiness, +3);
                ChangeStat(ref hunger, +2);
                Console.WriteLine($"{Name} plays enthusiastically — great bonding time!");
            }
            ReportIfSpecial();
        }

        public void Rest()
        {
            Console.WriteLine($"\n{Name} takes a rest.");
            ChangeStat(ref health, +2);
            ChangeStat(ref happiness, -1);
            ChangeStat(ref hunger, +1);
            Console.WriteLine($"{Name} looks more relaxed and healthier after the nap.");
            ReportIfSpecial();
        }

        public void PassTime(int hours = 1)
        {
            for (int i = 0; i < hours; i++)
            {
                ChangeStat(ref hunger, +1);
                ChangeStat(ref happiness, -1);

                if (hunger >= 9)
                {
                    Console.WriteLine($"\nWarning: {Name} is starving! Health will deteriorate if neglected.");
                    ChangeStat(ref health, -2);
                }
                if (happiness <= 2)
                {
                    Console.WriteLine($"\nWarning: {Name} is very unhappy. Health may decline.");
                    ChangeStat(ref health, -1);
                }

                int chance = rng.Next(100);
                if (chance < 5)
                {
                    Console.WriteLine($"\nLucky moment! {Name} found a little treat and looks happier.");
                    ChangeStat(ref happiness, +1);
                }
                else if (chance >= 95)
                {
                    Console.WriteLine($"\nUh-oh. {Name} had a small stumble and feels a bit hurt.");
                    ChangeStat(ref health, -1);
                }
            }

            Console.WriteLine("\n(An hour has passed...)");
            DisplayCriticalWarnings();
        }

        private void ChangeStat(ref int stat, int delta)
        {
            stat += delta;
            if (stat > MAX_STAT) stat = MAX_STAT;
            if (stat < MIN_STAT) stat = MIN_STAT;
        }

        public void DisplayStatus()
        {
            Console.WriteLine("\n===== PET STATUS =====");
            Console.WriteLine($"Name     : {Name} ({Type})");
            Console.WriteLine($"Hunger   : {Hunger} / 10   {(Hunger >= 8 ? "(Very hungry)" : Hunger <= 2 ? "(Full)" : "")}");
            Console.WriteLine($"Happiness: {Happiness} / 10   {(Happiness <= 2 ? "(Very sad)" : Happiness >= 8 ? "(Very happy)" : "")}");
            Console.WriteLine($"Health   : {Health} / 10   {(Health <= 2 ? "(Critical!)" : Health >= 8 ? "(Excellent)" : "")}");
            Console.WriteLine("=======================\n");

            DisplayCriticalWarnings();
        }

        private void DisplayCriticalWarnings()
        {
            bool warned = false;
            if (hunger >= 9)
            {
                Console.WriteLine($"ALERT: {Name} is starving! Feed immediately or health will drop.");
                warned = true;
            }
            if (hunger >= 7 && !warned)
            {
                Console.WriteLine($"{Name} is quite hungry — consider feeding soon.");
                warned = true;
            }
            if (happiness <= 2)
            {
                Console.WriteLine($"ALERT: {Name} is very unhappy! Play with your pet to raise happiness.");
                warned = true;
            }
            if (health <= 2)
            {
                Console.WriteLine($"CRITICAL: {Name}'s health is critically low. Seek care (feed, rest).");
                warned = true;
            }

            if (!warned)
            {
                Console.WriteLine($"{Name} seems to be doing okay for now. Keep interacting regularly!");
            }
        }

        private void ReportIfSpecial()
        {
            if (happiness >= 9)
            {
                Console.WriteLine($"{Name} is ecstatic and purrs happily (or wags tail)!");
            }
            if (hunger <= 2)
            {
                Console.WriteLine($"{Name} is well-fed and satisfied.");
            }
            if (health >= 9)
            {
                Console.WriteLine($"{Name} is in peak health!");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Title = "Virtual Pet Simulator";
            WelcomeMessage();
            Pet pet = CreatePet();

            bool running = true;
            while (running)
            {
                DisplayMenu();
                int choice = GetMenuChoice();

                switch (choice)
                {
                    case 1:
                        pet.Feed();
                        pet.PassTime(1);
                        break;
                    case 2:
                        pet.Play();
                        pet.PassTime(1);
                        break;
                    case 3:
                        pet.Rest();
                        pet.PassTime(1);
                        break;
                    case 4:
                        pet.DisplayStatus();
                        break;
                    case 5:
                        Console.WriteLine($"\nThanks for playing! Goodbye — take care of {pet.Name} later!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }

                if (pet.Health <= 1)
                {
                    Console.WriteLine($"\n{pet.Name}'s health has reached a critical low point.");
                    Console.WriteLine("You should restart and try to take better care of your pet next time.");
                    Console.WriteLine("Press Enter to exit...");
                    Console.ReadLine();
                    running = false;
                }
            }
        }

        static void WelcomeMessage()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   Welcome to the Virtual Pet App   ");
            Console.WriteLine("====================================\n");
            Console.WriteLine("In this simulation you will choose a pet and take care of it.");
            Console.WriteLine("Keep an eye on Hunger (1 = full, 10 = starving), Happiness and Health (1..10).");
            Console.WriteLine("Each action takes an hour and affects the pet's stats. Don't neglect your pet!\n");
        }

        static Pet CreatePet()
        {
            Console.WriteLine("Choose a pet type:");
            Console.WriteLine("1) Cat");
            Console.WriteLine("2) Dog");
            Console.WriteLine("3) Rabbit");
            Console.WriteLine("4) Custom");

            string typeChoice = "";
            while (true)
            {
                Console.Write("Enter choice (1-4): ");
                string input = Console.ReadLine();
                if (input == "1") { typeChoice = "Cat"; break; }
                else if (input == "2") { typeChoice = "Dog"; break; }
                else if (input == "3") { typeChoice = "Rabbit"; break; }
                else if (input == "4")
                {
                    Console.Write("Enter custom pet type (e.g., Turtle): ");
                    typeChoice = Console.ReadLine().Trim();
                    if (!string.IsNullOrEmpty(typeChoice)) break;
                }
                else
                {
                    Console.WriteLine("Invalid selection. Try again.");
                }
            }

            Console.Write("Give your pet a name: ");
            string name = Console.ReadLine().Trim();
            if (string.IsNullOrEmpty(name))
            {
                name = "Fluffy";
                Console.WriteLine($"No name entered — defaulting to '{name}'.");
            }

            Console.WriteLine($"\nWelcome, {name} the {typeChoice}! Let's take good care of them.\n");
            return new Pet(typeChoice, name);
        }

        static void DisplayMenu()
        {
            Console.WriteLine("\n====== MAIN MENU ======");
            Console.WriteLine("1) Feed the pet");
            Console.WriteLine("2) Play with the pet");
            Console.WriteLine("3) Let the pet rest");
            Console.WriteLine("4) Check pet status");
            Console.WriteLine("5) Exit");
            Console.Write("Choose an option (1-5): ");
        }

        static int GetMenuChoice()
        {
            string raw = Console.ReadLine();
            int choice;
            if (!int.TryParse(raw, out choice))
            {
                return -1;
            }
            return choice;
        }
    }
}
