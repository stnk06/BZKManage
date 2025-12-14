using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BZKManage.Infrastructure
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        private static bool? _isInDesignMode;
        public bool IsInDesignMode
        {
            get
            {
                if (!_isInDesignMode.HasValue)
                {
                    _isInDesignMode = (bool)DesignerProperties.GetIsInDesignMode(new DependencyObject());
                }
                return _isInDesignMode.Value;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Метод для вызова события PropertyChanged.
        /// </summary>
        /// <param name="propertyName">Имя измененного свойства.
        /// Автоматически подставляется компилятором.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected virtual bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}