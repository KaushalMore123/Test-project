using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_cx_section
{
    public int id { get; set; }

    public string name { get; set; } = null!;

    public string? description { get; set; }

    public int cx_assessment_id { get; set; }

    public string? status { get; set; }

    public DateTime? created_at { get; set; }
}
