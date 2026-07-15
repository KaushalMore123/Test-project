using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_cx_result_typing
{
    public int id { get; set; }

    public int assessment_id { get; set; }

    public int user_id { get; set; }

    public int attempt_no { get; set; }

    public int? total_words { get; set; }

    public int? time_taken_seconds { get; set; }

    public int? wpm { get; set; }

    public decimal? accuracy { get; set; }

    public DateTime? created_at { get; set; }
}
