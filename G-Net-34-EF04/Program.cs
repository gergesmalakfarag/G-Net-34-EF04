using G_Net_34_EF04;
using G_Net_34_EF04.Models;
using Microsoft.EntityFrameworkCore;

namespace G_Net_34_EF04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ApplicationDbContext dbContext = new();

            #region 1. Create (Seeding Initial Data)
            if (!dbContext.Branches.Any())
            {
                #region Branch & Manager (1:1)
                var mainBranch = new Branch
                {
                    Name = "Main Branch - Zagazig",
                    Address = "Al-Moafaza St, Zagazig",
                    PhoneNumber = "01280000001"
                };

                var manager01 = new Manager
                {
                    FullName = "Ahmed Mohamed",
                    Email = "ahmed.m@bank.com",
                    PhoneNumber = "01012345678",
                    HireDate = DateTime.Now,
                    Branch = mainBranch
                };

                dbContext.Branches.Add(mainBranch);
                dbContext.Managers.Add(manager01);
                #endregion

                #region Customer & Account (M:M)
                var customer01 = new Customer
                {
                    FullName = "Yassin Ali",
                    Email = "yassin@gmail.com",
                    PhoneNumber = "01200000010",
                    Address = "Zagazig",
                    DateOfBirth = new DateTime(1995, 10, 20),
                    NationalId = "29510200000001",
                    CustomerType = "Individual"
                };

                var account01 = new Account
                {
                    AccountNumber = "ACC-1001",
                    CurrentBalance = 50000m,
                    AccountType = "Savings",
                    OpeningDate = DateTime.Now,
                    Branch = mainBranch
                };

                dbContext.Customers.Add(customer01);
                dbContext.Accounts.Add(account01);
                dbContext.SaveChanges();

                var accountLink = new AccountCustomer
                {
                    AccountNumber = account01.AccountNumber,
                    CustomerId = customer01.Id,
                    OwnershipType = "Primary holder",
                    OwnershipStartDate = DateTime.Now,
                    AccountStatus = "Active"
                };
                dbContext.AccountCustomers.Add(accountLink);
                #endregion

                #region Transactions (1:M)
                var transaction01 = new Transaction
                {
                    Amount = 5000,
                    TransactionType = "Deposit",
                    TransactionDate = DateTime.Now,
                    Note = "Initial Deposit",
                    AccountNumber = account01.AccountNumber
                };
                dbContext.Transactions.Add(transaction01);
                #endregion

                dbContext.SaveChanges();
                Console.WriteLine("Data Seeded Successfully!");
            }
            #endregion

            #region Part 03: Functional Operations via Interactive Menu
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("National Bank Management");
                Console.WriteLine("===================================");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.Write("\nEnter choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    Thread.Sleep(1500);
                    continue;
                }

                switch (choice)
                {
                    case 1: AddCustomer(dbContext); break;
                    case 2: OpenAccount(dbContext); break;
                    case 3: UpdateAccountStatus(dbContext); break;
                    case 4: RemoveAccount(dbContext); break;
                    case 5: ListCustomers(dbContext); break;
                    case 0: exit = true; break;
                    default: Console.WriteLine("Invalid choice!"); break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to return to the menu...");
                    Console.ReadKey();
                }
            }
            #endregion
        }

        #region Menu Logic Methods

        static void AddCustomer(ApplicationDbContext db)
        {
            Console.WriteLine("\n--- Add New Customer ---");
            Console.Write("Full Name: "); string name = Console.ReadLine();
            Console.Write("National ID: "); string nId = Console.ReadLine();
            Console.Write("Date of Birth (yyyy-MM-dd): "); DateTime dob;
            while (!DateTime.TryParse(Console.ReadLine(), out dob)) Console.Write("Invalid date! Use (yyyy-MM-dd): ");

            Console.Write("Email: "); string email = Console.ReadLine();
            Console.Write("Phone: "); string phone = Console.ReadLine();
            Console.Write("Address: "); string address = Console.ReadLine();
            Console.WriteLine("Customer Type: 1) Individual 2) Business");
            string type = Console.ReadLine() == "1" ? "Individual" : "Business";

            var customer = new Customer { FullName = name, NationalId = nId, DateOfBirth = dob, Email = email, PhoneNumber = phone, Address = address, CustomerType = type };
            db.Customers.Add(customer);
            db.SaveChanges();
            Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
        }

        static void OpenAccount(ApplicationDbContext db)
        {
            Console.WriteLine("\n--- Open New Account ---");
            Console.Write("Account Number: "); string accNum = Console.ReadLine();
            Console.WriteLine("Account Type: 1) Savings 2) Current 3) Business");
            string accType = Console.ReadLine() switch { "1" => "Savings", "2" => "Current", _ => "Business" };

            Console.Write("Branch Code (e.g., 1): "); int branchCode = GetValidInt();
            Console.Write("Customer Id: "); int cId = GetValidInt();

            var branchExists = db.Branches.Any(b => b.Code == branchCode);
            var customerExists = db.Customers.Any(c => c.Id == cId);

            if (branchExists && customerExists)
            {
                var acc = new Account { AccountNumber = accNum, AccountType = accType, BranchId = branchCode, OpeningDate = DateTime.Now, CurrentBalance = 0 };
                db.Accounts.Add(acc);
                db.SaveChanges();

                db.AccountCustomers.Add(new AccountCustomer { AccountNumber = accNum, CustomerId = cId, OwnershipType = "Primary", OwnershipStartDate = DateTime.Now, AccountStatus = "Active" });
                db.SaveChanges();
                 Console.WriteLine($"Account '{accNum}' created and linked to customer {cId}."); 
            }
            else
            {
                Console.WriteLine("Error: Branch or Customer does not exist!");
            }
        }

        static void UpdateAccountStatus(ApplicationDbContext db)
        {
            Console.WriteLine("\n--- Update Account Status ---");
            Console.Write("Account Number: "); string accNum = Console.ReadLine();
            Console.Write("Customer Id: "); int cId = GetValidInt();

            var link = db.AccountCustomers.FirstOrDefault(ac => ac.AccountNumber == accNum && ac.CustomerId == cId);

            if (link != null)
            {
                Console.WriteLine("New Status: 1) Active 2) Closed");
                string choice = Console.ReadLine();
                link.AccountStatus = choice == "1" ? "Active" : "Closed";
                db.SaveChanges();
                Console.WriteLine($"Status updated to {link.AccountStatus}."); 
            }
            else
            {
                Console.WriteLine("Error: Link between this Account and Customer not found!");
            }
        }

        static void RemoveAccount(ApplicationDbContext db)
        {
            Console.WriteLine("\n--- Remove Account From Customer ---");
            Console.Write("Account Number: "); string accNum = Console.ReadLine();
            Console.Write("Customer Id: "); int cId = GetValidInt();

            var link = db.AccountCustomers.FirstOrDefault(ac => ac.AccountNumber == accNum && ac.CustomerId == cId);

            if (link != null)
            {
                db.AccountCustomers.Remove(link);
                db.SaveChanges();
                 Console.WriteLine("Ownership link deleted."); 

                bool otherOwnersExist = db.AccountCustomers.Any(ac => ac.AccountNumber == accNum);
                if (!otherOwnersExist)
                {
                    var account = db.Accounts.Find(accNum);
                    if (account != null)
                    {
                        db.Accounts.Remove(account);
                        db.SaveChanges();
                        Console.WriteLine($"That was the last owner, account '{accNum}' was also removed."); 
                    }
                }
            }
            else
            {
                Console.WriteLine("Error: Ownership record not found.");
            }
        }

        static void ListCustomers(ApplicationDbContext db)
        {
            Console.WriteLine("\n--- All Customers ---");
            var customers = db.Customers.Include(c => c.AccountCustomers).ThenInclude(ac => ac.Account).ToList();

            foreach (var c in customers)
            {
                 Console.WriteLine($"#{c.Id} {c.FullName} ({c.CustomerType})"); 
                if (c.AccountCustomers.Any())
                {
                    foreach (var ac in c.AccountCustomers)
                    {
                         Console.WriteLine($"   {ac.AccountNumber} - {ac.Account.AccountType} | Balance: {ac.Account.CurrentBalance:N2} | {ac.AccountStatus}"); 
                    }
                }
                else
                {
                    Console.WriteLine("   (no accounts)"); 
                }
            }
        }

        static int GetValidInt()
        {
            int result;
            while (!int.TryParse(Console.ReadLine(), out result))
            {
                Console.Write("Invalid input! Please enter a valid number: "); 
            }
            return result;
        }

        #endregion
    }
}