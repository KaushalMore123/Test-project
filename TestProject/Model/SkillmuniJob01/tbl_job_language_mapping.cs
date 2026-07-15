using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_job_language_mapping
{
    public int id { get; set; }

    public int? job_id { get; set; }

    public int? language_id { get; set; }

    public string? preference { get; set; }

    public string? status { get; set; }

    public string? custom_language { get; set; }
}
