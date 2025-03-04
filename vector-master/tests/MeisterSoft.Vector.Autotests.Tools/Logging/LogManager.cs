using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting.Logging;
using OpenQA.Selenium;

namespace MeisterSoft.Vector.Autotests.Tools.Logging
{
    public class LogManager
    {
        private static LogManager instance;
        public static LogManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new LogManager();
                }
                return instance;
            }
        }

        private string exceptionsLogFolderPath;

        private readonly CultureInfo culture = new CultureInfo("ru-RU");
        public LogManager()
        {
            Initialize();
        }

        public void CleanTargetFolder()
        {
            if(!Directory.GetFiles(exceptionsLogFolderPath).Any())
            {
                Directory.Delete(exceptionsLogFolderPath);
            }
        }

        public void LogTestRunStart()
        {
            Logger.LogMessage($"Test Run {GetTimeFormatedForFileName()} started");
        }

        public void LogTestStart(string testName)
        {
            Logger.LogMessage($"Started test: '{testName}'");
        }

        public void LogTestFinishing(string testName, string testOutcome)
        {
            Logger.LogMessage($"Finished test: '{testName}', outcome: '{testOutcome}'");
        }

        public void LogTestException(string testName, string testExceptionLog)
        {
            string baseExceptionLogPath = GetBaseExceptionLogFilePath(exceptionsLogFolderPath, testName);
            Logger.LogMessage($"Test '{testName}' failed by exception '{testExceptionLog}'");
            File.WriteAllText(baseExceptionLogPath + "_log.txt", testExceptionLog);
        }

        public void SaveTestEndingScreenshot(Screenshot screenshot, string testName)
        {
            string baseExceptionLogPath = GetBaseExceptionLogFilePath(exceptionsLogFolderPath, testName);

            screenshot.SaveAsFile(baseExceptionLogPath + "_snapshot.jpg");
        }

        public void Log(string message = "")
        {
            Debug.WriteLine("\t" + message);
            Console.WriteLine("\t" + message);
        }

        private void Initialize()
        {
            exceptionsLogFolderPath = GetPathToExceptionsLoggingFolder(Directory.GetCurrentDirectory());
            CreateFolderForExceptionsLogs(exceptionsLogFolderPath);
        }

        private void CreateFolderForExceptionsLogs(string basePath)
        {
            DirectoryInfo pathToCurrentExceptionLogsFolder = new DirectoryInfo(exceptionsLogFolderPath);
            if (!pathToCurrentExceptionLogsFolder.Exists)
            {
                Directory.CreateDirectory(exceptionsLogFolderPath);
            }
        }

        private string GetPathToExceptionsLoggingFolder(string basePath)
        {
            DirectoryInfo pathToCurrentExceptionLogsFolder = new DirectoryInfo(basePath);
            while (pathToCurrentExceptionLogsFolder.Name != "MeisterSoft.Vector.Autotests")
            {
                pathToCurrentExceptionLogsFolder = Directory.GetParent(pathToCurrentExceptionLogsFolder.FullName);
            }

            return Path.Combine(pathToCurrentExceptionLogsFolder.FullName, "build" , "reports", $"TestRun_{GetTimeFormatedForFileName()}");
        }

        private string GetBaseExceptionLogFilePath(string currentExceptionsLoggingFolderPath, string testName)
        {
            return Path.Combine(currentExceptionsLoggingFolderPath, testName);
        }

        private string GetTimeFormatedForFileName()
        {
            return DateTime.Now.ToString(culture).Replace(":", ".");
        }
    }
}
