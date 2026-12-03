using Penny;
Console.WriteLine(DateTime.Now);

Console.WriteLine("Penny- Expense Tracker Console Application");

bool flag = true;

ExpenseManager manager = new ExpenseManager();
while (flag)
{
    Console.WriteLine("Main Menu");
    Console.WriteLine(" 1.Add Item\n 2.See all items\n 3.Delete one item\n 4.Search an item\n 5.Update an item \n 6.Delete all\n 7. Exit ");

    Console.Write("What is your choice? ");
    string userChoice = Console.ReadLine();
    bool success = int.TryParse(userChoice, out int userNumber);

    if (success == true)
    {
        switch (userNumber)
        {
            case 1:
                Console.WriteLine("ADD ITEM:");
                Console.Write("Please enter Name");
                string name = Console.ReadLine() ?? "";

                Console.Write("Please enter price: ");
                string priceInput = Console.ReadLine() ?? "";

                Console.Write("Is it todays date?(Y/N): ");
                string userDate = Console.ReadLine() ?? "";

                DateTime date = DateTime.Now;
                bool dateIsValid = true;
               
               if (userDate.Trim().ToLower() != 'y')
                {
                    Console.Write("Enter the date (e.g. 2026-12-03):");
                    string dateInput = Console.ReadLine() ?? "";
                    dateIsValid = DateTime.TryParse(dateInput,out date);
                }
                
                if(!decimal.TryParse(priceInput, out decimal price))
                {
                    Console.WriteLine("Invalid price!");
                }
                else if(!dateIsValid){
                    Console.WriteLine("Invalid date!");
                }
                else
                {
                    Expense ? added = manager.Add(name,price,date);

                    if(added == null)
                    {
                        Console.WriteLine("Could not add: name can't be emptyand price must be above 0. ");
                    }
                    else
                    {
                        Console.WriteLine($"Added {added.Name} with Id {added.Id}");
                    }
                }
                break;
        

            case 2:
                Console.WriteLine("See all items selected");
                break;

            case 3:
                Console.Write("Enter the item number you want to delete: ");
                string userId = Console.ReadLine()
                bool success2 = int.TryParse(userId, out int userIdNumber);
                if (success2)
                {
                    manager.Delete(userIdNumber);
                }
                break;

            case 4:
                Console.WriteLine("Search an itemselected");
                break;

            case 5:
                Console.WriteLine("Update an item selected");
                break;

            case 6:
                Console.WriteLine("Delete all selected");
                break;

            case 7:
                Console.WriteLine("EXIT selected");
                flag = false;
                break;

            default:
                Console.WriteLine("Incorrect option. Please select 1 to 7");
                break;
        }
    }
    else
    {
        Console.WriteLine("Incorrect option.. Please select the correct option.");
    }

}


