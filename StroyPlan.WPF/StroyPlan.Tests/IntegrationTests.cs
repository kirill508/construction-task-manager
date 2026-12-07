using Xunit;
using System.IO;
using StroyPlan.Data.Services;
using StroyPlan.Core.Models;

using TaskModel = StroyPlan.Core.Models.Task;

namespace StroyPlan.Tests
{
    public class IntegrationTests
    {
        [Fact]
        public void Repository_SavesAndLoadsDataCorrectly()
        {
            string testFilePath = "test_project.json";
            var storage = new JsonStorageService();
            var repo = new ProjectRepository(storage);

            var testData = new AppData();
            testData.Objects.Add(new ConstructionObject { Name = "Тестовый объект" });
            testData.Tasks.Add(new TaskModel { Title = "Тестовая задача", Status = StroyPlan.Core.Models.TaskStatus.InProgress });

            repo.SaveToFile(testFilePath, testData);

            Assert.True(File.Exists(testFilePath));

            var loadedData = repo.LoadFromFile(testFilePath);

            Assert.NotNull(loadedData);
            Assert.Single(loadedData.Objects);
            Assert.Single(loadedData.Tasks);
            Assert.Equal("Тестовая задача", loadedData.Tasks[0].Title);

            File.Delete(testFilePath);
        }
    }
}