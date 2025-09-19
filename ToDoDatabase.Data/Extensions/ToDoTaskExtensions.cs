using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Models.ToDoTaskModel;

namespace ToDoDatabase.Data.Extensions
{
    public static class ToDoTaskExtensions
    {
        public static DateOnly? GetNextPlannedDate(this ToDoTask toDoTask)
        {
            var interval = toDoTask.RepeatInterval;
            var currentPlannedDate = (DateOnly)toDoTask.PlannedDate;

            switch (toDoTask.RepeatType.Value)
            {
                case RepeatType.Daily:
                    return currentPlannedDate.AddDays((int)interval);

                case RepeatType.Weekly:
                    foreach (var day in toDoTask.RepeatDays)
                    {
                        if ((int)day > (int)currentPlannedDate.DayOfWeek)
                        {
                            int diff = ((int)day - (int)currentPlannedDate.DayOfWeek + 7) % 7;
                            if (diff > 0)
                                return currentPlannedDate.AddDays(diff);
                        }
                    }
                    var first = toDoTask.RepeatDays[0];
                    int diffToFirst = ((int)first - (int)currentPlannedDate.DayOfWeek + 7) % 7;
                    return currentPlannedDate.AddDays(diffToFirst + 7 * ((int)interval - 1));


                case RepeatType.Monthly:
                    return currentPlannedDate.AddMonths((int)interval);

                case RepeatType.Yearly:
                    return currentPlannedDate.AddYears((int)interval);

                default:
                    return null;
            }
        }
    }
}
