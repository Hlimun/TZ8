using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using TZ8.Infrastructure;

namespace TZ8.ViewModels
{
    internal class DetailViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public RelayCommand PreviousCommand { get; }
        public RelayCommand NextCommand { get; }

        public DetailViewModel(ObservableCollection<City> cities, City city)
        {
            _cities = cities;
            _index = cities.IndexOf(city);
            CurrentCity = city;

            PreviousCommand = new RelayCommand(
                _ => Previous(),
                _ => _index > 0
            );

            NextCommand = new RelayCommand(
                _ => Next(),
                _ => _index < cities.Count() - 1
            );

        }

        private void Previous()
        {
            if (_index <= 0) return;
            _index--;
            CurrentCity = _cities[_index];
            PreviousCommand.RaiseCanExecuteChanged();
            NextCommand.RaiseCanExecuteChanged();
        }

        private void Next()
        {
            if (_index >= _cities.Count()-1) return;
            _index++;
            CurrentCity = _cities[_index];
            PreviousCommand.RaiseCanExecuteChanged();
            NextCommand.RaiseCanExecuteChanged();
        }

        private int _index;
        public int Index
        {
            get => _index;
            set
            {
                if (_index == value) return;
                _index = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Index)));
            }
        }

        private readonly ObservableCollection<City> _cities;
        public ObservableCollection<City> Cities
        {
            get => _cities;
        }

        private City _currentCity;
        public City CurrentCity
        {
            get => _currentCity;
            set
            {
                if (_currentCity == value) return;
                _currentCity = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentCity)));
            }
        }
    }
}
