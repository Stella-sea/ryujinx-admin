using Ryujinx.Horizon.Sdk.Nfc.AmiiboDecryption;
using Ryujinx.Horizon.Sdk.Nfc.Nfp;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Types;
using Ryujinx.Horizon.Sdk.Nfc.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Ryujinx.Horizon.Services.Nfc
{
    public sealed class NfcService : ServiceBase, IService, IDisposable
    {
        public static int ServiceCount => 1;
        
        private static NfcIpcServer _nfcServer;
        
        public static List<NfcDevice> NfcDevices { get; private set; } = new();
        
        protected override void Run()
        {
            _nfcServer = IpcServer.Create<NfcIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _nfcServer.Stop();
        }
        
        public static void ScanAmiibo(int nfpDeviceId, string amiiboId, bool useRandomUuid)
        {
            if (VirtualAmiibo.ApplicationBytes.Length > 0)
            {
                VirtualAmiibo.ApplicationBytes = [];
                VirtualAmiibo.InputBin = string.Empty;
            }

            if (NfcDevices[nfpDeviceId].State == NfpDeviceState.SearchingForTag)
            {
                NfcDevices[nfpDeviceId].State = NfpDeviceState.TagFound;
                NfcDevices[nfpDeviceId].AmiiboId = amiiboId;
                NfcDevices[nfpDeviceId].UseRandomUuid = useRandomUuid;
            }
        }
        public static void ScanAmiiboFromBin(string path)
        {
            VirtualAmiibo.InputBin = path;
            if (VirtualAmiibo.ApplicationBytes.Length > 0)
            {
                VirtualAmiibo.ApplicationBytes = [];
            }

            byte[] encryptedData = File.ReadAllBytes(path);
            VirtualAmiiboFile newFile = AmiiboBinReader.ReadBinFile(encryptedData);
            if (SearchingForAmiibo(out int nfpDeviceId))
            {
                NfcDevices[nfpDeviceId].State = NfpDeviceState.TagFound;
                NfcDevices[nfpDeviceId].AmiiboId = newFile.AmiiboId;
                NfcDevices[nfpDeviceId].UseRandomUuid = false;
            }
        }

        public static void ScanSkylander(int nfcDeviceId, byte[] data)
        {
            if (NfcDevices[nfcDeviceId].State == NfpDeviceState.SearchingForTag)
            {
                NfcDevices[nfcDeviceId].State = NfpDeviceState.TagFound;
                NfcDevices[nfcDeviceId].Data = data;
            }
        }

        public static bool SearchingForAmiibo(out int nfpDeviceId)
        {
            nfpDeviceId = 0;

            for (int i = 0; i < NfcDevices.Count; i++)
            {
                if (NfcDevices[i].State == NfpDeviceState.SearchingForTag)
                {
                    nfpDeviceId = i;

                    return true;
                }
            }

            return false;
        }

        public static bool SearchingForSkylander(out int nfcDeviceId)
        {
            nfcDeviceId = 0;

            for (int i = 0; i < NfcDevices.Count; i++)
            {
                if (NfcDevices[i].State == NfpDeviceState.SearchingForTag)
                {
                    nfcDeviceId = i;

                    return true;
                }
            }

            return false;
        }

        public static bool HasSkylander(out int nfcDeviceId)
        {
            nfcDeviceId = 0;

            for (int i = 0; i < NfcDevices.Count; i++)
            {
                if (NfcDevices[i].State == NfpDeviceState.TagFound)
                {
                    nfcDeviceId = i;

                    return true;
                }
            }

            return false;
        }

        public static void RemoveSkylander()
        {
            for (int i = 0; i < NfcDevices.Count; i++)
            {
                if (NfcDevices[i].State == NfpDeviceState.TagFound)
                {
                    NfcDevices[i].State = NfpDeviceState.Initialized;
                    NfcDevices[i].SignalDeactivate();
                    Thread.Sleep(100); // NOTE: Simulate skylander scanning delay.
                }
            }
        }

        public void Dispose()
        {
            foreach (NfcDevice device in NfcDevices)
            {
                Os.DestroySystemEvent(ref device.ActivateEvent);
                Os.DestroySystemEvent(ref device.DeactivateEvent);
            }
        }
    }
}
