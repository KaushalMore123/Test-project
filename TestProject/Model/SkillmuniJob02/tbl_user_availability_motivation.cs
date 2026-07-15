using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_user_availability_motivation
{
    public int id { get; set; }

    public int user_id { get; set; }

    public bool is_full_time_available { get; set; }

    public string? motivation { get; set; }

    public string status { get; set; } = null!;

    public DateTime created_at { get; set; }

    public DateTime? updated_at { get; set; }
}
