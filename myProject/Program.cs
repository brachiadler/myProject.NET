
using MedicalEquipment.Data;
using MedicalEquipment.Models;

internal class Program
{
    static void Main(string[] args)
    {
        //הוספה
        int? id = AddBorrower(
            "Avi", "0501234567", "Jerusalem");

        if (id == null)
            return;

        // קריאה
        List<Borrower>? borrowers = GetAllBorrowers();

        if (borrowers != null)
        {
            foreach (Borrower b in borrowers)
            {
                Console.WriteLine(
                    $"{b.Id}: {b.FullName} - {b.City}");
            }
        }

        // עדכון
        UpdateBorrower(id.Value, "Haifa");

        // מחיקה
        DeleteBorrower(id.Value);
    }

    // יצירה
    static int? AddBorrower(
        string name, string phone, string city)
    {
        try
        {
            using (AppDbContext context = new AppDbContext())
            {
                Borrower borrower = new Borrower()
                {
                    FullName = name,
                    Phone = phone,
                    City = city
                };

                context.Borrowers.Add(borrower);
                context.SaveChanges();

                Console.WriteLine("Borrower added!");
                return borrower.Id;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }

    // קריאה
    static List<Borrower>? GetAllBorrowers()
    {
        try
        {
            using (AppDbContext context = new AppDbContext())
            {
                List<Borrower> borrowers =
                    context.Borrowers.ToList();

                return borrowers;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }

    // עדכון
    static bool UpdateBorrower(int id, string newCity)
    {
        try
        {
            using (AppDbContext context = new AppDbContext())
            {
                Borrower? borrower = context.Borrowers.Find(id);

                if (borrower == null)
                    return false;

                borrower.City = newCity;
                context.SaveChanges();

                Console.WriteLine("Borrower updated!");
                return true;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
    }

    //מחיקה
    static bool DeleteBorrower(int id)
    {
        try
        {
            using (AppDbContext context = new AppDbContext())
            {
                Borrower? borrower = context.Borrowers.Find(id);

                if (borrower == null)
                    return false;

               
                if (context.Loans.Any(l => l.BorrowerId == id))
                    return false;

                context.Borrowers.Remove(borrower);
                context.SaveChanges();

                Console.WriteLine("Borrower deleted!");
                return true;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
    }
}
