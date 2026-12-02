using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Models;
using DAL.Data;

namespace DAL
{
    public class BorrowerDAL
    {
        private readonly AppDbContext _context;

        public BorrowerDAL(AppDbContext context)
        {
            _context = context;
        }

        public List<Borrower> GetAll()
        {
            return _context.Borrowers.ToList();
        }

        public Borrower? GetById(int id)
        {
            return _context.Borrowers.Find(id);
        }

        public void Add(Borrower borrower)
        {
            _context.Borrowers.Add(borrower);
            _context.SaveChanges();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public bool HasLoans(int id)
        {
            return _context.Loans.Any(
                loan => loan.BorrowerId == id);
        }

        public void Delete(Borrower borrower)
        {
            _context.Borrowers.Remove(borrower);
            _context.SaveChanges();
        }
    }
}

