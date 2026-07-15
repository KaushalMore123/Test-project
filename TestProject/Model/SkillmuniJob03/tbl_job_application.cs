using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_job_application
{
    public int id { get; set; }

    public int? candidate_id { get; set; }

    public int? job_id { get; set; }

    public int? career_fest_id { get; set; }

    public DateTime? application_date { get; set; }

    public string? application_status { get; set; }

    public string? status { get; set; }
}
