using System;
using System.Collections.Generic;
using System.Text;

namespace IntroErrorHandling
{
    internal class Demo
    {
        public static void Run1()
        {
            int? number = null;

            while (number == null)
            {
                Console.Write("Skriv et tall: ");
                var input = Console.ReadLine();

                try
                {
                    number = int.Parse(input);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Ugyldig tall: " + input);
                    Console.WriteLine(e.Message);
                    Console.WriteLine(e.StackTrace);
                }
            }

            Console.WriteLine($"Tallet er {number}");
        }

        public static void Run2()
        {
            int? number = null;

            while (number == null)
            {
                Console.Write("Skriv et tall: ");
                var input = Console.ReadLine();

                var isSuccess = int.TryParse(input, out int numberx);
                if (isSuccess)
                {
                    number = numberx;
                }
                else
                {
                    Console.WriteLine("Ugyldig tall: " + input);
                }
            }

            Console.WriteLine($"Tallet er {number}");
        }

        public static void Run3()
        {
            try
            {
                var text = File.ReadAllText("data.txt");
                File.WriteAllText("data.txt", text);
                Console.WriteLine(text);
            }
            catch (FileNotFoundException e)
            {
                Console.WriteLine("Filen finnes ikke.");
            }
            catch (IOException e)
            {
                Console.WriteLine("Det oppstod en feil ved lesing av filen.");
            }
            catch (Exception e)
            {
                Console.WriteLine("Noe uventet gikk galt.");
            }
        }

        public static void Run4()
        {
            try
            {
                var age = new Age(-1);
                Console.WriteLine(age.Value);
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
