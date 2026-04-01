namespace Practica4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var processor = new TaskProcesser();

            while (true)
            {
                Console.WriteLine("\n1. Додати задачу");
                Console.WriteLine("2. Змінити статус");
                Console.WriteLine("3. Показати всі задачі");
                Console.WriteLine("4. Вийти");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введи назву задачі: ");
                        var title = Console.ReadLine();
                        processor.AddTask(title);
                        break;

                    case "2":
                        Console.WriteLine(processor.GetAllTasks());
                        Console.Write("Номер задачі: ");
                        string index = Console.ReadLine();
                        processor.ToggleTask(index);
                        break;

                    case "3":
                        Console.WriteLine(processor.GetAllTasks());
                        break;

                    case "4":
                        processor.SaveTasks();
                        return;


                }
            }
        }
    }
}
