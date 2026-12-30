using System;
using JuraganBaju.Data;

namespace JuraganBaju.Core
{
    /// <summary>Which part of a Ruko day is running (v1.1 design, "Jam di dalam game").</summary>
    public enum DayPhase { Prep, Open, Closed }

    /// <summary>
    /// The in-game clock of one day: 07.00 to 09.00 is preparation, 09.00 to 21.00 the store is open.
    /// It only moves when Tick is called, so it pauses by itself when the app loses focus.
    /// </summary>
    public sealed class DayClock
    {
        private readonly double _prepSeconds;
        private readonly double _openSeconds;
        private double _elapsed;
        private double _speedFactor = 1d;

        public DayClock(double prepSeconds, double openSeconds)
        {
            if (prepSeconds <= 0d) throw new ArgumentOutOfRangeException(nameof(prepSeconds));
            if (openSeconds <= 0d) throw new ArgumentOutOfRangeException(nameof(openSeconds));
            _prepSeconds = prepSeconds;
            _openSeconds = openSeconds;
        }

        /// <summary>1 (normal) or 2 (fast). Any other value snaps to the nearer of the two.</summary>
        public double SpeedFactor
        {
            get { return _speedFactor; }
            set { _speedFactor = value >= 1.5d ? 2d : 1d; }
        }

        /// <summary>
        /// The game minute while the store is open, from the seconds the doors have been open: 540 (09.00) at the start,
        /// 1260 (21.00) once openSeconds have passed, rounded down to a whole stepMinutes (1 = every minute). Pure, for the HUD.
        /// </summary>
        public static int OpenMinuteAt(double openElapsedSeconds, double openSeconds, int stepMinutes)
        {
            if (openSeconds <= 0d) throw new ArgumentOutOfRangeException(nameof(openSeconds));
            int step = stepMinutes < 1 ? 1 : stepMinutes;
            double share = Math.Max(0d, Math.Min(1d, openElapsedSeconds / openSeconds));
            int minutesOpen = (int)(share * (GameBalance.DayCloseMinute - GameBalance.DayOpenMinute));
            return GameBalance.DayOpenMinute + minutesOpen / step * step;
        }

        public void Tick(double deltaSeconds)
        {
            if (deltaSeconds <= 0d) return;
            _elapsed = Math.Min(_prepSeconds + _openSeconds, _elapsed + deltaSeconds * _speedFactor);
        }

        public DayPhase Phase
        {
            get
            {
                if (_elapsed < _prepSeconds) return DayPhase.Prep;
                return _elapsed < _prepSeconds + _openSeconds ? DayPhase.Open : DayPhase.Closed;
            }
        }

        /// <summary>Minutes since 00.00 of the game day: 420 at the start, 540 at opening, 1260 at closing.</summary>
        public int GameMinuteOfDay
        {
            get
            {
                if (_elapsed < _prepSeconds)
                {
                    return GameBalance.DayStartMinute
                        + (int)(_elapsed / _prepSeconds * (GameBalance.DayOpenMinute - GameBalance.DayStartMinute));
                }
                return GameBalance.DayOpenMinute
                    + (int)((_elapsed - _prepSeconds) / _openSeconds * (GameBalance.DayCloseMinute - GameBalance.DayOpenMinute));
            }
        }
    }
}
