using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_career_driver
{
    public int id { get; set; }

    public string driver_name { get; set; } = null!;

    public string? shortname { get; set; }

    public string? focus { get; set; }

    public string? definition { get; set; }

    public string? strength_zone { get; set; }

    public string? recommended_career_families { get; set; }

    public string? status { get; set; }

    public string? image { get; set; }
}
