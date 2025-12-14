namespace BZKManage.Services
{
    public interface IDialogService
    {
        void ShowError(string message, string title);
        void ShowMessage(string message, string title);
        bool ShowConfirmation(string message, string title);
    }
}