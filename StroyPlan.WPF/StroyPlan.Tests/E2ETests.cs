using Xunit;
using FlaUI.Core;
using FlaUI.UIA3;
using FlaUI.Core.AutomationElements;
using System.Diagnostics;
using System.Threading;

namespace StroyPlan.Tests
{
    public class E2ETests
    {
        [Fact]
        public void AppLaunchesAndCanClickAddTask()
        {
           
            string appPath = @"C:\Users\MyPC\Documents\GitHub\TeoRiYa_PrOg\StroyPlan.WPF\StroyPlan.WPF\bin\Debug\net8.0-windows\StroyPlan.WPF.exe";

            var app = Application.Launch(appPath);
            using var automation = new UIA3Automation();
            var window = app.GetMainWindow(automation);

            // Проверяем, что окно открылось
            Assert.NotNull(window);
            Assert.Contains("СтройПлан", window.Title); // Ищем название окна

            // 2. Ищем кнопку по AutomationId и кликаем
            var addTaskBtn = window.FindFirstDescendant(cf => cf.ByAutomationId("AddTaskButton")).AsButton();
            Assert.NotNull(addTaskBtn);
            addTaskBtn.Click();

            // 3. Ждем немного и закрываем приложение
            Thread.Sleep(1000);
            app.Close();
        }
    }
}