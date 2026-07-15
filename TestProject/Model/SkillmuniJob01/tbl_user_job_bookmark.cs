using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_user_job_bookmark
{
    public int id { get; set; }

    public int user_id { get; set; }

    public int job_id { get; set; }

    public bool? status { get; set; }

    public DateTime? created_at { get; set; }
}
