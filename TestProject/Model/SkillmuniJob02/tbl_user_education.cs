using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_user_education
{
    public int id { get; set; }

    public int user_id { get; set; }

    public int? highest_qualification_id { get; set; }

    public string? custom_highest_qualification { get; set; }

    public int? qualification_branch_id { get; set; }

    public string? custom_qualification_branch { get; set; }

    public string? specialisation { get; set; }

    public string? high_school_name { get; set; }

    public short? last_school_year_completed { get; set; }

    public string? current_employment_status { get; set; }

    public string? status { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }
}
