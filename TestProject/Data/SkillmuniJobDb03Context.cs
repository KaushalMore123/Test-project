using System;
using System.Collections.Generic;
using JobPoratlAPI.Model.SkillmuniJob;
using Microsoft.EntityFrameworkCore;

namespace JobPoratlAPI.Data;

public partial class SkillmuniJobDb03Context : DbContext
{
    public SkillmuniJobDb03Context(DbContextOptions<SkillmuniJobDb03Context> options)
        : base(options)
    {
    }

    public virtual DbSet<admin_user> admin_users { get; set; }

    public virtual DbSet<jobportal_user> jobportal_users { get; set; }

    public virtual DbSet<organization> organizations { get; set; }

    public virtual DbSet<role> roles { get; set; }

    public virtual DbSet<tbl_app_careerfest_mapping> tbl_app_careerfest_mappings { get; set; }

    public virtual DbSet<tbl_app_org_job_mapping> tbl_app_org_job_mappings { get; set; }

    public virtual DbSet<tbl_archetype> tbl_archetypes { get; set; }

    public virtual DbSet<tbl_archetype_job_role_mapping> tbl_archetype_job_role_mappings { get; set; }

    public virtual DbSet<tbl_career_assessment_statement> tbl_career_assessment_statements { get; set; }

    public virtual DbSet<tbl_career_assessment_user_log> tbl_career_assessment_user_logs { get; set; }

    public virtual DbSet<tbl_career_driver> tbl_career_drivers { get; set; }

    public virtual DbSet<tbl_career_fest> tbl_career_fests { get; set; }

    public virtual DbSet<tbl_career_fest_interview_round> tbl_career_fest_interview_rounds { get; set; }

    public virtual DbSet<tbl_career_fest_interview_round_result> tbl_career_fest_interview_round_results { get; set; }

    public virtual DbSet<tbl_career_fest_interview_schedule> tbl_career_fest_interview_schedules { get; set; }

    public virtual DbSet<tbl_career_fest_interview_slot> tbl_career_fest_interview_slots { get; set; }

    public virtual DbSet<tbl_career_fest_job_mapping> tbl_career_fest_job_mappings { get; set; }

    public virtual DbSet<tbl_career_fest_orgnization> tbl_career_fest_orgnizations { get; set; }

    public virtual DbSet<tbl_category_job_mapping> tbl_category_job_mappings { get; set; }

    public virtual DbSet<tbl_certification> tbl_certifications { get; set; }

    public virtual DbSet<tbl_city> tbl_cities { get; set; }

    public virtual DbSet<tbl_country> tbl_countries { get; set; }

    public virtual DbSet<tbl_cx_assessment> tbl_cx_assessments { get; set; }

    public virtual DbSet<tbl_cx_assessment_job_mapping> tbl_cx_assessment_job_mappings { get; set; }

    public virtual DbSet<tbl_cx_assessmnt_log> tbl_cx_assessmnt_logs { get; set; }

    public virtual DbSet<tbl_cx_option> tbl_cx_options { get; set; }

    public virtual DbSet<tbl_cx_passage> tbl_cx_passages { get; set; }

    public virtual DbSet<tbl_cx_question> tbl_cx_questions { get; set; }

    public virtual DbSet<tbl_cx_result_mcq> tbl_cx_result_mcqs { get; set; }

    public virtual DbSet<tbl_cx_result_typing> tbl_cx_result_typings { get; set; }

    public virtual DbSet<tbl_cx_section> tbl_cx_sections { get; set; }

    public virtual DbSet<tbl_cx_section_cutoff> tbl_cx_section_cutoffs { get; set; }

    public virtual DbSet<tbl_cx_user_response> tbl_cx_user_responses { get; set; }

    public virtual DbSet<tbl_demographic_info> tbl_demographic_infos { get; set; }

    public virtual DbSet<tbl_enquiry_person> tbl_enquiry_people { get; set; }

    public virtual DbSet<tbl_industry> tbl_industries { get; set; }

