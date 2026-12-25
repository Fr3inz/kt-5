using System;

namespace GenericsTasks
{
    // Часть 1. Обобщённый класс
    class Box<T>
    {
        private T _item;

        public void Put(T item)
        {
            _item = item;
        }

        public T Get()
        {
            return _item;
        }
    }

    // Часть 2. Обобщённый метод
    class Utils
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }

    // Часть 3. Пара значений
    class Pair<TFirst, TSecond>
    {
        public TFirst First { get; set; }
        public TSecond Second { get; set; }

        public Pair(TFirst first, TSecond second)
        {
            First = first;
            Second = second;
        }
    }

    class Program
    {
        static void Main()
        {
            // Часть 1
            Box<int> numberBox = new Box<int>();
            numberBox.Put(42);

            Box<string> textBox = new Box<string>();
            textBox.Put("Hello");

            Console.WriteLine("Число в коробке: " + numberBox.Get());
            Console.WriteLine("Строка в коробке: " + textBox.Get());

            // Часть 2
            int a = 5;
            int b = 10;
            Utils.Swap(ref a, ref b);
            Console.WriteLine("Числа после Swap: " + a + ", " + b);

            string s1 = "Hello";
            string s2 = "World";
            Utils.Swap(ref s1, ref s2);
            Console.WriteLine("Строки после Swap: " + s1 + ", " + s2);

            // Часть 3
            Pair<int, string> pair = new Pair<int, string>(5, "Hello");
            Console.WriteLine("Первое значение: " + pair.First + ", Второе значение: " + pair.Second);
        }
    }
}
