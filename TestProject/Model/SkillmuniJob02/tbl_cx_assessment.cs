using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_cx_assessment
{
    public int id { get; set; }

    public int org_id { get; set; }

    public int industry_id { get; set; }

    public string assessment_name { get; set; } = null!;

    public string? description { get; set; }

    public string assessment_type { get; set; } = null!;

    public int? total_marks { get; set; }

    public int? duration_minutes { get; set; }

    public string? status { get; set; }

    public DateTime? created_at { get; set; }

    public int? max_attempt { get; set; }
}
