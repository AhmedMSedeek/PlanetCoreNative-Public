using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class PackageType
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Package> Packages { get; set; } = new List<Package>();
}
