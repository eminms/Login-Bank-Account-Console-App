
namespace ConsoleApp1
{
    public class AccountService
    {
        public void CheckBalance(User user)
        {
            Console.WriteLine($"Balans:{user.Balance}");
        }
        public void TopUpBalance(User user,double amount)
        {
            user.Balance += amount;
            Console.WriteLine($"{amount} elave olundu.Yeni balans:{user.Balance}");
        }
        public void ChangePassword(User user)
        {
            while (true)
            {
                Console.Write("Yeni parolu daxil et:");
                string newPassword=Console.ReadLine();

                if (!IsValidPassword(newPassword))
                {
                    Console.WriteLine("Parol qaydalara uygun deyil!");
                    continue;
                }
                user.Password = newPassword;
                Console.WriteLine("Parol deyisdirildi");
                    break;
            }
        }
        public bool IsValidPassword(string password)
        {
            if (password.Length < 8) return false;

            bool hasUpper = false;
            bool hasLower = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsLower(c)) hasLower = true;
            }
            return hasUpper && hasLower;
        }

    }
}
