using System.Windows;
using arina_project.UI;

namespace arina_project
{
    public partial class NameDialogWindow : Window
    {
        public string Value
        {
            get { return ValueBox.Text; }
        }

        public NameDialogWindow(string title, string prompt, string value)
        {
            InitializeComponent();
            Title = title;
            TitleText.Text = title;
            PromptText.Text = prompt;
            ValueBox.Text = value;
            ValueBox.Focus();
            ValueBox.SelectAll();
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ValueBox.Text))
            {
                MessageBox.Show(UiText.EmptyField, UiText.ValidationTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
        }

        private void CancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
