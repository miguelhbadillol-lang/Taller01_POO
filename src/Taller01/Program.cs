using System;
using System.Collections.Generic;
using System.Globalization;
using Taller01;

class Program
{
    static void Main()
    {
        // Para que los separadores de miles salgan con coma, como en el ejemplo
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        var t1 = new Time();
        var t2 = new Time(14);
        var t3 = new Time(9, 34);
        var t4 = new Time(19, 45, 56);
        var t5 = new Time(23, 3, 45, 678);

        var times = new List<Time> { t1, t2, t3, t4, t5 };

        foreach (Time time in times)
        {
            Console.WriteLine($"Time: {time}");
            Console.WriteLine($"\tMilliseconds : {time.ToMilliseconds(),15:N0}");
            Console.WriteLine($"\tSeconds      : {time.ToSeconds(),15:N0}");
            Console.WriteLine($"\tMinutes      : {time.ToMinutes(),15:N0}");
            Console.WriteLine($"\tAdd          : {time.Add(t3),15}");
            Console.WriteLine($"\tIs Other day : {time.IsOtherDay(t4)}");
            Console.WriteLine();
        }

        // Validación desde el Main (sin excepciones en la clase)
        int h = 45, m = -7, s = 90, ms = -87;
        if (!Time.ValidHour(h))              Console.WriteLine($"The hour: {h}, is not valid.");
        else if (!Time.ValidMinute(m))       Console.WriteLine($"The minute: {m}, is not valid.");
        else if (!Time.ValidSecond(s))       Console.WriteLine($"The second: {s}, is not valid.");
        else if (!Time.ValidMillisecond(ms)) Console.WriteLine($"The millisecond: {ms}, is not valid.");
        else
        {
            var t6 = new Time(h, m, s, ms);
            Console.WriteLine(t6);
        }
    }
}
