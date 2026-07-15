using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_cx_assessmnt_log
{
    public int id { get; set; }

    public int assessmnt_id { get; set; }

    public int user_id { get; set; }

    public int attempt_no { get; set; }

    public string? status { get; set; }

    public DateTime? updated_date_time { get; set; }

    public int? score { get; set; }
}
