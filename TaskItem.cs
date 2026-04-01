using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica4
{
    internal class TaskItem
    {
        public TaskItem(string title)
        {
            Title = title;
            IsCompleted = false;
            
        }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }

        public override string ToString()
        {
            return $"{(IsCompleted ? "✔" : "✘")} {Title}";
        }

    }
}
