using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_qualification_branch
{
    public int id { get; set; }

    public string title { get; set; } = null!;

    public int? qualification_id { get; set; }

    public int? position { get; set; }

    public string? status { get; set; }
}
