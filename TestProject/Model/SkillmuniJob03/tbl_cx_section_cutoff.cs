using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_cx_section_cutoff
{
    public int id { get; set; }

    public int job_id { get; set; }

    public int assessment_id { get; set; }

    public int section_id { get; set; }

    public decimal percentage { get; set; }

    public string status { get; set; } = null!;

    public DateTime created_at { get; set; }

    public DateTime? updated_at { get; set; }
}
