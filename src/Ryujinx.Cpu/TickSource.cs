using ARMeilleure.State;
using System;
using System.Diagnostics;

namespace Ryujinx.Cpu
{
    public static class TickSource
    {
        public const long RealityTickScalar = 100;

        /// <summary>
        /// Counter frequency in Hertz.
        /// </summary>
        public const ulong Frequency = 19_200_000;

        public static readonly TickCounter Counter;

        private static readonly Stopwatch _tickCounter;

        private static readonly double _hostTickFreq;

        /// <summary>
        /// Current counter value.
        /// </summary>
        public static ulong Count => (ulong)(ElapsedSeconds * Frequency);
        
        /// <summary>
        /// Clock tick scalar, in percent points (100 = 1.0).
        /// </summary>
        public static long TickScalar { get; set; }

        private static long _acumElapsedTicks;

        private static long _lastElapsedTicks;

        /// <summary>
        /// Time elapsed since the counter was created.
        /// </summary>
        private static long ElapsedTicks
        {
            get
            {
                long elapsedTicks = _tickCounter.ElapsedTicks;

                _acumElapsedTicks += (elapsedTicks - _lastElapsedTicks) * TickScalar / 100;

                _lastElapsedTicks = elapsedTicks;

                return _acumElapsedTicks;
            }
        }

        /// <inheritdoc/>

        public static TimeSpan ElapsedTime => Stopwatch.GetElapsedTime(0, ElapsedTicks);

        /// <inheritdoc/>
        public static double ElapsedSeconds => ElapsedTicks * _hostTickFreq;

        static TickSource()
        {
            Counter = new TickCounter();
            
            TickScalar = RealityTickScalar;
            _hostTickFreq = 1.0 / Stopwatch.Frequency;

            _tickCounter = new Stopwatch();
            _tickCounter.Start();
        }

        /// <summary>
        /// Stops counting.
        /// </summary>
        public static void Suspend()
        {
            _tickCounter.Stop();
        }

        /// <summary>
        /// Resumes counting after a call to <see cref="Suspend"/>.
        /// </summary>
        public static void Resume()
        {
            _tickCounter.Start();
        }

        public class TickCounter : ICounter
        {
            /// <inheritdoc/>
            ulong ICounter.Frequency => TickSource.Frequency;

            /// <inheritdoc/>
            ulong ICounter.Counter => TickSource.Count;
        }
    }
}
