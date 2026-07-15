using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class admin_user
{
    public int user_id { get; set; }

    public string name { get; set; } = null!;

    public string email { get; set; } = null!;

    public string password_hash { get; set; } = null!;

    public int role_id { get; set; }

    public bool? status { get; set; }

    public DateTime? last_login_at { get; set; }

    public int? created_by { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual ICollection<admin_user> Inversecreated_byNavigation { get; set; } = new List<admin_user>();

    public virtual admin_user? created_byNavigation { get; set; }

    public virtual role role { get; set; } = null!;
}
