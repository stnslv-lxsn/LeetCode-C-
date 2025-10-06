using System;

namespace Chlen
{
    public class Asteroid
    {
        private const double MoveSpeed = 10; // одинаковая скорость
        public int[] Num { get; set; } // -1000 - 1000 <> 0
        public int Size { get; set; } // 2 - 10^4
        public int Direction { get; set; } // >0 движение вправо, <0 движение влево
        
    }
    public class Asteroid_Collision : Asteroid
    {
        static void Main(string[] args)
        {

        }
    }
}