namespace BankingApp.Logging
{
    public sealed class FileLogger
    {
        private static readonly object _lock = new object();
        private static FileLogger? _instance;
        private readonly string _logFilePath;

        private FileLogger()
        {
            _logFilePath = Path.Combine(AppContext.BaseDirectory, "app.log");
        }

        public static FileLogger Instance
        {
            get
            {
                lock (_lock)
                {
                    _instance ??= new FileLogger();
                    return _instance;
                }
            }
        }

        public void LogInfo(string message) => WriteLog("INFO", message);

        public void LogWarning(string message) => WriteLog("WARNING", message);

        public void LogError(string message, Exception? ex = null)
        {
            string fullMessage = ex == null ? message : $"{message}  Exception: {ex.Message}";
            WriteLog("ERROR", fullMessage);
        }

        private void WriteLog(string level, string message)
        {
            try
            {
                string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
                lock (_lock)
                {
                    File.AppendAllText(_logFilePath, line + Environment.NewLine);
                }
            }
            catch
            {
            }
        }
    }
}
