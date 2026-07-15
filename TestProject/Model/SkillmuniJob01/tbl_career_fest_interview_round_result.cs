using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_career_fest_interview_round_result
{
    public int id { get; set; }

    public int interview_round_id { get; set; }

    public int candidate_id { get; set; }

    public string? result { get; set; }

    public string? feedback { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public int? updated_by { get; set; }
}
