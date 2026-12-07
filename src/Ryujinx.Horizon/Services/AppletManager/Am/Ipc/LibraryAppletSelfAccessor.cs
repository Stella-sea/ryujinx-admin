using Ryujinx.Audio;
using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class LibraryAppletSelfAccessor : ILibraryAppletSelfAccessor
    {
        private readonly AppletStandalone _appletStandalone = new();

        public LibraryAppletSelfAccessor(ulong pid)
        {
            ulong programId = Device.Current.System.GetProcessByPid(pid).TitleId;

            if (programId == 0x0100000000001009)
            {
                // Create MiiEdit data.
                _appletStandalone = new AppletStandalone()
                {
                    AppletId = AppletId.LibraryAppletMiiEdit,
                    LibraryAppletMode = LibraryAppletMode.AllForeground,
                };

                byte[] miiEditInputData = new byte[0x100];
                miiEditInputData[0] = 0x03; // Hardcoded unknown value.

                _appletStandalone.InputData.Enqueue(miiEditInputData);
            }
            else
            {
                throw new NotImplementedException($"{programId} applet is not implemented.");
            }
        }

        [CmifCommand(0)]
        // PopInData() -> object<nn::am::service::IStorage>
        public AmResult PopInData(out IStorage storage)
        {
            storage = null;
            
            byte[] appletData = _appletStandalone.InputData.Dequeue();

            if (appletData.Length == 0)
            {
                return AmResult.NotAvailable;
            }

            storage = new Storage(appletData);

            return AmResult.Success;
        }
        
        [CmifCommand(1)]
        // PushOutData(object<nn::am::service::IStorage>)
        public AmResult PushOutData(IStorage storage)
        {
            if (storage == null || storage.Data.Length == 0) // is this necessary?
            {
                return AmResult.NullObject;
            }
    
            _appletStandalone.InputData.Enqueue(storage.Data);

            return AmResult.Success;
        }
        
        [CmifCommand(10)]
        // ExitProcessAndReturn -> nn::am::service::LibraryAppletInfo
        public ResultCode ExitProcessAndReturn()
        {
            // Exits the LibraryApplet and returns to running the title which launched this LibraryApplet (qlaunch for example).
            // On success, official sw will enter an infinite loop with sleep-thread value 86400000000000.
            // Since we don't currently support qlaunch, it's fine to stub it.
            
            Logger.Stub?.PrintStub(LogClass.Service);
            return ResultCode.Success;
        }


        [CmifCommand(11)]
        // GetLibraryAppletInfo() -> nn::am::service::LibraryAppletInfo
        public ResultCode GetLibraryAppletInfo(out LibraryAppletInfo libraryAppletInfo)
        {
            libraryAppletInfo = new LibraryAppletInfo
            {
                AppletId = _appletStandalone.AppletId,
                LibraryAppletMode = _appletStandalone.LibraryAppletMode,
            };

            return ResultCode.Success;
        }

        [CmifCommand(14)]
        // GetCallerAppletIdentityInfo() -> nn::am::service::AppletIdentityInfo
        public ResultCode GetCallerAppletIdentityInfo(out AppletIdentifyInfo appletIdentifyInfo)
        {
             appletIdentifyInfo = new AppletIdentifyInfo
            {
                AppletId = AppletId.SystemAppletMenu,
                // 0x4 padding
                TitleId = 0x0100000000001000, // qlaunch systemAppletMenu title ID
            };

            return ResultCode.Success;
        }
    }
}
