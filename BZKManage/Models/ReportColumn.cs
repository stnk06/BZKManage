using BZKManage.Infrastructure;

namespace BZKManage.Models
{
    public class ReportColumn : BaseViewModel
    {
        public string Header { get; set; } = string.Empty; 
        public string PropertyName { get; set; } = string.Empty; 

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
    }
}