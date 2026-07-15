using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_job_certification_mapping
{
    public int id { get; set; }

    public int? job_id { get; set; }

    public int? certification_id { get; set; }

    public string? status { get; set; }
}
