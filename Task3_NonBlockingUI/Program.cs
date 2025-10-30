using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_NonBlockingUI
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Start the long-running task
            var processingTask = ProcessDataAsync();

            Console.WriteLine("You can still type while processing...");
            Console.WriteLine("Type something and press Enter:");

            // Simulate UI responsiveness
            string userInput = Console.ReadLine();
            Console.WriteLine($"You typed: {userInput}");

            // Wait for the background task to complete
            await processingTask;

            Console.WriteLine("Processing complete.");
        }

        static async Task ProcessDataAsync()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Processing item {i}...");
                await Task.Delay(2000); // Simulate work
            }
        }
    }

}
