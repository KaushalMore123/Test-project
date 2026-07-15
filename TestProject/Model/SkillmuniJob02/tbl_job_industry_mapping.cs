using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_job_industry_mapping
{
    public int id { get; set; }

    public int? job_id { get; set; }

    public int? industry_id { get; set; }

    public string? other { get; set; }

    public string? status { get; set; }
}
