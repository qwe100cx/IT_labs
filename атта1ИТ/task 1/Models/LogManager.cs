using System.Text;
using System.IO;

namespace LogManager.App.Models;

public class LogManager
{
    private readonly List<LogMessage> _messages;

    public LogManager()
    {
        _messages = new List<LogMessage>();
    }

    public LogMessage this[int index]
    {
        get => _messages[index];
        set => _messages[index] = value;
    }

    public int MessagesCount => _messages.Count;

    public void AddMessage(LogMessage message)
    {
        _messages.Add(message);
    }

    public List<LogMessage> GetMessagesByType(LogMessageType messageType)
    {
        return _messages.Where(message => message.MessageType == messageType).ToList();
    }

    public List<LogMessage> GetMessagesInTimeRange(DateTime startDateTime, DateTime endDateTime)
    {
        return _messages
            .Where(message => message.DateTime >= startDateTime && message.DateTime <= endDateTime)
            .ToList();
    }

    public void SaveMessagesToFile(string filePath)
    {
        var builder = new StringBuilder();

        foreach (var message in _messages)
        {
            builder.AppendLine($"[{message.DateTime:dd.MM.yyyy HH:mm:ss}] {message.MessageType}: {message.Text}");
        }

        File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8);
    }

    public List<LogMessage> GetAllMessages()
    {
        return _messages.ToList();
    }
}
