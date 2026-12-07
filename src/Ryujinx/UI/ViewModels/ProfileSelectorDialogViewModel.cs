using CommunityToolkit.Mvvm.ComponentModel;
using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Types;
using System.Collections.ObjectModel;

namespace Ryujinx.Ava.UI.ViewModels
{
    public partial class ProfileSelectorDialogViewModel : BaseModel
    {

        [ObservableProperty]
        public partial Uid SelectedUserId { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<BaseModel> Profiles { get; set; } = [];
    }
}
