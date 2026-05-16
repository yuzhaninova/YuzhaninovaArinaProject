namespace arina_project.UI.Services
{
    public interface IMessageService
    {
        void ShowInfo(string message);

        void ShowError(string message);

        bool Confirm(string message);
    }
}
