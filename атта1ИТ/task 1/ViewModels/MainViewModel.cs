using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using LogManager.App.Infrastructure;
using LogManager.App.Models;
using Microsoft.Win32;

namespace LogManager.App.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly Models.LogManager _logManager;
    private readonly RelayCommand _addMessageCommand;
    private readonly RelayCommand _replaceByIndexerCommand;
    private readonly RelayCommand _filterByRangeCommand;

    private string _newMessageText;
    private LogMessageType _selectedMessageType;
    private LogMessageType _filterMessageType;
    private DateTime _startDate;
    private DateTime _endDate;
    private int _selectedIndex;

    public MainViewModel(Models.LogManager logManager)
    {
        _logManager = logManager;

        _newMessageText = string.Empty;
        _selectedMessageType = LogMessageType.Information;
        _filterMessageType = LogMessageType.Information;
        _startDate = DateTime.Today;
        _endDate = DateTime.Today;
        _selectedIndex = -1;

        DisplayedMessages = new ObservableCollection<LogMessage>();
        MessageTypes = Enum.GetValues<LogMessageType>().ToList();

        _addMessageCommand = new RelayCommand(AddMessage, CanAddMessage);
        _replaceByIndexerCommand = new RelayCommand(ReplaceSelectedTextByIndexer, CanReplaceSelectedByIndexer);
        _filterByRangeCommand = new RelayCommand(FilterByRange, CanFilterByRange);

        AddMessageCommand = _addMessageCommand;
        ReplaceByIndexerCommand = _replaceByIndexerCommand;
        ShowAllMessagesCommand = new RelayCommand(ShowAllMessages);
        FilterByTypeCommand = new RelayCommand(FilterByType);
        FilterByRangeCommand = _filterByRangeCommand;
        SaveToFileCommand = new RelayCommand(SaveToFile);
    }

    public ObservableCollection<LogMessage> DisplayedMessages { get; }

    public List<LogMessageType> MessageTypes { get; }

    public string NewMessageText
    {
        get => _newMessageText;
        set
        {
            if (SetProperty(ref _newMessageText, value))
            {
                _addMessageCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public LogMessageType SelectedMessageType
    {
        get => _selectedMessageType;
        set => SetProperty(ref _selectedMessageType, value);
    }

    public LogMessageType FilterMessageType
    {
        get => _filterMessageType;
        set => SetProperty(ref _filterMessageType, value);
    }

    public DateTime StartDate
    {
        get => _startDate;
        set
        {
            if (SetProperty(ref _startDate, value))
            {
                OnPropertyChanged(nameof(HasValidRange));
                _filterByRangeCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DateTime EndDate
    {
        get => _endDate;
        set
        {
            if (SetProperty(ref _endDate, value))
            {
                OnPropertyChanged(nameof(HasValidRange));
                _filterByRangeCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            if (SetProperty(ref _selectedIndex, value))
            {
                _replaceByIndexerCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public int MessagesCount => _logManager.MessagesCount;

    public bool HasValidRange => StartDate.Date <= EndDate.Date;

    public ICommand AddMessageCommand { get; }

    public ICommand ReplaceByIndexerCommand { get; }

    public ICommand ShowAllMessagesCommand { get; }

    public ICommand FilterByTypeCommand { get; }

    public ICommand FilterByRangeCommand { get; }

    public ICommand SaveToFileCommand { get; }

    private bool CanAddMessage()
    {
        return !string.IsNullOrWhiteSpace(NewMessageText);
    }

    private void AddMessage()
    {
        _logManager.AddMessage(new LogMessage
        {
            MessageType = SelectedMessageType,
            DateTime = DateTime.Now,
            Text = NewMessageText.Trim()
        });

        NewMessageText = string.Empty;
        ShowAllMessages();
    }

    private bool CanReplaceSelectedByIndexer()
    {
        return SelectedIndex >= 0 && SelectedIndex < _logManager.MessagesCount;
    }

    private void ReplaceSelectedTextByIndexer()
    {
        var message = _logManager[SelectedIndex];
        message.Text = $"{message.Text} (изменено индексатором)";
        _logManager[SelectedIndex] = message;
        ShowAllMessages();
    }

    private void ShowAllMessages()
    {
        SetDisplayedMessages(_logManager.GetAllMessages());
    }

    private void FilterByType()
    {
        SetDisplayedMessages(_logManager.GetMessagesByType(FilterMessageType));
    }

    private bool CanFilterByRange()
    {
        return HasValidRange;
    }

    private void FilterByRange()
    {
        var rangeStart = StartDate.Date;
        var rangeEnd = EndDate.Date.AddDays(1).AddTicks(-1);
        SetDisplayedMessages(_logManager.GetMessagesInTimeRange(rangeStart, rangeEnd));
    }

    private void SaveToFile()
    {
        var dialog = new SaveFileDialog
        {
            FileName = "messages",
            DefaultExt = ".txt",
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
        };

        var result = dialog.ShowDialog();
        if (result == true)
        {
            _logManager.SaveMessagesToFile(dialog.FileName);
            MessageBox.Show("Сообщения сохранены.", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void SetDisplayedMessages(List<LogMessage> messages)
    {
        DisplayedMessages.Clear();
        foreach (var message in messages)
        {
            DisplayedMessages.Add(message);
        }

        OnPropertyChanged(nameof(MessagesCount));
    }
}
