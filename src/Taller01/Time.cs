using System;
using System.Globalization;

namespace Taller01
{
    public class Time
    {
        //Fields 
        private int _hour;
        private int _millisecond;
        private int _minute;
        private int _second;

        //Properties 
        public int Hour
        {
            get => _hour;
            set
            {
                if (!ValidHour(value)) throw new Exception($"The hour: {value}, is not valid.");
                _hour = value;
            }
        }

        public int Millisecond
        {
            get => _millisecond;
            set
            {
                if (!ValidMillisecond(value)) throw new Exception($"The millisecond: {value}, is not valid.");
                _millisecond = value;
            }
        }

        public int Minute
        {
            get => _minute;
            set
            {
                if (!ValidMinute(value)) throw new Exception($"The minute: {value}, is not valid.");
                _minute = value;
            }
        }

        public int Second
        {
            get => _second;
            set
            {
                if (!ValidSecond(value)) throw new Exception($"The second: {value}, is not valid.");
                _second = value;
            }
        }

        //Methods

        
        public Time Add(Time other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            const int MILLIS_PER_DAY = 24 * 60 * 60 * 1000;

            int total = (ToMilliseconds() + other.ToMilliseconds()) % MILLIS_PER_DAY;

            int h  =  total / 3_600_000; total %= 3_600_000;
            int m  =  total /    60_000; total %=    60_000;
            int s  =  total /     1_000;
            int ms =  total %     1_000;

            return new Time(h, m, s, ms);
        }

        
        public bool IsOtherDay(Time other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            const int MILLIS_PER_DAY = 24 * 60 * 60 * 1000;
            return ToMilliseconds() + other.ToMilliseconds() >= MILLIS_PER_DAY;
        }

        // Constructors
        public Time() : this(0, 0, 0, 0) { }
        public Time(int hour) : this(hour, 0, 0, 0) { }
        public Time(int hour, int minute) : this(hour, minute, 0, 0) { }
        public Time(int hour, int minute, int second) : this(hour, minute, second, 0) { }
        public Time(int hour, int minute, int second, int millisecond)
        {
            
            Hour        = hour;
            Minute      = minute;
            Second      = second;
            Millisecond = millisecond;
        }

       
        public int ToMilliseconds()
            => (((_hour * 60) + _minute) * 60 + _second) * 1000 + _millisecond;

        
        public int ToMinutes()
            => (_hour * 60) + _minute;

       
        public int ToSeconds()
            => ((_hour * 60) + _minute) * 60 + _second;

        
        public override string ToString()
        {
            var dt = new DateTime(1, 1, 1, _hour, _minute, _second, _millisecond);
            return dt.ToString("hh':'mm':'ss'.'fff tt", CultureInfo.InvariantCulture);
        }

       
        public static bool ValidHour(int h) => h >= 0 && h <= 23;

       
        public static bool ValidMillisecond(int ms) => ms >= 0 && ms <= 999;

        
        public static bool ValidMinute(int m) => m >= 0 && m <= 59;

       
        public static bool ValidSecond(int s) => s >= 0 && s <= 59;
    }
}