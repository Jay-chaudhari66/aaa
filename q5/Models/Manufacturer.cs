using System;
using System.Collections.Generic;

namespace q5.Models;

public partial class Manufacturer
{
    public int ManufacturerId { get; set; }

    public string ManufacturerName { get; set; } = null!;

    public virtual ICollection<MobileInfo> MobileInfos { get; set; } = new List<MobileInfo>();
}
