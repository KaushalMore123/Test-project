using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_cx_question
{
    public int id { get; set; }

    public int assessment_id { get; set; }

    public int? section_id { get; set; }

    public int? passage_id { get; set; }

    public string question_text { get; set; } = null!;

    public string question_type { get; set; } = null!;

    public int? attempt_number { get; set; }

    public int? marks { get; set; }

    public string? status { get; set; }

    public DateTime? created_at { get; set; }
}
