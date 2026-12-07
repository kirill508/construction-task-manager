using Xunit;
using System;
using StroyPlan.Core.Models;
using StroyPlan.WPF.Converters;
using System.Globalization;

using TaskModel = StroyPlan.Core.Models.Task;
using TaskStatusModel = StroyPlan.Core.Models.TaskStatus;
namespace StroyPlan.Tests
{
    public class UnitTests
    {
        [Theory]
        [InlineData("Купить бетон", true)]
        [InlineData("", false)] 
        [InlineData("   ", false)] 
        [InlineData(null, false)] 
        public void Task_IsValid_ReturnsCorrectResult(string title, bool expectedIsValid)
        {
            var task = new TaskModel { Title = title };
            var isValid = task.IsValid;

            Assert.Equal(expectedIsValid, isValid);
        }

        [Fact]
        public void Task_IsOverdue_ReturnsTrueForYesterday()
        {
            var task = new TaskModel
            {
                EndDate = DateTime.Today.AddDays(-1),
                Status = TaskStatusModel.New
            };
            Assert.True(task.IsOverdue);
        }

        [Fact]
        public void Task_IsOverdue_ReturnsFalseForToday()
        {
            var task = new TaskModel
            {
                EndDate = DateTime.Today,
                Status = TaskStatusModel.New
            };
            Assert.False(task.IsOverdue);
        }

        [Fact]
        public void Task_IsOverdue_ReturnsFalseIfCompleted()
        {
            var task = new TaskModel
            {
                EndDate = DateTime.Today.AddDays(-5),
                Status = TaskStatusModel.Completed 
            };
            Assert.False(task.IsOverdue);
        }

        [Theory]
        [InlineData(Priority.High, "Высокий")]
        [InlineData(Priority.Medium, "Средний")]
        [InlineData(Priority.Low, "Низкий")]
        public void PriorityConverter_ConvertsCorrectly(Priority priority, string expectedText)
        {
            var converter = new PriorityConverter();
            var result = converter.Convert(priority, typeof(string), null, CultureInfo.InvariantCulture);
            Assert.Equal(expectedText, result);
        }

        [Theory]
        [InlineData(BuildStage.Preparation, "Подготовка")]
        [InlineData(BuildStage.Foundation, "Фундамент")]
        [InlineData(BuildStage.Engineering, "Инженерия")]
        public void StageConverter_ConvertsCorrectly(BuildStage stage, string expectedText)
        {
            var converter = new StageConverter();
            var result = converter.Convert(stage, typeof(string), null, CultureInfo.InvariantCulture);
            Assert.Equal(expectedText, result);
        }
    }
}