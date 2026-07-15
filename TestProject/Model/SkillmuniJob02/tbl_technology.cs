using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_technology
{
    public int id { get; set; }

    public string technology_name { get; set; } = null!;

    public string? status { get; set; }
}
