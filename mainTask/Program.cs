
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mainTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            
            List <Computer> computers = new List<Computer>()
            {
            new Computer(){ComputerBrand="Lenovo",ProcessorType = "CPU", ProcessorOperatingFrequency = (2.5), AmountOfRAM = 16, HardDriveCapacity = 2, VideoCardMemoryCapacity = 12, Price = 80000,InStock = 100},
            new Computer(){ComputerBrand="Apple",ProcessorType = "CPU", ProcessorOperatingFrequency = (4), AmountOfRAM = 16, HardDriveCapacity = 3, VideoCardMemoryCapacity = 14, Price = 200000,InStock = 1},
            new Computer(){ComputerBrand="HP",ProcessorType = "CPU", ProcessorOperatingFrequency = (2), AmountOfRAM = 8, HardDriveCapacity = 1, VideoCardMemoryCapacity = 10, Price = 40000,InStock = 10000},
            new Computer(){ComputerBrand="Lenovo",ProcessorType = "CPU", ProcessorOperatingFrequency = (3), AmountOfRAM = 16, HardDriveCapacity = 4, VideoCardMemoryCapacity = 16, Price = 100000,InStock = 20},
            new Computer(){ComputerBrand="Asus",ProcessorType = "NPU", ProcessorOperatingFrequency = (1.5), AmountOfRAM = 8, HardDriveCapacity = 1, VideoCardMemoryCapacity = 11, Price = 35000,InStock = 15},
            new Computer(){ComputerBrand="Apple",ProcessorType = "CPU", ProcessorOperatingFrequency = (3), AmountOfRAM = 32, HardDriveCapacity = 2, VideoCardMemoryCapacity = 16, Price = 300000,InStock = 0},
            new Computer(){ComputerBrand="Dell",ProcessorType = "CPU", ProcessorOperatingFrequency = (3), AmountOfRAM = 16, HardDriveCapacity = 3, VideoCardMemoryCapacity = 16, Price = 75000,InStock = 50},
            new Computer(){ComputerBrand="Dell",ProcessorType = "CPU", ProcessorOperatingFrequency = (4), AmountOfRAM = 32, HardDriveCapacity = 4, VideoCardMemoryCapacity = 8, Price = 93000,InStock = 90}
            };

            Console.WriteLine("");

            void requestProcessor(string processor)
            {
                IEnumerable<Computer> temp = computers.Where(item => item.ProcessorType == processor);
                foreach (Computer computer in temp)
                {
                    computer.printAllInformation();
                 
                }
            }
            Console.WriteLine("Вводите нужный тип процессора");
            requestProcessor(Console.ReadLine());
            Console.WriteLine("");

            void requestRAM(int amountOfRAM)
            {
                IEnumerable<Computer> temp1 = computers.Where(item1 => item1.AmountOfRAM >= amountOfRAM);
                foreach (Computer computer in temp1)
                {
                    computer.printAllInformation();

                }
            }
            Console.WriteLine("Вводите необходимый объём ОЗУ");
            requestRAM(Convert.ToInt32(Console.ReadLine()));
            Console.WriteLine("");

            void sortByPrice()
            {
                IEnumerable<Computer> temp1 = computers.OrderBy(item1 => item1.Price);
                foreach (Computer computer in temp1)
                {
                    computer.printAllInformation();

                }
            }
            Console.WriteLine("Сортировка по возрастанию цены");
            sortByPrice();
            Console.WriteLine("");

            void groupByProcessorType()
            {
                IEnumerable<IGrouping<string,Computer>> temp1 = computers.GroupBy(item1 => item1.ProcessorType);
                foreach (IGrouping<string, Computer> computer in temp1)
                {
                    Console.WriteLine(computer.Key);
                    foreach (Computer tComputer in computer)
                    {
                        tComputer.printAllInformation();
                    }
                }
            }
            Console.WriteLine("Групировка по типу процессора");
            groupByProcessorType();
            Console.WriteLine("");

            void absPrice()
            {
                int maxPrice = computers.Max(item1 => item1.Price);
                int minPrice = computers.Min(item1 => item1.Price);
                Computer maxPriceComputer = computers.Find(item =>  item.Price == maxPrice);
                Computer minPriceComputer = computers.Find(item => item.Price == minPrice);
                Console.WriteLine("Самый дорогой ПК");
                maxPriceComputer.printAllInformation();
                Console.WriteLine("Самый дешёвый ПК");
                minPriceComputer.printAllInformation();
            }
            absPrice();
            Console.WriteLine("");

            if(computers.Any(computer => computer.InStock >= 30))
            {
                Console.WriteLine("Да, есть как минимум 1 ПК в кол-ве не менее 30 штук");
            }
            else
            {
                Console.WriteLine("Не ни одного ПК в кол-ве не менее 30 штук");
            }

        }
    }
    class Computer
    {
        public string ComputerBrand { get; set; }
        public string ProcessorType { get; set; }
        public double ProcessorOperatingFrequency { get; set; }
        public int AmountOfRAM { get; set; }
        public int HardDriveCapacity { get; set; }
        public int VideoCardMemoryCapacity { get; set; }
        public int Price { get; set; }
        public int InStock { get; set; }
        //List<Computer> RequestComputer {  get; set; }
        public void printAllInformation()
        {
            Console.WriteLine($"Марка: {ComputerBrand}, тип процессора: {ProcessorType}, частота работы процессора: {ProcessorOperatingFrequency}," +
                $" объём оперативной памяти: {AmountOfRAM}, объём жёсткого диска: {HardDriveCapacity}" +
                $", объём памяти видеокарты: {VideoCardMemoryCapacity}, цена: {Price}, есть в наличии: {InStock}");
        }



    }
}
