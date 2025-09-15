using System.Diagnostics;

namespace PlanetCoreNative.Shared.CodeBase
{
    public static class Logger
    {
        //private Logger() { }
        //private static readonly Logger instance = new Logger();
        //public static Logger Instance { get { return instance; } }
        private static string AssemblyPath = Helper.GetAssemblyDirectory();
        private static SemaphoreSlim loggingSemaphore = new SemaphoreSlim(1, 1);
        private static int LogNumber { get; set; }
        private static async Task WriteToLogAsync(string message)
        {
            string loggingPath = Path.Combine(AssemblyPath, "Logs");
            if (!Directory.Exists(loggingPath))
            {
                Directory.CreateDirectory(loggingPath);
            }
            string logFileName = string.Concat("Log_", DateTime.UtcNow.ToString("yyyyMMdd"), ".txt");
            string logFilePath = Path.Combine(loggingPath, logFileName);
            await loggingSemaphore.WaitAsync();
            using (StreamWriter outputFile = new StreamWriter(logFilePath, true))
            {
                await outputFile.WriteLineAsync(message);
            }
            loggingSemaphore.Release();
        }
        public static async Task LogInformationAsync(string message)
        {
            LogNumber += 1;
            string modifiedMessage;
            modifiedMessage = string.Format("Log Number: {0} - Log Time: {1}", LogNumber, DateTime.UtcNow.AddHours(2).ToString("yyyy-MM-dd HH:mm:ss.fffffff"));
            modifiedMessage = string.Format("{0} - Message: {1}", modifiedMessage, message);
            modifiedMessage = string.Format("{0}{1}", modifiedMessage, Environment.NewLine);
            //System.Diagnostics.Trace.TraceInformation(modifiedMessage);
            await WriteToLogAsync(modifiedMessage);
        }
        public static async Task LogWarningAsync(string message)
        {
            LogNumber += 1;
            string modifiedMessage;
            modifiedMessage = string.Format("Log Number: {0} - Log Time: {1}", LogNumber, DateTime.UtcNow.AddHours(2).ToString("yyyy-MM-dd HH:mm:ss.fffffff"));
            modifiedMessage = string.Format("{0} - Message: {1}", modifiedMessage, message);
            modifiedMessage = string.Format("{0}{1}", modifiedMessage, Environment.NewLine);
            //System.Diagnostics.Trace.TraceWarning(modifiedMessage);
            await WriteToLogAsync(modifiedMessage);
        }
        public static async Task LogErrorAsync(string message)
        {
            LogNumber += 1;
            string modifiedMessage;
            modifiedMessage = string.Format("Log Number: {0} - Log Time: {1}", LogNumber, DateTime.UtcNow.AddHours(2).ToString("yyyy-MM-dd HH:mm:ss.fffffff"));
            modifiedMessage = string.Format("{0} - Message: {1}", modifiedMessage, message);
            modifiedMessage = string.Format("{0}{1}", modifiedMessage, Environment.NewLine);
            //System.Diagnostics.Trace.TraceWarning(modifiedMessage);
            await WriteToLogAsync(modifiedMessage);
        }
        public static async Task LogErrorAsync(Exception ex)
        {
            await LogErrorAsync(null, ex);
        }
        private static async Task LogErrorAsync(int? logNumber, Exception ex)
        {
            string Type;
            if (logNumber == null)
            {
                LogNumber += 1;
                logNumber = LogNumber;
                Type = "Exception";
            }
            else
                Type = "Inner Exception";
            string message;
            StackTrace st = new StackTrace(ex, true);
            StackFrame? frame = st.GetFrame(0);
            message = string.Format("Log Number: {0} - Log Time: {1}", logNumber, DateTime.UtcNow.AddHours(2).ToString("yyyy-MM-dd HH:mm:ss.fffffff"));
            message = string.Format("{0} - StackTrace: {1}{2}", message, ex.StackTrace, Environment.NewLine);
            message = string.Format("{0} - Type: {1} - File Name: {2} - Method Name: {3} - Line Number: {4} - Message: {5}", message, Type, frame?.GetFileName(), frame?.GetMethod()?.Name, frame?.GetFileLineNumber().ToString(), ex.Message);
            if (ex.Data.Count > 0)
            {
                message = string.Format("{0}{1}    - Exception Data:", message, Environment.NewLine);
                foreach (object key in ex.Data.Keys)
                {
                    message = string.Format("{0}{1}        - Key: {2} - Value: {3}", message, Environment.NewLine, key, ex.Data[key]);
                }
            }
            message = string.Format("{0}{1}", message, Environment.NewLine);
            //System.Diagnostics.Trace.TraceError(message);
            await WriteToLogAsync(message);
            if (ex.InnerException != null)
                await LogErrorAsync(logNumber, ex.InnerException);
        }
    }
}