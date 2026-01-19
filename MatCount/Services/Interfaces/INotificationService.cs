namespace MatCount.Services.Interfaces
{
    public interface INotificationService
    {
        void Show(string message);
        void ShowError(string message);
        void ShowWarning(string message);
    }
}