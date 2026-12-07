using LibHac.Tools.FsSystem.NcaUtils;
using System;

namespace Ryujinx.Horizon.Sdk.Ncm.Types
{
    public struct LocationEntry : IEquatable<LocationEntry>
    {
        public string ContentPath { get; private set; }
        public int Flag { get; private set; }
        public ulong TitleId { get; private set; }
        public NcaContentType ContentType { get; private set; }

        public LocationEntry(string contentPath, int flag, ulong titleId, NcaContentType contentType)
        {
            ContentPath = contentPath;
            Flag = flag;
            TitleId = titleId;
            ContentType = contentType;
        }

        public void SetFlag(int flag)
        {
            Flag = flag;
        }

        public bool Equals(LocationEntry other)
        {
            return ContentPath == other.ContentPath && Flag == other.Flag && TitleId == other.TitleId && ContentType == other.ContentType;
        }

        public override bool Equals(object obj)
        {
            return obj is LocationEntry other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ContentPath, Flag, TitleId, (int)ContentType);
        }

        public static bool operator ==(LocationEntry left, LocationEntry right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(LocationEntry left, LocationEntry right)
        {
            return !(left == right);
        }
    }
}
