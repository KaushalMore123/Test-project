using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_personal_information
{
    public int id { get; set; }

    public int user_id { get; set; }

    public int org_id { get; set; }

    public string full_name { get; set; } = null!;

    public string? id_number { get; set; }

    public DateOnly date_of_birth { get; set; }

    public string gender { get; set; } = null!;

    public string home_language { get; set; } = null!;

    public string mobile_number { get; set; } = null!;

    public string email_address { get; set; } = null!;

    public string municipality { get; set; } = null!;

    public string residential_address { get; set; } = null!;

    public string status { get; set; } = null!;

    public DateTime? created_time { get; set; }

    public DateTime? updated_time { get; set; }
}
