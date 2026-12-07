using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace StroyPlan.Core.Models
{
    public class Task
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now;

        public Priority Priority { get; set; } = Priority.Medium;
        public BuildStage Stage { get; set; } = BuildStage.Preparation;
        public TaskStatus Status { get; set; } = TaskStatus.New;

        public Guid AssigneeId { get; set; } 
        public Guid ObjectId { get; set; }

        public List<SubTask> SubTasks { get; set; } = new();
        public List<Attachment> Attachments { get; set; } = new();

        [JsonIgnore]
        public bool IsOverdue => EndDate.Date < DateTime.Today && Status != TaskStatus.Completed;

        [JsonIgnore]
        public bool IsValid => !string.IsNullOrWhiteSpace(Title);
    }

    public class SubTask
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
    }

    public class Attachment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
    }
}