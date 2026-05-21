namespace ConsoleApp.Menus
{
    internal class MainMenu : MenuParent
    {

        private readonly List<MenuParent> _menus;

        public MainMenu(List<MenuParent> menus)
        {
            _menus = menus;
        }

        public override async Task ShowAsync()
        {
            while (true)
            {
                var selected = SelectFromList<MenuParent>(_menus);

                if (selected is null)
                {
                    return; //0 valgt = afslut
                }

                await selected.ShowAsync();
                //efter submenuen lukker, vender vi tilbage og viser hovedmenuen igen
            }
        }
    }
}
