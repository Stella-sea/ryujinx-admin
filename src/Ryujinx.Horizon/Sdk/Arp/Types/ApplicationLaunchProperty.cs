using Ryujinx.Horizon.Sdk.Ncm.Types;
using System;
using System.Runtime.InteropServices;
using ApplicationId = Ryujinx.Horizon.Sdk.Ncm.Types.ApplicationId;

namespace Ryujinx.Horizon.Sdk.Arp.Types
{
    public struct ApplicationLaunchProperty
    {
        public ApplicationId ApplicationId;
        public uint Version;
        public StorageId Storage;
        public StorageId PatchStorage;
        public ApplicationKind ApplicationKind;
        public byte Padding;
        
        public static implicit operator LibHac.Arp.ApplicationLaunchProperty(ApplicationLaunchProperty launchProperty) => 
            MemoryMarshal.Cast<ApplicationLaunchProperty, LibHac.Arp.ApplicationLaunchProperty>(new Span<ApplicationLaunchProperty>(ref launchProperty))[0];
        
        public static ApplicationLaunchProperty Default
        {
            get
            {
                return new ApplicationLaunchProperty
                {
                    ApplicationId = default,
                    Version = 0x00,
                    Storage = StorageId.BuiltInSystem,
                    PatchStorage = StorageId.None,
                    ApplicationKind = ApplicationKind.Application
                };
            }
        }
    }
}
