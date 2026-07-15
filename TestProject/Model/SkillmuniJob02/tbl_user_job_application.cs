using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_user_job_application
{
    public int ApplicationId { get; set; }

    public int UserId { get; set; }

    public int JobId { get; set; }

    public int Status { get; set; }

    public DateTime AppliedDate { get; set; }

    public DateTime UpdatedAt { get; set; }
}
