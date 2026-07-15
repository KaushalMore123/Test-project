using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_language
{
    public int id { get; set; }

    public int? country_id { get; set; }

    public string language_name { get; set; } = null!;

    public string? status { get; set; }
}
