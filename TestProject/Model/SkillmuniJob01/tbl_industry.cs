using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_industry
{
    public int id { get; set; }

    public string title { get; set; } = null!;

    public string? description { get; set; }

    public int? position { get; set; }

    public string? status { get; set; }

    public string? image { get; set; }

    public virtual ICollection<tbl_organization_industry_mapping> tbl_organization_industry_mappings { get; set; } = new List<tbl_organization_industry_mapping>();
}
