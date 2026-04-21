namespace Bank_App
{
    internal class Program
    {
        static int bala = 0;

        static Dictionary<string, string> users = new Dictionary<string, string>()
        {
            {"tolu7", "password"},
            {"tolu8", "pass"}
        };

        static void CreateAccount()
        {
            Console.Write("Please enter your desired username: ");
            string username = Console.ReadLine();
            if (users.ContainsKey(username))
            {
                Console.WriteLine("Username already exists!");
                CreateAccount();
                return;
            }
            Console.Write("Please enter your desired password: ");
            string password = Console.ReadLine();
            Console.Write("Please confirm your password: ");
            string confirmPassword = Console.ReadLine();
            if (password != confirmPassword)
            {
                Console.WriteLine("Passwords do not match. Please try again.");
                CreateAccount(); // Retry account creation
                return;
            }
            // Here you would typically save the new account details to a database
            users.Add(username, password);
            Console.WriteLine("Account created successfully! Please log in with your new credentials.");
            Login(); // Redirect to login after account creation
        }
        static void Login()
        {
            Console.Write("Please enter your username: ");
            string username = Console.ReadLine();
            Console.Write("Please enter your password: ");
            string password = Console.ReadLine();

            if (users.TryGetValue(username, out string storedPassword) && storedPassword == password)
            {
                Console.WriteLine("Login successful!");
                // Proceed to the main menu or dashboard
            }
            else
            {
                Console.WriteLine("Invalid username or password.");
                Console.Write("Do you want to try again or you want to create a new account? (try/new): ");
                string answer = Console.ReadLine();
                if (answer.ToLower() == "new")
                {
                    CreateAccount();
                }
                else
                {
                    Login(); // Retry login
                }
            }
        }

        static void balance()
        {
            Console.WriteLine($"Your account balance is: ${bala}: ");
        }

        static void deposit()
        {
            Console.Write("Please enter the amount to deposit: ");
            string amount = Console.ReadLine();
            if (int.TryParse(amount, out int depositAmount))
            {
                // Here you would typically update the balance in a database
                Console.WriteLine($"You have deposited ${depositAmount}");
                bala += depositAmount; // Update the balance variable
                balance();
            }
            else
            {
                Console.WriteLine("Invalid amount. Please enter a numeric value.");
                deposit(); // Retry deposit
            }           
        }

        static void withdraw()
        {
            Console.Write("Please enter the amount to withdraw: ");
            string amount = Console.ReadLine();
            if (int.TryParse(amount, out int withdrawAmount))
            {
                if (withdrawAmount <= bala)
                {
                    // Here you would typically update the balance in a database
                    Console.WriteLine($"You have withdrawn ${withdrawAmount}");
                    bala -= withdrawAmount; // Update the balance variable
                    balance();
                }
                else
                {
                    Console.WriteLine("Insufficient funds. Please enter a smaller amount.");
                    withdraw(); // Retry withdrawal
                }
            }
            else
            {
                Console.WriteLine("Invalid amount. Please enter a numeric value.");
                withdraw(); // Retry withdrawal
            }
        }

        static void view()
        {
            Console.WriteLine("Please select an option:");
            Console.WriteLine("1. View Account Balance");
            Console.WriteLine("2. Deposit Funds");
            Console.WriteLine("3. Withdraw Funds");
            Console.WriteLine("4. Exit");
            Console.Write("Please enter your choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                balance();
                retryview();
            }
            else if (choice == "2")
            {
                deposit();
                retryview();
            }
            else if (choice == "3")
            {
                withdraw();
                retryview();
            }
            else if (choice == "4")
            {
                Console.WriteLine("Thank you for using the Bank App. Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
                view();
            }
          
        }

        static void retryview()
        {
            Console.Write("Do you want to perform another transaction? (yes/no): ");
            string answer = Console.ReadLine();
            if (answer.ToLower() == "yes")
            {
                view(); // Call the view method again for another transaction
            }
            else
            {
                Console.WriteLine("Thank you for using the Bank App. Goodbye!");
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Login();
            Console.WriteLine("Welcome to the Bank App!");
            view();
           
        }
    }
}
