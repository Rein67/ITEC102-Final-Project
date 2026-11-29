using System;
using System.IO;

class Program
{
    static Random random = new Random();

    const string SaveFile = "sarolino_save.txt";
    const int TotalDays = 100;
    const int EnergyPerDay = 10;
    const int MaxPlotSlots = 20;

    static string playerName = "";
    static int day = 1;
    static int coins = 100;
    static int energy = EnergyPerDay;
    static int taskProgress = 0;
    static bool taskDone = false;
    static int tasksCompleted = 0;
    static int totalVisits = 0;
    static bool ateMerienda = false;
    static int[] seeds = new int[4];
    static int[] plotCrop = new int[MaxPlotSlots];
    static int[] plotDays = new int[MaxPlotSlots];
    static string[] seedNames =
    {
        "Kangkong (Water Spinach)",
        "Kamatis (Tomato)",
        "Mais (Corn)",
        "Palay (Rice)"
    };
    static ConsoleColor[] seedColors =
    {
        ConsoleColor.Green,
        ConsoleColor.Red,
        ConsoleColor.Yellow,
        ConsoleColor.Cyan
    };
    static int[] growDays = { 1, 2, 3, 4 };
    static int[] buyPrice = { 3, 5, 8, 12 };
    static int[] sellPrice = { 6, 12, 22, 35 };

    static string[] lolaLines =
    {
        "\"Sit, apo. Eat first. A farmer cannot plant on an empty stomach.\"",
        "\"Your Lolo used to say the soil listens. Talk to it while you work.\"",
        "\"In the city you counted money. Here we count sunrises.\"",
        "\"Do not rush the rice, apo. Even the fastest harvest needs its time.\"",
        "\"I am not lonely anymore. The house has your footsteps in it now.\"",
        "\"When you were small, you hid in the kangkong patch to avoid your bath. Remember?\"",
        "\"Work is not your whole life, apo. It is only the part that pays the bills.\"",
        "\"Did you call your friends? No? Then at least call your mother.\"",
        "\"Take my old straw hat. It has seen fifty harvests.\"",
        "\"Happiness is not far away. It is usually right behind a good day's work.\"",
        "\"Sit with me a little longer. The rice can wait.\"",
        "\"I am proud of you. I should have said it more often.\""
    };

    static void Main()
    {
        bool exit = false;

        while (exit == false)
        {
            bool hasSave = File.Exists(SaveFile);

            int newNum = 1;
            int contNum = 0;
            int howNum = 2;
            int exitNum = 3;

            if (hasSave)
            {
                contNum = 2;
                howNum = 3;
                exitNum = 4;
            }

            ShowTitle();
            WriteColoredLine(newNum + ". New Game", ConsoleColor.Green);
            if (hasSave)
            {
                WriteColoredLine(contNum + ". Continue", ConsoleColor.Cyan);
            }
            WriteColoredLine(howNum + ". How to Play", ConsoleColor.Yellow);
            WriteColoredLine(exitNum + ". Exit", ConsoleColor.DarkGray);

            int choice = ReadInt("Enter your choice (1-" + exitNum + "): ", 1, exitNum);

            if (choice == newNum)
            {
                NewGame();
            }
            else if (hasSave && choice == contNum)
            {
                if (LoadGame())
                {
                    Console.WriteLine();
                    WriteColoredLine("Welcome back, " + FullName() + "! Day " + day + " is waiting.", ConsoleColor.Green);
                    PlayGame();
                }
            }
            else if (choice == howNum)
            {
                ShowInstructions();
            }
            else
            {
                WriteColoredLine("Paalam! (Goodbye!)", ConsoleColor.Yellow);
                exit = true;
            }
        }
    }

    static void ShowTitle()
    {
        Console.WriteLine();
        WriteColoredLine("==================================================", ConsoleColor.DarkGreen);
        WriteColored("   *  *  *   ", ConsoleColor.Yellow);
        WriteColored("SAROLINO'S FARMING", ConsoleColor.Green);
        WriteColoredLine("   *  *  *", ConsoleColor.Yellow);
        WriteColoredLine("              A Farming Simulator", ConsoleColor.White);
        WriteColoredLine("==================================================", ConsoleColor.DarkGreen);
    }

    static string FullName()
    {
        return playerName + " Sarolino";
    }

