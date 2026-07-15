using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_user_archetype_mapping
{
    public int id { get; set; }

    public int user_id { get; set; }

    public int recommended_archetype_id { get; set; }

    public int? not_recommended_archetype_id { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }
}
