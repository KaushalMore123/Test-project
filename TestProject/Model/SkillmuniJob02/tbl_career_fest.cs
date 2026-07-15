using System;
using System.Collections.Generic;

namespace JobPortalApi.Model.SkillmuniJob;

public partial class tbl_career_fest
{
    public int id { get; set; }

    public int id_org { get; set; }

    public int job_org_id { get; set; }

    public string event_name { get; set; } = null!;

    public string? event_contact_person { get; set; }

    public string? event_contact_details { get; set; }

    public DateTime? start_time { get; set; }

    public DateTime? end_time { get; set; }

    public int? city_id { get; set; }

    public int? state_id { get; set; }

    public int? country_id { get; set; }

    public string? location { get; set; }

    public string? description { get; set; }

    public string? event_type { get; set; }

    public bool? status { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }
}
