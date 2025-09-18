using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Data.Extensions;
using ToDoDatabase.Data.Models.ToDoTask;
using ToDoDatabase.Data.Repositories;

namespace TestProject1
{
    public class ToDoTaskExtensionsTests
    {
        [Fact]
        public void GetNextPlannedDate_RepeatTypeDaily_ReturnsDatePlusInterval()
        {
            // Arrange
            var today = DateOnly.FromDateTime(DateTime.Today);
            var task = new ToDoTask
            {
                RepeatType = RepeatType.Daily,
                RepeatInterval = 2,
                PlannedDate = today
            };

            // Act
            var result = task.GetNextPlannedDate();

            // Assert
            Assert.Equal(today.AddDays(2), result);
        }

        [Fact]
        public void GetNextPlannedDate_RepeatTypeWeekly_WithValidDays_ReturnsCorrectNextDay()
        {
            // Arrange
            var monday = DateOnly.FromDateTime(DateTime.Today).AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday);
            var task = new ToDoTask
            {
                RepeatType = RepeatType.Weekly,
                RepeatInterval = 1,
                PlannedDate = monday,
                RepeatDays = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday }
            };

            // Act
            var result = task.GetNextPlannedDate();

            // Assert
            Assert.Equal(monday.AddDays(2), result); // Wednesday
        }

        [Fact]
        public void GetNextPlannedDate_RepeatTypeWeekly_NoFutureDaysThisWeek_ReturnsNextWeek()
        {
            // Arrange
            var friday = DateOnly.FromDateTime(DateTime.Today).AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Friday);
            var task = new ToDoTask
            {
                RepeatType = RepeatType.Weekly,
                RepeatInterval = 1,
                PlannedDate = friday,
                RepeatDays = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday }
            };

            // Act
            var result = task.GetNextPlannedDate();

            // Assert
            Assert.Equal(friday.AddDays(3), result); // Next Monday (Friday + 3 days)
        }

        [Fact]
        public void GetNextPlannedDate_RepeatTypeWeekly_ReturnsAllDaysFromRepeat()
        {
            // Arrange
            var monday = DateOnly.FromDateTime(DateTime.Today).AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday);
            var task = new ToDoTask
            {
                RepeatType = RepeatType.Weekly,
                RepeatInterval = 1,
                PlannedDate = monday,
                RepeatDays = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Saturday }
            };

            // Act & Assert
            var nextDate = monday.AddDays(2);
            var nextPlanedDate = task.GetNextPlannedDate();
            Assert.Equal(nextDate, nextPlanedDate); // Wednesday

            task.PlannedDate = nextDate;
            nextDate = nextDate.AddDays(3);
            nextPlanedDate = task.GetNextPlannedDate();
            Assert.Equal(nextDate, nextPlanedDate); // Saturday

            task.PlannedDate = nextDate;
            nextDate = nextDate.AddDays(2);
            nextPlanedDate = task.GetNextPlannedDate();
            Assert.Equal(nextDate, nextPlanedDate); // Monday (next week)
        }

        [Fact]
        public void GetNextPlannedDate_RepeatTypeMonthly_ReturnsDatePlusMonths()
        {
            // Arrange
            var date = new DateOnly(2025, 1, 15);
            var task = new ToDoTask
            {
                RepeatType = RepeatType.Monthly,
                RepeatInterval = 1,
                PlannedDate = date
            };

            // Act
            var result = task.GetNextPlannedDate();

            // Assert
            Assert.Equal(new DateOnly(2025, 2, 15), result);
        }

        [Fact]
        public void GetNextPlannedDate_RepeatTypeMonthly_EndOfMonth_HandlesCorrectly()
        {
            // Arrange
            var jan31 = new DateOnly(2024, 1, 31);
            var task = new ToDoTask
            {
                RepeatType = RepeatType.Monthly,
                RepeatInterval = 1,
                PlannedDate = jan31
            };

            // Act
            var result = task.GetNextPlannedDate();

            // Assert
            Assert.Equal(new DateOnly(2024, 2, 29), result); // 2024 is leap year
        }

        [Fact]
        public void GetNextPlannedDate_RepeatTypeYearly_ReturnsDatePlusYears()
        {
            // Arrange
            var date = new DateOnly(2025, 1, 15);
            var task = new ToDoTask
            {
                RepeatType = RepeatType.Yearly,
                RepeatInterval = 1,
                PlannedDate = date
            };

            // Act
            var result = task.GetNextPlannedDate();

            // Assert
            Assert.Equal(new DateOnly(2026, 1, 15), result);
        }
    }
}
