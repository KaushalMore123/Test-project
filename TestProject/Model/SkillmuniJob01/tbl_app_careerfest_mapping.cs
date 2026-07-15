using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_app_careerfest_mapping
{
    public long id { get; set; }

    public int org_id { get; set; }

    public int careerfestid { get; set; }

    public string status { get; set; } = null!;

    public DateTime created_on { get; set; }

    public int created_by { get; set; }

    public DateTime? modified_on { get; set; }

    public int? modified_by { get; set; }
}
