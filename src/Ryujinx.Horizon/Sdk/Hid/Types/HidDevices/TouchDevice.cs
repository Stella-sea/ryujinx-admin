using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Common;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.TouchScreen;
using Ryujinx.Horizon.Services.Hid;
using System;

namespace Ryujinx.Horizon.Sdk.Hid.Types.HidDevices
{
    public class TouchDevice : BaseDevice
    {
        public TouchDevice(bool active) : base(active) { }

        public void Update(params ReadOnlySpan<TouchPoint> points)
        {
            ref RingLifo<TouchScreenState> lifo = ref HidService.HidImpl.SharedMemory.TouchScreen;

            ref TouchScreenState previousEntry = ref lifo.GetCurrentEntryRef();

            TouchScreenState newState = new()
            {
                SamplingNumber = previousEntry.SamplingNumber + 1,
            };

            if (Active)
            {
                newState.TouchesCount = points.Length;

                Span<TouchState> touchesSpan = newState.Touches.AsSpan();
                
                int pointsLength = Math.Min(points.Length, touchesSpan.Length);

                for (int i = 0; i < pointsLength; ++i)
                {
                    TouchPoint pi = points[i];
                    touchesSpan[i] = new TouchState
                    {
                        DeltaTime = newState.SamplingNumber,
                        Attribute = pi.Attribute,
                        X = pi.X,
                        Y = pi.Y,
                        FingerId = (uint)i,
                        DiameterX = pi.DiameterX,
                        DiameterY = pi.DiameterY,
                        RotationAngle = pi.Angle,
                    };
                }
            }

            lifo.Write(ref newState);
        }
    }
}
