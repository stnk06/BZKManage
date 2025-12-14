using System;
using System.Windows.Input;

namespace BZKManage.Infrastructure
{
    /// <summary>
    /// Универсальная реализация ICommand для паттерна MVVM.
    /// Позволяет привязать XAML-элементы к методам в ViewModel.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        /// <summary>
        /// Событие, уведомляющее об изменении возможности выполнения команды.
        /// </summary>
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// Конструктор для команды, которая всегда может быть выполнена.
        /// </summary>
        public RelayCommand(Action<object?> execute)
            : this(execute, null)
        {
        }

        /// <summary>
        /// Конструктор для команды с условием выполнения.
        /// </summary>
      
        /// можно ли выполнить команду.</param>
        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }


        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        /// <summary>
        /// Выполняет логику команды.
        /// </summary>
        /// <param name="parameter">Параметр команды (может быть null).</param>
        public void Execute(object? parameter)
        {
            _execute(parameter);
        }
    }
}