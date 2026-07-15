using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_career_assessment_statement
{
    public int id { get; set; }

    public string? statement { get; set; }

    public int? section { get; set; }

    public int? driver_id { get; set; }

    public string? status { get; set; }
}
