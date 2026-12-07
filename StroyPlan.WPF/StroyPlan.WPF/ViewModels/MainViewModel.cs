using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using StroyPlan.Core.Models;
using StroyPlan.Data.Services;
using StroyPlan.WPF.Services;

using TaskModel = StroyPlan.Core.Models.Task;
using TaskStatusModel = StroyPlan.Core.Models.TaskStatus;

namespace StroyPlan.WPF.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private ProjectRepository _repo;
        private AppData _appData;
        private readonly ExportService _exportService;
        private readonly ThemeService _themeService;

        [ObservableProperty] private ObservableCollection<ConstructionObject> objects = new();
        [ObservableProperty] private ObservableCollection<TaskModel> tasks = new();
        [ObservableProperty] private ObservableCollection<User> users = new();
        [ObservableProperty] private ConstructionObject? selectedObject;
        [ObservableProperty] private TaskModel? selectedTask;
        [ObservableProperty] private string searchText = string.Empty;
        [ObservableProperty] private string newSubTaskText = string.Empty;

        [ObservableProperty] private BuildStage? selectedStageFilter;
        public Array StageList => Enum.GetValues(typeof(BuildStage));

        public ObservableCollection<TaskModel> NewTasks { get; } = new();
        public ObservableCollection<TaskModel> InProgressTasks { get; } = new();
        public ObservableCollection<TaskModel> OnReviewTasks { get; } = new();
        public ObservableCollection<TaskModel> CompletedTasks { get; } = new();
        public ObservableCollection<TaskModel> PostponedTasks { get; } = new();

        public int TotalTasks => Tasks.Count;
        public int InProgressCount => Tasks.Count(t => t.Status == TaskStatusModel.InProgress);
        public int OverdueCount => Tasks.Count(t => t.IsOverdue);

        public MainViewModel()
        {
            _repo = new ProjectRepository(new JsonStorageService());
            _appData = _repo.LoadData();
            _exportService = new ExportService();
            _themeService = new ThemeService();

            Objects = new ObservableCollection<ConstructionObject>(_appData.Objects);
            Tasks = new ObservableCollection<TaskModel>(_appData.Tasks);

            Users = new ObservableCollection<User>(_appData.Users);
            if (!Users.Any())
            {
                Users.Add(new User { Id = Guid.NewGuid(), FullName = "Иванов И.И. (Бригадир)" });
                Users.Add(new User { Id = Guid.NewGuid(), FullName = "Петров П.П. (Инженер)" });
            }

            if (File.Exists("project.json"))
                File.Copy("project.json", $"project_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json", true);

            SelectedObject = Objects.FirstOrDefault();
            UpdateColumns();
        }

        partial void OnSearchTextChanged(string value) => UpdateColumns();
        partial void OnSelectedStageFilterChanged(BuildStage? value) => UpdateColumns();

        partial void OnSelectedObjectChanged(ConstructionObject? value)
        {
            SelectedTask = null;
            UpdateColumns();
        }

        private void UpdateColumns()
        {
            NewTasks.Clear(); InProgressTasks.Clear(); OnReviewTasks.Clear();
            CompletedTasks.Clear(); PostponedTasks.Clear();

            var filteredTasks = GetFilteredTasks();
            DistributeTasksByStatus(filteredTasks);
            UpdateStatistics();
        }

        // Выделенный метод (Извлечение метода)
        private System.Collections.Generic.IEnumerable<TaskModel> GetFilteredTasks()
        {
            var filtered = Tasks.Where(t => SelectedObject == null || t.ObjectId == SelectedObject.Id);

            if (SelectedStageFilter.HasValue)
                filtered = filtered.Where(t => t.Stage == SelectedStageFilter.Value);

            if (!string.IsNullOrWhiteSpace(SearchText))
                filtered = filtered.Where(t => t.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                                               t.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            return filtered;
        }

        // Выделенный метод (Извлечение метода)
        private void DistributeTasksByStatus(System.Collections.Generic.IEnumerable<TaskModel> tasks)
        {
            foreach (var task in tasks)
            {
                switch (task.Status)
                {
                    case TaskStatusModel.New: NewTasks.Add(task); break;
                    case TaskStatusModel.InProgress: InProgressTasks.Add(task); break;
                    case TaskStatusModel.OnReview: OnReviewTasks.Add(task); break;
                    case TaskStatusModel.Completed: CompletedTasks.Add(task); break;
                    case TaskStatusModel.Postponed: PostponedTasks.Add(task); break;
                }
            }
        }

        private void UpdateStatistics()
        {
            OnPropertyChanged(nameof(TotalTasks));
            OnPropertyChanged(nameof(InProgressCount));
            OnPropertyChanged(nameof(OverdueCount));
        }

        public void MoveTask(TaskModel task, TaskStatusModel newStatus)
        {
            if (task.Status == newStatus) return;
            task.Status = newStatus;
            Save();
            UpdateColumns();
            if (SelectedTask == task) SelectedTask = null;
        }

        [RelayCommand]
        private void ExportToCsv()
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV файлы (*.csv)|*.csv", FileName = "Отчет_СтройПлан.csv" };
            if (sfd.ShowDialog() == true)
            {
                try
                {
                    _exportService.ExportToCsv(sfd.FileName, _appData);
                    MessageBox.Show("Отчет успешно экспортирован!", "Успех");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
            }
        }

        [RelayCommand]
        private void ShowStatistics()
        {
            string stats = $"📊 Статистика:\n\nВсего задач: {TotalTasks}\nВ работе: {InProgressCount}\nПросрочено: {OverdueCount}\n\nОбъектов: {Objects.Count}";
            MessageBox.Show(stats, "Статистика", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        private void ToggleTheme() => _themeService.ToggleTheme();

        [RelayCommand]
        private void AddTask()
        {
            if (SelectedObject == null) return;
            var newTask = new TaskModel
            {
                Id = Guid.NewGuid(),
                Title = "Новая задача",
                ObjectId = SelectedObject.Id,
                Status = TaskStatusModel.New,
                Priority = Priority.Medium,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(7),
                AssigneeId = Users.FirstOrDefault()?.Id ?? Guid.Empty
            };
            Tasks.Add(newTask);
            Save();
            UpdateColumns();
            SelectedTask = null;
        }

        [RelayCommand]
        private void SaveTask()
        {
            if (SelectedTask == null) return;
            if (string.IsNullOrWhiteSpace(SelectedTask.Title))
            {
                MessageBox.Show("Название задачи не может быть пустым!", "Ошибка");
                return;
            }
            Save();
            UpdateColumns();
            SelectedTask = null;
            MessageBox.Show("Задача сохранена!", "Успех");
        }

        [RelayCommand]
        private void DeleteTask()
        {
            if (SelectedTask == null) return;
            Tasks.Remove(SelectedTask);
            _appData.Tasks.Remove(SelectedTask);
            Save();
            UpdateColumns();
            SelectedTask = null;
        }

        [RelayCommand]
        private void AddSubTask()
        {
            if (SelectedTask == null || string.IsNullOrWhiteSpace(NewSubTaskText)) return;
            SelectedTask.SubTasks.Add(new SubTask { Title = NewSubTaskText, IsCompleted = false });
            NewSubTaskText = string.Empty;
            Save();
            var temp = SelectedTask; SelectedTask = null; SelectedTask = temp;
        }

        [RelayCommand]
        private void AddAttachment()
        {
            if (SelectedTask == null) return;
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Все файлы (*.*)|*.*" };
            if (ofd.ShowDialog() == true)
            {
                SelectedTask.Attachments.Add(new Attachment { FileName = Path.GetFileName(ofd.FileName), FilePath = ofd.FileName });
                Save();
                var temp = SelectedTask; SelectedTask = null; SelectedTask = temp;
            }
        }

        [RelayCommand]
        private void OpenAttachment(Attachment attachment)
        {
            if (attachment == null || !File.Exists(attachment.FilePath))
            {
                MessageBox.Show("Файл не найден!");
                return;
            }
            Process.Start(new ProcessStartInfo(attachment.FilePath) { UseShellExecute = true });
        }

        [RelayCommand]
        private void AddObject()
        {
            var newObj = new ConstructionObject { Id = Guid.NewGuid(), Name = "Новый объект" };
            Objects.Add(newObj);
            _appData.Objects.Add(newObj);
            Save();
            SelectedObject = newObj;
        }

        [RelayCommand]
        private void SaveObject() => Save();

        [RelayCommand]
        private void DeleteObject()
        {
            if (SelectedObject == null) return;
            if (MessageBox.Show($"Удалить объект '{SelectedObject.Name}' и все его задачи?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var tasksToRemove = Tasks.Where(t => t.ObjectId == SelectedObject.Id).ToList();
                foreach (var t in tasksToRemove) Tasks.Remove(t);
                Objects.Remove(SelectedObject);
                _appData.Objects.Remove(SelectedObject);
                Save();
                SelectedObject = Objects.FirstOrDefault();
                UpdateColumns();
            }
        }

        [RelayCommand]
        private void SaveFile()
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "JSON файлы (*.json)|*.json", FileName = "project.json" };
            if (sfd.ShowDialog() == true)
            {
                _repo.SaveToFile(sfd.FileName, _appData);
                MessageBox.Show("Проект сохранен!", "Успех");
            }
        }

        [RelayCommand]
        private void OpenFile()
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "JSON файлы (*.json)|*.json" };
            if (ofd.ShowDialog() == true)
            {
                var newData = _repo.LoadFromFile(ofd.FileName);
                if (newData != null)
                {
                    _appData = newData;
                    Objects = new ObservableCollection<ConstructionObject>(_appData.Objects);
                    Tasks = new ObservableCollection<TaskModel>(_appData.Tasks);
                    Users = new ObservableCollection<User>(_appData.Users);
                    SelectedObject = Objects.FirstOrDefault();
                    UpdateColumns();
                    MessageBox.Show("Проект загружен!", "Успех");
                }
            }
        }

        [RelayCommand]
        private void ShowHelp() => MessageBox.Show("СтройПлан v1.0", "Справка");

        private void Save()
        {
            _appData.Tasks = Tasks.ToList();
            _appData.Objects = Objects.ToList();
            _appData.Users = Users.ToList();
            _repo.SaveData(_appData);
            UpdateColumns();
        }
    }
}