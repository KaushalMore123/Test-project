using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_cx_option
{
    public int id { get; set; }

    public int question_id { get; set; }

    public string? option_text { get; set; }

    public bool? is_correct { get; set; }

    public string? status { get; set; }

    public DateTime? created_at { get; set; }
}
