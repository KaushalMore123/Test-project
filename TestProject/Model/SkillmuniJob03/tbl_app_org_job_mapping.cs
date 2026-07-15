using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_app_org_job_mapping
{
    public int id { get; set; }

    public int? org_id { get; set; }

    public int? job_id { get; set; }

    public string? status { get; set; }
}
