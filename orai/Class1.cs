using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace orai
{
    
        public class Goat
        {
            public string name { get; set; }
            public string color { get; set; }
            public double weight { get; set; }
            public int age { get; set; }

            public Goat(string[] data)
            {
                this.name = data[0];
                this.color = data[1];
                this.weight = double.Parse(data[2].Replace('.', ','));
                this.age = int.Parse(data[3]);
            }
            public bool fight(Goat opponent)
            {
                if (fightingPower() > opponent.fightingPower())
                {
                    Console.WriteLine(" nyert");
                    return true;
                }
                else
                {
                    Console.WriteLine("vesztett");
                    return false;
                }
            }
            public double dailyInTake()
            {
                double napikaja = weight * 0.05;
                Console.WriteLine($"ennyi lesz a napi étel: {napikaja} kg");
                return napikaja;
            }
            public double fightingPower()
            {
                if (age >= 0 && age <= 2)
                {
                    return weight * 3;
                }
                else if (age >= 5 && age <= 6)
                {
                    return weight * 3;
                }
                else
                {
                    return weight * 5;
                }
            }
            public bool feed(double food)
            {
                Console.WriteLine($"Ennyi kaját adtál neki: {food} kg");
                if (food >= dailyInTake())
                {
                    weight += weight * 0.01;
                    return true;
                }
                else
                {
                    weight -= weight * 0.005;
                    return false;
                }
            }
            public override string ToString()
            {
                return $"neve: {name}, színe: {color}, súlya: {weight}, kora: {age}";
            }
        }
}