    public virtual DbSet<tbl_job> tbl_jobs { get; set; }

    public virtual DbSet<tbl_job_application> tbl_job_applications { get; set; }

    public virtual DbSet<tbl_job_archetype_mapping> tbl_job_archetype_mappings { get; set; }

    public virtual DbSet<tbl_job_career_driver_mapping> tbl_job_career_driver_mappings { get; set; }

    public virtual DbSet<tbl_job_category> tbl_job_categories { get; set; }

    public virtual DbSet<tbl_job_certification_mapping> tbl_job_certification_mappings { get; set; }

    public virtual DbSet<tbl_job_experience> tbl_job_experiences { get; set; }

    public virtual DbSet<tbl_job_industry_mapping> tbl_job_industry_mappings { get; set; }

    public virtual DbSet<tbl_job_language_mapping> tbl_job_language_mappings { get; set; }

    public virtual DbSet<tbl_job_minimum_qualification> tbl_job_minimum_qualifications { get; set; }

    public virtual DbSet<tbl_job_opening> tbl_job_openings { get; set; }

    public virtual DbSet<tbl_job_org> tbl_job_orgs { get; set; }

    public virtual DbSet<tbl_job_pathway> tbl_job_pathways { get; set; }

    public virtual DbSet<tbl_job_pathway_mapping> tbl_job_pathway_mappings { get; set; }

    public virtual DbSet<tbl_job_shift> tbl_job_shifts { get; set; }

    public virtual DbSet<tbl_job_skill_mapping> tbl_job_skill_mappings { get; set; }

    public virtual DbSet<tbl_job_to_category_mapping> tbl_job_to_category_mappings { get; set; }

    public virtual DbSet<tbl_job_type> tbl_job_types { get; set; }

    public virtual DbSet<tbl_language> tbl_languages { get; set; }

    public virtual DbSet<tbl_location> tbl_locations { get; set; }

    public virtual DbSet<tbl_org_saved_candidate> tbl_org_saved_candidates { get; set; }

    public virtual DbSet<tbl_organization_industry_mapping> tbl_organization_industry_mappings { get; set; }

    public virtual DbSet<tbl_personal_information> tbl_personal_informations { get; set; }

    public virtual DbSet<tbl_qualification> tbl_qualifications { get; set; }

    public virtual DbSet<tbl_qualification_branch> tbl_qualification_branches { get; set; }

    public virtual DbSet<tbl_qualification_level> tbl_qualification_levels { get; set; }

    public virtual DbSet<tbl_role> tbl_roles { get; set; }

    public virtual DbSet<tbl_role_mapping> tbl_role_mappings { get; set; }

    public virtual DbSet<tbl_skill> tbl_skills { get; set; }

    public virtual DbSet<tbl_state> tbl_states { get; set; }

    public virtual DbSet<tbl_technology> tbl_technologies { get; set; }

    public virtual DbSet<tbl_technology_mapping> tbl_technology_mappings { get; set; }

    public virtual DbSet<tbl_user_archetype_mapping> tbl_user_archetype_mappings { get; set; }

    public virtual DbSet<tbl_user_availability_motivation> tbl_user_availability_motivations { get; set; }

    public virtual DbSet<tbl_user_declaration> tbl_user_declarations { get; set; }

    public virtual DbSet<tbl_user_document_upload> tbl_user_document_uploads { get; set; }

    public virtual DbSet<tbl_user_education> tbl_user_educations { get; set; }

    public virtual DbSet<tbl_user_experience> tbl_user_experiences { get; set; }

    public virtual DbSet<tbl_user_job_application> tbl_user_job_applications { get; set; }

    public virtual DbSet<tbl_user_job_bookmark> tbl_user_job_bookmarks { get; set; }

    public virtual DbSet<tbl_user_job_profile_status> tbl_user_job_profile_statuses { get; set; }

    public virtual DbSet<tbl_user_skill_mapping> tbl_user_skill_mappings { get; set; }

    public virtual DbSet<tbl_user_spoken_language_mapping> tbl_user_spoken_language_mappings { get; set; }

