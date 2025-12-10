using System;

namespace Codecool.Wardrobe
{
    public static class Program
    {
        /// <summary>
        ///     Entry point
        /// </summary>
        /// <param name="args"></param>
        public static void Main(string[] args)
        {
            // Create an instance of our class with the test data
            Wardrobe wardrobe = new Wardrobe(30);
            Console.WriteLine("Hello World");
        }
    }
}
