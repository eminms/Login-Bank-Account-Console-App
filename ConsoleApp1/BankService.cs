
namespace ConsoleApp1
{
    public class BankService
    {
        public Bank bank;
        public int NextId = 1;
        public BankService(Bank bank)
        {
            this.bank = bank;
        }
        public User Register(string name, string surname, string email, string password, bool isAdmin)
        {
            if (name.Length < 3 || surname.Length < 3)
            {
                Console.WriteLine("Name ve Surname min 3 simvol olmalidir!");
                return null;
            }
            if (!IsValidEmail(email))
            {
                Console.WriteLine("Email yanlisdir!");
                return null;
            }

            bool emailVar = false;

            foreach (var item in bank.users)
            {
                if (item.Email == email)
                {
                    emailVar = true;
                    break;
                }
            }

            if (emailVar)
            {
                Console.WriteLine("Bu email artıq movcuddur!");
                return null;
            }

            if (!IsValidPassword(password))
            {
                Console.WriteLine("Parol yanlisdir!");
                return null;
            }

            var user = new User
            {
                Id = NextId++,
                Name = name,
                Surname = surname,
                Email = email,
                Password = password,
                IsAdmin = isAdmin,
            };

            bank.users.Add(user);
            return user;
        }

        public bool IsValidEmail(string email)
        {
            return email.IndexOf("@") == 1;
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
        public User Login(string email, string password)
        {
            foreach (var item in bank.users)
            {
                if(item.Email == email&& item.Password == password)
                {
                    if(item.IsBlocked)
                    {
                        Console.WriteLine("Istifadeci bloklanib!");
                        return null;
                    }
                    item.IsLogged = true;
                    return item;
                } 
            }
            return null;
        }
        public User FindUser(string email)
        {
            foreach (var item in bank.users)
            {
                if (item.Email == email)
                    return item;
            }
            return null;
        }

        public void BlockUser(string email)
        {
            User user=FindUser(email);
            if (user != null)
            {
                user.IsBlocked = true;
                Console.WriteLine("Istifadeci bloklandi!");
            }
            else
            {
                Console.WriteLine("Istifadeci tapilmadi");
            }
        }
        public void UserList()
        {
            foreach (var item in bank.users)
            {
                Console.WriteLine($"Istifadeci adi:{item.Name} Soyadi{item.Surname}");
            }
        }
    }
}
