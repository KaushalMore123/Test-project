using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_org_saved_candidate
{
    public int id { get; set; }

    public int job_organization_id { get; set; }

    public int app_organization_id { get; set; }

    public int candidate_id { get; set; }

    public int application_id { get; set; }

    public int job_id { get; set; }

    public bool status { get; set; }

    public DateTime created_at { get; set; }

    public DateTime updated_at { get; set; }
}
