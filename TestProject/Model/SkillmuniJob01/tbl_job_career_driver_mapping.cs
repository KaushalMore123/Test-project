using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_job_career_driver_mapping
{
    public int id { get; set; }

    public int? job_id { get; set; }

    public int? career_driver_id { get; set; }

    public string? status { get; set; }
}
