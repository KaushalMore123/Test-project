using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_category_job_mapping
{
    public int id_category_job_mapping { get; set; }

    public int category_id { get; set; }

    public int job_id { get; set; }

    public string status { get; set; } = null!;

    public int? created_by { get; set; }

    public DateTime created_at { get; set; }

    public int? updated_by { get; set; }

    public DateTime? updated_at { get; set; }
}
