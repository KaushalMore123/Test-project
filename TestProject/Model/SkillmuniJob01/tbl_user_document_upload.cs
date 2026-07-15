using System;
using System.Collections.Generic;

namespace JobPoratlAPI.Model.SkillmuniJob;

public partial class tbl_user_document_upload
{
    public int id { get; set; }

    public int user_id { get; set; }

    public string? id_document { get; set; }

    public string? highest_qualification { get; set; }

    public string? cv_file { get; set; }

    public string? video_cv { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }
}
