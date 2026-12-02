using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace MedicalEquipment.Models;

public class EquipmentItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string SerialNumber { get; set; } = string.Empty;

    public string Status { get; set; } = "Available";

    public int BranchId { get; set; }

    public virtual Branch Branch { get; set; } = null!;
}


