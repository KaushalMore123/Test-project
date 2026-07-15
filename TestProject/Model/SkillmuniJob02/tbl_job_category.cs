using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_job_category
{
    public int id { get; set; }

    public int? industry_id { get; set; }

    public string category_name { get; set; } = null!;

    public string? description { get; set; }

    public int? position { get; set; }

    public string? status { get; set; }
}
