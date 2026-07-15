using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_cx_passage
{
    public int id { get; set; }

    public int assessment_id { get; set; }

    public string? passage_text { get; set; }

    public int? attempt_number { get; set; }

    public string? status { get; set; }

    public DateTime? created_at { get; set; }
}
