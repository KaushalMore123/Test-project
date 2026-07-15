using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class organization
{
    public int org_id { get; set; }

    public string org_name { get; set; } = null!;

    public string? org_code { get; set; }

    public bool? status { get; set; }

    public DateTime? created_at { get; set; }
}
