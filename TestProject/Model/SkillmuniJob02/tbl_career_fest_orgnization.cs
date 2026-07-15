using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_career_fest_orgnization
{
    public int id { get; set; }

    public string name { get; set; } = null!;

    public string? contact_person { get; set; }

    public string? contact_details { get; set; }

    public bool? status { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public string? logo { get; set; }
}
