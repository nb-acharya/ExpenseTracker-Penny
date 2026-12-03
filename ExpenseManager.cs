
namespace Penny;

public class ExpenseManager
{
    private readonly List<Expense> _expenses = new List<Expense>();
    private int _nextId = 1;

    public Expense? Add(string name, decimal price, DateTime date)
    {
        if (string.IsNullOrWhiteSpace(name) || price <= 0)
        {
            return null;
        }

        var expense = new Expense
        {
            Id = _nextId,
            Name = name.Trim(),
            Price = price,
            Date = date
        };

        _nextId++;
        _expenses.Add(expense);

        return expense; 
    }

    // public bool Delete(int id)
    // {
    //     Expense? expense = _expenses.Find(e => e.Id == id);

    //     if (expense == null)
    //     {
    //         return false;
    //     }

    //     _expenses.Remove(expense);

    //     return true;
    // }

    // public List<Expense> GetAll()
    // {
    //     return new List<Expense>(_expenses);
    // }
}
