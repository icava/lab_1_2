using System;

namespace OOP_Lab1_2
{
    public interface ILogger
    {
        void Log(string message);
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[Console]: {message}");
        }
    }

    public class FileLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[File]: {message}");
        }
    }

    public class ServerLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[Server]: {message}");
        }
    }

    public abstract class LogCreator
    {
        public abstract ILogger CreateLogger();

        public void LogMessage(string message)
        {
            ILogger logger = CreateLogger();
            logger.Log(message);
        }
    }

    public class ConsoleLogCreator : LogCreator
    {
        public override ILogger CreateLogger()
        {
            return new ConsoleLogger();
        }
    }

    public class FileLogCreator : LogCreator
    {
        public override ILogger CreateLogger()
        {
            return new FileLogger();
        }
    }

    public class ServerLogCreator : LogCreator
    {
        public override ILogger CreateLogger()
        {
            return new ServerLogger();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            LogCreator creator;

            creator = new ConsoleLogCreator();
            creator.LogMessage("Main page opened");

            creator = new FileLogCreator();
            creator.LogMessage("User logged in");

            creator = new ServerLogCreator();
            creator.LogMessage("Data saved");

            Console.ReadLine();
        }
    }
}