    public virtual DbSet<tbl_user_technology_mapping> tbl_user_technology_mappings { get; set; }

    public virtual DbSet<tbl_user_written_language_mapping> tbl_user_written_language_mappings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<admin_user>(entity =>
        {
            entity.HasKey(e => e.user_id).HasName("PRIMARY");

            entity.HasIndex(e => e.email, "email").IsUnique();

            entity.HasIndex(e => e.created_by, "fk_admin_user_creator");

            entity.HasIndex(e => e.role_id, "fk_admin_user_role");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.last_login_at).HasColumnType("datetime");
            entity.Property(e => e.name).HasMaxLength(100);
            entity.Property(e => e.password_hash).HasMaxLength(255);
            entity.Property(e => e.status).HasDefaultValueSql("'1'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");

            entity.HasOne(d => d.created_byNavigation).WithMany(p => p.Inversecreated_byNavigation)
                .HasForeignKey(d => d.created_by)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_admin_user_creator");

            entity.HasOne(d => d.role).WithMany(p => p.admin_users)
                .HasForeignKey(d => d.role_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_admin_user_role");
        });

        modelBuilder.Entity<jobportal_user>(entity =>
        {
            entity.HasKey(e => e.user_id).HasName("PRIMARY");

            entity.HasIndex(e => e.email, "email").IsUnique();

            entity.HasIndex(e => e.job_organization_id, "job_organization_id");

            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.mobilenumber).HasMaxLength(15);
            entity.Property(e => e.password).HasMaxLength(255);
            entity.Property(e => e.role).HasMaxLength(50);
            entity.Property(e => e.status).HasMaxLength(50);
            entity.Property(e => e.username).HasMaxLength(100);

            entity.HasOne(d => d.job_organization).WithMany(p => p.jobportal_users)
                .HasForeignKey(d => d.job_organization_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("jobportal_users_ibfk_1");
        });

