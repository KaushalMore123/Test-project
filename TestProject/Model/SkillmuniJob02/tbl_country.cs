using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_country
{
    public int id { get; set; }

    public string sortname { get; set; } = null!;

    public string name { get; set; } = null!;

    public string? status { get; set; }
}
