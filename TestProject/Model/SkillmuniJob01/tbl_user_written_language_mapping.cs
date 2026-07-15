using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_user_written_language_mapping
{
    public int id { get; set; }

    public int user_id { get; set; }

    public int language_id { get; set; }

    public string status { get; set; } = null!;

    public string? custom_language_name { get; set; }
}