        modelBuilder.Entity<organization>(entity =>
        {
            entity.HasKey(e => e.org_id).HasName("PRIMARY");

            entity.HasIndex(e => e.org_code, "org_code").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.org_code).HasMaxLength(50);
            entity.Property(e => e.org_name).HasMaxLength(150);
            entity.Property(e => e.status).HasDefaultValueSql("'1'");
        });

        modelBuilder.Entity<role>(entity =>
        {
            entity.HasKey(e => e.role_id).HasName("PRIMARY");

            entity.HasIndex(e => e.role_name, "role_name").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.description).HasMaxLength(255);
            entity.Property(e => e.is_system_role).HasDefaultValueSql("'0'");
            entity.Property(e => e.role_name).HasMaxLength(50);
            entity.Property(e => e.status).HasDefaultValueSql("'1'");
        });

        modelBuilder.Entity<tbl_app_careerfest_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_app_careerfest_mapping");

            entity.HasIndex(e => e.careerfestid, "idx_careerfestid");

            entity.HasIndex(e => e.org_id, "idx_org_id");

            entity.HasIndex(e => new { e.org_id, e.careerfestid }, "uk_org_careerfest").IsUnique();

            entity.Property(e => e.created_on)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.modified_on).HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
        });

        modelBuilder.Entity<tbl_app_org_job_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_app_org_job_mapping");

            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_archetype>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_archetype");

            entity.Property(e => e.archetype_name).HasMaxLength(255);
            entity.Property(e => e.definition).HasColumnType("text");
            entity.Property(e => e.driver_pair).HasMaxLength(10);
            entity.Property(e => e.image).HasMaxLength(255);
            entity.Property(e => e.role_description).HasColumnType("text");
            entity.Property(e => e.status).HasMaxLength(10);
        });

        modelBuilder.Entity<tbl_archetype_job_role_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_archetype_job_role_mapping");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
        });

        modelBuilder.Entity<tbl_career_assessment_statement>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_career_assessment_statement");

            entity.Property(e => e.statement).HasColumnType("text");
            entity.Property(e => e.status).HasMaxLength(50);
        });

        modelBuilder.Entity<tbl_career_assessment_user_log>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_career_assessment_user_log");

            entity.Property(e => e.attempt_number).HasDefaultValueSql("'1'");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.status).HasMaxLength(50);
        });

        modelBuilder.Entity<tbl_career_driver>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_career_driver");

            entity.Property(e => e.definition).HasColumnType("text");
            entity.Property(e => e.driver_name).HasMaxLength(255);
            entity.Property(e => e.focus).HasColumnType("text");
            entity.Property(e => e.image).HasMaxLength(255);
            entity.Property(e => e.recommended_career_families).HasColumnType("text");
            entity.Property(e => e.shortname).HasMaxLength(10);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
            entity.Property(e => e.strength_zone).HasColumnType("text");
        });

        modelBuilder.Entity<tbl_career_fest>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_career_fest");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.end_time).HasColumnType("datetime");
            entity.Property(e => e.event_contact_details).HasMaxLength(255);
            entity.Property(e => e.event_contact_person).HasMaxLength(255);
            entity.Property(e => e.event_name).HasMaxLength(255);
            entity.Property(e => e.event_type)
                .HasDefaultValueSql("'free'")
                .HasColumnType("enum('paid','free')");
            entity.Property(e => e.location).HasColumnType("text");
            entity.Property(e => e.start_time).HasColumnType("datetime");
            entity.Property(e => e.status).HasDefaultValueSql("'1'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_career_fest_interview_round>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.round_date).HasColumnType("datetime");
            entity.Property(e => e.round_status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Pending'");
            entity.Property(e => e.round_type).HasMaxLength(50);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_career_fest_interview_round_result>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.feedback).HasColumnType("text");
            entity.Property(e => e.result)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Pending'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_career_fest_interview_schedule>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_career_fest_interview_schedule");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.interview_date).HasColumnType("datetime");
            entity.Property(e => e.interview_mode)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Offline'");
            entity.Property(e => e.interview_status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Scheduled'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_career_fest_interview_slot>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.Property(e => e.candidates_booked).HasDefaultValueSql("'0'");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.max_candidates_allowed).HasDefaultValueSql("'0'");
            entity.Property(e => e.slot_end_time).HasColumnType("datetime");
            entity.Property(e => e.slot_start_time).HasColumnType("datetime");
            entity.Property(e => e.status).HasDefaultValueSql("'1'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_career_fest_job_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_career_fest_job_mapping");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.status).HasDefaultValueSql("'1'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_career_fest_orgnization>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_career_fest_orgnization");

            entity.Property(e => e.contact_details).HasMaxLength(255);
            entity.Property(e => e.contact_person).HasMaxLength(255);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.logo).HasMaxLength(255);
            entity.Property(e => e.name).HasMaxLength(255);
            entity.Property(e => e.status).HasDefaultValueSql("'1'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_category_job_mapping>(entity =>
        {
            entity.HasKey(e => e.id_category_job_mapping).HasName("PRIMARY");

            entity.ToTable("tbl_category_job_mapping");

            entity.HasIndex(e => e.category_id, "idx_category");

            entity.HasIndex(e => e.job_id, "idx_job");

            entity.HasIndex(e => e.status, "idx_status");

            entity.HasIndex(e => new { e.category_id, e.job_id }, "uq_category_job").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_certification>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_certification");

            entity.Property(e => e.certificate_organization).HasMaxLength(255);
            entity.Property(e => e.position).HasMaxLength(50);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
            entity.Property(e => e.title).HasMaxLength(255);
        });

        modelBuilder.Entity<tbl_city>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.name, "idx_cities");

            entity.HasIndex(e => e.id, "idx_city_id");

            entity.Property(e => e.name).HasMaxLength(75);
            entity.Property(e => e.status)
                .HasMaxLength(45)
                .HasDefaultValueSql("'D'");
        });

        modelBuilder.Entity<tbl_country>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.name, "idx_country");

            entity.HasIndex(e => e.id, "idx_country_id");

            entity.Property(e => e.name).HasMaxLength(150);
            entity.Property(e => e.sortname).HasMaxLength(3);
            entity.Property(e => e.status)
                .HasMaxLength(2)
                .IsFixedLength();
        });

        modelBuilder.Entity<tbl_cx_assessment>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_assessment");

            entity.Property(e => e.assessment_name).HasMaxLength(255);
            entity.Property(e => e.assessment_type).HasColumnType("enum('PASSAGE_MCQ','MCQ','TYPING')");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.duration_minutes).HasDefaultValueSql("'0'");
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
            entity.Property(e => e.total_marks).HasDefaultValueSql("'0'");
        });

        modelBuilder.Entity<tbl_cx_assessment_job_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_assessment_job_mapping");
        });

        modelBuilder.Entity<tbl_cx_assessmnt_log>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_assessmnt_log");

            entity.Property(e => e.status)
                .HasMaxLength(45)
                .HasDefaultValueSql("'A'");
            entity.Property(e => e.updated_date_time)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_cx_option>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_option");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.is_correct).HasDefaultValueSql("'0'");
            entity.Property(e => e.option_text).HasMaxLength(500);
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
        });

        modelBuilder.Entity<tbl_cx_passage>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_passage");

            entity.HasIndex(e => new { e.assessment_id, e.attempt_number }, "ix_passage_attempt");

            entity.Property(e => e.attempt_number).HasDefaultValueSql("'1'");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.passage_text).HasColumnType("text");
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
        });

        modelBuilder.Entity<tbl_cx_question>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_question");

            entity.HasIndex(e => new { e.assessment_id, e.attempt_number }, "ix_question_attempt");

            entity.Property(e => e.attempt_number).HasDefaultValueSql("'1'");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.marks).HasDefaultValueSql("'1'");
            entity.Property(e => e.question_text).HasColumnType("text");
            entity.Property(e => e.question_type).HasColumnType("enum('MCQ','TYPING')");
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
        });

        modelBuilder.Entity<tbl_cx_result_mcq>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_result_mcq");

            entity.HasIndex(e => new { e.user_id, e.assessment_id, e.attempt_no }, "ix_result_mcq_lookup").IsUnique();

            entity.Property(e => e.attempt_no).HasDefaultValueSql("'1'");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.percentage).HasPrecision(5, 2);
        });

        modelBuilder.Entity<tbl_cx_result_typing>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_result_typing");

            entity.HasIndex(e => new { e.user_id, e.assessment_id, e.attempt_no }, "ix_result_typing_lookup").IsUnique();

            entity.Property(e => e.accuracy).HasPrecision(5, 2);
            entity.Property(e => e.attempt_no).HasDefaultValueSql("'1'");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_cx_section>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_section");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.name).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
        });

        modelBuilder.Entity<tbl_cx_section_cutoff>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_section_cutoff");

            entity.HasIndex(e => e.assessment_id, "idx_section_cutoff_assessment");

            entity.HasIndex(e => e.job_id, "idx_section_cutoff_job");

            entity.HasIndex(e => e.section_id, "idx_section_cutoff_section");

            entity.HasIndex(e => new { e.job_id, e.assessment_id, e.section_id }, "uq_job_assessment_section").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.percentage).HasPrecision(5, 2);
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_cx_user_response>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_cx_user_response");

            entity.HasIndex(e => new { e.user_id, e.assessment_id, e.attempt_no }, "ix_response_lookup");

            entity.HasIndex(e => new { e.assessment_id, e.user_id, e.attempt_no, e.question_id }, "uq_response").IsUnique();

            entity.Property(e => e.attempt_no).HasDefaultValueSql("'1'");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.is_correct).HasDefaultValueSql("'0'");
            entity.Property(e => e.time_taken_seconds).HasDefaultValueSql("'0'");
            entity.Property(e => e.typed_text).HasColumnType("text");
        });

        modelBuilder.Entity<tbl_demographic_info>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_demographic_info");

            entity.HasIndex(e => new { e.userId, e.orgId }, "unique_user_org").IsUnique();

            entity.Property(e => e.disability_status).HasMaxLength(50);
            entity.Property(e => e.race).HasMaxLength(255);
            entity.Property(e => e.type_of_disability).HasColumnType("text");
        });

        modelBuilder.Entity<tbl_enquiry_person>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_enquiry_person");

            entity.Property(e => e.contact_number).HasMaxLength(50);
            entity.Property(e => e.email).HasMaxLength(255);
            entity.Property(e => e.name).HasMaxLength(255);
            entity.Property(e => e.position).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_industry>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_industry");

            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.image).HasMaxLength(256);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
            entity.Property(e => e.title).HasMaxLength(100);
        });

        modelBuilder.Entity<tbl_job>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job");

            entity.Property(e => e.id_job_doc).HasMaxLength(255);
            entity.Property(e => e.job_description).HasColumnType("text");
            entity.Property(e => e.job_requirements).HasColumnType("text");
            entity.Property(e => e.max_salary).HasPrecision(10, 2);
            entity.Property(e => e.min_salary).HasPrecision(10, 2);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
            entity.Property(e => e.title).HasMaxLength(255);
            entity.Property(e => e.work_mode)
                .HasDefaultValueSql("'onsite'")
                .HasColumnType("enum('remote','hybrid','onsite')");
        });

        modelBuilder.Entity<tbl_job_application>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_application");

            entity.Property(e => e.application_date).HasColumnType("datetime");
            entity.Property(e => e.application_status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'pending'");
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_archetype_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_archetype_mapping");

            entity.Property(e => e.status)
                .HasMaxLength(11)
                .HasDefaultValueSql("'A'");
        });

        modelBuilder.Entity<tbl_job_career_driver_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_career_driver_mapping");

            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_category>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_category");

            entity.Property(e => e.category_name).HasMaxLength(100);
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_certification_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_certification_mapping");

            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_experience>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_experience");

            entity.Property(e => e.is_relevant).HasDefaultValueSql("'1'");
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_industry_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_industry_mapping");

            entity.Property(e => e.other).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_language_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_language_mapping");

            entity.Property(e => e.custom_language).HasMaxLength(255);
            entity.Property(e => e.preference).HasMaxLength(50);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_minimum_qualification>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_minimum_qualification");

            entity.Property(e => e.other_branch).HasMaxLength(255);
            entity.Property(e => e.other_level).HasMaxLength(255);
            entity.Property(e => e.other_qualification).HasMaxLength(255);
            entity.Property(e => e.specialization).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_opening>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.Property(e => e.any_gender).HasDefaultValueSql("'1'");
            entity.Property(e => e.expiry_time).HasColumnType("datetime");
            entity.Property(e => e.female_closed).HasDefaultValueSql("'0'");
            entity.Property(e => e.female_openings).HasDefaultValueSql("'0'");
            entity.Property(e => e.male_closed).HasDefaultValueSql("'0'");
            entity.Property(e => e.male_openings).HasDefaultValueSql("'0'");
            entity.Property(e => e.start_time).HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
            entity.Property(e => e.total_closed).HasDefaultValueSql("'0'");
            entity.Property(e => e.total_openings).HasDefaultValueSql("'0'");
        });

        modelBuilder.Entity<tbl_job_org>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_org");

            entity.Property(e => e.Updated_at).HasColumnType("datetime");
            entity.Property(e => e.contact_number).HasMaxLength(50);
            entity.Property(e => e.created_at).HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.head_office_address).HasColumnType("text");
            entity.Property(e => e.logo).HasMaxLength(255);
            entity.Property(e => e.name).HasMaxLength(255);
            entity.Property(e => e.social_media).HasColumnType("text");
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
            entity.Property(e => e.website).HasMaxLength(255);
        });

        modelBuilder.Entity<tbl_job_pathway>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_pathway");

            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.pathway_name).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_pathway_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_pathway_mapping");

            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_shift>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_shift");

            entity.Property(e => e.end_time).HasColumnType("time");
            entity.Property(e => e.shift_type).HasMaxLength(50);
            entity.Property(e => e.start_time).HasColumnType("time");
        });

        modelBuilder.Entity<tbl_job_skill_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_skill_mapping");

            entity.Property(e => e.other).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_to_category_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_to_category_mapping");

            entity.Property(e => e.other).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_job_type>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_job_type");

            entity.Property(e => e.job_type).HasMaxLength(50);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_language>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_language");

            entity.Property(e => e.language_name).HasMaxLength(100);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_location>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_location");

            entity.Property(e => e.address_line_1).HasMaxLength(255);
            entity.Property(e => e.address_line_2).HasMaxLength(255);
        });

        modelBuilder.Entity<tbl_org_saved_candidate>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_org_saved_candidate");

            entity.HasIndex(e => e.app_organization_id, "idx_app_organization_id");

            entity.HasIndex(e => e.application_id, "idx_application_id");

            entity.HasIndex(e => e.candidate_id, "idx_candidate_id");

            entity.HasIndex(e => e.job_id, "idx_job_id");

            entity.HasIndex(e => e.job_organization_id, "idx_job_organization_id");

            entity.HasIndex(e => e.status, "idx_status");

            entity.HasIndex(e => new { e.job_organization_id, e.app_organization_id, e.candidate_id, e.job_id }, "uq_saved_candidate_job").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_organization_industry_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_organization_industry_mapping");

            entity.HasIndex(e => e.industry_id, "fk_org_industry_industry");

            entity.HasIndex(e => e.org_id, "idx_org_id");

            entity.HasIndex(e => new { e.org_id, e.industry_id }, "uk_org_industry").IsUnique();

            entity.Property(e => e.created_on)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.modified_on).HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();

            entity.HasOne(d => d.industry).WithMany(p => p.tbl_organization_industry_mappings)
                .HasForeignKey(d => d.industry_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_org_industry_industry");
        });

        modelBuilder.Entity<tbl_personal_information>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_personal_information");

            entity.Property(e => e.created_time)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.email_address).HasMaxLength(100);
            entity.Property(e => e.full_name).HasMaxLength(255);
            entity.Property(e => e.gender).HasMaxLength(50);
            entity.Property(e => e.home_language).HasMaxLength(50);
            entity.Property(e => e.id_number).HasMaxLength(50);
            entity.Property(e => e.mobile_number).HasMaxLength(15);
            entity.Property(e => e.municipality).HasMaxLength(100);
            entity.Property(e => e.residential_address).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'A'");
            entity.Property(e => e.updated_time)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_qualification>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_qualification");

            entity.Property(e => e.has_branch).HasDefaultValueSql("'0'");
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
            entity.Property(e => e.title).HasMaxLength(255);
        });

        modelBuilder.Entity<tbl_qualification_branch>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_qualification_branch");

            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
            entity.Property(e => e.title).HasMaxLength(255);
        });

        modelBuilder.Entity<tbl_qualification_level>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_qualification_level");

            entity.Property(e => e.level).HasMaxLength(50);
            entity.Property(e => e.position).HasMaxLength(50);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_role>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_role");

            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.role).HasMaxLength(100);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_role_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_role_mapping");

            entity.Property(e => e.other).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_skill>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_skill");

            entity.Property(e => e.image).HasMaxLength(256);
            entity.Property(e => e.skill_name).HasMaxLength(100);
            entity.Property(e => e.skill_type).HasColumnType("enum('Functional','Technical','Behavioral','Leadership')");
            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_state>(entity =>
        {
            entity.HasKey(e => e.my_row_id).HasName("PRIMARY");

            entity.ToTable("tbl_state");

            entity.Property(e => e.name).HasColumnType("text");
        });

        modelBuilder.Entity<tbl_technology>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_technology");

            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
            entity.Property(e => e.technology_name).HasMaxLength(100);
        });

        modelBuilder.Entity<tbl_technology_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_technology_mapping");

            entity.Property(e => e.status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'active'");
        });

        modelBuilder.Entity<tbl_user_archetype_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_user_archetype_mapping");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_user_availability_motivation>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_user_availability_motivation");

            entity.HasIndex(e => new { e.user_id, e.status }, "idx_user_status");

            entity.HasIndex(e => e.user_id, "uq_user_id").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.motivation).HasMaxLength(500);
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_user_declaration>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_user_declaration");

            entity.HasIndex(e => e.user_id, "uq_user_id").IsUnique();

            entity.Property(e => e.created_on)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
        });

        modelBuilder.Entity<tbl_user_document_upload>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_user_document_upload");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.cv_file).HasMaxLength(255);
            entity.Property(e => e.highest_qualification).HasMaxLength(255);
            entity.Property(e => e.id_document).HasMaxLength(255);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.video_cv).HasMaxLength(255);
        });

        modelBuilder.Entity<tbl_user_education>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_user_education");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.current_employment_status).HasMaxLength(100);
            entity.Property(e => e.custom_highest_qualification).HasMaxLength(255);
            entity.Property(e => e.custom_qualification_branch).HasMaxLength(255);
            entity.Property(e => e.high_school_name).HasMaxLength(255);
            entity.Property(e => e.last_school_year_completed).HasColumnType("year");
            entity.Property(e => e.specialisation).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(10)
                .HasDefaultValueSql("'A'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
        });

        modelBuilder.Entity<tbl_user_experience>(entity =>
        {
            entity.HasKey(e => e.id_user_experience).HasName("PRIMARY");

            entity.ToTable("tbl_user_experience");

            entity.Property(e => e.created_time)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.custom_category).HasMaxLength(200);
            entity.Property(e => e.custom_industry).HasMaxLength(200);
            entity.Property(e => e.custom_role).HasMaxLength(200);
            entity.Property(e => e.employment_type).HasMaxLength(100);
            entity.Property(e => e.end_date).HasColumnType("datetime");
            entity.Property(e => e.job_description).HasColumnType("text");
            entity.Property(e => e.organisation_name).HasMaxLength(200);
            entity.Property(e => e.start_date).HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
        });

        modelBuilder.Entity<tbl_user_job_application>(entity =>
        {
            entity.HasKey(e => e.ApplicationId).HasName("PRIMARY");

            entity.Property(e => e.AppliedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_user_job_bookmark>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_user_job_bookmark");

            entity.HasIndex(e => new { e.user_id, e.job_id }, "uq_user_job").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.status).HasDefaultValueSql("'1'");
        });

        modelBuilder.Entity<tbl_user_job_profile_status>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_user_job_profile_status");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.current_step).HasDefaultValueSql("'0'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_user_skill_mapping>(entity =>
        {
            entity.HasKey(e => e.id_user_skill_mapping).HasName("PRIMARY");

            entity.ToTable("tbl_user_skill_mapping");

            entity.HasIndex(e => new { e.id_user, e.id_skill }, "id_user").IsUnique();

            entity.Property(e => e.created_date)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(1)
                .HasDefaultValueSql("'A'")
                .IsFixedLength();
            entity.Property(e => e.updated_date)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<tbl_user_spoken_language_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_user_spoken_language_mapping");

            entity.HasIndex(e => e.user_id, "idx_user_id");

            entity.Property(e => e.custom_language_name).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(45)
                .HasDefaultValueSql("'Active'");
        });

        modelBuilder.Entity<tbl_user_technology_mapping>(entity =>
        {
            entity.HasKey(e => new { e.user_id, e.technology_id })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("tbl_user_technology_mapping");

            entity.Property(e => e.status)
                .HasMaxLength(45)
                .HasDefaultValueSql("'Active'");
        });

        modelBuilder.Entity<tbl_user_written_language_mapping>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("tbl_user_written_language_mapping");

            entity.HasIndex(e => e.user_id, "idx_user_id");

            entity.Property(e => e.custom_language_name).HasMaxLength(255);
            entity.Property(e => e.status)
                .HasMaxLength(45)
                .HasDefaultValueSql("'Active'");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
