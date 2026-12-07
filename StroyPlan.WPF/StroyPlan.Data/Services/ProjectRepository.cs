using System;
using System.Collections.Generic;
using StroyPlan.Core.Models;

using TaskModel = StroyPlan.Core.Models.Task;
using TaskStatusModel = StroyPlan.Core.Models.TaskStatus;

namespace StroyPlan.Data.Services
{
    public class AppData
    {
        public List<ConstructionObject> Objects { get; set; } = new();
        public List<TaskModel> Tasks { get; set; } = new();
        public List<User> Users { get; set; } = new();
    }

    public class ProjectRepository
    {
        private readonly JsonStorageService _storage;
        private readonly string _defaultFilePath = "project.json";

        public ProjectRepository(JsonStorageService storage) => _storage = storage;

        public AppData LoadData() => LoadFromFile(_defaultFilePath) ?? CreateDefaultData();

        public void SaveData(AppData data) => _storage.SaveToFile(_defaultFilePath, data);
        public void SaveToFile(string filePath, AppData data) => _storage.SaveToFile(filePath, data);
        public AppData? LoadFromFile(string filePath) => _storage.LoadFromFile<AppData>(filePath);

        private AppData CreateDefaultData()
        {
            var newData = new AppData();

            // Тестовые объекты
            var obj1 = new ConstructionObject { Id = Guid.NewGuid(), Name = "ЖК Солнечный" };
            var obj2 = new ConstructionObject { Id = Guid.NewGuid(), Name = "Бизнес-центр Плаза" };
            newData.Objects.Add(obj1);
            newData.Objects.Add(obj2);

            // Тестовые пользователи
            var user1 = new User { Id = Guid.NewGuid(), FullName = "Иванов И.И. (Бригадир)", Role = UserRole.Foreman };
            var user2 = new User { Id = Guid.NewGuid(), FullName = "Петров П.П. (Инженер)", Role = UserRole.Engineer };
            var user3 = new User { Id = Guid.NewGuid(), FullName = "Сидоров С.С. (Строитель)", Role = UserRole.Worker };
            newData.Users.Add(user1);
            newData.Users.Add(user2);
            newData.Users.Add(user3);

            newData.Tasks.Add(new TaskModel { Id = Guid.NewGuid(), Title = "Подготовка площадки", ObjectId = obj1.Id, Status = TaskStatusModel.New, Priority = Priority.Medium, AssigneeId = user1.Id, Stage = BuildStage.Preparation });
            newData.Tasks.Add(new TaskModel { Id = Guid.NewGuid(), Title = "Заливка фундамента", ObjectId = obj1.Id, Status = TaskStatusModel.InProgress, Priority = Priority.High, AssigneeId = user1.Id, Stage = BuildStage.Foundation });
            newData.Tasks.Add(new TaskModel { Id = Guid.NewGuid(), Title = "Проверка сметы", ObjectId = obj2.Id, Status = TaskStatusModel.OnReview, Priority = Priority.Low, AssigneeId = user2.Id, Stage = BuildStage.Preparation });

            SaveData(newData);
            return newData;
        }
    }
}