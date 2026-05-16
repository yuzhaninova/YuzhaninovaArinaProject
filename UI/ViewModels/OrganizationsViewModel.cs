using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using arina_project.UI;
using arina_project.UI.Commands;
using arina_project.UI.Services;
using WarehouseCore.Models;
using WarehouseCore.Services;

namespace arina_project.UI.ViewModels
{
    public class OrganizationsViewModel : ViewModelBase
    {
        private readonly WarehouseApplicationService application;
        private readonly IWarehouseDialogService dialogs;
        private readonly IMessageService messages;
        private Organization selectedOrganization;

        public ObservableCollection<Organization> Organizations { get; private set; }

        public RelayCommand AddOrganizationCommand { get; private set; }

        public RelayCommand EditOrganizationCommand { get; private set; }

        public RelayCommand DeleteOrganizationCommand { get; private set; }

        public Organization SelectedOrganization
        {
            get { return selectedOrganization; }
            set
            {
                if (selectedOrganization == value)
                {
                    return;
                }

                selectedOrganization = value;
                OnPropertyChanged();
                OnPropertyChanged("SelectedOrganizationName");
                RefreshCommands();
            }
        }

        public string SelectedOrganizationName
        {
            get { return SelectedOrganization == null ? string.Empty : SelectedOrganization.Name; }
        }

        public OrganizationsViewModel(WarehouseApplicationService application, IWarehouseDialogService dialogs, IMessageService messages)
        {
            this.application = application;
            this.dialogs = dialogs;
            this.messages = messages;
            Organizations = new ObservableCollection<Organization>();
            AddOrganizationCommand = new RelayCommand(AddOrganization);
            EditOrganizationCommand = new RelayCommand(EditOrganization, HasOrganization);
            DeleteOrganizationCommand = new RelayCommand(DeleteOrganization, HasOrganization);
            LoadOrganizations();
        }

        private void LoadOrganizations()
        {
            Fill(Organizations, application.GetOrganizations());
            if (Organizations.Count > 0 && SelectedOrganization == null)
            {
                SelectedOrganization = Organizations[0];
            }
        }

        private void AddOrganization()
        {
            var value = dialogs.RequestText(UiText.NewOrganization, UiText.CompanyName, string.Empty);
            if (value == null)
            {
                return;
            }

            RunAction(delegate
            {
                application.Organizations.Add(value);
                SelectedOrganization = null;
                LoadOrganizations();
            });
        }

        private void EditOrganization()
        {
            var value = dialogs.RequestText(UiText.EditOrganization, UiText.CompanyName, SelectedOrganization.Name);
            if (value == null)
            {
                return;
            }

            RunAction(delegate
            {
                application.Organizations.Update(SelectedOrganization.Id, value);
                LoadOrganizations();
            });
        }

        private void DeleteOrganization()
        {
            var value = dialogs.RequestText(UiText.DeleteOrganization, UiText.DeleteOrganizationPrompt, string.Empty);
            if (value == null || value != SelectedOrganization.Name)
            {
                messages.ShowInfo(UiText.DeleteNotConfirmed);
                return;
            }

            application.Organizations.Delete(SelectedOrganization.Id);
            SelectedOrganization = null;
            LoadOrganizations();
        }

        private void RunAction(Action action)
        {
            try
            {
                action();
                RefreshCommands();
            }
            catch (Exception ex)
            {
                messages.ShowError(ex.Message);
            }
        }

        private bool HasOrganization()
        {
            return SelectedOrganization != null;
        }

        private void RefreshCommands()
        {
            EditOrganizationCommand.RaiseCanExecuteChanged();
            DeleteOrganizationCommand.RaiseCanExecuteChanged();
        }

        private static void Fill<T>(ObservableCollection<T> collection, IEnumerable<T> items)
        {
            collection.Clear();
            foreach (var item in items)
            {
                collection.Add(item);
            }
        }
    }
}
