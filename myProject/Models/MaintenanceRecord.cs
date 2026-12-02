using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MedicalEquipment.Models;

public class MaintenanceRecord
{
    public int Id { get; set; }

    public int EquipmentItemId { get; set; }

    public virtual EquipmentItem EquipmentItem { get; set; } = null!;

    public string ActivityType { get; set; } = string.Empty;

    public DateTime PerformedAt { get; set; }

    public DateTime? NextDueDate { get; set; }

    public string Result { get; set; } = string.Empty;
}
