using System.Windows;
using arina_project.UI;

namespace arina_project.UI.Services
{
    public class WindowMessageService : IMessageService
    {
        public void ShowInfo(string message)
        {
            MessageBox.Show(message, UiText.AttentionTitle, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, UiText.ErrorTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public bool Confirm(string message)
        {
            return MessageBox.Show(message, UiText.ConfirmationTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }
    }
}
