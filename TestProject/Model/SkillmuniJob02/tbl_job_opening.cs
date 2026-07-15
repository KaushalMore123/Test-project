using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_job_opening
{
    public int id { get; set; }

    public int? job_id { get; set; }

    public bool? any_gender { get; set; }

    public int? male_openings { get; set; }

    public int? female_openings { get; set; }

    public int? male_closed { get; set; }

    public int? female_closed { get; set; }

    public int? total_openings { get; set; }

    public int? total_closed { get; set; }

    public DateTime? start_time { get; set; }

    public DateTime? expiry_time { get; set; }

    public string? status { get; set; }
}
