using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_job_type
{
    public int id { get; set; }

    public string job_type { get; set; } = null!;

    public string? status { get; set; }
}
