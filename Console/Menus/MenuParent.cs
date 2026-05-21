using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp.Menus
{
    internal abstract class MenuParent
    {
        public abstract Task ShowAsync();

        protected T SelectFromList<T>(List<T> list)
        {
            for(int i = 0; i < list.Count(); i++)
            {
                Console.WriteLine($"[{i + 1}] {list[i]}");
            }
            Console.WriteLine("[0] Tilbage/Afslut");

            while (true)
            {

                Console.Write("Vælg: ");
                var input = Console.ReadLine();

                if(int.TryParse(input, out int choice))
                {
                    if(choice == 0)
                    {
                        return default;
                    }

                    if(choice >= 1 && choice <= list.Count)
                    {
                        return list[choice - 1];
                    }


                }

                Console.WriteLine("Ugyldigt valg, prøv igen!");

            }
        }
    }
}
