using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_user_declaration
{
    public int id { get; set; }

    public int user_id { get; set; }

    public bool information_accuracy { get; set; }

    public bool data_processing_consent { get; set; }

    public bool authenticity_declaration { get; set; }

    public string status { get; set; } = null!;

    public DateTime created_on { get; set; }
}
