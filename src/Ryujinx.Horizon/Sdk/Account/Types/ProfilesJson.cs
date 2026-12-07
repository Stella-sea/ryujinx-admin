using System.Collections.Generic;

namespace Ryujinx.Horizon.Sdk.Account.Types
{
    internal struct ProfilesJson
    {
        public List<UserProfileJson> Profiles { get; set; }
        public string LastOpened { get; set; }
    }
}
