namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankService bank = new BankService();
            MenuService menu = new MenuService();

            menu.ShowLoginMenu();
            menu.ShowBankMenu();
        }
    }
}
