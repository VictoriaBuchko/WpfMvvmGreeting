using MvvmGreeting.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MvvmGreeting.ViewModels
{
    internal class MainViewModel : INotifyPropertyChanged
    {
        private readonly UserModel user = new();
        private string greeting = string.Empty;

        public string Name
        {
            get => user.Name;
            set
            {
                user.Name = value;
                OnPropertyChanged();
            }
        }

        public string Greeting
        {
            get => greeting;
            set
            {
                greeting = value;
                OnPropertyChanged();
            }
        }

        public ICommand ShowGreetingCommand { get; }

        public MainViewModel()
        {
            ShowGreetingCommand = new RelayCommand(ShowGreeting);
        }

        private void ShowGreeting()
        {
            Greeting = string.IsNullOrWhiteSpace(Name) ? "Введіть ім'я!" : $"Привіт, {Name}!";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
