using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_job_org
{
    public int id { get; set; }

    public string name { get; set; } = null!;

    public string? email { get; set; }

    public string? description { get; set; }

    public string? contact_number { get; set; }

    public string? logo { get; set; }

    public string? website { get; set; }

    public int? industry_type_id { get; set; }

    public string? social_media { get; set; }

    public string? head_office_address { get; set; }

    public int? employee_count { get; set; }

    public string? status { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? Updated_at { get; set; }

    public virtual ICollection<jobportal_user> jobportal_users { get; set; } = new List<jobportal_user>();
}
