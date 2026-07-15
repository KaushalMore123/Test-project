using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_archetype
{
    public int id { get; set; }

    public int? archetype_id { get; set; }

    public string? driver_pair { get; set; }

    public string? archetype_name { get; set; }

    public string? definition { get; set; }

    public string? role_description { get; set; }

    public string? status { get; set; }

    public string? image { get; set; }
}
