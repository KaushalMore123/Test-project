using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class role
{
    public int role_id { get; set; }

    public string role_name { get; set; } = null!;

    public int role_level { get; set; }

    public string? description { get; set; }

    public bool? is_system_role { get; set; }

    public bool? status { get; set; }

    public DateTime? created_at { get; set; }

    public virtual ICollection<admin_user> admin_users { get; set; } = new List<admin_user>();
}
