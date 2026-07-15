using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_career_fest_interview_round
{
    public int id { get; set; }

    public int interview_schedule_id { get; set; }

    public int round_number { get; set; }

    public string round_type { get; set; } = null!;

    public DateTime round_date { get; set; }

    public string? round_status { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public int? updated_by { get; set; }
}
