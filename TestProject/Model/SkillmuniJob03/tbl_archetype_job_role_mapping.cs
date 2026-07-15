using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_archetype_job_role_mapping
{
    public int id { get; set; }

    public int archetype_id { get; set; }

    public int job_role_id { get; set; }

    public DateTime? created_at { get; set; }
}
