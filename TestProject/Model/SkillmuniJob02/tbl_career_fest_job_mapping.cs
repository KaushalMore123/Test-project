using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_career_fest_job_mapping
{
    public int id { get; set; }

    public int job_id { get; set; }

    public int career_fest_id { get; set; }

    public bool? status { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public int? updated_by { get; set; }
}
