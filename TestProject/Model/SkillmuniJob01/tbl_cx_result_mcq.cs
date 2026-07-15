using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_cx_result_mcq
{
    public int id { get; set; }

    public int assessment_id { get; set; }

    public int user_id { get; set; }

    public int attempt_no { get; set; }

    public int? total_questions { get; set; }

    public int? correct_answers { get; set; }

    public int? total_marks { get; set; }

    public int? obtained_marks { get; set; }

    public decimal? percentage { get; set; }

    public int? time_taken_seconds { get; set; }

    public DateTime? created_at { get; set; }
}
