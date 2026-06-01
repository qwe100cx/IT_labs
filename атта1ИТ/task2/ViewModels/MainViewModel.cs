using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Task2App.Commands;
using Task2App.Models;

namespace Task2App.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private LivingCreature _currentCreature;
    private string _selectedCreatureType;
    private string _statusMessage = "Готово к работе.";

    public MainViewModel()
    {
        CreatureTypes = new ObservableCollection<string>
        {
            "Пантера",
            "Собака",
            "Черепаха"
        };

        MoveCommand = new RelayCommand(ExecuteMove);
        StandCommand = new RelayCommand(ExecuteStand);
        VoiceCommand = new RelayCommand(ExecuteVoice, CanGiveVoice);
        ClimbTreeCommand = new RelayCommand(ExecuteClimbTree, CanClimbTree);

        _selectedCreatureType = CreatureTypes[0];
        _currentCreature = CreateCreature(_selectedCreatureType);
        SubscribeToVoiceEvent(_currentCreature);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<string> CreatureTypes { get; }

    public string SelectedCreatureType
    {
        get => _selectedCreatureType;
        set
        {
            if (_selectedCreatureType == value)
            {
                return;
            }

            _selectedCreatureType = value;
            OnPropertyChanged();
            ChangeCreature();
        }
    }

    public double CurrentSpeed => CurrentCreature.MovementSpeed;

    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (_statusMessage == value)
            {
                return;
            }

            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    public RelayCommand MoveCommand { get; }

    public RelayCommand StandCommand { get; }

    public RelayCommand VoiceCommand { get; }

    public RelayCommand ClimbTreeCommand { get; }

    private LivingCreature CurrentCreature
    {
        get => _currentCreature;
        set
        {
            _currentCreature = value;
            OnPropertyChanged(nameof(CurrentSpeed));
        }
    }

    private void ChangeCreature()
    {
        UnsubscribeFromVoiceEvent(CurrentCreature);
        CurrentCreature = CreateCreature(SelectedCreatureType);
        SubscribeToVoiceEvent(CurrentCreature);

        StatusMessage = $"Выбрано: {SelectedCreatureType}.";
        RaiseCommandStates();
    }

    private LivingCreature CreateCreature(string creatureType)
    {
        return creatureType switch
        {
            "Пантера" => new Panther(maxSpeed: 80, speedStep: 20),
            "Собака" => new Dog(maxSpeed: 50, speedStep: 10),
            "Черепаха" => new Turtle(maxSpeed: 10, speedStep: 2),
            _ => throw new InvalidOperationException("Неизвестный тип живого существа.")
        };
    }

    private void ExecuteMove()
    {
        CurrentCreature.Move();
        OnPropertyChanged(nameof(CurrentSpeed));
        StatusMessage = $"{SelectedCreatureType} двигается.";
    }

    private void ExecuteStand()
    {
        CurrentCreature.Stand();
        OnPropertyChanged(nameof(CurrentSpeed));
        StatusMessage = $"{SelectedCreatureType} замедляется и стоит.";
    }

    private bool CanGiveVoice()
    {
        return CurrentCreature is IVoiceCreature;
    }

    private void ExecuteVoice()
    {
        if (CurrentCreature is IVoiceCreature voiceCreature)
        {
            voiceCreature.GiveVoice();
        }
    }

    private bool CanClimbTree()
    {
        return CurrentCreature is ITreeClimber;
    }

    private void ExecuteClimbTree()
    {
        if (CurrentCreature is ITreeClimber climber)
        {
            StatusMessage = climber.ClimbTree();
        }
    }

    private void SubscribeToVoiceEvent(LivingCreature creature)
    {
        if (creature is IVoiceCreature voiceCreature)
        {
            voiceCreature.VoiceGiven += OnVoiceGiven;
        }
    }

    private void UnsubscribeFromVoiceEvent(LivingCreature creature)
    {
        if (creature is IVoiceCreature voiceCreature)
        {
            voiceCreature.VoiceGiven -= OnVoiceGiven;
        }
    }

    private void OnVoiceGiven(object? sender, string message)
    {
        StatusMessage = message;
    }

    private void RaiseCommandStates()
    {
        VoiceCommand.RaiseCanExecuteChanged();
        ClimbTreeCommand.RaiseCanExecuteChanged();
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
