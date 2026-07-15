using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_user_technology_mapping
{
    public int user_id { get; set; }

    public int technology_id { get; set; }

    public string status { get; set; } = null!;
}
