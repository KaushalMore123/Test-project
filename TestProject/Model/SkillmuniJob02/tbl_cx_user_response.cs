using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_cx_user_response
{
    public int id { get; set; }

    public int assessment_id { get; set; }

    public int user_id { get; set; }

    public int question_id { get; set; }

    public int attempt_no { get; set; }

    public int? selected_option_id { get; set; }

    public string? typed_text { get; set; }

    public bool? is_correct { get; set; }

    public int? time_taken_seconds { get; set; }

    public DateTime? created_at { get; set; }
}
