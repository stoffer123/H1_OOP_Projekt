using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp.Menus
{
    internal class MenuItem
    {
        public string Navn { get; set; }
        public Func<Task> Action { get; set; }

        public override string ToString() => Navn;
    }
}
