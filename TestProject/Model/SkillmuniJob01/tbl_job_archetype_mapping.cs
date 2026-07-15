using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_job_archetype_mapping
{
    public int id { get; set; }

    public int archetype_id { get; set; }

    public int? id_job { get; set; }

    public string? status { get; set; }
}
