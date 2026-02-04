namespace AI.RulesEngine.DependencyResolution.Logger
{
    public enum LoggingEventType { Debug, Information, Warning, Error, Fatal };

    public struct LogEntry
    {
        public LoggingEventType Severity { get; }
        public string Message { get; }
        public Exception Exception { get; }

        public LogEntry(LoggingEventType severity, string msg, Exception ex = null)
        {
            if (msg is null) throw new ArgumentNullException(nameof(msg));
            if (msg.Length == 0) throw new ArgumentException("empty", nameof(msg));

            this.Severity = severity;
            this.Message = msg;
            this.Exception = ex;
        }
    }
}
