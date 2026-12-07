using System;

namespace Ryujinx.Horizon.Sdk.Account.Types
{
    public class UserProfile
    {
        public Uid UserId { get; }

        public long LastModifiedTimestamp { get; set; }

        public string Name
        {
            get;
            set
            {
                field = value;

                UpdateLastModifiedTimestamp();
            }
        }

        public byte[] Image
        {
            get;
            set
            {
                field = value;

                UpdateLastModifiedTimestamp();
            }
        }

        public AccountState AccountState
        {
            get;
            set
            {
                field = value;

                UpdateLastModifiedTimestamp();
            }
        }

        public AccountState OnlinePlayState
        {
            get;
            set
            {
                field = value;

                UpdateLastModifiedTimestamp();
            }
        }

        public UserProfile(Uid userId, string name, byte[] image, long lastModifiedTimestamp = 0)
        {
            UserId = userId;
            Name = name;
            Image = image;

            AccountState = AccountState.Closed;
            OnlinePlayState = AccountState.Closed;

            if (lastModifiedTimestamp != 0)
            {
                LastModifiedTimestamp = lastModifiedTimestamp;
            }
            else
            {
                UpdateLastModifiedTimestamp();
            }
        }

        private void UpdateLastModifiedTimestamp()
        {
            LastModifiedTimestamp = (long)(DateTime.Now - DateTime.UnixEpoch).TotalSeconds;
        }
    }
}
