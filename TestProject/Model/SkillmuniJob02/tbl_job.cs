using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_job
{
    public int id { get; set; }

    public int? org_id { get; set; }

    public string title { get; set; } = null!;

    public decimal? min_salary { get; set; }

    public decimal? max_salary { get; set; }

    public string? job_description { get; set; }

    public string? job_requirements { get; set; }

    public string? id_job_doc { get; set; }

    public int? job_shift_id { get; set; }

    public int? enquiry_person_id { get; set; }

    public int? job_location_id { get; set; }

    public int? job_type_id { get; set; }

    public int? qualification_id { get; set; }

    public int? experience_id { get; set; }

    public string? status { get; set; }

    public string work_mode { get; set; } = null!;
}
