using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_certification
{
    public int id { get; set; }

    public string title { get; set; } = null!;

    public string? certificate_organization { get; set; }

    public string? status { get; set; }

    public string? position { get; set; }
}
