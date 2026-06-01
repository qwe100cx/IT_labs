using System.Windows;
using LogManager.App.Models;
using LogManager.App.ViewModels;

namespace LogManager.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(new Models.LogManager());
    }
}