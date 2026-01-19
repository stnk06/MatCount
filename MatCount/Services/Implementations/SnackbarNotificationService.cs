using MaterialDesignThemes.Wpf;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class SnackbarNotificationService : INotificationService
    {
        private readonly ISnackbarMessageQueue _messageQueue;

        public SnackbarNotificationService(ISnackbarMessageQueue messageQueue)
        {
            _messageQueue = messageQueue;
        }

        public void Show(string message)
        {
            _messageQueue.Enqueue(message);
        }

        public void ShowError(string message)
        {
            _messageQueue.Enqueue($"ОШИБКА: {message}");
        }

        public void ShowWarning(string message)
        {
            _messageQueue.Enqueue($"Внимание: {message}");
        }
    }
}