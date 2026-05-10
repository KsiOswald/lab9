internal class Time
{
    private byte _hours;
    private byte _minutes;

    public Time()
    {
        Hours = 0;
        Minutes = 0;
    }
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
                this._hours = value;
            }
            else
            {
                this._hours = 0;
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
                this._minutes = value;
            }
            else
            {
                this._minutes = 0;
            }
        }
    }

    public static Time operator +(Time t, uint addMin)
    {
        uint totalMinutes = (uint)(t.Hours * 60 + t.Minutes + addMin) % 1440;
        uint newMinutes = totalMinutes % 60;
        uint newHours = (totalMinutes / 60);
        return new Time((byte)newHours, (byte)newMinutes);
    }

    public static Time operator +(uint addMin, Time t)
    {
        return t + addMin;
    }

    public static Time operator -(Time t, uint subMin)
    {
        uint totalMinutes = (uint)(t.Hours * 60 + t.Minutes);
        if (totalMinutes >= subMin)
        {
            uint newMinutes = (totalMinutes - subMin) % 60;
            uint newHours = ((totalMinutes - subMin) / 60);
            return new Time((byte)newHours, (byte)newMinutes);
        }
        else
        {
            totalMinutes = (1440 + totalMinutes - subMin % 1440)%1440;
            uint newHours = totalMinutes / 60;
            uint newMinutes = totalMinutes % 60;
            return new Time((byte)newHours, (byte)newMinutes);
        }
    }

    public static Time operator -(uint subMin, Time t)
    {
        return t - subMin;
    }

    public static Time operator ++(Time t)
    {
        return t + 1;
    }

    public static Time operator --(Time t)
    {
        return t - 1;
    }

    public static explicit operator byte(Time t)
    {
        return t.Hours;
    }

    public static implicit operator bool(Time t)
    {
        return t.Hours != 0 && t.Minutes != 0;
    }

    public override string ToString()
    {
        return $"{Hours:D2}:{Minutes:D2}";
    }
}