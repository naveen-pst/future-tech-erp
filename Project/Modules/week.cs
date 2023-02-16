using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Windows.Forms;
using System.Globalization;

namespace eTrans.Modules
{
    public class Week
    {
        public DateTime Start { get; set; }                                 // Start date of the week
        public DateTime End { get; set; }                                   // End date of the week
        public int Number { get; set; }                                     // Number of week
        public int Days { get { return End.Subtract(Start).Days + 1; } }    // How many days does the week have
        public bool IsOdd { get { return Days < 7; } }                   // A week is odd if it has less than 7 days
        public int Year { get { return Start.Year; } }                      // Which year does this week belong to

        public Week(DateTime start, DateTime end, int weekNumber)
        {
            this.Start = new DateTime(start.Year, start.Month, start.Day);
            this.End = new DateTime(end.Year, end.Month, end.Day);
            this.Number = weekNumber;
        }


        public bool Contains(DateTime date)
        {
            DateTime tmp = new DateTime(date.Year, date.Month, date.Day);
            return Start <= tmp && tmp <= End;
        }


        public static List<Week> GetAllWeeks(
            DateTime start,
            DateTime end,
            CalendarWeekRule rule,
            DayOfWeek firstDayOfWeek,
            GregorianCalendarTypes calendarType)
            {
                GregorianCalendar calendar = new GregorianCalendar(calendarType);
                List<Week> result = new List<Week>();
                DateTime currentDate = start;
                // Find start date of current week of year
                int currentWeekNumber = calendar.GetWeekOfYear(currentDate, rule, firstDayOfWeek);
                do
                {
                    currentDate = currentDate.AddDays(-1);
                } while (currentWeekNumber == calendar.GetWeekOfYear(currentDate, rule, firstDayOfWeek));
                currentDate = currentDate.AddDays(1);
                Week currentWeek = null;
                DateTime startDateOfWeek = currentDate;
                int nextWeekNumber = currentWeekNumber;
                while (currentDate < end)
                {
                    currentDate = currentDate.AddDays(1);
                    if (currentWeekNumber != calendar.GetWeekOfYear(currentDate, rule, firstDayOfWeek))
                    {
                        currentWeek = new Week(startDateOfWeek, currentDate.AddDays(-1), currentWeekNumber);
                        result.Add(currentWeek);
                        currentWeekNumber = calendar.GetWeekOfYear(currentDate, rule, firstDayOfWeek);
                        startDateOfWeek = currentDate;
                    }
                }
                // We need to add another week if none are in the result or if we have a startDateOfWeek
                // different from our last result
                if (result.Count == 0 || startDateOfWeek != result.Last().Start)
                {
                    // Now lets seek to the end of the week
                    while (currentWeekNumber == calendar.GetWeekOfYear(currentDate, rule, firstDayOfWeek))
                    {
                        currentDate = currentDate.AddDays(1);
                    }
                    result.Add(new Week(startDateOfWeek, currentDate.AddDays(-1), currentWeekNumber));
                }
                return result;
            }
    }
}
