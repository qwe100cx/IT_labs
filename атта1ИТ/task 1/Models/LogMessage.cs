namespace LogManager.App.Models;

public struct LogMessage
{
    public LogMessageType MessageType { get; set; }

    public DateTime DateTime { get; set; }

    public string Text { get; set; }
}
