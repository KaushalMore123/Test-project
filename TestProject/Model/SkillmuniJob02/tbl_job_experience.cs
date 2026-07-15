using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_job_experience
{
    public int id { get; set; }

    public int? months { get; set; }

    public int? years { get; set; }

    public bool? is_relevant { get; set; }

    public int? job_type_id { get; set; }

    public string? status { get; set; }
}
