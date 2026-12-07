using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using FluentAvalonia.UI.Controls;
using Ryujinx.Ava.Common.Locale;
using Ryujinx.Ava.Systems.Configuration;
using Ryujinx.Ava.UI.Controls;
using Ryujinx.Ava.UI.Helpers;
using Ryujinx.Ava.UI.ViewModels;
using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Types;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using UserProfile = Ryujinx.Ava.UI.Models.UserProfile;
using UserProfileSft = Ryujinx.Horizon.Sdk.Account.Types.UserProfile;

namespace Ryujinx.Ava.UI.Applet
{
    public partial class ProfileSelectorDialog : RyujinxControl<ProfileSelectorDialogViewModel>
    {
        //Fix compiler warning
        public ProfileSelectorDialog()
        {
            
        }
        
        public ProfileSelectorDialog(ProfileSelectorDialogViewModel viewModel)
        {
            DataContext = ViewModel = viewModel;

            InitializeComponent();
        }

        private void Grid_PointerEntered(object sender, PointerEventArgs e)
        {
            if (sender is Grid { DataContext: UserProfile profile })
            {
                profile.IsPointerOver = true;
            }
        }

        private void Grid_OnPointerExited(object sender, PointerEventArgs e)
        {
            if (sender is Grid { DataContext: UserProfile profile })
            {
                profile.IsPointerOver = false;
            }
        }

        private void ProfilesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox)
            {
                int selectedIndex = listBox.SelectedIndex;

                if (selectedIndex >= 0 && selectedIndex < ViewModel.Profiles.Count)
                {
                    if (ViewModel.Profiles[selectedIndex] is UserProfile userProfile)
                    {
                        ViewModel.SelectedUserId = userProfile.UserId;
                        Logger.Info?.Print(LogClass.UI, $"Selected: {userProfile.UserId}", "ProfileSelector");

                        ObservableCollection<BaseModel> newProfiles = [];

                        foreach (BaseModel item in ViewModel.Profiles)
                        {
                            if (item is UserProfile originalItem)
                            {
                                UserProfileSft profile = new(originalItem.UserId, originalItem.Name, originalItem.Image);

                                if (profile.UserId == ViewModel.SelectedUserId)
                                {
                                    profile.AccountState = AccountState.Open;
                                }

                                newProfiles.Add(new UserProfile(profile, new NavigationDialogHost()));
                            }
                        }

                        ViewModel.Profiles = newProfiles;
                    }
                }
            }
        }

        public static async Task<(Uid Id, bool Result)> ShowInputDialog(ProfileSelectorDialogViewModel viewModel)
        {

            if (ConfigurationState.Instance.System.SkipUserProfilesManager)
            {
                Uid defaultId = viewModel.SelectedUserId;
                return (defaultId, true);
            }

            FAContentDialog contentDialog = new()
            {
                Title = LocaleManager.Instance[LocaleKeys.UserProfileWindowTitle],
                PrimaryButtonText = LocaleManager.Instance[LocaleKeys.Continue],
                SecondaryButtonText = string.Empty,
                CloseButtonText = LocaleManager.Instance[LocaleKeys.Cancel],
                Content = new ProfileSelectorDialog(viewModel),
                Padding = new Thickness(0)
            };

            Uid result = default;
            bool input = false;

            contentDialog.Closed += Handler;

            await ContentDialogHelper.ShowAsync(contentDialog);

            return (result, input);

            void Handler(FAContentDialog sender, FAContentDialogClosedEventArgs eventArgs)
            {
                if (eventArgs.Result == FAContentDialogResult.Primary)
                {
                    result = viewModel.SelectedUserId;
                    input = true;
                }
                else
                {
                    result = default;
                    input = false;
                }
            }
        }
    }
}
