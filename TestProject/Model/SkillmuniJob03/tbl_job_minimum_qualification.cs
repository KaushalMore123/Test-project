using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_job_minimum_qualification
{
    public int id { get; set; }

    public int? level_id { get; set; }

    public int? qualification_id { get; set; }

    public int? branch_id { get; set; }

    public string? specialization { get; set; }

    public string? other_qualification { get; set; }

    public string? other_branch { get; set; }

    public string? other_level { get; set; }

    public string? status { get; set; }
}
