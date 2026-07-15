using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_user_job_profile_status
{
    public int id { get; set; }

    public int? user_id { get; set; }

    public int? current_step { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }
}
