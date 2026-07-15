using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_city
{
    public int id { get; set; }

    public string name { get; set; } = null!;

    public int state_id { get; set; }

    public string? status { get; set; }
}
