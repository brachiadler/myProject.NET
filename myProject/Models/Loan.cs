using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MedicalEquipment.Models;

public class Loan
{
    public int Id { get; set; }

    public int BorrowerId { get; set; }
    public virtual Borrower Borrower { get; set; } = null!;

    public int EquipmentItemId { get; set; }
    public virtual EquipmentItem EquipmentItem { get; set; } = null!;

    public DateTime LoanDate { get; set; }

    public DateTime DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }
}

