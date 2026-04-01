using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    class Student
    {
        public Student(string name, int age, double averageScore)
        {
            Name = name;
            Age = age;
            AverageScore = averageScore;
        }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public double AverageScore { get; set; }


        public override string ToString()
        {
            return $"{Name} {Age} {AverageScore}";
        }
    }

}
