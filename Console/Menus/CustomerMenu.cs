using ConsoleApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp.Menus
{
    internal class CustomerMenu : MenuParent
    {
        private readonly CustomerApiService _service;

        private readonly List<MenuItem> _menuValg;

        public CustomerMenu(CustomerApiService service)
        {
            _service = service;

            _menuValg = new List<MenuItem>()
            {
                new MenuItem { Navn = "Vis alle", Action = ShowAllAsync },
                new MenuItem { Navn = "Opret", Action = CreateAsync },
                new MenuItem { Navn = "Opdater", Action = UpdateAsync },
                new MenuItem { Navn = "Slet", Action = DeleteAsync }
            };
        }

        public override async Task ShowAsync()
        {
            while(true)
            {
                var valgt = SelectFromList(_menuValg);
                if(valgt is null)
                {
                    return;
                }

                await valgt.Action();
            }
        }

        private async Task ShowAllAsync()
        {
            throw new NotImplementedException();
        }

        private async Task CreateAsync()
        {
            throw new NotImplementedException();
        }

        private async Task UpdateAsync()
        {
            throw new NotImplementedException();
        }

        private async Task DeleteAsync()
        {
            throw new NotImplementedException();
        }
    }
}