    static void NewGame()
    {
        if (File.Exists(SaveFile))
        {
            WriteColoredLine("\nA saved game already exists. Starting a new game will erase it.", ConsoleColor.Red);
            Console.WriteLine("1. Start new game");
            Console.WriteLine("2. Go back");
            int sure = ReadInt("Enter your choice (1-2): ", 1, 2);
            if (sure == 2)
            {
                return;
            }
        }

        Console.Write("\nEnter your first name (your last name is Sarolino): ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        playerName = Console.ReadLine();
        Console.ResetColor();

        if (playerName == null)
        {
            playerName = "";
        }
        playerName = playerName.Replace(",", "").Trim();
        if (playerName == "")
        {
            playerName = "Juan";
        }

        ResetState();

        WriteColoredLine("\nWelcome, " + FullName() + "!", ConsoleColor.Green);
        StartNewDay();
        SaveGame();
        PlayGame();
    }

    static void ResetState()
    {
        day = 1;
        coins = 100;
        energy = EnergyPerDay;
        taskProgress = 0;
        taskDone = false;
        tasksCompleted = 0;
        totalVisits = 0;
        ateMerienda = false;
        seeds = new int[4];
        for (int i = 0; i < MaxPlotSlots; i++)
        {
            plotCrop[i] = -1;
            plotDays[i] = 0;
        }
    }

    static void ShowInstructions()
    {
        Console.WriteLine();
        WriteColoredLine("==================== HOW TO PLAY ====================", ConsoleColor.Yellow);
        Console.WriteLine("You are a Sarolino who left a busy city life to help your");
        Console.WriteLine("Lola Victoria on her farm. You have exactly " + TotalDays + " days.");
        Console.WriteLine();
        WriteColoredLine("EVERY DAY:", ConsoleColor.Cyan);
        Console.WriteLine("- Lola Victoria gives you ONE task for the day.");
        Console.WriteLine("- You have " + EnergyPerDay + " energy a day. Planting, harvesting and");
        Console.WriteLine("  visiting Lola each cost energy.");
        Console.WriteLine("- Finish the task to earn bonus coins. A missed task has no penalty,");
        Console.WriteLine("  but you will miss the reward.");
        Console.WriteLine("- A 'HOW TO' line under the task tells you exactly what to do next.");
        Console.WriteLine("- When you are done, choose 'End the day'. Crops grow overnight.");
        Console.WriteLine();
        WriteColoredLine("TASK TYPES (they rotate each day):", ConsoleColor.Cyan);
        Console.WriteLine("- Plant X seeds");
        Console.WriteLine("- Harvest X crops");
        Console.WriteLine("- Earn X coins by selling crops");
        Console.WriteLine("- Spend time with Lola Victoria");
        Console.WriteLine();
        WriteColoredLine("SEEDS (each seed type is color-coded across the game):", ConsoleColor.Cyan);
        for (int i = 0; i < 4; i++)
        {
            Console.Write("- ");
            WriteSeedName(i);
            Console.WriteLine(": buy " + buyPrice[i] + ", sells " + sellPrice[i]
                + ", grows in " + growDays[i] + " day(s)");
        }
        Console.WriteLine();
        WriteColoredLine("MENU DURING THE GAME:", ConsoleColor.Cyan);
        Console.WriteLine("1. Buy seeds        4. Visit Lola       7. Save and exit to main menu");
        Console.WriteLine("2. Plant seeds      5. View task/farm   8. Delete saved history (reset)");
        Console.WriteLine("3. Harvest crops    6. End the day");
        Console.WriteLine();
        WriteColoredLine("SAVING:", ConsoleColor.Cyan);
        Console.WriteLine("- The game saves automatically after every action.");
        Console.WriteLine("- 'Continue' only appears on the main menu once you have a saved game.");
        Console.WriteLine("- Deleting your history resets the game from Day 1.");
        Console.WriteLine();
        WriteColoredLine("TIPS:", ConsoleColor.Green);
        Console.Write("- Lola gives you 2 ");
        WriteSeedName(0);
        Console.WriteLine(" seeds every morning.");
        Console.WriteLine("- Your farm gets a new plot every 10 days.");
        Console.WriteLine("- Storms and pests can destroy a growing crop.");
        Console.WriteLine("- Visiting Lola once a day gives you merienda: +2 energy.");
        WriteColoredLine("=====================================================", ConsoleColor.Yellow);
        Pause();
    }

    static void PlayGame()
    {
        bool backToMenu = false;

        while (backToMenu == false)
        {
            ShowStatus();

            WriteColoredLine("What would you like to do?", ConsoleColor.White);
            Console.WriteLine("1. Buy seeds");
            Console.WriteLine("2. Plant seeds");
            Console.WriteLine("3. Harvest crops");
            WriteColoredLine("4. Visit Lola Victoria", ConsoleColor.Magenta);
            Console.WriteLine("5. View task and farm");
            WriteColoredLine("6. End the day", ConsoleColor.Blue);
            Console.WriteLine("7. Save and exit to main menu");
            WriteColoredLine("8. Delete saved history (reset game)", ConsoleColor.DarkRed);
            int choice = ReadInt("Enter your choice (1-8): ", 1, 8);

            if (choice == 1)
            {
                BuySeeds();
            }
            else if (choice == 2)
            {
                PlantSeeds();
            }
            else if (choice == 3)
            {
                HarvestCrops();
            }
            else if (choice == 4)
            {
                VisitLola();
            }
            else if (choice == 5)
            {
                ShowTaskAndFarm();
            }
            else if (choice == 6)
            {
                bool finished = EndDay();
                if (finished)
                {
                    backToMenu = true;
                }
            }
            else if (choice == 7)
            {
                SaveGame();
                WriteColoredLine("\nGame saved. See you soon, " + FullName() + "!", ConsoleColor.Green);
                backToMenu = true;
            }
            else
            {
                WriteColoredLine("\nThis will permanently delete your saved game and reset everything.", ConsoleColor.Red);
                Console.WriteLine("1. Yes, delete my history");
                Console.WriteLine("2. No, keep playing");
                int sure = ReadInt("Enter your choice (1-2): ", 1, 2);
                if (sure == 1)
                {
                    if (File.Exists(SaveFile))
                    {
                        File.Delete(SaveFile);
                    }
                    ResetState();
                    WriteColoredLine("\nYour history was deleted. You can start a new game from the main menu.", ConsoleColor.Yellow);
                    backToMenu = true;
                }
            }

            if (backToMenu == false)
            {
                CheckTask();
                SaveGame();
            }
        }
    }

    static void ShowStatus()
    {
        Console.WriteLine();
        WriteColoredLine("==================================================", ConsoleColor.DarkGreen);

        WriteColored("Day " + day + "/" + TotalDays, ConsoleColor.White);
        Console.Write("  |  ");
        WriteColored("Energy: " + energy, energy <= 2 ? ConsoleColor.Red : ConsoleColor.Cyan);
        Console.Write("  |  ");
        WriteColoredLine("Coins: " + coins, ConsoleColor.Yellow);

        WriteColored("Player: ", ConsoleColor.DarkGray);
        WriteColoredLine(FullName(), ConsoleColor.White);

        WriteColoredLine("--------------------------------------------------", ConsoleColor.DarkGray);
        WriteColored("TODAY'S TASK: ", ConsoleColor.Yellow);
        Console.WriteLine(TaskDescription());

        if (taskDone)
        {
            Console.Write("Progress: " + TaskProgressText() + "  ");
            WriteColoredLine("[DONE]", ConsoleColor.Green);
        }
        else
        {
            Console.WriteLine("Progress: " + TaskProgressText());
        }

        WriteColored("HOW TO: ", ConsoleColor.Cyan);
        Console.WriteLine(TaskHint());
        WriteColoredLine("--------------------------------------------------", ConsoleColor.DarkGray);

        WriteColoredLine("SEEDS IN BAG", ConsoleColor.White);
        for (int i = 0; i < 4; i++)
        {
            Console.Write((i + 1) + ". ");
            WriteSeedName(i);
            Console.WriteLine(" x" + seeds[i]);
        }

        Console.Write("Plots: " + UsedPlots() + "/" + MaxPlots() + " in use  |  Ready to harvest: ");
        WriteColoredLine(ReadyCount().ToString(), ReadyCount() > 0 ? ConsoleColor.Green : ConsoleColor.DarkGray);
        WriteColoredLine("==================================================", ConsoleColor.DarkGreen);
    }

    static void ShowTaskAndFarm()
    {
        Console.WriteLine();
        WriteColoredLine("---------------- TASK AND FARM ----------------", ConsoleColor.Cyan);
        WriteColored("Task: ", ConsoleColor.Yellow);
        Console.WriteLine(TaskDescription());
        Console.WriteLine("Progress: " + TaskProgressText());
        WriteColored("How to do it: ", ConsoleColor.Cyan);
        Console.WriteLine(TaskHint());
        WriteColored("Reward for finishing: ", ConsoleColor.Yellow);
        Console.WriteLine(TaskReward() + " coins");
        Console.WriteLine("Days left: " + (TotalDays - day) + " after today");
        Console.WriteLine("Tasks completed so far: " + tasksCompleted);
        Console.WriteLine();
        WriteColoredLine("YOUR PLOTS:", ConsoleColor.White);

        for (int i = 0; i < MaxPlots(); i++)
        {
            Console.Write("Plot " + (i + 1) + ": ");
            if (plotCrop[i] < 0)
            {
                WriteColoredLine("empty", ConsoleColor.DarkGray);
            }
            else if (plotDays[i] == 0)
            {
                WriteSeedName(plotCrop[i]);
                WriteColoredLine(" - READY!", ConsoleColor.Green);
            }
            else
            {
                WriteSeedName(plotCrop[i]);
                Console.WriteLine(" - " + plotDays[i] + " day(s) left");
            }
        }
        WriteColoredLine("-----------------------------------------------", ConsoleColor.Cyan);
        Pause();
    }

    static int TaskType()
    {
        return (day - 1) % 4;
    }

    static int TaskAmount()
    {
        int type = TaskType();

        if (type == 2)
        {
            return 10 + day;
        }
        else if (type == 3)
        {
            return 1 + day / 50;
        }
        else
        {
            return 1 + day / 12;
        }
    }

    static int TaskReward()
    {
        return 20 + day;
    }

    static string TaskDescription()
    {
        int type = TaskType();
        int amount = TaskAmount();

        if (type == 0)
        {
            return "Plant " + amount + " seed(s) in the field";
        }
        else if (type == 1)
        {
            return "Harvest " + amount + " crop(s)";
        }
        else if (type == 2)
        {
            return "Earn " + amount + " coins by selling crops";
        }
        else
        {
            return "Spend time with Lola Victoria (" + amount + " visit(s))";
        }
    }

    static string TaskHint()
    {
        int type = TaskType();
        int amount = TaskAmount();
        int totalSeeds = seeds[0] + seeds[1] + seeds[2] + seeds[3];
        int growing = GrowingCount();
        int ready = ReadyCount();

        if (taskDone)
        {
            return "Task finished! Visit Lola, plant for tomorrow, then choose 6 (End the day).";
        }

        if (type == 0)
        {
            if (totalSeeds == 0)
            {
                return "You have no seeds. Choose 1 (Buy seeds) first, then choose 2 (Plant seeds).";
            }
            if (MaxPlots() - UsedPlots() <= 0)
            {
                return "All plots are full. Choose 3 (Harvest crops) to free some plots, then plant.";
            }
            return "Choose 2 (Plant seeds), pick a seed, and type how many. Each seed uses 1 energy.";
        }
        else if (type == 1)
        {
            if (ready > 0)
            {
                return "Crops are ready! Choose 3 (Harvest crops). You need " + amount + " crop(s) in total.";
            }
            if (growing > 0)
            {
                return "Nothing is ready yet. Your crops are still growing. Check 5 (View task and farm) for days left.";
            }
            return "Nothing is planted. Choose 2 to plant seeds now. Kangkong is ready in 1 day, so plant it today for tomorrow's harvests.";
        }
        else if (type == 2)
        {
            if (ready > 0)
            {
                int value = ReadyValue();
                if (value >= amount - taskProgress)
                {
                    return "Your ready crops are worth " + value + " coins. Choose 3 (Harvest crops) to sell them and finish the task.";
                }
                return "Your ready crops are worth " + value + " coins, but you need " + (amount - taskProgress)
                    + " more. Harvest them anyway, and plant high-value crops like Palay (Rice) for later.";
            }
            return "Coins come from selling harvested crops (option 3). Nothing is ready yet. Plant now, and harvest when they ripen.";
        }
        else
        {
            return "Choose 4 (Visit Lola Victoria) " + amount + " time(s). Your first visit each day also gives merienda (+2 energy).";
        }
    }

    static string TaskProgressText()
    {
        return taskProgress + "/" + TaskAmount();
    }

    static void CheckTask()
    {
        if (taskDone == false && taskProgress >= TaskAmount())
        {
            taskDone = true;
            tasksCompleted++;
            coins = coins + TaskReward();

            Console.WriteLine();
            WriteColoredLine("*****************************************", ConsoleColor.Yellow);
            WriteColoredLine("  TASK COMPLETE!  Lola Victoria gives you +" + TaskReward() + " coins.", ConsoleColor.Green);
            WriteColoredLine("*****************************************", ConsoleColor.Yellow);
        }
    }

    static int MaxPlots()
    {
        int plots = 6 + day / 10;
        if (plots > MaxPlotSlots)
        {
            plots = MaxPlotSlots;
        }
        return plots;
    }

    static int UsedPlots()
    {
        int count = 0;
        for (int i = 0; i < MaxPlots(); i++)
        {
            if (plotCrop[i] >= 0)
            {
                count++;
            }
        }
        return count;
    }

    static int GrowingCount()
    {
        int count = 0;
        for (int i = 0; i < MaxPlotSlots; i++)
        {
            if (plotCrop[i] >= 0 && plotDays[i] > 0)
            {
                count++;
            }
        }
        return count;
    }

    static int ReadyValue()
    {
        int value = 0;
        for (int i = 0; i < MaxPlotSlots; i++)
        {
            if (plotCrop[i] >= 0 && plotDays[i] == 0)
            {
                value = value + sellPrice[plotCrop[i]];
            }
        }
        return value;
    }

    static int ReadyCount()
    {
        int count = 0;
        for (int i = 0; i < MaxPlotSlots; i++)
        {
            if (plotCrop[i] >= 0 && plotDays[i] == 0)
            {
                count++;
            }
        }
        return count;
    }

    static void BuySeeds()
    {
        Console.WriteLine();
        WriteColored("---- SEED SHOP ---- ", ConsoleColor.Yellow);
        WriteColoredLine("(You have " + coins + " coins)", ConsoleColor.White);

        for (int i = 0; i < 4; i++)
        {
            Console.Write((i + 1) + ". ");
            WriteSeedName(i);
            Console.WriteLine(" - Price: " + buyPrice[i]
                + " | Sells for: " + sellPrice[i] + " | Grows in: " + growDays[i] + " day(s)");
        }
        Console.WriteLine("0. Back");

        int pick = ReadInt("Which seed do you want to buy? (0-4): ", 0, 4);
        if (pick == 0)
        {
            return;
        }

        int index = pick - 1;
        int maxAfford = coins / buyPrice[index];

        if (maxAfford == 0)
        {
            WriteColoredLine("You don't have enough coins for that seed.", ConsoleColor.Red);
            return;
        }

        int qty = ReadInt("How many? (0-" + maxAfford + "): ", 0, maxAfford);
        if (qty > 0)
        {
            coins = coins - qty * buyPrice[index];
            seeds[index] = seeds[index] + qty;
            Console.Write("You bought " + qty + " ");
            WriteSeedName(index);
            Console.WriteLine(" seed(s).");
        }
    }

    static void PlantSeeds()
    {
        if (energy <= 0)
        {
            WriteColoredLine("\nYou are too tired to plant. End the day to rest.", ConsoleColor.Red);
            return;
        }

        int freePlots = MaxPlots() - UsedPlots();
        if (freePlots <= 0)
        {
            WriteColoredLine("\nAll your plots are in use. Wait for crops to be ready, then harvest.", ConsoleColor.Yellow);
            return;
        }

        Console.WriteLine();
        WriteColored("---- PLANT SEEDS ---- ", ConsoleColor.Green);
        WriteColoredLine("(Energy: " + energy + " | Free plots: " + freePlots + ")", ConsoleColor.White);

        for (int i = 0; i < 4; i++)
        {
            Console.Write((i + 1) + ". ");
            WriteSeedName(i);
            Console.WriteLine(" - Seeds: " + seeds[i] + " | Grows in: " + growDays[i] + " day(s)");
        }
        Console.WriteLine("0. Back");

        int pick = ReadInt("Which seed do you want to plant? (0-4): ", 0, 4);
        if (pick == 0)
        {
            return;
        }

        int index = pick - 1;
        int max = Math.Min(seeds[index], Math.Min(energy, freePlots));

        if (max == 0)
        {
            WriteColoredLine("You don't have any of that seed. Buy some first!", ConsoleColor.Red);
            return;
        }

        int qty = ReadInt("How many? (0-" + max + "): ", 0, max);
        int planted = 0;

        for (int i = 0; i < MaxPlots() && planted < qty; i++)
        {
            if (plotCrop[i] < 0)
            {
                plotCrop[i] = index;
                plotDays[i] = growDays[index];
                planted++;
            }
        }

        if (planted > 0)
        {
            seeds[index] = seeds[index] - planted;
            energy = energy - planted;
            taskProgressAdd(0, planted);
            Console.Write("You planted " + planted + " ");
            WriteSeedName(index);
            Console.WriteLine("!");
        }
    }

    static void taskProgressAdd(int type, int amount)
    {
        if (TaskType() == type)
        {
            taskProgress = taskProgress + amount;
        }
    }

    static void HarvestCrops()
    {
        int totalReady = ReadyCount();

        if (totalReady == 0)
        {
            WriteColoredLine("\nNo crops are ready yet. Plant seeds and wait for them to grow.", ConsoleColor.Yellow);
            return;
        }

        if (energy <= 0)
        {
            WriteColoredLine("\nYou are too tired to harvest. End the day to rest.", ConsoleColor.Red);
            return;
        }

        energy = energy - 1;
        int income = 0;
        int[] counts = new int[4];

        for (int i = 0; i < MaxPlotSlots; i++)
        {
            if (plotCrop[i] >= 0 && plotDays[i] == 0)
            {
                counts[plotCrop[i]]++;
                income = income + sellPrice[plotCrop[i]];
                plotCrop[i] = -1;
            }
        }

        Console.WriteLine();
        for (int i = 0; i < 4; i++)
        {
            if (counts[i] > 0)
            {
                Console.Write("Harvested " + counts[i] + " ");
                WriteSeedName(i);
                WriteColoredLine(" = +" + (counts[i] * sellPrice[i]) + " coins", ConsoleColor.Yellow);
            }
        }

        coins = coins + income;
        taskProgressAdd(1, totalReady);
        taskProgressAdd(2, income);
        WriteColoredLine("Total: +" + income + " coins!", ConsoleColor.Green);
    }

    static void VisitLola()
    {
        if (energy <= 0)
        {
            WriteColoredLine("\nYou are too tired. Even Lola says you should rest.", ConsoleColor.Red);
            return;
        }

        energy = energy - 1;
        Console.WriteLine();
        WriteColoredLine("You sit beside Lola Victoria on the porch.", ConsoleColor.White);
        WriteColored("Lola Victoria: ", ConsoleColor.Magenta);
        WriteColoredLine(lolaLines[totalVisits % lolaLines.Length], ConsoleColor.Yellow);
        totalVisits++;
        taskProgressAdd(3, 1);

        if (ateMerienda == false)
        {
            ateMerienda = true;
            energy = energy + 2;
            WriteColoredLine("She hands you warm biko for merienda. (+2 energy)", ConsoleColor.Cyan);
        }
    }

    static bool EndDay()
    {
        WriteColoredLine("\nThe sun sets over the farm... crops are growing.", ConsoleColor.DarkYellow);

        for (int i = 0; i < MaxPlotSlots; i++)
        {
            if (plotCrop[i] >= 0 && plotDays[i] > 0)
            {
                plotDays[i]--;
            }
        }

        day++;

        if (day > TotalDays)
        {
            ShowEnding();
            if (File.Exists(SaveFile))
            {
                File.Delete(SaveFile);
            }
            ResetState();
            return true;
        }

        StartNewDay();
        SaveGame();
        return false;
    }

    static void StartNewDay()
    {
        energy = EnergyPerDay;
        taskProgress = 0;
        taskDone = false;
        ateMerienda = false;

        string story = DayStory(day);
        if (story != "")
        {
            ShowStory(story);
        }

        Console.WriteLine();
        WriteColoredLine("----- Day " + day + " -----", ConsoleColor.Yellow);

        seeds[0] = seeds[0] + 2;
        Console.Write("Lola Victoria leaves 2 ");
        WriteSeedName(0);
        Console.WriteLine(" seeds on the table for you.");

        ShowLolaTip();

        if (day == 1)
        {
            return;
        }

        int weather = random.Next(1, 101);
        if (weather <= 50)
        {
            WriteColoredLine("Weather: Sunny!", ConsoleColor.Yellow);
        }
        else if (weather <= 80)
        {
            WriteColoredLine("Weather: Rainy! The cool air gives you +1 energy today.", ConsoleColor.Cyan);
            energy++;
        }
        else
        {
            WriteColoredLine("Weather: Stormy!", ConsoleColor.Red);
            if (LoseOneCrop())
            {
                WriteColoredLine("The storm destroyed one growing crop!", ConsoleColor.DarkRed);
            }
            else
            {
                Console.WriteLine("Luckily, nothing was growing to lose.");
            }
        }

        int pestChance = 10 + day / 10;
        int farmEvent = random.Next(1, 101);

        if (farmEvent <= 10)
        {
            WriteColoredLine("Farm event: A neighbor bought some vegetables. +15 coins!", ConsoleColor.Green);
            coins = coins + 15;
        }
        else if (farmEvent <= 25)
        {
            int type = random.Next(0, 4);
            Console.Write("Farm event: A neighbor gave you a ");
            WriteSeedName(type);
            Console.WriteLine(" seed!");
            seeds[type]++;
        }
        else if (farmEvent <= 25 + pestChance)
        {
            WriteColoredLine("Farm event: Pests attacked your farm!", ConsoleColor.Red);
            if (LoseOneCrop() == false)
            {
                Console.WriteLine("But there were no growing crops to damage.");
            }
        }
        else
        {
            WriteColoredLine("Farm event: A peaceful day.", ConsoleColor.DarkGray);
        }
    }

    static void ShowLolaTip()
    {
        if (day == 1)
        {
            WriteColored("Lola's tip: ", ConsoleColor.Magenta);
            Console.Write("Choose 2 (Plant seeds) and plant your free ");
            WriteSeedName(0);
            Console.WriteLine(". It will be ready tomorrow.");
        }
        else if (day == 2)
        {
            WriteColored("Lola's tip: ", ConsoleColor.Magenta);
            Console.Write("Your ");
            WriteSeedName(0);
            Console.WriteLine(" is ready. Choose 3 (Harvest crops) to sell it, then plant again.");
        }
        else if (day == 3)
        {
            WriteColored("Lola's tip: ", ConsoleColor.Magenta);
            Console.WriteLine("Today you need to earn coins. Harvest ready crops, and keep planting a little every day.");
        }
        else if (day == 4)
        {
            WriteColored("Lola's tip: ", ConsoleColor.Magenta);
            Console.WriteLine("Come sit with me today, apo. Choose 4 (Visit Lola Victoria).");
        }
    }

    static bool LoseOneCrop()
    {
        int count = 0;
        for (int i = 0; i < MaxPlotSlots; i++)
        {
            if (plotCrop[i] >= 0 && plotDays[i] > 0)
            {
                count++;
            }
        }

        if (count == 0)
        {
            return false;
        }

        int r = random.Next(count);

        for (int i = 0; i < MaxPlotSlots; i++)
        {
            if (plotCrop[i] >= 0 && plotDays[i] > 0)
            {
                if (r == 0)
                {
                    plotCrop[i] = -1;
                    plotDays[i] = 0;
                    return true;
                }
                r--;
            }
        }

        return false;
    }

    static string DayStory(int d)
    {
        if (d == 1)
        {
            return "DAY 1 - THE LONG WAY HOME\n" +
                "{name} was always the first one in the office and the last one to leave.\n" +
                "Years of overtime became savings, a house, a piece of land, a car, and a\n" +
                "business of his own. Yet one quiet night, staring at his bank balance, he\n" +
                "felt nothing at all. He suddenly remembers his lola and wanted to visit her and stay for a while to help her on the farm. The next morning, he filed a leave request for a month. His boss is happy for him because this is the first time he requested a leave of absence.\n" +
                "The day after he drove to Bulacan, to the farm of his Lola Victoria, whom he had not\n" +
                "visited in three years. She is standing at the gate with a straw hat in her hands.\n" +
                "\"Apo! You did not even text!\" she scolds, hugging him so tight he forgets to breathe.\n" +
                "\"Lola, I miss you sooo much. I will be staying here for a while. I want to help with the farm,\" he says.\n" +
                "She smiles. \"Then let's go we should start right now. The rooster does not wait.\" \nthey both smile and go to the farm. The sun is rising, and the day is just beginning.";
        }
        if (d == 5)
        {
            return "DAY 5 - BLISTERS\n" +
                "Five mornings of roosters and sore backs. {name} has not opened his email once.\n" +
                "Lola Victoria rubs ointment on his blistered hands. \"The land is like a person,\"\n" +
                "she says. \"If you only take, it leaves you. If you care for it, it stays.\"\n" +
                "He laughs for the first time in months, and it surprises him.";
        }
        if (d == 10)
        {
            return "DAY 10 - THE FIRST MEAL\n" +
                "The first harvest becomes dinner: ginisang kamatis with egg and kangkong adobo.\n" +
                "They eat on the porch with the neighbors. \"This is the best meal I have had\n" +
                "in years,\" {name} says. Lola Victoria grins. \"It is just vegetables, apo.\n" +
                "The difference is that you grew them.\"";
        }
        if (d == 20)
        {
            return "DAY 20 - THE DRAWER\n" +
                "His phone has been in a drawer for days. Tonight he checks it. His business\n" +
                "partner has texted: \"When are you coming back?\" {name} stares at the message,\n" +
                "then types: \"Not yet. I am finally learning how to live.\"\n" +
                "He sleeps better that night than he has in years.";
        }
        if (d == 30)
        {
            return "DAY 30 - THE PHOTOGRAPH\n" +
                "On a rainy evening, Lola Victoria shows him an old photo: she and Lolo as\n" +
                "young farmers, standing in a field of palay. \"We had nothing but this land and\n" +
                "each other,\" she says. \"It was enough.\" {name} thinks of his big, silent house\n" +
                "in the city, and of this small, noisy one, full of life.";
        }
        if (d == 40)
        {
            return "DAY 40 - THE STORM\n" +
                "A typhoon warning. The neighbors arrive to tie down roofs and cover the\n" +
                "seedbeds, the way they have done for every storm for generations.\n" +
                "After it passes, {name} notices Lola Victoria resting longer than before,\n" +
                "one hand on her chest. \"Just tired,\" she says. He is not sure.";
        }
        if (d == 50)
        {
            return "DAY 50 - PISTA\n" +
                "The barangay fiesta! Lola Victoria dances in her best terno while the whole\n" +
                "barangay claps along. {name} does not take a single photo. He only watches.\n" +
                "\"Apo,\" she says afterward, out of breath, \"you laughed so loud today.\"\n" +
                "\"I know, Lola,\" he says. \"I think this is what happiness sounds like.\"";
        }
        if (d == 60)
        {
            return "DAY 60 - THE RECIPE NOTEBOOK\n" +
                "Lola Victoria begins teaching him her recipes: how much salt is \"just enough\",\n" +
                "how to wait until the rice \"sings\" in the pot. \"Write it down,\" she says.\n" +
                "\"Someday you will cook this for someone you love.\" On the cover of a new\n" +
                "notebook, {name} writes: Resipe ni Lola Victoria.";
        }
        if (d == 70)
        {
            return "DAY 70 - THE DOCTOR'S WORDS\n" +
                "Lola Victoria faints in the kitchen. The town doctor speaks softly: her heart\n" +
                "is weak, and she should rest in the city hospital. Lola refuses. \"If my time\n" +
                "is short, I would rather spend it here, with my apo and my land.\"\n" +
                "{name} makes a decision. That night, he calls his partner and sells his share\n" +
                "of the business. \"Finally,\" he says, \"I know what I am working for.\"";
        }
        if (d == 80)
        {
            return "DAY 80 - THE OLD BENCH\n" +
                "Every evening, they sit on the bench Lolo built on the highest part of the farm\n" +
                "and watch the sunset. \"Thank you for coming, apo,\" Lola Victoria says.\n" +
                "\"I was not sad before you came. But I was waiting.\"";
        }
        if (d == 90)
        {
            return "DAY 90 - THE LAND TITLE\n" +
                "Lola Victoria hands him an old envelope: the land title, with his name written\n" +
                "on it. \"I do not want a title, Lola. I want you.\" She pats his cheek.\n" +
                "\"I know, apo. That is exactly why you deserve it.\"";
        }
        if (d == 99)
        {
            return "DAY 99 - FIREFLIES\n" +
                "Fireflies fill the rice field like fallen stars. Lola Victoria holds his hand.\n" +
                "\"Ninety-nine days ago, you came home tired. Look at you now.\"\n" +
                "\"I was never tired from the work, Lola,\" {name} says. \"I was tired from\n" +
                "forgetting who I was.\" She smiles. \"Then you remembered.\"";
        }
        if (d == 100)
        {
            return "DAY 100 - THE LAST DAY\n" +
                "Lola Victoria wakes up late, but she is smiling. Today, she insists on making\n" +
                "breakfast herself: champorado, with trembling hands. \"Stay close to me today,\n" +
                "apo,\" she asks. \"Work the farm, but stay close.\"\n" +
                "{name} does not ask why. He only nods, and holds the bowl with both hands.";
        }
        return "";
    }

    static void ShowEnding()
    {
        string text =
            "==================================================\n" +
            "                    THE FINAL NIGHT\n" +
            "==================================================\n" +
            "That evening, {name} and Lola Victoria sit on the porch and watch the last light\n" +
            "fade over the fields. She tells him the story of her first harvest, and he\n" +
            "listens as if he has never heard it before. Slowly, her words grow quiet.\n" +
            "She falls asleep in her rocking chair, hand in his, a small smile on her face.\n" +
            "In the morning, she does not wake up.\n" +
            "\n" +
            "The whole barangay comes to say goodbye. The neighbors bring flowers and food,\n" +
            "the way they do for family. Kuya, Ate, Mang and Tita, everyone who ever shared\n" +
            "a meal with her, fills the little house with stories.\n" +
            "\n" +
            "On the kitchen table, {name} finds a letter in her handwriting:\n" +
            "\n" +
            "   \"Apo, if you are reading this, I am sleeping now. Do not be sad for long.\n" +
            "    You came back and you stay with me for a short period of time, even if I'm no longer here with you...I will always be right there, lingering and resting in your mind.\n" +
            "    Keep the farm. Call your friends. Cook my recipes for someone you love.\n" +
            "    And remember... you were never too late.\n" +
            "                                           - Lola Victoria\"\n" +
            "\n" +
            "{name} cries for a long time. Then he picks up the straw hat, walks into the\n" +
            "field, and begins to plant. By the gate he plants sampaguita, her favorite.\n";

        if (tasksCompleted >= 80)
        {
            text = text + "The barangay says the farm has never looked so alive.\n";
        }
        else if (tasksCompleted >= 40)
        {
            text = text + "The barangay says the farm has found its caretaker.\n";
        }
        else
        {
            text = text + "The farm is not perfect, but it is full of love, and that is enough.\n";
        }

        text = text +
            "\n" +
            "A new wooden sign hangs at the gate: SAROLINO'S FARMING.\n" +
            "\n" +
            "     *** THE END - Salamat po, Lola Victoria. ***\n" +
            "\n" +
            "Days on the farm: " + TotalDays + "  |  Tasks completed: " + tasksCompleted
            + "  |  Visits with Lola: " + totalVisits;

        ShowStory(text);
    }

    static void SaveGame()
    {
        string data = playerName + "," + day + "," + coins + "," + energy + ","
            + taskProgress + "," + (taskDone ? 1 : 0) + "," + tasksCompleted + ","
            + totalVisits + "," + (ateMerienda ? 1 : 0);

        for (int i = 0; i < 4; i++)
        {
            data = data + "," + seeds[i];
        }
        for (int i = 0; i < MaxPlotSlots; i++)
        {
            data = data + "," + plotCrop[i];
        }
        for (int i = 0; i < MaxPlotSlots; i++)
        {
            data = data + "," + plotDays[i];
        }

        File.WriteAllText(SaveFile, data);
    }

    static bool LoadGame()
    {
        if (File.Exists(SaveFile) == false)
        {
            WriteColoredLine("\nNo saved game found. Please start a New Game first.", ConsoleColor.Red);
            return false;
        }

        try
        {
            string[] p = File.ReadAllText(SaveFile).Trim().Split(',');

            if (p.Length != 13 + MaxPlotSlots * 2)
            {
                WriteColoredLine("\nThe save file is damaged. Please start a New Game.", ConsoleColor.Red);
                return false;
            }

            playerName = p[0];
            day = int.Parse(p[1]);
            coins = int.Parse(p[2]);
            energy = int.Parse(p[3]);
            taskProgress = int.Parse(p[4]);
            taskDone = int.Parse(p[5]) == 1;
            tasksCompleted = int.Parse(p[6]);
            totalVisits = int.Parse(p[7]);
            ateMerienda = int.Parse(p[8]) == 1;

            for (int i = 0; i < 4; i++)
            {
                seeds[i] = int.Parse(p[9 + i]);
            }
            for (int i = 0; i < MaxPlotSlots; i++)
            {
                plotCrop[i] = int.Parse(p[13 + i]);
                plotDays[i] = int.Parse(p[13 + MaxPlotSlots + i]);
                if (plotCrop[i] < -1 || plotCrop[i] > 3)
                {
                    WriteColoredLine("\nThe save file is damaged. Please start a New Game.", ConsoleColor.Red);
                    return false;
                }
            }

            if (day < 1 || day > TotalDays)
            {
                WriteColoredLine("\nThe save file is damaged. Please start a New Game.", ConsoleColor.Red);
                return false;
            }

            return true;
        }
        catch
        {
            WriteColoredLine("\nThe save file is damaged. Please start a New Game.", ConsoleColor.Red);
            return false;
        }
    }

    static void WriteSeedName(int index)
    {
        WriteColored(seedNames[index], seedColors[index]);
    }

    static void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }

    static void WriteColoredLine(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    static void ShowStory(string text)
    {
        Console.WriteLine();
        WriteColoredLine("--------------------------------------------------", ConsoleColor.DarkYellow);
        WriteColoredLine(text.Replace("{name}", FullName()), ConsoleColor.Gray);
        WriteColoredLine("--------------------------------------------------", ConsoleColor.DarkYellow);
        Pause();
    }

    static void Pause()
    {
        WriteColored("\nPress Enter to continue...", ConsoleColor.DarkGray);
        Console.ReadLine();
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            Console.ForegroundColor = ConsoleColor.White;
            string input = Console.ReadLine();
            Console.ResetColor();

            int value;
            if (int.TryParse(input, out value) && value >= min && value <= max)
            {
                return value;
            }

            WriteColoredLine("Please enter a number from " + min + " to " + max + ".", ConsoleColor.Red);
        }
    }
}