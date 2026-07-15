using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_qualification
{
    public int id { get; set; }

    public string title { get; set; } = null!;

    public int? level_id { get; set; }

    public int? country_id { get; set; }

    public int? position { get; set; }

    public bool? has_branch { get; set; }

    public string? status { get; set; }
}
