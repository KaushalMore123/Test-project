using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_user_experience
{
    public int id_user_experience { get; set; }

    public int user_id { get; set; }

    public int? industry_id { get; set; }

    public string? custom_industry { get; set; }

    public int? category_id { get; set; }

    public string? custom_category { get; set; }

    public int? role_id { get; set; }

    public string? custom_role { get; set; }

    public int? total_experience_years { get; set; }

    public int? total_experience_months { get; set; }

    public string? employment_type { get; set; }

    public string? organisation_name { get; set; }

    public string? job_description { get; set; }

    public DateTime? start_date { get; set; }

    public DateTime? end_date { get; set; }

    public string status { get; set; } = null!;

    public DateTime created_time { get; set; }
}
