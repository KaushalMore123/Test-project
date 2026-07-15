using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_state
{
    public ulong my_row_id { get; set; }

    public int? id { get; set; }

    public string? name { get; set; }

    public int? country_id { get; set; }
}
