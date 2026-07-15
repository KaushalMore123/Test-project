using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_skill
{
    public int id { get; set; }

    public string skill_name { get; set; } = null!;

    public string? skill_type { get; set; }

    public int? industry_id { get; set; }

    public string? status { get; set; }

    public string? image { get; set; }
}
