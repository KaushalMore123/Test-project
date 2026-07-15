using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class jobportal_user
{
    public int user_id { get; set; }

    public int job_organization_id { get; set; }

    public int app_organization_id { get; set; }

    public int? is_org_Created { get; set; }

    public string username { get; set; } = null!;

    public string password { get; set; } = null!;

    public string email { get; set; } = null!;

    public string? mobilenumber { get; set; }

    public string role { get; set; } = null!;

    public string? status { get; set; }

    public virtual tbl_job_org job_organization { get; set; } = null!;
}
