using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientApp
{
    class BorrowerStore
    {
        public static ObservableCollection<Borrower> Borrowers { get; } = new()
    {
        new Borrower { FullName = "ברכי", Phone = "0987654321", City = "אלעד" }
    };
    }
}
