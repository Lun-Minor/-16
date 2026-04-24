using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//расчеты случайностей. чтобы каждый раз Random не писать
namespace пр16
{
    public static class RandomService
    {
        private static Random _random = new Random();

        //возыращает рандомное число от мин до макс не включая
        public static int Next(int min, int max)
        {
            return _random.Next(min, max);
        }
        //возвращает дробное от 0 до 1 не включая
        public static double NextDouble()
        {
            return _random.NextDouble();
        }
        //проверка шанса
        public static bool Chance(double probability)
        {
            return _random.NextDouble() < probability;
        }
        //случайное число от мин до макс включительно
        public static int Range(int min, int max)
        {
            return _random.Next(min, max + 1);
        }
        // Возвращает случайное дробное число от min до max
        public static double Range(double min, double max)
        {
            return min + _random.NextDouble() * (max - min);
        }
    }
}