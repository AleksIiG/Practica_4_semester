using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Practica4
{
    internal class TaskProcesser
    {
        private const string filePath = "tasks.json";
        private readonly List<TaskItem> _tasks = new List<TaskItem>();

        public TaskProcesser()
        {
            _tasks = LoadTasks();
        }
        public void AddTask(string title)
        {
            if(title != null)
            { 
                _tasks.Add(new TaskItem(title));
            }

        }

        public void ToggleTask(string title)
        {
            var task = _tasks.FirstOrDefault(t => t.Title == title);
            if(task != null)
            {
                task.IsCompleted = !task.IsCompleted;
            }
        }


        public string GetAllTasks()
        {
            if (_tasks.Count == 0)
                return "Список задач порожній";
            string result = "";
            foreach(var task in _tasks)
            {
                result += task.ToString() + "\n";
            }
            return result;
        }

        public void SaveTasks()
        {
            var json = JsonSerializer.Serialize(_tasks);

            File.WriteAllText(filePath, json);
        }

        public List<TaskItem> LoadTasks()
        {
            if (!File.Exists(filePath))
                return new List<TaskItem>();


            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();


        }
    }
}
