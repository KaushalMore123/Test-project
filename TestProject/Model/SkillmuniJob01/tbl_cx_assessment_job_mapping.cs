using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_cx_assessment_job_mapping
{
    public int id { get; set; }

    public int? id_job { get; set; }

    public int? id_industry { get; set; }

    public int? assessment_id { get; set; }

    public int? percentage { get; set; }
}
