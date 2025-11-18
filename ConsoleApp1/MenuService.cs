namespace ConsoleApp1
{
    public class MenuService
    {
        public void ShowLoginMenu()
        {
            Console.WriteLine("---Login Menu---");
            Console.WriteLine("1.Register");
            Console.WriteLine("2.Login");
            Console.WriteLine("3.Find User");
            Console.WriteLine("0.Exit");

            Console.WriteLine("Sec:");
            string choice= Console.ReadLine();

            switch (choice)
            {

            }
        }
        public void ShowBankMenu()
        {

            Console.WriteLine("---Bank Menu---");
            Console.WriteLine("1.Check Balance");
            Console.WriteLine("2.Top Up Balance ");
            Console.WriteLine("3.Change Password");
            Console.WriteLine("4.List Users");
            Console.WriteLine("5.Block User");
            Console.WriteLine("0.Exit");
            Console.WriteLine("Sec:");
            string choice=Console.ReadLine();
            switch (choice)
            {

            }
        }
    }
}
