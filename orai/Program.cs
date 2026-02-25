namespace orai
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Goat> kecskek = FileManager.Readfile("kecskek.csv");
            foreach (Goat item in kecskek)
            {
                Console.WriteLine(item);
            }
            int kecskedarab = 0;
            foreach (Goat item in kecskek)
            {
                kecskedarab++;
            }
            Console.WriteLine(kecskedarab);

            foreach (Goat item in kecskek)
            {
                if (item.age >= 0 && item.age <= 2)
                {
                    Console.WriteLine(item.name);
                }
            }
            Goat legnehezebbKecske = kecskek[0];
            foreach (Goat item in kecskek)
            {
                if (legnehezebbKecske.weight < item.weight)
                {
                    legnehezebbKecske = item;
                }
            }
            Console.WriteLine(legnehezebbKecske);

            Goat legkonnyebbKecske = kecskek[0];
            foreach (Goat item in kecskek)
            {
                if (legkonnyebbKecske.weight > item.weight)
                {
                    legkonnyebbKecske = item;
                }
            }
            Console.WriteLine(legkonnyebbKecske);

            legkonnyebbKecske.feed(10);

            double osszsuly = 0;
            foreach (Goat item in kecskek)
            {
                osszsuly += item.weight;
            }
            double atlagsuly = osszsuly / kecskedarab;
            Console.WriteLine($"a kecskek atlagsulya: {atlagsuly} kg");

            Random rnd = new Random();
            Goat randomKecske1 = kecskek[rnd.Next(0, kecskek.Count)];
            Goat randomKecske2 = kecskek[rnd.Next(0, kecskek.Count)];
            Console.WriteLine(randomKecske1);
            Console.WriteLine(randomKecske2);

            Goat könnyebbrandomkecske = randomKecske1;

            if (randomKecske1.weight > randomKecske2.weight)
            {
                könnyebbrandomkecske = randomKecske1;
            }
            else
            {
                könnyebbrandomkecske = randomKecske2;
            }

            könnyebbrandomkecske.feed(könnyebbrandomkecske.dailyInTake());

            if (randomKecske1.fight(randomKecske2) == true)
            {
                randomKecske1.feed(10);
            }
            else
            {
                randomKecske2.feed(10);
            }

            double osszesnapikaja = 0;
            foreach (Goat item in kecskek)
            {
                osszesnapikaja += item.dailyInTake();
            }

            Console.WriteLine($"az összes szükséges kaja: {osszesnapikaja} kg");

            List<string> colors = new List<string>();

            foreach (Goat item in kecskek)
            {
                if (!colors.Contains(item.color))
                {
                    colors.Add(item.color);
                }
            }

            Console.WriteLine(colors.Count);
            foreach (Goat item in kecskek)
            {
                Console.WriteLine(item.color);
            }

            List<Goat> nullaketto = new List<Goat>();
            List<Goat> othat = new List<Goat>();
            List<Goat> felnott = new List<Goat>();
            foreach (Goat item in kecskek)
            {
                if (item.age >= 0 && item.age <= 2)
                {
                    nullaketto.Add(item);
                }
                else if (item.age >= 5 && item.age <= 6)
                {
                    othat.Add(item);
                }
                else
                {
                    felnott.Add(item);
                }
            }

            int fiataldb = nullaketto.Count;
            int idősdb = othat.Count;
            int felnottdb = felnott.Count;

            double fiatalossz = 0;
            double idosossz = 0;
            double felnottossz = 0;

            foreach (Goat item in nullaketto)
            {
                fiatalossz += item.fightingPower();
            }
            foreach (Goat item in othat)
            {
                idosossz += item.fightingPower();
            }
            foreach (Goat item in felnott)
            {
                felnottossz += item.fightingPower();
            }

            double atlagfight1 = fiatalossz / fiataldb;
            double atlagfight2 = idosossz / idősdb;
            double atlagfight3 = felnottossz / felnottdb;

            double[] atlagok  = {atlagfight1, atlagfight2,  atlagfight3};

            double legnagyobbFightAtlag = atlagok[0];

            for (int i = 0; i > atlagok.Length; i++)
            {
                if (atlagok[i] > legnagyobbFightAtlag)
                {
                    legnagyobbFightAtlag = atlagok[i];
                }
            }

            Console.WriteLine(legnagyobbFightAtlag);

            Goat legnehezebbKecskefiatal = nullaketto[0];
            foreach (Goat item in nullaketto)
            {
                if (legnehezebbKecskefiatal.weight < item.weight)
                {
                    legnehezebbKecskefiatal = item;
                }
            }
            Console.WriteLine($"legnehezebb fiatal kecske: {legnehezebbKecskefiatal}");

            Goat legnehezebbKecskeidos = othat[0];
            foreach (Goat item in nullaketto)
            {
                if (legnehezebbKecskeidos.weight < item.weight)
                {
                    legnehezebbKecskeidos = item;
                }
            }
            Console.WriteLine($"legnehezebb idos kecske: {legnehezebbKecskeidos}");

            Goat legnehezebbKecskefelnott = felnott[0];
            foreach (Goat item in felnott)
            {
                if (legnehezebbKecskefelnott.weight < item.weight)
                {
                    legnehezebbKecskefelnott = item;
                }
            }
            Console.WriteLine($"legnehezebb felnott kecske: {legnehezebbKecskefelnott}");

            Goat legkonnyebbKecskefelnott = felnott[0];
            foreach (Goat item in felnott)
            {
                if (legkonnyebbKecskefelnott.weight < item.weight)
                {
                    legkonnyebbKecskefelnott = item;
                }
            }
            Console.WriteLine($"legnehezebb felnott kecske: {legkonnyebbKecskefelnott}");


            Console.WriteLine(legnehezebbKecskefiatal.fight(legnehezebbKecskeidos));
            Console.WriteLine(legnehezebbKecskefiatal.fight(legkonnyebbKecskefelnott));
            Console.WriteLine(legnehezebbKecskeidos.fight(legnehezebbKecskefelnott));

        }
    }
}
