using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_career_fest_interview_schedule
{
    public int id { get; set; }

    public int interview_slot_id { get; set; }

    public int candidate_id { get; set; }

    public DateTime interview_date { get; set; }

    public string? interview_mode { get; set; }

    public string? interview_status { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public int? updated_by { get; set; }
}
