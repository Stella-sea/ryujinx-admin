using Ryujinx.Common;
using Ryujinx.Common.Configuration.Hid;
using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Exceptions;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Sdk.Hid.Types;
using Ryujinx.Horizon.Sdk.Hid.Types.HidDevices;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Common;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.DebugMouse;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.DebugPad;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Keyboard;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Mouse;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Npad;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.TouchScreen;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NpadStyleTag = Ryujinx.Horizon.Sdk.Hid.Types.Npad.NpadStyleTag;
using PlayerIndex = Ryujinx.Horizon.Sdk.Hid.Types.Npad.PlayerIndex;

namespace Ryujinx.Horizon.Services.Hid.Hid
{
    public class HidImpl : IDisposable
    {
        public SharedMemoryStorage HidStorage { get; private set; }

        public ref SharedMemory SharedMemory => ref HidStorage.GetRef<SharedMemory>(0);
        public KSharedMemory HidSharedMem { get; private set; }

        public const int SharedMemEntryCount = 17;

        public DebugPadDevice DebugPad;
        public TouchDevice Touchscreen;
        public MouseDevice Mouse;
        public DebugMouseDevice DebugMouse;
        public KeyboardDevice Keyboard;
        public NpadDevices Npads;

        private static void CheckTypeSizeOrThrow<T>(int expectedSize)
        {
            if (Unsafe.SizeOf<T>() != expectedSize)
            {
                throw new InvalidStructLayoutException<T>(expectedSize);
            }
        }

        static HidImpl()
        {
            CheckTypeSizeOrThrow<RingLifo<DebugPadState>>(0x2c8);
            CheckTypeSizeOrThrow<RingLifo<TouchScreenState>>(0x2C38);
            CheckTypeSizeOrThrow<RingLifo<MouseState>>(0x350);
            CheckTypeSizeOrThrow<RingLifo<DebugMouseState>>(0x350);
            CheckTypeSizeOrThrow<RingLifo<KeyboardState>>(0x3D8);
            CheckTypeSizeOrThrow<Array10<NpadState>>(0x32000);
            CheckTypeSizeOrThrow<SharedMemory>(HidService.HidSize);
        }

        internal HidImpl(ulong pa)
        {
            KPageList hidPageList = new();
            hidPageList.AddRange(pa, HidService.HidSize / KPageTableBase.PageSize);
            
            HidStorage = new SharedMemoryStorage(hidPageList);

            SharedMemory = SharedMemory.Create();

            HidSharedMem = new KSharedMemory(HidStorage, 0, 0, KMemoryPermission.Read);

            InitDevices();
        }

        private void InitDevices()
        {
            DebugPad = new DebugPadDevice(true);
            Touchscreen = new TouchDevice(true);
            Mouse = new MouseDevice(false);
            DebugMouse = new DebugMouseDevice(false);
            Keyboard = new KeyboardDevice(false);
            Npads = new NpadDevices(true);
        }

        public void RefreshInputConfig(List<InputConfig> inputConfig)
        {
            ControllerConfig[] npadConfig = new ControllerConfig[inputConfig.Count];

            for (int i = 0; i < npadConfig.Length; ++i)
            {
                npadConfig[i].Player = (PlayerIndex)inputConfig[i].PlayerIndex;
                npadConfig[i].Type = (NpadStyleTag)inputConfig[i].ControllerType;
            }

            HidService.HidImpl.Npads.Configure(npadConfig);
        }

        public ControllerKeys UpdateStickButtons(AnalogStickState leftStick, AnalogStickState rightStick)
        {
            const int StickButtonThreshold = short.MaxValue / 2;
            ControllerKeys result = 0;

#pragma warning disable IDE0055 // Disable formatting
            result |= (leftStick.X < -StickButtonThreshold) ? ControllerKeys.LStickLeft  : result;
            result |= (leftStick.X > StickButtonThreshold)  ? ControllerKeys.LStickRight : result;
            result |= (leftStick.Y < -StickButtonThreshold) ? ControllerKeys.LStickDown  : result;
            result |= (leftStick.Y > StickButtonThreshold)  ? ControllerKeys.LStickUp    : result;

            result |= (rightStick.X < -StickButtonThreshold) ? ControllerKeys.RStickLeft  : result;
            result |= (rightStick.X > StickButtonThreshold)  ? ControllerKeys.RStickRight : result;
            result |= (rightStick.Y < -StickButtonThreshold) ? ControllerKeys.RStickDown  : result;
            result |= (rightStick.Y > StickButtonThreshold)  ? ControllerKeys.RStickUp    : result;
#pragma warning restore IDE0055

            return result;
        }

        internal ulong GetTimestampTicks()
        {
            return (ulong)PerformanceCounter.ElapsedMilliseconds * 19200;
        }

        public void Dispose()
        {
            Npads.Dispose();
        }
    }
}
