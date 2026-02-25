using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace orai
{
    internal class FileManager
    {
        public static List<Goat> Readfile(string fileName)
        {
            List<Goat> sorok = new List<Goat>();
            try
            {
                foreach (string sor in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1))
                {

                    sorok.Add(new Goat(sor.Split(',')));


                }
            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
            }
            return sorok;
        }
    }
}
