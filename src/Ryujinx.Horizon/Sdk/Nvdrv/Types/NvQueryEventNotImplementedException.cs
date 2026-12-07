using Ryujinx.Horizon.Sdk.Nvdrv.Impl;
using System;
using System.Text;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Types
{
    class NvQueryEventNotImplementedException : Exception
    {
        public NvDeviceFile DeviceFile { get; }
        public uint EventId { get; }

        public NvQueryEventNotImplementedException(NvDeviceFile deviceFile, uint eventId)
            : this(deviceFile, eventId, "This query event is not implemented.")
        { }

        public NvQueryEventNotImplementedException(NvDeviceFile deviceFile, uint eventId, string message)
            : base(message)
        {
            DeviceFile = deviceFile;
            EventId = eventId;
        }

        public override string Message
        {
            get
            {
                return base.Message +
                    Environment.NewLine +
                    Environment.NewLine +
                    BuildMessage();
            }
        }

        private string BuildMessage()
        {
            StringBuilder sb = new();

            sb.AppendLine($"Device File: {DeviceFile.GetType().Name}");
            sb.AppendLine();

            sb.AppendLine($"Event ID: (0x{EventId:x8})");

            sb.AppendLine("Guest Stack Trace:");
            sb.AppendLine(Horizon.CurrentThread.GetGuestStackTrace());

            return sb.ToString();
        }
    }
}
