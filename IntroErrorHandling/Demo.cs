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
            Console.Write("Skriv en alder: ");
            var ageStr = Console.ReadLine();
            try
            {
                var age = new AgeWithException(int.Parse(ageStr));
                Console.WriteLine(age.Value);
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("Ferdig");
            }
        }

        public static void Run5()
        {
            Console.Write("Skriv en alder: ");
            var ageStr = Console.ReadLine();
            var ageResult = AgeWithHardcodedResult.Create(int.Parse(ageStr));

            if (ageResult.IsSuccess)
            {
                Console.WriteLine(ageResult.Value);
            }
            else
            {
                Console.WriteLine(ageResult.ErrorMessage);
            }
            Console.WriteLine("Ferdig");
        }

        public static void Run6()
        {
            Console.Write("Skriv en alder: ");
            var ageStr = Console.ReadLine();
            var ageResult = AgeWithGeneralResult.Create(int.Parse(ageStr));

            if (ageResult.IsSuccess)
            {
                Console.WriteLine(ageResult.Value);
            }
            else
            {
                Console.WriteLine(ageResult.ErrorMessage);
            }
            Console.WriteLine("Ferdig");
        }

        public static void Run7()
        {
            while (true)
            {
                Console.WriteLine("Farger: " + GameColorNullable.ValidColorNames);
                Console.Write("Velg en farge: ");
                var colorName = Console.ReadLine();
                var gameColor = GameColorNullable.Create(colorName);
                if (gameColor == null)
                {
                    Console.WriteLine("Ugyldig farge: " + colorName);
                }
                else
                {
                    var consoleColor = Enum.Parse<ConsoleColor>(gameColor.Name, true);
                    WriteLineWithColor(consoleColor, colorName);
                }
            }
        }

        private static void WriteLineWithColor(ConsoleColor color, string text)
        {
            var selectedColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ForegroundColor = selectedColor;
        }

        public static void Run8()
        {
            Console.WriteLine("Starter Run8");
            try
            {
                A();
            }
            catch (Exception e)
            {
                throw e;
            }
            Console.WriteLine("Fullført Run8");
        }

        private static void A()
        {
            Console.WriteLine("Starter A");
            try
            {
                B();
            }
            catch (Exception e)
            {
                throw e;
            }

            Console.WriteLine("Fullført A");
        }

        private static void B()
        {
            Console.WriteLine("Starter B");
            throw new Exception("Noe feil");
            Console.WriteLine("Fullført B");
        }
    }
}
