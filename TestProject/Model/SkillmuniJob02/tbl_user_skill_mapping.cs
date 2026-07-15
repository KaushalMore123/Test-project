using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_user_skill_mapping
{
    public int id_user_skill_mapping { get; set; }

    public int id_user { get; set; }

    public int id_skill { get; set; }

    public int? proficiency_level { get; set; }

    public string? status { get; set; }

    public DateTime? created_date { get; set; }

    public DateTime? updated_date { get; set; }
}
