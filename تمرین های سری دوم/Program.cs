// tamrin sort
// Amirhossein Mohammadi


using System;

namespace SimpleSorting
{
    class Program
    {
        static void Main()
        {
            int[] numbers = new int[20];
            Random rnd = new Random();
            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = rnd.Next(1, 100);

            // انتخاب الگوریتم مرتب‌سازی
            Sorter sorter = new BubbleSort(); // می‌تونی اینجا تغییرش بدی
            sorter.Sort(numbers);
            sorter.Print(numbers);
        }
    }
}