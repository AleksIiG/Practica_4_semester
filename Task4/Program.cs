using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Order order = new Order();
            order.Id = 1;
            order.Status = OrderStatus.Completed;

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            options.Converters.Add(new JsonStringEnumConverter());


            string json = JsonSerializer.Serialize(order, options);

            Console.WriteLine(json);

            var model = JsonSerializer.Deserialize<Order>(json, options);
            Console.WriteLine($"{model.Id} - {model.Status}");
        }
    }
}
