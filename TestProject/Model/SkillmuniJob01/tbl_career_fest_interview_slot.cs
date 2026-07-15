using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_career_fest_interview_slot
{
    public int id { get; set; }

    public int career_fest_id { get; set; }

    public int job_id { get; set; }

    public DateTime slot_start_time { get; set; }

    public DateTime slot_end_time { get; set; }

    public int? max_candidates_allowed { get; set; }

    public int? candidates_booked { get; set; }

    public bool? status { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public int? updated_by { get; set; }
}
