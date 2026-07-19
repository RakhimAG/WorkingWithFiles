namespace WorkingWithFiles;

static class FileManager
{
    static public string ReadFromFile(string path)
    {
        try
        {
            using (StreamReader sr = new StreamReader(path))
            {
                return sr.ReadToEnd();
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{ex.Message}\n Press anything to continue..");
            Console.ReadKey(true);
            return null!;
        }
    }

    static public void WriteToFile(string path, string info)
    {
        try
        {
            using (StreamWriter sw = new(path, true))
            {
                sw.WriteLine(info);
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{ex.Message}\n Press anything to continue..");
            Console.ReadKey(true);
        }
    }

    static public long GetSizeOfFile(string path)
    {
        FileInfo fi = new FileInfo(path);
        return fi.Length;
    }

    static public int GetLineCountFromFile(string path) =>
        File.ReadLines(path).Count();
}