using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.OsTypes;

namespace Ryujinx.Horizon.Sdk.Bluetooth
{
    static class BluetoothEventManager
    {
        public static SystemEventType InitializeBleDebugEvent;
        public static int InitializeBleDebugEventHandle;

        public static SystemEventType UnknownBleDebugEvent;
        public static int UnknownBleDebugEventHandle;

        public static SystemEventType RegisterBleDebugEvent;
        public static int RegisterBleDebugEventHandle;

        public static SystemEventType InitializeBleEvent;
        public static int InitializeBleEventHandle;

        public static SystemEventType UnknownBleEvent;
        public static int UnknownBleEventHandle;

        public static SystemEventType RegisterBleEvent;
        public static int RegisterBleEventHandle;

        public static void Init()
        {
            if (InitializeBleEventHandle == 0)
            {
                Os.CreateSystemEvent(out InitializeBleEvent, EventClearMode.AutoClear, interProcess: true).AbortOnFailure();

                InitializeBleEventHandle = Os.GetReadableHandleOfSystemEvent(ref InitializeBleEvent);
            }

            if (UnknownBleEventHandle == 0)
            {
                Os.CreateSystemEvent(out UnknownBleEvent, EventClearMode.AutoClear, interProcess: true).AbortOnFailure();

                UnknownBleEventHandle = Os.GetReadableHandleOfSystemEvent(ref UnknownBleEvent);
            }

            if (RegisterBleEventHandle == 0)
            {
                Os.CreateSystemEvent(out RegisterBleEvent, EventClearMode.AutoClear, interProcess: true).AbortOnFailure();

                RegisterBleEventHandle = Os.GetReadableHandleOfSystemEvent(ref RegisterBleEvent);
            }
        }
        
        public static void InitDebug()
        {
            if (InitializeBleDebugEventHandle == 0)
            {
                Os.CreateSystemEvent(out InitializeBleDebugEvent, EventClearMode.AutoClear, interProcess: true).AbortOnFailure();

                InitializeBleDebugEventHandle = Os.GetReadableHandleOfSystemEvent(ref InitializeBleDebugEvent);
            }

            if (UnknownBleDebugEventHandle == 0)
            {
                Os.CreateSystemEvent(out UnknownBleDebugEvent, EventClearMode.AutoClear, interProcess: true).AbortOnFailure();

                UnknownBleDebugEventHandle = Os.GetReadableHandleOfSystemEvent(ref UnknownBleDebugEvent);
            }

            if (RegisterBleDebugEventHandle == 0)
            {
                Os.CreateSystemEvent(out RegisterBleDebugEvent, EventClearMode.AutoClear, interProcess: true).AbortOnFailure();

                RegisterBleDebugEventHandle = Os.GetReadableHandleOfSystemEvent(ref RegisterBleDebugEvent);
            }
        }

        public static void Dispose()
        {
            if (InitializeBleEventHandle != 0)
            {
                Os.DestroySystemEvent(ref InitializeBleEvent);
                InitializeBleEventHandle = 0;
            }

            if (UnknownBleEventHandle != 0)
            {
                Os.DestroySystemEvent(ref UnknownBleEvent);
                UnknownBleEventHandle = 0;
            }

            if (RegisterBleEventHandle != 0)
            {
                Os.DestroySystemEvent(ref RegisterBleEvent);
                RegisterBleEventHandle = 0;
            }
            
            if (InitializeBleDebugEventHandle != 0)
            {
                Os.DestroySystemEvent(ref InitializeBleDebugEvent);
                InitializeBleDebugEventHandle = 0;
            }

            if (UnknownBleDebugEventHandle != 0)
            {
                Os.DestroySystemEvent(ref UnknownBleDebugEvent);
                UnknownBleDebugEventHandle = 0;
            }

            if (RegisterBleDebugEventHandle != 0)
            {
                Os.DestroySystemEvent(ref RegisterBleDebugEvent);
                RegisterBleDebugEventHandle = 0;
            }
        }
    }
}
