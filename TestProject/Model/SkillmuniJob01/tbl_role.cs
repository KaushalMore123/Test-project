using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_role
{
    public int id { get; set; }

    public int? category_id { get; set; }

    public string role { get; set; } = null!;

    public string? description { get; set; }

    public int? position { get; set; }

    public string? status { get; set; }
}
