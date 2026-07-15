using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_location
{
    public int id { get; set; }

    public string? address_line_1 { get; set; }

    public string? address_line_2 { get; set; }

    public int? city_id { get; set; }

    public int? state_id { get; set; }

    public int? country_id { get; set; }
}
