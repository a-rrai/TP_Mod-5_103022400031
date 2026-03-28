// See https://aka.ms/new-console-template for more information
using System;

namespace TP_MODUL5_103022400031
{
    public class DataGeneric<T>
    {
        private T data;

        public DataGeneric(T data)
        {
            this.data = data;
        }

        public void PrintData()
        {
            Console.WriteLine("Data yang tersimpan adalah: " + data);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DataGeneric<String> dataNim = new DataGeneric<String>("1302201234");
            dataNim.PrintData();
        }
    }
}