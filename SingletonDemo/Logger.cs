using System;
using System.IO;

public sealed class Logger
{
    // This line makes sure the Logger object is created only once, only when needed, and in a thread-safe way.
    private static readonly Lazy<Logger> _instance =
        new Lazy<Logger>(() => new Logger());

    private string logFilePath = "app.log";

    // Private constructor
    private Logger()
    {
    }

    // What is compulsory is a static access point (method or property).
    public static Logger Instance
    {
        get
        {
            // .Value means “create once, reuse forever”.
            // _instance.Value returns a Logger because _instance is declared as Lazy<Logger>, and the Value property of Lazy<T> is of type T.
            return _instance.Value;
        }
    }

    public void Log(string message)
    {
        File.AppendAllText(logFilePath,
            $"{DateTime.Now}: {message}{Environment.NewLine}");
    }
}
