using NLog;
using System.Reflection;
using System.Text.Json;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

// deserialize characters from json files
string marioFileName = "mario.json";
string dkFileName = "dk.json";
string sf2FileName = "sf2.json";
List<Mario> marios = [];
List<Dk> donkeys = [];
List<Sf2> fighters = [];
if (File.Exists(marioFileName))
{
    marios = JsonSerializer.Deserialize<List<Mario>>(File.ReadAllText(marioFileName))!;
    logger.Info($"File deserialized {marioFileName}");
}
if (File.Exists(dkFileName))
{
    donkeys = JsonSerializer.Deserialize<List<Dk>>(File.ReadAllText(dkFileName))!;
    logger.Info($"File deserialized {dkFileName}");
}
if (File.Exists(sf2FileName))
{
    fighters = JsonSerializer.Deserialize<List<Sf2>>(File.ReadAllText(sf2FileName))!;
    logger.Info($"File deserialized {sf2FileName}");
}
do
{
    // display choices to user
    Console.WriteLine("1) Display Mario Characters");
    Console.WriteLine("2) Add Mario Character");
    Console.WriteLine("3) Remove Mario Character");
    Console.WriteLine("4) Display Donkey Kong Characters");
    Console.WriteLine("5) Add Donkey Kong Character");
    Console.WriteLine("6) Remove Donkey Kong Character");
    Console.WriteLine("7) Display Street Fighter Characters");
    Console.WriteLine("8) Add Street Fighter Character");
    Console.WriteLine("9) Remove Street Fighter Character");
    Console.WriteLine("10) Edit Mario Character");
    Console.WriteLine("11) Edit Donkey Kong Character");
    Console.WriteLine("12) Edit Street Fighter Character");
    Console.WriteLine("Enter to quit");

    // input selection
    string? choice = Console.ReadLine();
    logger.Info("User choice: {Choice}", choice);

    if (choice == "1")
    {
        // Display Mario Characters
        foreach (var c in marios)
        {
            Console.WriteLine(c.Display());
        }
    }
    else if (choice == "2")
    {
        // Add Mario Character
        // Generate unique Id
        Mario mario = new()
        {
            Id = marios.Count == 0 ? 1 : marios.Max(c => c.Id) + 1
        };
        InputCharacter(mario);
        // Add Character
        marios.Add(mario);
        File.WriteAllText(marioFileName, JsonSerializer.Serialize(marios));
        logger.Info($"Character added: {mario.Name}");
    }
    else if (choice == "3")
    {
        // Remove Mario Character
        Console.WriteLine("Enter the Id of the character to remove:");
        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            logger.Info($"Character Id {Id} entered");
            Mario? character = marios.FirstOrDefault(c => c.Id == Id);
            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                marios.Remove(character);
                // serialize list<marioCharacter> into json file
                File.WriteAllText(marioFileName, JsonSerializer.Serialize(marios));
                logger.Info($"Character Id {Id} removed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }
    else if (choice == "4")
    {
        // Display DK Characters
        foreach (var c in donkeys)
        {
            Console.WriteLine(c.Display());
        }
    }
    else if (choice == "5")
    {
        // Add dk Character
        // Generate unique Id
        Dk donkey = new()
        {
            Id = donkeys.Count == 0 ? 1 : donkeys.Max(c => c.Id) + 1
        };
        InputCharacter(donkey);
        // Add Character
        donkeys.Add(donkey);
        File.WriteAllText(dkFileName, JsonSerializer.Serialize(donkeys));
        logger.Info($"Character added: {donkey.Name}");
    }
    else if (choice == "6")
    {
        // Remove dk Character
        Console.WriteLine("Enter the Id of the character to remove:");
        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            logger.Info($"Character Id {Id} entered");
            Dk? character = donkeys.FirstOrDefault(c => c.Id == Id);
            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                donkeys.Remove(character);
                // serialize list<dkCharacter> into json file
                File.WriteAllText(dkFileName, JsonSerializer.Serialize(donkeys));
                logger.Info($"Character Id {Id} removed");
            }
        }
    }
    else if (choice == "7")
    {
        // Display sf2 Characters
        foreach (var c in fighters)
        {
            Console.WriteLine(c.Display());
        }
    }
    else if (choice == "8")
    {
        // Add sf2 Character
        // Generate unique Id
        Sf2 fighter = new()
        {
            Id = fighters.Count == 0 ? 1 : fighters.Max(c => c.Id) + 1
        };
        InputCharacter(fighter);
        // Add Character
        fighters.Add(fighter);
        File.WriteAllText(sf2FileName, JsonSerializer.Serialize(fighters));
        logger.Info($"Character added: {fighter.Name}");
    }
    else if (choice == "9")
    {
        // Remove sf2 Character
        Console.WriteLine("Enter the Id of the character to remove:");
        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            logger.Info($"Character Id {Id} entered");
            Sf2? character = fighters.FirstOrDefault(c => c.Id == Id);
            if (character == null)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                fighters.Remove(character);
                // serialize list<sf2Character> into json file
                File.WriteAllText(sf2FileName, JsonSerializer.Serialize(fighters));
                logger.Info($"Character Id {Id} removed");
            }
        }
    }
    else if (choice == "10")
    {
        Console.WriteLine("Enter the ID of the character you want to edit:");
        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            logger.Info($"Character Id {Id} entered");
            int marioIndex = marios.FindIndex(c => c.Id == Id);
            if (marioIndex == -1)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                // Console.WriteLine("Enter new character name:");
                // string? newName = Console.ReadLine();
                // serialize list<marioCharacter> into json file

                Mario mario = new()
                {
                    Id = marios[marioIndex].Id
                };
                InputCharacter(mario);
                marios[marioIndex] = mario;
                File.WriteAllText(marioFileName, JsonSerializer.Serialize(marios));
                logger.Info($"Character Id {Id} changed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }
    else if (choice == "11")
    {
        Console.WriteLine("Enter the ID of the character you want to edit:");
        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            logger.Info($"Character Id {Id} entered");
            int dkIndex = donkeys.FindIndex(c => c.Id == Id);
            if (dkIndex == -1)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                // Console.WriteLine("Enter new character name:");
                // string? newName = Console.ReadLine();
                // serialize list<marioCharacter> into json file

                Dk donkey = new()
                {
                    Id = donkeys[dkIndex].Id
                };
                InputCharacter(donkey);
                donkeys[dkIndex] = donkey;
                File.WriteAllText(dkFileName, JsonSerializer.Serialize(donkeys));
                logger.Info($"Character Id {Id} changed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }
    else if (choice == "12")
    {
        Console.WriteLine("Enter the ID of the character you want to edit:");
        if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
        {
            logger.Info($"Character Id {Id} entered");
            int sfIndex = fighters.FindIndex(c => c.Id == Id);
            if (sfIndex == -1)
            {
                logger.Error($"Character Id {Id} not found");
            }
            else
            {
                // Console.WriteLine("Enter new character name:");
                // string? newName = Console.ReadLine();
                // serialize list<marioCharacter> into json file

                Sf2 fighter = new()
                {
                    Id = fighters[sfIndex].Id
                };
                InputCharacter(fighter);
                fighters[sfIndex] = fighter;
                File.WriteAllText(sf2FileName, JsonSerializer.Serialize(fighters));
                logger.Info($"Character Id {Id} changed");
            }
        }
        else
        {
            logger.Error("Invalid Id");
        }
    }
    else if (string.IsNullOrEmpty(choice))
    {
        break;
    }
    else
    {
        logger.Info("Invalid choice");
    }
} while (true);

logger.Info("Program ended");
static void InputCharacter(Character character)
{
    Type type = character.GetType();
    PropertyInfo[] properties = type.GetProperties();
    var props = properties.Where(p => p.Name != "Id");
    foreach (PropertyInfo prop in props)
    {
        if (prop.PropertyType == typeof(string))
        {
            Console.WriteLine($"Enter {prop.Name}:");
            prop.SetValue(character, Console.ReadLine());
        }
        else if (prop.PropertyType == typeof(List<string>))
        {
            List<string> list = [];
            do
            {
                Console.WriteLine($"Enter {prop.Name} or (enter) to quit:");
                string response = Console.ReadLine()!;
                if (string.IsNullOrEmpty(response))
                {
                    break;
                }
                list.Add(response);
            } while (true);
            prop.SetValue(character, list);
        }
    }
}