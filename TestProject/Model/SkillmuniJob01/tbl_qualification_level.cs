using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_qualification_level
{
    public int id { get; set; }

    public string level { get; set; } = null!;

    public string? position { get; set; }

    public string? status { get; set; }
}
