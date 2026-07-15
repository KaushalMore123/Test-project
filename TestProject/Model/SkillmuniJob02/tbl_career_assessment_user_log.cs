using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_career_assessment_user_log
{
    public int id { get; set; }

    public int? user_id { get; set; }

    public int? statement_id { get; set; }

    public int? driver_id { get; set; }

    public string? status { get; set; }

    public DateTime? created_at { get; set; }

    public int? score { get; set; }

    public int? attempt_number { get; set; }
}
