using System;
using System.Globalization;

public static class DateTimeController
{
    private const string DATE_FORMAT = "yyyyMMdd";
    
    public static DateTime ToDateTime(int date)
    {
        return DateTime.ParseExact(date.ToString(), DATE_FORMAT, CultureInfo.InvariantCulture);
    }

    public static int ToDateInt(DateTime date)
    {
        return int.Parse(date.ToString(DATE_FORMAT));
    }

    public static int AddDays(int date, int days)
    {
        return ToDateInt(ToDateTime(date).AddDays(days));
    }
}