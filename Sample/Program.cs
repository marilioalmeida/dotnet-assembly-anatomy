// A deliberately trivial assembly: two types, Program (with Main) and Logger.
// The Inspect project reads this one's metadata, so keep it free of lambdas and
// extra string literals — that keeps the metadata tables clean to read.

class Program
{
    static void Main()
    {
        var logger = new Logger(level: 1);
        logger.Log("hello world");
    }
}

class Logger
{
    private int _level;

    public Logger(int level) => _level = level;

    public void Log(string message) => System.Console.WriteLine(message);
}
