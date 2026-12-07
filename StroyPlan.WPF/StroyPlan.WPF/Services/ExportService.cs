using System;
using System.IO;
using System.Linq;
using System.Text;
using StroyPlan.Core.Models;
using StroyPlan.Data.Services;

using TaskModel = StroyPlan.Core.Models.Task;

namespace StroyPlan.WPF.Services
{
    public class ExportService
    {
        public void ExportToCsv(string filePath, AppData data)
        {
            try
            {
                StringBuilder csv = new StringBuilder();
                csv.AppendLine("Название;Объект;Статус;Приоритет;Этап;Ответственный;Дата начала;Дата окончания");

                foreach (var t in data.Tasks)
                {
                    string objName = data.Objects.FirstOrDefault(o => o.Id == t.ObjectId)?.Name ?? "Без объекта";
                    string userName = data.Users.FirstOrDefault(u => u.Id == t.AssigneeId)?.FullName ?? "Не назначен";

                    csv.AppendLine($"{t.Title};{objName};{t.Status};{t.Priority};{t.Stage};{userName};{t.StartDate:dd.MM.yyyy};{t.EndDate:dd.MM.yyyy}");
                }

                File.WriteAllText(filePath, csv.ToString(), new UTF8Encoding(true));
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка при экспорте: " + ex.Message);
            }
        }
    }
}