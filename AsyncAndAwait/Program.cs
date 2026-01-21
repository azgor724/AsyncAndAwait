using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncAndAwait
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Console.ReadKey();
        }

        //public static void Task1()
        //{
        //    Console.WriteLine("task 1 starting............");
        //    Thread.Sleep(1000);
        //    Console.WriteLine("task 1 completed");
        //}
        //public static void Task2()
        //{
        //    Console.WriteLine("task 2 starting.........");
        //    Thread.Sleep(5000);
        //    Console.WriteLine("task 2 completed");
        //}
        //public static void Task3()
        //{
        //    Console.WriteLine("task 3 starting.........");
        //    Thread.Sleep(4000);
        //    Console.WriteLine("task 3 completed");
        //}
        //public static void Task4()
        //{
        //    Console.WriteLine("task 4 starting.........");
        //    Thread.Sleep(2000);
        //    Console.WriteLine("task 4 completed");
        //}




        public static async void Task1()
        {
           await Task.Run(() =>    //নতুন Thread এ কাজ চালায়
           {
                Console.WriteLine("task 1 starting............");
                Thread.Sleep(1000);
                Console.WriteLine("task 1 completed");
            });
        }
        public static async void Task2()
        {
            await Task.Run(() =>
            {
                Console.WriteLine("task 2 starting.........");
                Thread.Sleep(5000);
                Console.WriteLine("task 2 completed");
            });
        }
        public static async void Task3()
        {
            await Task.Run(() =>
            {
                Console.WriteLine("task 3 starting.........");
                Thread.Sleep(4000);
                Console.WriteLine("task 3 completed");
            });
        }
        public static async void Task4()
        {
            await Task.Run(() =>
            {
                Console.WriteLine("task 4 starting.........");
                Thread.Sleep(2000);
                Console.WriteLine("task 4 completed");
            });
        }
    }
}
