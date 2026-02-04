using Microsoft.Extensions.Logging;

namespace AI.RulesEngine.DependencyResolution.Logger
{
    public class MicrosoftLoggingAdapter : ILogger
    {
        private readonly Microsoft.Extensions.Logging.ILogger m_Adaptee;

        public MicrosoftLoggingAdapter(Microsoft.Extensions.Logging.ILogger adaptee)
        {
            m_Adaptee = adaptee;
        }

        public void Log(LogEntry entry)
        {
            if (entry.Severity == LoggingEventType.Debug)
            {
                m_Adaptee.LogDebug(entry.Exception, entry.Message);
            }
            else if (entry.Severity == LoggingEventType.Information)
            {
                m_Adaptee.LogInformation(entry.Exception, entry.Message);
            }
            else if (entry.Severity == LoggingEventType.Warning)
            {
                m_Adaptee.LogWarning(entry.Exception, entry.Message);
            }
            else if (entry.Severity == LoggingEventType.Error)
            {
                m_Adaptee.LogError(entry.Exception, entry.Message);
            }
            else if (entry.Severity == LoggingEventType.Fatal)
            {
                m_Adaptee.LogCritical(entry.Exception, entry.Message);
            }
        }
    }
}
