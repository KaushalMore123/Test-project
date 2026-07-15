using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_job_pathway
{
    public int id { get; set; }

    public string pathway_name { get; set; } = null!;

    public string? description { get; set; }

    public string? status { get; set; }
}
