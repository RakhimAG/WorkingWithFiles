using System.Runtime.CompilerServices;
using System.Text.Json;

using Serilog;
using Serilog.Core;

namespace WorkingWithFiles;

internal class Program
{
    static void Main(string[] args)
    {
        TaskOne();

        //TaskTwo();

        //TaskThree();
    }

    static public void TaskOne()
    {
        const string studentsDB = "students.txt";
        // Create and write 5 students to file
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"{i}. student name : ");
            string studentName = Console.ReadLine()!;
            FileManager.WriteToFile(studentsDB, studentName);
        }

        // Read from file and write to console
        string studentNames = FileManager.ReadFromFile(studentsDB);
        Console.WriteLine($"All students names :\n{studentNames}\n");

        // Count of lines in file
        int lineCount = FileManager.GetLineCountFromFile(studentsDB);
        Console.WriteLine($"{lineCount} - LINES COUNT");

        // Size of file or count of bytes
        long fileSize = FileManager.GetSizeOfFile(studentsDB);
        Console.WriteLine($"{fileSize} bytes - FILE SIZE");
    }

    static public void TaskTwo()
    {
        // Create source.txt and write random stuff
        const string sourcePath = "source.txt";
        const string copiedPath = "copy.txt";
        FileManager.WriteToFile(sourcePath, "I would like some icecream rn!!");

        // Copy it to another file named copy.txt
        File.Copy(sourcePath, copiedPath);

        // Checking if both exists in fs
        if (File.Exists(sourcePath))
            Console.WriteLine($"{sourcePath} EXISTS!");
        else
            Console.WriteLine($"File named {sourcePath} does not exist.");

        if (File.Exists(copiedPath))
        {
            Console.WriteLine($"{copiedPath} EXISTS!");
            Console.WriteLine($"Press any key to delete {copiedPath}.. ");
            Console.ReadKey(true);
            File.Delete(copiedPath);
            Console.WriteLine("Succesfully deleted!");
        }
        else
            Console.WriteLine($"File named {copiedPath} does not exist");

    }

    static public void TaskThree()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File("logs.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        Log.Verbose("Application started");

        ConsoleKey pressedKey;
        List<Student> students = new(8);
        Log.Verbose("Students list was created with default value");

        Log.Verbose("Application is fully ready for the main loop");
        do
        {
            Console.WriteLine(@"Press any KEY (0 - 4) to choose your option :
            0. EXIT
            1. ADD NEW STUDENT
            2. SHOW STUDENTS
            3. SAVE STUDENTS INTO FILE
            4. LOAD STUDENTS FROM FILE");

            pressedKey = Console.ReadKey(true).Key;
            Log.Information("User pressed {pressedKey} key", pressedKey);
            switch (pressedKey)
            {
                case ConsoleKey.D0:
                    break;

                case ConsoleKey.D1:
                    AddNewStudent(students);
                    break;

                case ConsoleKey.D2:
                    PrintAllStudents(students);
                    break;

                case ConsoleKey.D3:
                    SaveStudentsToJSON(students);
                    break;

                case ConsoleKey.D4:
                    LoadStudentsFromJSON(ref students);
                    break;

                default:
                    Log.Warning("User pressed not valid key");
                    break;
            }
        } while (pressedKey != ConsoleKey.D0);
        Log.Verbose("Application closed.");
    }

    // Below all methods used in task three
    static public void AddNewStudent(List<Student> students)
    {
        Student student = new();

        // Validating new student's name
        Console.Write("Enter student's name : ");
        string studentName = Console.ReadLine()!;
        while (string.IsNullOrWhiteSpace(studentName))
        {
            Console.Write("Please enter valid student name : ");
            studentName = Console.ReadLine()!;
        }
        student.Name = studentName;

        // validating age
        int age;
        Console.Write("Enter student's age : ");
        while (!int.TryParse(Console.ReadLine(), out age) || (age is < 0 or > 128) )
        {
            Console.Write("Enter a valid age for student! : ");
        }
        student.Age = age;
        
        // validating GPA
        int GPA;
        Console.Write("Enter student's GPA : ");
        while (!int.TryParse(Console.ReadLine(), out GPA) || (GPA is < 0 or > 100) )
        {
            Console.Write("Enter a valid GPA for student! (0 - 100) : ");
        }
        student.GPA = GPA;

        Log.Information
            (
                "User created and added to list a new student : {Name}, {Age}, {GPA}",
                studentName, age, GPA
            );

        students.Add(student);
    }

    static public void SaveStudentsToJSON(List<Student> students)
    {
        var studentsInJSON = JsonSerializer.Serialize(students);
        Log.Verbose("Serialization of students was succesful. Result : {JsonData}", studentsInJSON);

        File.WriteAllText("students.json", studentsInJSON);
        Log.Information("User saved students into files");
    }

    static public void LoadStudentsFromJSON(ref List<Student> students)
    {
        if (!File.Exists("students.json"))
            return;

        string studentsinJSON = File.ReadAllText("students.json");
        Log.Verbose("All text was read succesfully from json file. Result : {JsonData}", studentsinJSON);

        students = JsonSerializer.Deserialize<List<Student>>(studentsinJSON)!;
        Log.Information("User loaded students from save file.");

        if (students == null || students.Count == 0)
        {
            students = new List<Student>();
            Log.Warning("User loaded empty list from save file. Chance of information loss of unsaved data");
        }
    }

    static public void PrintAllStudents(List<Student> students)
    {
        if (students.Count == 0)
        {
            Console.WriteLine("\nThere is no students :(\n");
            return;
        }

        Console.WriteLine("All students : \n");
        foreach (Student student in students)
        {
            Console.WriteLine(student);
        }
    }
}
