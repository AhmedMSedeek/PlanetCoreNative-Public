using System;
using System.Collections.Generic;

namespace PlanetCoreNative.DAL.ORM;

public partial class Setting
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Value { get; set; } = null!;
}
