using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_enquiry_person
{
    public int id { get; set; }

    public string name { get; set; } = null!;

    public string email { get; set; } = null!;

    public string? contact_number { get; set; }

    public string? position { get; set; }

    public string? status { get; set; }
}
