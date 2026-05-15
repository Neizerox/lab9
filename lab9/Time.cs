using System;

namespace lab9
{
    internal class Time
    {
        byte _hours;
        byte _minutes;

        public Time(byte hours, byte minutes)
        {
            Hours = hours;
            Minutes = minutes;
        }

        public byte Hours
        {
            get
            {
                return _hours;
            }
            set
            {
                if (value < 24)
                {
                    _hours = value;
                }
            }
        }

        public byte Minutes
        {
            get
            {
                return _minutes;
            }
            set
            {
                if (value < 60)
                {
                    _minutes = value;
                }
            }
        }

        // Операция вычитания (из задания 2)
        public static Time operator -(Time t1, Time t2)
        {
            int totalmin_1 = t1._hours * 60 + t1._minutes;
            int totalmin_2 = t2._hours * 60 + t2._minutes;
            int res = totalmin_1 - totalmin_2;
            if (res < 0)
            {
                res += 1440;
            }
            byte hours = (byte)(res / 60);
            byte minutes = (byte)(res % 60);
            return new Time(hours, minutes);
        }

        // Унарные операции ++ и -- (задание 3)
        public static Time operator ++(Time t1)
        {
            int totalmin = t1._hours * 60 + t1._minutes + 1;
            if (totalmin >= 1440)
            {
                totalmin = 0;
            }
            t1._hours = (byte)(totalmin / 60);
            t1._minutes = (byte)(totalmin % 60);
            return t1;
        }

        public static Time operator --(Time t1)
        {
            int totalmin = t1._hours * 60 + t1._minutes - 1;
            if (totalmin < 0)
            {
                totalmin = 1439;
            }
            t1._hours = (byte)(totalmin / 60);
            t1._minutes = (byte)(totalmin % 60);
            return t1;
        }

        // Операции приведения типа
        public static implicit operator int(Time t1)
        {
            return t1._hours * 60 + t1._minutes;
        }

        public static explicit operator bool(Time t1)
        {
            return !(t1._hours == 0 && t1._minutes == 0);
        }

        // Бинарные операции сравнения
        public static bool operator <(Time t1, Time t2)
        {
            int totalmin1 = t1._hours * 60 + t1._minutes;
            int totalmin2 = t2._hours * 60 + t2._minutes;
            return totalmin1 < totalmin2;
        }

        public static bool operator >(Time t1, Time t2)
        {
            int totalmin1 = t1._hours * 60 + t1._minutes;
            int totalmin2 = t2._hours * 60 + t2._minutes;
            return totalmin1 > totalmin2;
        }

        public override string ToString()
        {
            return $"{_hours:D2}:{_minutes:D2}";
        }
    }
}