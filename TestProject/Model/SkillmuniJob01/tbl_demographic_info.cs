using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_demographic_info
{
    public int id { get; set; }

    public int? userId { get; set; }

    public int? orgId { get; set; }

    public string? race { get; set; }

    public string? disability_status { get; set; }

    public string? type_of_disability { get; set; }
}
