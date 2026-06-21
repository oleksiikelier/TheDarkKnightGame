using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TheDarkKnight.Debugging;

/// <summary>
///     Logger can write strings to a text file. Usage: Logger.Log("Your message") will write "Your message" in the text file.
///     Use Logger.Log("Your message", True) if you want the message to only be logged once.
/// </summary>
public static class Logger
{
    private static readonly object _lock = new object(); // used for thread safety
    private static readonly string _logName = "log.txt";
    private static readonly string _logFilePath = InitLogFilePath();
    private static readonly HashSet<string> _printedBefore = []; // Keeps track of printed messages

    /// <summary>
    ///     Creates a file named "_logName" at "_logFilePath". If the file already exists, empties the file.
    /// </summary>
    private static string InitLogFilePath()
    {
        var logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _logName);
        Console.WriteLine(logFilePath);
        try
        {
            // Ensure the log file is empty when the application starts
            File.WriteAllText(logFilePath, string.Empty);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error initializing log file: " + ex.Message);
        }
        return logFilePath;
    }

    /// <summary>
    ///     Writes the log message. If printOnlyOnce is true, the message is logged only if it hasn't been logged before.
    /// </summary>
    /// <param name="message">String to write to the log.</param>
    /// <param name="printOnlyOnce">If true, logs the message only if it hasn't been logged before.</param>
    public static void Log(string message, bool printOnlyOnce = false)
    {
        // lock ensures that only one thread can execute this block at a time.
        lock (_lock)
        {
            if (printOnlyOnce)
            {
                // If the message has already been printed, skip logging it again.
                if (_printedBefore.Contains(message))
                {
                    return;
                }
                // Add the message to the printedBefore set
                _printedBefore.Add(message);

            }

            try
            {
                string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} - {message}{Environment.NewLine}";
                File.AppendAllText(_logFilePath, logMessage, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to write to log: " + ex.Message);
            }
        }
    }
}
