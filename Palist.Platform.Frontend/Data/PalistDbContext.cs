using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Palist.Platform.Frontend.Models;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Palist.Platform.Frontend.Data;

public partial class PalistDbContext : DbContext
{
    public PalistDbContext()
    {
    }

    public PalistDbContext(DbContextOptions<PalistDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AboutTheSyndicate8362> AboutTheSyndicate8362s { get; set; }

    public virtual DbSet<AccessHistory> AccessHistories { get; set; }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<AdminSetting> AdminSettings { get; set; }

    public virtual DbSet<Advertisements8362> Advertisements8362s { get; set; }

    public virtual DbSet<Apps1552305519> Apps1552305519s { get; set; }

    public virtual DbSet<Branch8371> Branch8371s { get; set; }

    public virtual DbSet<BulkPushNotification1633289547> BulkPushNotification1633289547s { get; set; }

    public virtual DbSet<BulkSms1652425418> BulkSms1652425418s { get; set; }

    public virtual DbSet<BusinessType8368> BusinessType8368s { get; set; }

    public virtual DbSet<Codes8311> Codes8311s { get; set; }

    public virtual DbSet<ColorPalette1645099749> ColorPalette1645099749s { get; set; }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Complementary1614118171> Complementary1614118171s { get; set; }

    public virtual DbSet<Connections1565698558> Connections1565698558s { get; set; }

    public virtual DbSet<ContactForm8363> ContactForm8363s { get; set; }

    public virtual DbSet<ContactInfo8363> ContactInfo8363s { get; set; }

    public virtual DbSet<Control1566842582> Control1566842582s { get; set; }

    public virtual DbSet<Cookies1565697908> Cookies1565697908s { get; set; }

    public virtual DbSet<Countries1556139283> Countries1556139283s { get; set; }

    public virtual DbSet<Croner8308> Croner8308s { get; set; }

    public virtual DbSet<DocumentationItems8343> DocumentationItems8343s { get; set; }

    public virtual DbSet<Documentations8343> Documentations8343s { get; set; }

    public virtual DbSet<EmploymentStatus8368> EmploymentStatus8368s { get; set; }

    public virtual DbSet<EntriesLog8503> EntriesLog8503s { get; set; }

    public virtual DbSet<Error1528374155> Error1528374155s { get; set; }

    public virtual DbSet<Events8362> Events8362s { get; set; }

    public virtual DbSet<Files1577206823> Files1577206823s { get; set; }

    public virtual DbSet<Fonts1582219344> Fonts1582219344s { get; set; }

    public virtual DbSet<Gender8371> Gender8371s { get; set; }

    public virtual DbSet<HashWords1507402735> HashWords1507402735s { get; set; }

    public virtual DbSet<HighSchoolCountry8371> HighSchoolCountry8371s { get; set; }

    public virtual DbSet<HomeSlider8362> HomeSlider8362s { get; set; }

    public virtual DbSet<HomeVideos8429> HomeVideos8429s { get; set; }

    public virtual DbSet<InternalSystem8367> InternalSystem8367s { get; set; }

    public virtual DbSet<JoinUs8367> JoinUs8367s { get; set; }

    public virtual DbSet<JoiningRequestForm8371> JoiningRequestForm8371s { get; set; }

    public virtual DbSet<Languages1557157519> Languages1557157519s { get; set; }

    public virtual DbSet<LinkHandler1566934564> LinkHandler1566934564s { get; set; }

    public virtual DbSet<Mailer1565894237> Mailer1565894237s { get; set; }

    public virtual DbSet<Majors8367> Majors8367s { get; set; }

    public virtual DbSet<Meepo1646265283> Meepo1646265283s { get; set; }

    public virtual DbSet<MemberEducation8417> MemberEducation8417s { get; set; }

    public virtual DbSet<Members8364> Members8364s { get; set; }

    public virtual DbSet<Menu1564508145> Menu1564508145s { get; set; }

    public virtual DbSet<MenuItems1564508835> MenuItems1564508835s { get; set; }

    public virtual DbSet<Module> Modules { get; set; }

    public virtual DbSet<ModuleAction> ModuleActions { get; set; }

    public virtual DbSet<ModuleField> ModuleFields { get; set; }

    public virtual DbSet<ModuleSetting> ModuleSettings { get; set; }

    public virtual DbSet<News8362> News8362s { get; set; }

    public virtual DbSet<Notifier1644648674> Notifier1644648674s { get; set; }

    public virtual DbSet<OtherLaws8419> OtherLaws8419s { get; set; }

    public virtual DbSet<Pages1478423482> Pages1478423482s { get; set; }

    public virtual DbSet<Photos8366> Photos8366s { get; set; }

    public virtual DbSet<PhotosLibrary8366> PhotosLibrary8366s { get; set; }

    public virtual DbSet<PisOffices8363> PisOffices8363s { get; set; }

    public virtual DbSet<Privileges1565709771> Privileges1565709771s { get; set; }

    public virtual DbSet<ProgramsAndTraining8366> ProgramsAndTraining8366s { get; set; }

    public virtual DbSet<ProtectedFilesHash863024> ProtectedFilesHash863024s { get; set; }

    public virtual DbSet<Provinces8371> Provinces8371s { get; set; }

    public virtual DbSet<Psn1627841195> Psn1627841195s { get; set; }

    public virtual DbSet<Publications8367> Publications8367s { get; set; }

    public virtual DbSet<QuickAccess1563567918> QuickAccess1563567918s { get; set; }

    public virtual DbSet<SeoCustom852526> SeoCustom852526s { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<Sms1583164170> Sms1583164170s { get; set; }

    public virtual DbSet<SocialLinks8363> SocialLinks8363s { get; set; }

    public virtual DbSet<SocialSituation8368> SocialSituation8368s { get; set; }

    public virtual DbSet<Statistics8324> Statistics8324s { get; set; }

    public virtual DbSet<StatisticsBox8324> StatisticsBox8324s { get; set; }

    public virtual DbSet<SyndicateGoals8364> SyndicateGoals8364s { get; set; }

    public virtual DbSet<Tester1565720578> Tester1565720578s { get; set; }

    public virtual DbSet<Token> Tokens { get; set; }

    public virtual DbSet<TrainingsAndWorkshops8419> TrainingsAndWorkshops8419s { get; set; }

    public virtual DbSet<TypeOfEmployment8400> TypeOfEmployment8400s { get; set; }

    public virtual DbSet<UndergraduateDegree8371> UndergraduateDegree8371s { get; set; }

    public virtual DbSet<UniversityCountry8371> UniversityCountry8371s { get; set; }

    public virtual DbSet<Uploader1585790561> Uploader1585790561s { get; set; }

    public virtual DbSet<Users8400> Users8400s { get; set; }

    public virtual DbSet<VideoGallery8367> VideoGallery8367s { get; set; }

    public virtual DbSet<WebNotifications1644647708> WebNotifications1644647708s { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=palist_legion;user=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.4.32-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<AboutTheSyndicate8362>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("about_the_syndicate_8362")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.MissionContent)
                .HasComment("Mission Content")
                .HasColumnType("text")
                .HasColumnName("mission_content");
            entity.Property(e => e.MissionIcon)
                .HasMaxLength(1000)
                .HasComment("Mission Icon")
                .HasColumnName("mission_icon");
            entity.Property(e => e.MissionTitle)
                .HasMaxLength(250)
                .HasComment("Mission Title")
                .HasColumnName("mission_title");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.PhotoInSingle)
                .HasMaxLength(1000)
                .HasComment("Photo_in_single")
                .HasColumnName("photo_in_single");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Summary)
                .HasComment("Summary")
                .HasColumnType("text")
                .HasColumnName("summary");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
            entity.Property(e => e.VisionContent)
                .HasComment("Vision Content")
                .HasColumnType("text")
                .HasColumnName("vision_content");
            entity.Property(e => e.VisionIcon)
                .HasMaxLength(1000)
                .HasComment("Vision Icon")
                .HasColumnName("vision_icon");
            entity.Property(e => e.VisionTitle)
                .HasMaxLength(250)
                .HasComment("Vision Title")
                .HasColumnName("vision_title");
        });

        modelBuilder.Entity<AccessHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("access_history")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Browser)
                .HasMaxLength(250)
                .HasComment("Browser")
                .HasColumnName("browser");
            entity.Property(e => e.BrowserLanguage)
                .HasMaxLength(250)
                .HasComment("Browser Language")
                .HasColumnName("browser_language");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Ip)
                .HasMaxLength(250)
                .HasComment("IP")
                .HasColumnName("ip");
            entity.Property(e => e.ModulePrefix)
                .HasComment("Module Prefix")
                .HasColumnType("int(11)")
                .HasColumnName("module_prefix");
            entity.Property(e => e.Referer)
                .HasMaxLength(250)
                .HasComment("Referer")
                .HasColumnName("referer");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasComment("Remark")
                .HasColumnName("remark");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.UserId)
                .HasComment("User ID")
                .HasColumnType("int(11)")
                .HasColumnName("user_id");
        });

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("admins")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.Email, "email").IsUnique();

            entity.HasIndex(e => e.Username, "username").IsUnique();

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Country)
                .HasComment("Country")
                .HasColumnType("int(11)")
                .HasColumnName("country");
            entity.Property(e => e.DarkMode)
                .HasDefaultValueSql("'0'")
                .HasComment("Dark Mode")
                .HasColumnName("dark_mode");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Email)
                .HasMaxLength(250)
                .HasComment("Email")
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(250)
                .HasComment("First Name")
                .HasColumnName("first_name");
            entity.Property(e => e.LanguageId)
                .HasDefaultValueSql("'1'")
                .HasComment("Language")
                .HasColumnType("int(11)")
                .HasColumnName("language_id");
            entity.Property(e => e.LastName)
                .HasMaxLength(250)
                .HasComment("Last Name")
                .HasColumnName("last_name");
            entity.Property(e => e.MenuStyle)
                .HasMaxLength(500)
                .HasDefaultValueSql("'List'")
                .HasComment("Menu Style")
                .HasColumnName("menu_style");
            entity.Property(e => e.Password)
                .HasMaxLength(250)
                .HasComment("Password")
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasMaxLength(250)
                .HasComment("Phone")
                .HasColumnName("phone");
            entity.Property(e => e.Photo)
                .HasMaxLength(2000)
                .HasDefaultValueSql("'default_profile.png'")
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.Position)
                .HasMaxLength(250)
                .HasComment("Position")
                .HasColumnName("position");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Username)
                .HasMaxLength(250)
                .HasComment("Username")
                .HasColumnName("username");
        });

        modelBuilder.Entity<AdminSetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("admin_settings")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Admin)
                .HasComment("Admin")
                .HasColumnType("int(11)")
                .HasColumnName("admin");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.AppLinks)
                .HasDefaultValueSql("'1'")
                .HasComment("App Links")
                .HasColumnName("app_links");
            entity.Property(e => e.ColorsPalette)
                .HasDefaultValueSql("'1'")
                .HasComment("Colors Palette")
                .HasColumnName("colors_palette");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Datetime)
                .HasDefaultValueSql("'1'")
                .HasComment("Datetime")
                .HasColumnName("datetime");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.FrontControlOptions)
                .HasDefaultValueSql("'1'")
                .HasComment("Front Control Options")
                .HasColumnName("front_control_options");
            entity.Property(e => e.GridDashboard)
                .HasDefaultValueSql("'0'")
                .HasComment("Grid Dashboard")
                .HasColumnName("grid_dashboard");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.SitemapInfo)
                .HasDefaultValueSql("'1'")
                .HasComment("Sitemap Info")
                .HasColumnName("sitemap_info");
            entity.Property(e => e.StatusReport)
                .HasDefaultValueSql("'1'")
                .HasComment("Status Report")
                .HasColumnName("status_report");
            entity.Property(e => e.Storage)
                .HasDefaultValueSql("'1'")
                .HasComment("Storage")
                .HasColumnName("storage");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Todo)
                .HasDefaultValueSql("'1'")
                .HasComment("Todo")
                .HasColumnName("todo");
            entity.Property(e => e.Translations)
                .HasDefaultValueSql("'1'")
                .HasComment("Translations")
                .HasColumnName("translations");
        });

        modelBuilder.Entity<Advertisements8362>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("advertisements_8362")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Apps1552305519>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("apps_1552305519")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.AndroidActive)
                .HasDefaultValueSql("'1'")
                .HasComment("Android Active")
                .HasColumnName("android_active");
            entity.Property(e => e.AndroidDownloadImage)
                .HasMaxLength(1000)
                .HasComment("Android Download Image")
                .HasColumnName("android_download_image");
            entity.Property(e => e.AndroidStoreId)
                .HasMaxLength(250)
                .HasComment("Android Store ID")
                .HasColumnName("android_store_id");
            entity.Property(e => e.AndroidVersion)
                .HasMaxLength(250)
                .HasComment("Android Version")
                .HasColumnName("android_version");
            entity.Property(e => e.AppIcon)
                .HasMaxLength(1000)
                .HasComment("App Icon")
                .HasColumnName("app_icon");
            entity.Property(e => e.AppName)
                .HasMaxLength(250)
                .HasComment("App Name")
                .HasColumnName("app_name");
            entity.Property(e => e.AppleStoreId)
                .HasMaxLength(250)
                .HasComment("Apple Store ID")
                .HasColumnName("apple_store_id");
            entity.Property(e => e.AppleVersion)
                .HasMaxLength(250)
                .HasComment("Apple Version")
                .HasColumnName("apple_version");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.IosActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasComment("iOS Active")
                .HasColumnName("ios_active");
            entity.Property(e => e.IosDownloadImage)
                .HasMaxLength(1000)
                .HasComment("iOS Download Image")
                .HasColumnName("ios_download_image");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Branch8371>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("branch_8371")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<BulkPushNotification1633289547>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("bulk_push_notification_1633289547")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Message)
                .HasComment("Message")
                .HasColumnType("text")
                .HasColumnName("message");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.SpecificUsersModule)
                .HasComment("Specific Users Module")
                .HasColumnType("int(11)")
                .HasColumnName("specific_users_module");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<BulkSms1652425418>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("bulk_sms_1652425418")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Message)
                .HasComment("Message")
                .HasColumnType("text")
                .HasColumnName("message");
            entity.Property(e => e.MobileField)
                .HasComment("Mobile Field")
                .HasColumnType("int(11)")
                .HasColumnName("mobile_field");
            entity.Property(e => e.ModulePrefix)
                .HasComment("Module Prefix")
                .HasColumnType("int(11)")
                .HasColumnName("module_prefix");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<BusinessType8368>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("business_type_8368")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Codes8311>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("codes_8311")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Color)
                .HasMaxLength(10)
                .HasComment("Color")
                .HasColumnName("color");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Dimension)
                .HasDefaultValueSql("'512'")
                .HasComment("Dimension")
                .HasColumnType("int(11)")
                .HasColumnName("dimension");
            entity.Property(e => e.Hash)
                .HasComment("Hash")
                .HasColumnType("text")
                .HasColumnName("hash");
            entity.Property(e => e.HashOrigin)
                .HasComment("Hash Origin")
                .HasColumnType("text")
                .HasColumnName("hash_origin");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
            entity.Property(e => e.Value)
                .HasComment("Value")
                .HasColumnType("text")
                .HasColumnName("value");
        });

        modelBuilder.Entity<ColorPalette1645099749>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("color_palette_1645099749")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Color)
                .HasMaxLength(10)
                .HasComment("Color")
                .HasColumnName("color");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Name)
                .HasMaxLength(250)
                .HasComment("Name")
                .HasColumnName("name");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("comments")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Comment1)
                .HasComment("Comment")
                .HasColumnType("text")
                .HasColumnName("comment");
            entity.Property(e => e.CommenterId)
                .HasComment("Commenter ID")
                .HasColumnType("int(11)")
                .HasColumnName("commenter_id");
            entity.Property(e => e.CommenterModule)
                .HasComment("Commenter Module")
                .HasColumnType("int(11)")
                .HasColumnName("commenter_module");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Files)
                .HasMaxLength(1000)
                .HasComment("Files")
                .HasColumnName("files");
            entity.Property(e => e.ModulePrefix)
                .HasComment("Module Prefix")
                .HasColumnType("int(11)")
                .HasColumnName("module_prefix");
            entity.Property(e => e.RelatedId)
                .HasComment("Related ID")
                .HasColumnType("int(11)")
                .HasColumnName("related_id");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasComment("Remark")
                .HasColumnName("remark");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Complementary1614118171>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("complementary_1614118171")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.ChildId, "child_id");

            entity.HasIndex(e => e.ChildModulePrefix, "child_module_prefix");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.MotherId, "mother_id");

            entity.HasIndex(e => e.MotherModulePrefix, "mother_module_prefix");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.ChildId)
                .HasComment("Child ID")
                .HasColumnType("int(11)")
                .HasColumnName("child_id");
            entity.Property(e => e.ChildModulePrefix)
                .HasComment("Child Module Prefix")
                .HasColumnType("int(11)")
                .HasColumnName("child_module_prefix");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.MotherId)
                .HasComment("Mother ID")
                .HasColumnType("int(11)")
                .HasColumnName("mother_id");
            entity.Property(e => e.MotherModulePrefix)
                .HasComment("Mother Module Prefix")
                .HasColumnType("int(11)")
                .HasColumnName("mother_module_prefix");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Connections1565698558>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("connections_1565698558")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.FacebookChatColor)
                .HasMaxLength(10)
                .HasComment("Facebook Chat Color")
                .HasColumnName("facebook_chat_color");
            entity.Property(e => e.FacebookPageId)
                .HasMaxLength(250)
                .HasComment("Facebook Page ID")
                .HasColumnName("facebook_page_id");
            entity.Property(e => e.FbAppAnalytics)
                .HasMaxLength(1500)
                .HasComment("FB App Analytics")
                .HasColumnName("fb_app_analytics");
            entity.Property(e => e.FbAppId)
                .HasMaxLength(250)
                .HasComment("FB App ID")
                .HasColumnName("fb_app_id");
            entity.Property(e => e.FbAppSecretKey)
                .HasMaxLength(250)
                .HasComment("FB App Secret Key")
                .HasColumnName("fb_app_secret_key");
            entity.Property(e => e.FbPixel)
                .HasMaxLength(1500)
                .HasComment("FB Pixel")
                .HasColumnName("fb_pixel");
            entity.Property(e => e.FirebaseFileName)
                .HasMaxLength(250)
                .HasComment("Firebase File Name")
                .HasColumnName("firebase_file_name");
            entity.Property(e => e.FooterJs)
                .HasComment("Footer JS")
                .HasColumnType("text")
                .HasColumnName("footer_js");
            entity.Property(e => e.GAnalytics)
                .HasMaxLength(1000)
                .HasComment("G Analytics")
                .HasColumnName("g_analytics");
            entity.Property(e => e.HeadJs)
                .HasMaxLength(1000)
                .HasComment("Head JS")
                .HasColumnName("head_js");
            entity.Property(e => e.OnesignalAppId)
                .HasMaxLength(250)
                .HasComment("OneSignal App ID")
                .HasColumnName("onesignal_app_id");
            entity.Property(e => e.OnesignalAppSecretKey)
                .HasMaxLength(250)
                .HasComment("OneSignal App Secret Key")
                .HasColumnName("onesignal_app_secret_key");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Sharethis)
                .HasComment("Sharethis")
                .HasColumnType("text")
                .HasColumnName("sharethis");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<ContactForm8363>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("contact_form_8363")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Email)
                .HasMaxLength(250)
                .HasComment("Email")
                .HasColumnName("email");
            entity.Property(e => e.Message)
                .HasComment("Message")
                .HasColumnType("text")
                .HasColumnName("message");
            entity.Property(e => e.MobileNumber)
                .HasComment("Mobile Number")
                .HasColumnType("int(11)")
                .HasColumnName("mobile_number");
            entity.Property(e => e.Name)
                .HasMaxLength(250)
                .HasComment("Name")
                .HasColumnName("name");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Telephone)
                .HasComment("Telephone")
                .HasColumnType("int(11)")
                .HasColumnName("telephone");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<ContactInfo8363>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("contact_info_8363")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Email)
                .HasMaxLength(250)
                .HasComment("Email")
                .HasColumnName("email");
            entity.Property(e => e.Location)
                .HasMaxLength(250)
                .HasComment("Location")
                .HasColumnName("location");
            entity.Property(e => e.Phone)
                .HasMaxLength(250)
                .HasComment("Phone")
                .HasColumnName("phone");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Control1566842582>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("control_1566842582");

            entity.HasIndex(e => e.Code, "code").IsUnique();

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Active)
                .HasDefaultValueSql("'1'")
                .HasComment("Active")
                .HasColumnName("active");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Code)
                .HasMaxLength(250)
                .HasComment("Code")
                .HasColumnName("code");
            entity.Property(e => e.Color)
                .HasMaxLength(10)
                .HasComment("Color")
                .HasColumnName("color");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.File)
                .HasMaxLength(2000)
                .HasComment("File")
                .HasColumnName("file");
            entity.Property(e => e.FormattedText)
                .HasComment("Formatted Text")
                .HasColumnType("text")
                .HasColumnName("formatted_text");
            entity.Property(e => e.Photo)
                .HasMaxLength(50)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Text)
                .HasComment("Text")
                .HasColumnType("text")
                .HasColumnName("text");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Cookies1565697908>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("cookies_1565697908")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModuleId, "module_id");

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Browser)
                .HasComment("Browser")
                .HasColumnType("text")
                .HasColumnName("browser");
            entity.Property(e => e.BrowserName)
                .HasMaxLength(250)
                .HasComment("Browser Name")
                .HasColumnName("browser_name");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.ModuleId)
                .HasComment("Module ID")
                .HasColumnType("int(11)")
                .HasColumnName("module_id");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Token)
                .HasMaxLength(280)
                .HasComment("Token")
                .HasColumnName("token");
            entity.Property(e => e.UserId)
                .HasComment("User ID")
                .HasColumnType("int(11)")
                .HasColumnName("user_id");
        });

        modelBuilder.Entity<Countries1556139283>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("countries_1556139283")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Alpha2Code, "alpha_2_code").IsUnique();

            entity.HasIndex(e => e.Alpha3Code, "alpha_3_code").IsUnique();

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Active)
                .HasComment("Active")
                .HasColumnName("active");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Alpha2Code)
                .HasMaxLength(2)
                .HasComment("alpha_2_code")
                .HasColumnName("alpha_2_code");
            entity.Property(e => e.Alpha3Code)
                .HasMaxLength(3)
                .HasComment("alpha_3_code")
                .HasColumnName("alpha_3_code");
            entity.Property(e => e.CurrencyName)
                .HasMaxLength(250)
                .HasComment("Currency Name")
                .HasColumnName("currency_name");
            entity.Property(e => e.CurrencyShortname)
                .HasMaxLength(250)
                .HasComment("Currency Shortname")
                .HasColumnName("currency_shortname");
            entity.Property(e => e.CurrencySymbol)
                .HasMaxLength(250)
                .HasComment("Currency Symbol")
                .HasColumnName("currency_symbol");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Flag)
                .HasMaxLength(50)
                .HasComment("Flag")
                .HasColumnName("flag");
            entity.Property(e => e.Nationality)
                .HasMaxLength(250)
                .HasComment("Nationality")
                .HasColumnName("nationality");
            entity.Property(e => e.PhoneCode)
                .HasComment("Phone Code")
                .HasColumnType("int(5)")
                .HasColumnName("phone_code");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Croner8308>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("croner_8308")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ItemId, "item_id");

            entity.HasIndex(e => e.ModulePrefix, "module_prefix");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Emails)
                .HasMaxLength(250)
                .HasComment("Emails")
                .HasColumnName("emails");
            entity.Property(e => e.ItemId)
                .HasComment("Item ID")
                .HasColumnType("int(11)")
                .HasColumnName("item_id");
            entity.Property(e => e.ModulePrefix)
                .HasComment("Module Prefix")
                .HasColumnType("int(11)")
                .HasColumnName("module_prefix");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasComment("Remark")
                .HasColumnName("remark");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<DocumentationItems8343>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("documentation_items_8343")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdditionalContent)
                .HasComment("Additional Content")
                .HasColumnType("text")
                .HasColumnName("additional_content");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Documentation)
                .HasComment("Documentation")
                .HasColumnType("int(11)")
                .HasColumnName("documentation");
            entity.Property(e => e.OrderNumber)
                .HasComment("Order Number")
                .HasColumnType("int(11)")
                .HasColumnName("order_number");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Documentations8343>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("documentations_8343")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Errors)
                .HasDefaultValueSql("'0'")
                .HasComment("Errors")
                .HasColumnName("errors");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<EmploymentStatus8368>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("employment_status_8368")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<EntriesLog8503>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("entries_log_8503")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.EntryId, "entry_id");

            entity.HasIndex(e => e.EntryModule, "entry_module");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(250)
                .HasComment("Action")
                .HasColumnName("action");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.EntryId)
                .HasComment("Entry ID")
                .HasColumnType("int(11)")
                .HasColumnName("entry_id");
            entity.Property(e => e.EntryModule)
                .HasComment("Entry Module")
                .HasColumnType("int(11)")
                .HasColumnName("entry_module");
            entity.Property(e => e.Remark)
                .HasMaxLength(250)
                .HasComment("Remark")
                .HasColumnName("remark");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.UserId)
                .HasComment("User ID")
                .HasColumnType("int(11)")
                .HasColumnName("user_id");
            entity.Property(e => e.UserModule)
                .HasComment("User Module")
                .HasColumnType("int(11)")
                .HasColumnName("user_module");
        });

        modelBuilder.Entity<Error1528374155>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("error_1528374155")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Die)
                .HasComment("Die")
                .HasColumnName("die");
            entity.Property(e => e.ErrorDesc)
                .HasMaxLength(500)
                .HasComment("Error Desc")
                .HasColumnName("error_desc");
            entity.Property(e => e.Icon)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Logo'")
                .HasComment("Icon")
                .HasColumnName("icon");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Events8362>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("events_8362")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.EventDate)
                .HasComment("Event Date")
                .HasColumnName("event_date");
            entity.Property(e => e.EventsDescription)
                .HasComment("Events Description")
                .HasColumnType("text")
                .HasColumnName("events_description");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Files1577206823>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("files_1577206823")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.FullName, "full_name");

            entity.HasIndex(e => e.Name, "name");

            entity.HasIndex(e => e.ProtectedFile, "protected_file");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.AverageColor)
                .HasMaxLength(10)
                .HasComment("Average Color")
                .HasColumnName("average_color");
            entity.Property(e => e.Caption)
                .HasComment("Caption")
                .HasColumnType("text")
                .HasColumnName("caption");
            entity.Property(e => e.Credit)
                .HasMaxLength(250)
                .HasComment("Credit")
                .HasColumnName("credit");
            entity.Property(e => e.CreditLink)
                .HasMaxLength(1000)
                .HasComment("Credit Link")
                .HasColumnName("credit_link");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Extension)
                .HasMaxLength(10)
                .HasComment("Extension")
                .HasColumnName("extension");
            entity.Property(e => e.FullName)
                .HasMaxLength(250)
                .HasComment("Full Name")
                .HasColumnName("full_name");
            entity.Property(e => e.Height)
                .HasComment("Height")
                .HasColumnType("int(11)")
                .HasColumnName("height");
            entity.Property(e => e.Name)
                .HasMaxLength(250)
                .HasComment("Name")
                .HasColumnName("name");
            entity.Property(e => e.OriginalName)
                .HasMaxLength(250)
                .HasComment("Original Name")
                .HasColumnName("original_name");
            entity.Property(e => e.ProtectedFile)
                .HasDefaultValueSql("'0'")
                .HasComment("Protected File")
                .HasColumnName("protected_file");
            entity.Property(e => e.Quality)
                .HasComment("Quality")
                .HasColumnType("int(11)")
                .HasColumnName("quality");
            entity.Property(e => e.Reference)
                .HasMaxLength(250)
                .HasComment("Reference")
                .HasColumnName("reference");
            entity.Property(e => e.RelatedModule)
                .HasComment("Related Module")
                .HasColumnType("int(11)")
                .HasColumnName("related_module");
            entity.Property(e => e.RelatedModuleId)
                .HasComment("Related Module ID")
                .HasColumnType("int(11)")
                .HasColumnName("related_module_id");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Size)
                .HasComment("Size")
                .HasColumnName("size");
            entity.Property(e => e.SourceLink)
                .HasMaxLength(1000)
                .HasComment("Source Link")
                .HasColumnName("source_link");
            entity.Property(e => e.SourceName)
                .HasMaxLength(250)
                .HasComment("Source Name")
                .HasColumnName("source_name");
            entity.Property(e => e.SubType)
                .HasMaxLength(250)
                .HasComment("Sub Type")
                .HasColumnName("sub_type");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Type)
                .HasMaxLength(250)
                .HasComment("Type")
                .HasColumnName("type");
            entity.Property(e => e.UploaderModulePrefix)
                .HasComment("Uploader Module Prefix")
                .HasColumnType("int(11)")
                .HasColumnName("uploader_module_prefix");
            entity.Property(e => e.UploaderUserId)
                .HasComment("Uploader User ID")
                .HasColumnType("int(11)")
                .HasColumnName("uploader_user_id");
            entity.Property(e => e.Width)
                .HasComment("Width")
                .HasColumnType("int(11)")
                .HasColumnName("width");
        });

        modelBuilder.Entity<Fonts1582219344>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("fonts_1582219344")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.CssName, "css_name").IsUnique();

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.File, "file").HasAnnotation("MySql:IndexPrefixLength", new[] { 333 });

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.CssName)
                .HasMaxLength(250)
                .HasComment("CSS Name")
                .HasColumnName("css_name");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.File)
                .HasMaxLength(2000)
                .HasComment("File")
                .HasColumnName("file");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Gender8371>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("gender_8371")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<HashWords1507402735>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("hash_words_1507402735")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.Hash, "hash");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Hash)
                .HasMaxLength(250)
                .HasComment("Hash")
                .HasColumnName("hash");
            entity.Property(e => e.PhpVariable)
                .HasMaxLength(250)
                .HasComment("PHP Variable")
                .HasColumnName("php_variable");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<HighSchoolCountry8371>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("high_school_country_8371")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<HomeSlider8362>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("home_slider_8362")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Link)
                .HasMaxLength(1000)
                .HasComment("Link")
                .HasColumnName("link");
            entity.Property(e => e.OrderNumber)
                .HasComment("Order Number")
                .HasColumnType("int(11)")
                .HasColumnName("order_number");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Subtitle)
                .HasMaxLength(250)
                .HasComment("Subtitle")
                .HasColumnName("subtitle");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
            entity.Property(e => e.Video)
                .HasMaxLength(1000)
                .HasComment("Video")
                .HasColumnName("video");
        });

        modelBuilder.Entity<HomeVideos8429>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("home_videos_8429")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
            entity.Property(e => e.Video)
                .HasMaxLength(1000)
                .HasComment("Video")
                .HasColumnName("video");
        });

        modelBuilder.Entity<InternalSystem8367>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("internal_system_8367")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.PdfFile)
                .HasMaxLength(1000)
                .HasComment("Pdf File")
                .HasColumnName("pdf_file");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<JoinUs8367>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("join_us_8367")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Cv)
                .HasMaxLength(1000)
                .HasComment("Cv")
                .HasColumnName("cv");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Major)
                .HasComment("Major")
                .HasColumnType("int(11)")
                .HasColumnName("major");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<JoiningRequestForm8371>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("joining_request_form_8371")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Active)
                .HasMaxLength(250)
                .HasDefaultValueSql("'0'")
                .HasComment("Active")
                .HasColumnName("active");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.AllAttested)
                .HasMaxLength(1000)
                .HasComment("All University certificates (attested)")
                .HasColumnName("all_attested");
            entity.Property(e => e.Average)
                .HasComment("Average")
                .HasColumnType("int(11)")
                .HasColumnName("average");
            entity.Property(e => e.BankReceipt)
                .HasMaxLength(1000)
                .HasComment("Bank Receipt")
                .HasColumnName("bank_receipt");
            entity.Property(e => e.Branch)
                .HasComment("Branch")
                .HasColumnType("int(11)")
                .HasColumnName("branch");
            entity.Property(e => e.CertificateConduct)
                .HasMaxLength(1000)
                .HasComment("Certificate of non-conviction / good conduct")
                .HasColumnName("certificate_conduct");
            entity.Property(e => e.ConfirmEmailAddress)
                .HasMaxLength(250)
                .HasComment("Confirm Email Address")
                .HasColumnName("confirm_email_address");
            entity.Property(e => e.ConfirmThat)
                .HasComment("I declare that all the information including the academic certificates in the application are correct, and in the event that it turns out otherwise, the Association has the right to withdraw its decision to register me as a member, and I also bear the civil and criminal legal responsibility resulting from that.")
                .HasColumnName("confirm_that");
            entity.Property(e => e.Country)
                .HasComment("Country")
                .HasColumnType("int(11)")
                .HasColumnName("country");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.DateOfBirth)
                .HasComment("Date of Birth")
                .HasColumnName("date_of_birth");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.DisabilityDetails).HasComment("Details about disability");
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(250)
                .HasComment("Email Address")
                .HasColumnName("email_address");
            entity.Property(e => e.FullName)
                .HasMaxLength(250)
                .HasComment("Full Name")
                .HasColumnName("full_name");
            entity.Property(e => e.FullNameEn)
                .HasMaxLength(250)
                .HasColumnName("full_name_en");
            entity.Property(e => e.Gender)
                .HasComment("Gender")
                .HasColumnType("int(11)")
                .HasColumnName("gender");
            entity.Property(e => e.GovernorateAbroad)
                .HasMaxLength(250)
                .HasComment("Governorate in case of residence abroad")
                .HasColumnName("governorate_abroad");
            entity.Property(e => e.GraduationYear)
                .HasComment("Graduation Year")
                .HasColumnType("int(11)")
                .HasColumnName("graduation_year");
            entity.Property(e => e.HasDisability)
                .HasMaxLength(10)
                .HasDefaultValueSql("'No'")
                .HasComment("Disability Status (Yes/No)");
            entity.Property(e => e.HighAttested)
                .HasMaxLength(1000)
                .HasComment("High school certificate (attested)")
                .HasColumnName("high_attested");
            entity.Property(e => e.HomeAdress)
                .HasMaxLength(250)
                .HasComment("Home Adress")
                .HasColumnName("home_adress");
            entity.Property(e => e.IdNumber)
                .HasComment("Id Number")
                .HasColumnType("int(11)")
                .HasColumnName("id_number");
            entity.Property(e => e.MobileNumber)
                .HasComment("Mobile Number")
                .HasColumnType("int(11)")
                .HasColumnName("mobile_number");
            entity.Property(e => e.MotherProvince)
                .HasComment("Mother province")
                .HasColumnType("int(11)")
                .HasColumnName("mother_province");
            entity.Property(e => e.PalceOfBirth)
                .HasMaxLength(250)
                .HasComment("Palce of Birth")
                .HasColumnName("palce_of_birth");
            entity.Property(e => e.ProofPassport)
                .HasMaxLength(1000)
                .HasComment("Proof of identity (identity / passport)")
                .HasColumnName("proof_passport");
            entity.Property(e => e.ProvinceResidence)
                .HasComment("Province of current residence")
                .HasColumnType("int(11)")
                .HasColumnName("province_residence");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.SocialSituation)
                .HasComment("Social Situation")
                .HasColumnType("int(11)")
                .HasColumnName("social_situation");
            entity.Property(e => e.Submitted)
                .HasMaxLength(250)
                .HasDefaultValueSql("'0'")
                .HasComment("Submitted")
                .HasColumnName("submitted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.User)
                .HasComment("User")
                .HasColumnType("int(11)")
                .HasColumnName("user");
            entity.Property(e => e.WorkProof)
                .HasMaxLength(1000)
                .HasComment("Work Proof")
                .HasColumnName("work_proof");
        });

        modelBuilder.Entity<Languages1557157519>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("languages_1557157519")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Active)
                .HasDefaultValueSql("'1'")
                .HasComment("Active")
                .HasColumnName("active");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Direction)
                .HasMaxLength(3)
                .HasComment("Direction")
                .HasColumnName("direction");
            entity.Property(e => e.LanguageName)
                .HasMaxLength(250)
                .HasComment("Language Name")
                .HasColumnName("language_name");
            entity.Property(e => e.Prefix)
                .HasMaxLength(250)
                .HasComment("Prefix")
                .HasColumnName("prefix");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<LinkHandler1566934564>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("link_handler_1566934564")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.AllEntries, "all_entries");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModulePrefix, "module_prefix");

            entity.HasIndex(e => e.Single, "single");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.AllEntries)
                .HasMaxLength(250)
                .HasComment("All Entries")
                .HasColumnName("all_entries");
            entity.Property(e => e.AllEntriesDescription)
                .HasComment("All Entries Description")
                .HasColumnType("text")
                .HasColumnName("all_entries_description");
            entity.Property(e => e.AllEntriesPhoto)
                .HasMaxLength(2000)
                .HasComment("All Entries Photo")
                .HasColumnName("all_entries_photo");
            entity.Property(e => e.AllEntriesTitle)
                .HasMaxLength(250)
                .HasComment("All Entries Title")
                .HasColumnName("all_entries_title");
            entity.Property(e => e.Custom)
                .HasMaxLength(250)
                .HasComment("Custom")
                .HasColumnName("custom");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.ModulePrefix)
                .HasComment("Module Prefix")
                .HasColumnType("int(11)")
                .HasColumnName("module_prefix");
            entity.Property(e => e.PublishDateField)
                .HasComment("Publish Date Field")
                .HasColumnType("int(11)")
                .HasColumnName("publish_date_field");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.RobotFollow)
                .HasDefaultValueSql("'1'")
                .HasComment("Robot Follow")
                .HasColumnName("robot_follow");
            entity.Property(e => e.RobotIndex)
                .HasDefaultValueSql("'1'")
                .HasComment("Robot Index")
                .HasColumnName("robot_index");
            entity.Property(e => e.Single)
                .HasMaxLength(250)
                .HasComment("Single")
                .HasColumnName("single");
            entity.Property(e => e.SingleAlternative)
                .HasComment("Single Description Alternative")
                .HasColumnType("int(11)")
                .HasColumnName("single_alternative");
            entity.Property(e => e.SingleDescription)
                .HasComment("Single Description")
                .HasColumnType("int(11)")
                .HasColumnName("single_description");
            entity.Property(e => e.SinglePhoto)
                .HasComment("Single Photo")
                .HasColumnType("int(11)")
                .HasColumnName("single_photo");
            entity.Property(e => e.SinglePhotoDescription)
                .HasComment("Single Photo Description")
                .HasColumnType("int(11)")
                .HasColumnName("single_photo_description");
            entity.Property(e => e.SingleTitle)
                .HasComment("Single Title")
                .HasColumnType("int(11)")
                .HasColumnName("single_title");
            entity.Property(e => e.SingleTitleAlternative)
                .HasComment("Single Title Alternative")
                .HasColumnType("int(11)")
                .HasColumnName("single_title_alternative");
            entity.Property(e => e.SingleTitlePrefix)
                .HasMaxLength(250)
                .HasComment("Single Title Prefix")
                .HasColumnName("single_title_prefix");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Mailer1565894237>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mailer_1565894237");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModuleAction, "module_action");

            entity.HasIndex(e => e.ModuleId, "module_id");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.BccEmail)
                .HasMaxLength(250)
                .HasComment("BCC Email")
                .HasColumnName("bcc_email");
            entity.Property(e => e.CcEmail)
                .HasMaxLength(250)
                .HasComment("CC Email")
                .HasColumnName("cc_email");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.EmailTitle)
                .HasMaxLength(250)
                .HasComment("Email Title")
                .HasColumnName("email_title");
            entity.Property(e => e.ExtraCss)
                .HasComment("Extra CSS")
                .HasColumnType("text")
                .HasColumnName("extra_css");
            entity.Property(e => e.FromEmail)
                .HasMaxLength(250)
                .HasComment("From Email")
                .HasColumnName("from_email");
            entity.Property(e => e.IncludeSiteName)
                .HasDefaultValueSql("'1'")
                .HasComment("Include Site Name")
                .HasColumnName("include_site_name");
            entity.Property(e => e.ModuleAction)
                .HasComment("Module Action")
                .HasColumnType("int(11)")
                .HasColumnName("module_action");
            entity.Property(e => e.ModuleId)
                .HasComment("Module ID")
                .HasColumnType("int(11)")
                .HasColumnName("module_id");
            entity.Property(e => e.ReplyEmail)
                .HasMaxLength(250)
                .HasComment("Reply Email")
                .HasColumnName("reply_email");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.ToEmail)
                .HasMaxLength(250)
                .HasComment("To Email")
                .HasColumnName("to_email");
        });

        modelBuilder.Entity<Majors8367>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("majors_8367")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Meepo1646265283>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("meepo_1646265283")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Html)
                .HasComment("HTML")
                .HasColumnType("text")
                .HasColumnName("html");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<MemberEducation8417>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("member_education_8417")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Appreciation)
                .HasMaxLength(250)
                .HasComment("Appreciation")
                .HasColumnName("appreciation");
            entity.Property(e => e.CollegeName)
                .HasMaxLength(250)
                .HasComment("College Name")
                .HasColumnName("college_name");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.NameDegree)
                .HasMaxLength(250)
                .HasComment("Name of the university (highest degree)")
                .HasColumnName("name_degree");
            entity.Property(e => e.RelatedId)
                .HasComment("Related ID")
                .HasColumnType("int(11)")
                .HasColumnName("related_id");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.SpecializationinArabic)
                .HasMaxLength(250)
                .HasComment("Specialization(In Arabic)")
                .HasColumnName("specializationin_arabic");
            entity.Property(e => e.SpecializationinEnglish)
                .HasMaxLength(250)
                .HasComment("Specialization(In English)")
                .HasColumnName("specializationin_english");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.UndergraduateDegree)
                .HasComment("Undergraduate degree")
                .HasColumnType("int(11)")
                .HasColumnName("undergraduate_degree");
            entity.Property(e => e.UniversityCountry)
                .HasComment("University Country")
                .HasColumnType("int(11)")
                .HasColumnName("university_country");
            entity.Property(e => e.UniversityYear)
                .HasComment("University Graduation Year")
                .HasColumnType("int(11)")
                .HasColumnName("university_year");
        });

        modelBuilder.Entity<Members8364>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("members_8364")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.JobName)
                .HasMaxLength(250)
                .HasComment("Job Name")
                .HasColumnName("job_name");
            entity.Property(e => e.Name)
                .HasMaxLength(250)
                .HasComment("Name")
                .HasColumnName("name");
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(250)
                .HasComment("Order Number")
                .HasColumnName("order_number");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Summary)
                .HasMaxLength(250)
                .HasComment("Summary")
                .HasColumnName("summary");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Menu1564508145>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("menu_1564508145")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<MenuItems1564508835>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("menu_items_1564508835")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ItemId, "item_id");

            entity.HasIndex(e => e.MenuKey, "menu_key");

            entity.HasIndex(e => e.ModulePrefix, "module_prefix");

            entity.HasIndex(e => e.SubOf, "sub_of");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.CustomLink)
                .HasMaxLength(1000)
                .HasComment("Custom Link")
                .HasColumnName("custom_link");
            entity.Property(e => e.CustomTitle)
                .HasMaxLength(250)
                .HasComment("Custom Title")
                .HasColumnName("custom_title");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.ItemId)
                .HasComment("Item ID")
                .HasColumnType("int(5)")
                .HasColumnName("item_id");
            entity.Property(e => e.MenuKey)
                .HasComment("Menu Key")
                .HasColumnType("int(5)")
                .HasColumnName("menu_key");
            entity.Property(e => e.ModuleField)
                .HasMaxLength(40)
                .HasComment("Module Field")
                .HasColumnName("module_field");
            entity.Property(e => e.ModulePrefix)
                .HasMaxLength(250)
                .HasComment("Module Prefix")
                .HasColumnName("module_prefix");
            entity.Property(e => e.OpenNewWindow)
                .HasComment("Open New Window")
                .HasColumnName("open_new_window");
            entity.Property(e => e.OrderNum)
                .HasDefaultValueSql("'100'")
                .HasComment("Order Num")
                .HasColumnType("int(11)")
                .HasColumnName("order_num");
            entity.Property(e => e.PointsToHome)
                .HasComment("Points to Home")
                .HasColumnName("points_to_home");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.SubOf)
                .HasDefaultValueSql("'0'")
                .HasComment("Sub Of")
                .HasColumnType("int(5)")
                .HasColumnName("sub_of");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Module>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("modules")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModulePrefix, "module_prefix").HasAnnotation("MySql:IndexPrefixLength", new[] { 333 });

            entity.HasIndex(e => e.OrderBy, "order_by");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Cluster)
                .HasDefaultValueSql("'0'")
                .HasComment("Cluster")
                .HasColumnName("cluster");
            entity.Property(e => e.Commerce)
                .HasDefaultValueSql("'0'")
                .HasComment("Commerce")
                .HasColumnName("commerce");
            entity.Property(e => e.Core)
                .HasDefaultValueSql("'0'")
                .HasComment("Core")
                .HasColumnName("core");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.ExternalAccess)
                .HasDefaultValueSql("'0'")
                .HasComment("External Access")
                .HasColumnName("external_access");
            entity.Property(e => e.IsComplemantary)
                .HasDefaultValueSql("'0'")
                .HasComment("Is Complemantary")
                .HasColumnName("is_complemantary");
            entity.Property(e => e.IsEditOnly)
                .HasDefaultValueSql("'0'")
                .HasComment("Is Edit Only")
                .HasColumnName("is_edit_only");
            entity.Property(e => e.LegionBuild)
                .HasComment("Legion Build")
                .HasColumnType("int(5)")
                .HasColumnName("legion_build");
            entity.Property(e => e.LegionVersion)
                .HasDefaultValueSql("'1'")
                .HasComment("Legion Version")
                .HasColumnType("int(5)")
                .HasColumnName("legion_version");
            entity.Property(e => e.MainIcon)
                .HasMaxLength(250)
                .HasComment("Main Icon")
                .HasColumnName("main_icon");
            entity.Property(e => e.Ml)
                .HasDefaultValueSql("'0'")
                .HasComment("ML")
                .HasColumnName("ml");
            entity.Property(e => e.Models)
                .HasMaxLength(1000)
                .HasDefaultValueSql("'add,edit,delete,list,usage'")
                .HasComment("Models")
                .HasColumnName("models");
            entity.Property(e => e.ModuleName)
                .HasMaxLength(250)
                .HasComment("Module Name")
                .HasColumnName("module_name");
            entity.Property(e => e.ModulePrefix)
                .HasMaxLength(500)
                .HasComment("Module Prefix")
                .HasColumnName("module_prefix");
            entity.Property(e => e.OrderBy)
                .HasComment("Order By")
                .HasColumnType("int(11)")
                .HasColumnName("order_by");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Version)
                .HasMaxLength(5)
                .HasComment("Version")
                .HasColumnName("version");
        });

        modelBuilder.Entity<ModuleAction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("module_actions")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModuleId, "module_id");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .HasComment("Icon")
                .HasColumnName("icon");
            entity.Property(e => e.ModuleId)
                .HasComment("Module ID")
                .HasColumnType("int(11)")
                .HasColumnName("module_id");
            entity.Property(e => e.Private)
                .HasDefaultValueSql("'0'")
                .HasComment("Private")
                .HasColumnName("private");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .HasComment("Title")
                .HasColumnName("title");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasComment("Type")
                .HasColumnName("type");
        });

        modelBuilder.Entity<ModuleField>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("module_fields")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModuleId, "module_id");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.DbDefault)
                .HasMaxLength(250)
                .HasComment("DB Default")
                .HasColumnName("db_default");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.FieldName)
                .HasMaxLength(250)
                .HasComment("Field Name")
                .HasColumnName("field_name");
            entity.Property(e => e.IsMl)
                .HasDefaultValueSql("'0'")
                .HasComment("Is ML")
                .HasColumnName("is_ml");
            entity.Property(e => e.IsUnique)
                .HasDefaultValueSql("'0'")
                .HasComment("Is Unique")
                .HasColumnName("is_unique");
            entity.Property(e => e.Label)
                .HasMaxLength(250)
                .HasComment("Label")
                .HasColumnName("label");
            entity.Property(e => e.Main)
                .HasDefaultValueSql("'0'")
                .HasComment("Main")
                .HasColumnName("main");
            entity.Property(e => e.ModuleId)
                .HasComment("Module ID")
                .HasColumnType("int(11)")
                .HasColumnName("module_id");
            entity.Property(e => e.MultiFiles)
                .HasDefaultValueSql("'0'")
                .HasComment("Multi Files")
                .HasColumnName("multi_files");
            entity.Property(e => e.NoMce)
                .HasDefaultValueSql("'0'")
                .HasComment("NoMCE")
                .HasColumnName("noMCE");
            entity.Property(e => e.ParenterField)
                .HasDefaultValueSql("'0'")
                .HasComment("Parenter Field")
                .HasColumnName("parenter_field");
            entity.Property(e => e.ProtectedFile)
                .HasDefaultValueSql("'0'")
                .HasComment("Protected File")
                .HasColumnName("protected_file");
            entity.Property(e => e.Required)
                .HasDefaultValueSql("'0'")
                .HasComment("Required")
                .HasColumnName("required");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.SelectField)
                .HasMaxLength(250)
                .HasComment("Select Field")
                .HasColumnName("select_field");
            entity.Property(e => e.SelectTable)
                .HasMaxLength(250)
                .HasComment("Select Table")
                .HasColumnName("select_table");
            entity.Property(e => e.SubSubType)
                .HasMaxLength(250)
                .HasComment("Sub Sub Type")
                .HasColumnName("sub_sub_type");
            entity.Property(e => e.SubType)
                .HasMaxLength(250)
                .HasComment("Sub Type")
                .HasColumnName("sub_type");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Type)
                .HasMaxLength(250)
                .HasComment("Type")
                .HasColumnName("type");
            entity.Property(e => e.VisibilityMatrix)
                .HasMaxLength(250)
                .HasComment("Visibility Matrix")
                .HasColumnName("visibility_matrix");
        });

        modelBuilder.Entity<ModuleSetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("module_settings")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModulePrefix, "module_prefix");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.DefaultColumn)
                .HasMaxLength(250)
                .HasComment("Default Column")
                .HasColumnName("default_column");
            entity.Property(e => e.DefaultOrder)
                .HasMaxLength(4)
                .HasComment("Default Order")
                .HasColumnName("default_order");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.ItemsPerPage)
                .HasComment("Items Per Page")
                .HasColumnType("int(5)")
                .HasColumnName("items_per_page");
            entity.Property(e => e.MenuField)
                .HasMaxLength(250)
                .HasComment("Menu Field")
                .HasColumnName("menu_field");
            entity.Property(e => e.MlFields)
                .HasMaxLength(250)
                .HasComment("ML Fields")
                .HasColumnName("ml_fields");
            entity.Property(e => e.ModulePrefix)
                .HasMaxLength(250)
                .HasComment("Module Prefix")
                .HasColumnName("module_prefix");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<News8362>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("news_8362")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.PublishDate)
                .HasComment("Publish Date")
                .HasColumnName("publish_date");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Summary)
                .HasComment("Summary")
                .HasColumnType("text")
                .HasColumnName("summary");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(600)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Notifier1644648674>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("notifier_1644648674")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModuleAction, "module_action");

            entity.HasIndex(e => e.ModuleId, "module_id");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.EmailNotification)
                .HasDefaultValueSql("'0'")
                .HasComment("Email Notification")
                .HasColumnName("email_notification");
            entity.Property(e => e.ModuleAction)
                .HasComment("Module Action")
                .HasColumnType("int(11)")
                .HasColumnName("module_action");
            entity.Property(e => e.ModuleId)
                .HasComment("Module ID")
                .HasColumnType("int(11)")
                .HasColumnName("module_id");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<OtherLaws8419>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("other_laws_8419")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Summary)
                .HasMaxLength(10000)
                .HasComment("Summary")
                .HasColumnName("summary");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Pages1478423482>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("pages_1478423482");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.Slug, "slug").IsUnique();

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdditionalFile)
                .HasMaxLength(250)
                .HasComment("Additional File")
                .HasColumnName("additional_file");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Files)
                .HasMaxLength(2000)
                .HasComment("Files")
                .HasColumnName("files");
            entity.Property(e => e.Photo)
                .HasMaxLength(2000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.SigninRequired)
                .HasComment("Signin Required")
                .HasColumnType("int(11)")
                .HasColumnName("signin_required");
            entity.Property(e => e.Slug)
                .HasMaxLength(250)
                .HasComment("Slug")
                .HasColumnName("slug");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(500)
                .HasComment("Title")
                .HasColumnName("title");
            entity.Property(e => e.WithMessenger)
                .HasDefaultValueSql("'1'")
                .HasComment("With Messenger")
                .HasColumnName("with_messenger");
            entity.Property(e => e.WithShareFunctionality)
                .HasDefaultValueSql("'1'")
                .HasComment("With Share Functionality")
                .HasColumnName("with_share_functionality");
        });

        modelBuilder.Entity<Photos8366>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("photos_8366")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.AlbumCategory)
                .HasComment("Album Category")
                .HasColumnType("int(11)")
                .HasColumnName("album_category");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Photo)
                .HasMaxLength(2000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<PhotosLibrary8366>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("photos_library__8366")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.CoverPhoto)
                .HasMaxLength(2000)
                .HasComment("Cover Photo")
                .HasColumnName("cover_photo");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<PisOffices8363>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("pis_offices_8363")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Location)
                .HasMaxLength(250)
                .HasComment("Location")
                .HasColumnName("location");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Privileges1565709771>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("privileges_1565709771")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModuleName, "module_name");

            entity.HasIndex(e => e.TypeName, "type_name");

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.ModuleName)
                .HasMaxLength(250)
                .HasComment("Module Name")
                .HasColumnName("module_name");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.TypeName)
                .HasMaxLength(250)
                .HasComment("Type Name")
                .HasColumnName("type_name");
            entity.Property(e => e.UserId)
                .HasComment("User ID")
                .HasColumnType("int(11)")
                .HasColumnName("user_id");
        });

        modelBuilder.Entity<ProgramsAndTraining8366>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("programs_and_training_8366")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.PublishDate)
                .HasComment("Publish Date")
                .HasColumnName("publish_date");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<ProtectedFilesHash863024>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("protected_files_hash_863024")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Device)
                .HasComment("Device")
                .HasColumnType("int(11)")
                .HasColumnName("device");
            entity.Property(e => e.FileName)
                .HasMaxLength(250)
                .HasComment("File Name")
                .HasColumnName("file_name");
            entity.Property(e => e.Hash)
                .HasMaxLength(250)
                .HasComment("Hash")
                .HasColumnName("hash");
            entity.Property(e => e.Ip)
                .HasMaxLength(250)
                .HasComment("IP")
                .HasColumnName("ip");
            entity.Property(e => e.RequestedFileVersion)
                .HasMaxLength(250)
                .HasComment("Requested File Version")
                .HasColumnName("requested_file_version");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.User)
                .HasComment("User")
                .HasColumnType("int(11)")
                .HasColumnName("user");
            entity.Property(e => e.UserModule)
                .HasComment("User Module")
                .HasColumnType("int(11)")
                .HasColumnName("user_module");
            entity.Property(e => e.Version)
                .HasMaxLength(250)
                .HasComment("Version")
                .HasColumnName("version");
        });

        modelBuilder.Entity<Provinces8371>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("provinces_8371")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Psn1627841195>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("psn_1627841195")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModulePrefix, "module_prefix");

            entity.HasIndex(e => e.User, "user");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Extra)
                .HasMaxLength(1000)
                .HasComment("Extra")
                .HasColumnName("extra");
            entity.Property(e => e.Message)
                .HasMaxLength(250)
                .HasComment("Message")
                .HasColumnName("message");
            entity.Property(e => e.ModulePrefix)
                .HasComment("Module Prefix")
                .HasColumnType("int(11)")
                .HasColumnName("module_prefix");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Seen)
                .HasDefaultValueSql("'0'")
                .HasComment("Seen")
                .HasColumnName("seen");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
            entity.Property(e => e.User)
                .HasMaxLength(250)
                .HasComment("User")
                .HasColumnName("user");
        });

        modelBuilder.Entity<Publications8367>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("publications_8367")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Link)
                .HasMaxLength(1000)
                .HasComment("Link")
                .HasColumnName("link");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.PublishDate)
                .HasComment("Publish Date")
                .HasColumnName("publish_date");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<QuickAccess1563567918>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("quick_access_1563567918")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModulePrefix, "module_prefix");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.ActionOfModule)
                .HasMaxLength(250)
                .HasComment("Action of Module")
                .HasColumnName("action_of_module");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.CustomLink)
                .HasMaxLength(500)
                .HasComment("Custom Link")
                .HasColumnName("custom_link");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .HasComment("Icon")
                .HasColumnName("icon");
            entity.Property(e => e.ModulePrefix)
                .HasMaxLength(250)
                .HasComment("Module Prefix")
                .HasColumnName("module_prefix");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.TitleOfLink)
                .HasMaxLength(250)
                .HasComment("Title of link")
                .HasColumnName("title_of_link");
        });

        modelBuilder.Entity<SeoCustom852526>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("seo_custom_852526");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModuleId, "module_id");

            entity.HasIndex(e => e.RelatedId, "related_id");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.DefaultLanguage)
                .HasComment("Default Language")
                .HasColumnType("int(11)")
                .HasColumnName("default_language");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Description)
                .HasComment("Description")
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Meta)
                .HasComment("Meta")
                .HasColumnType("text")
                .HasColumnName("meta");
            entity.Property(e => e.ModuleId)
                .HasComment("Module ID")
                .HasColumnType("int(11)")
                .HasColumnName("module_id");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.RelatedId)
                .HasComment("Related ID")
                .HasColumnType("int(11)")
                .HasColumnName("related_id");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
            entity.Property(e => e.Type)
                .HasMaxLength(250)
                .HasComment("Type")
                .HasColumnName("type");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("settings")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminModifyId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_modify_id");
            entity.Property(e => e.AosAnimation).HasColumnName("aos_animation");
            entity.Property(e => e.ApiToken)
                .HasMaxLength(2000)
                .HasColumnName("api_token");
            entity.Property(e => e.AreYouSure).HasColumnName("are_you_sure");
            entity.Property(e => e.Author)
                .HasMaxLength(250)
                .HasDefaultValueSql("'ProVision'")
                .HasColumnName("author");
            entity.Property(e => e.AutoLang).HasColumnName("auto_lang");
            entity.Property(e => e.Charset)
                .HasMaxLength(250)
                .HasDefaultValueSql("'utf8'")
                .HasColumnName("charset");
            entity.Property(e => e.ClearCache).HasColumnName("clear_cache");
            entity.Property(e => e.ClearCachePanel).HasColumnName("clear_cache_panel");
            entity.Property(e => e.CmsFolder)
                .HasMaxLength(150)
                .HasColumnName("cms_folder");
            entity.Property(e => e.CpanelFolder)
                .HasMaxLength(150)
                .HasColumnName("cpanel_folder");
            entity.Property(e => e.CustomErrorlogPath)
                .HasMaxLength(200)
                .HasColumnName("custom_errorlog_path");
            entity.Property(e => e.CustomSystem).HasColumnName("custom_system");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Debug).HasColumnName("debug");
            entity.Property(e => e.DefaultFrom)
                .HasMaxLength(500)
                .HasDefaultValueSql("'no-reply@domain.com'")
                .HasColumnName("default_from");
            entity.Property(e => e.DefaultReplyto)
                .HasMaxLength(500)
                .HasDefaultValueSql("'no-reply@domain.com'")
                .HasColumnName("default_replyto");
            entity.Property(e => e.ExecTime).HasColumnName("exec_time");
            entity.Property(e => e.Facebook)
                .HasMaxLength(500)
                .HasDefaultValueSql("'facebook.jpg'")
                .HasColumnName("facebook");
            entity.Property(e => e.Fav)
                .HasMaxLength(2000)
                .HasDefaultValueSql("'default_fav.png'")
                .HasColumnName("fav");
            entity.Property(e => e.FavDark)
                .HasMaxLength(60)
                .HasDefaultValueSql("'default_fav.png'")
                .HasColumnName("fav_dark");
            entity.Property(e => e.File)
                .HasMaxLength(500)
                .HasComment("file extentions")
                .HasColumnName("file");
            entity.Property(e => e.HtmlBackgroundColor)
                .HasMaxLength(20)
                .HasDefaultValueSql("'#FFFFFF'")
                .HasColumnName("html_background_color");
            entity.Property(e => e.Http).HasColumnName("http");
            entity.Property(e => e.Language)
                .HasColumnType("int(5)")
                .HasColumnName("language");
            entity.Property(e => e.LegacyMode)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("legacy_mode");
            entity.Property(e => e.Login)
                .HasMaxLength(30)
                .HasColumnName("login");
            entity.Property(e => e.Logo)
                .HasMaxLength(2000)
                .HasDefaultValueSql("'default_logo.png'")
                .HasColumnName("logo");
            entity.Property(e => e.MainColor)
                .HasMaxLength(25)
                .HasDefaultValueSql("'a3d65c'")
                .HasColumnName("main_color");
            entity.Property(e => e.MainFont)
                .HasColumnType("int(11)")
                .HasColumnName("main_font");
            entity.Property(e => e.MainUrl)
                .HasMaxLength(150)
                .HasColumnName("main_url");
            entity.Property(e => e.MaxUploadSize)
                .HasDefaultValueSql("'50000000'")
                .HasColumnType("int(11)")
                .HasColumnName("max_upload_size");
            entity.Property(e => e.Photo)
                .HasMaxLength(500)
                .HasComment("photo extentions")
                .HasColumnName("photo");
            entity.Property(e => e.SiteDesc)
                .HasMaxLength(2000)
                .HasColumnName("site_desc");
            entity.Property(e => e.SiteName)
                .HasMaxLength(500)
                .HasDefaultValueSql("'ProVision'")
                .HasColumnName("site_name");
            entity.Property(e => e.SiteShortName)
                .HasMaxLength(30)
                .HasColumnName("site_short_name");
            entity.Property(e => e.Sitemapping).HasColumnName("sitemapping");
            entity.Property(e => e.SubMenuColor)
                .HasMaxLength(10)
                .HasDefaultValueSql("'#cfcfcf'")
                .HasColumnName("sub_menu_color");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Timezone)
                .HasMaxLength(250)
                .HasDefaultValueSql("'Asia/Jerusalem'")
                .HasColumnName("timezone");
            entity.Property(e => e.Uc).HasColumnName("uc");
            entity.Property(e => e.UnfoldInstalled)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("unfoldInstalled");
            entity.Property(e => e.Visibility)
                .HasMaxLength(50)
                .HasDefaultValueSql("'NOINDEX,NOFOLLOW'")
                .HasColumnName("visibility");
            entity.Property(e => e.Www).HasColumnName("www");
        });

        modelBuilder.Entity<Sms1583164170>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("sms_1583164170")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.CountryCode)
                .HasComment("Country Code")
                .HasColumnType("int(5)")
                .HasColumnName("country_code");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Message)
                .HasMaxLength(250)
                .HasComment("Message")
                .HasColumnName("message");
            entity.Property(e => e.PhoneNumber)
                .HasComment("Phone Number")
                .HasColumnType("int(11)")
                .HasColumnName("phone_number");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<SocialLinks8363>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("social_links_8363")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Link)
                .HasMaxLength(1000)
                .HasComment("Link")
                .HasColumnName("link");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.SocialFont)
                .HasMaxLength(250)
                .HasComment("Social Font")
                .HasColumnName("social_font");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<SocialSituation8368>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("social_situation_8368")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Statistics8324>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("statistics_8324")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Axis)
                .HasMaxLength(500)
                .HasComment("Axis")
                .HasColumnName("axis");
            entity.Property(e => e.ButtonLink)
                .HasMaxLength(1000)
                .HasComment("Button Link")
                .HasColumnName("button_link");
            entity.Property(e => e.ButtonTitle)
                .HasMaxLength(250)
                .HasComment("Button Title")
                .HasColumnName("button_title");
            entity.Property(e => e.ChartType)
                .HasMaxLength(500)
                .HasComment("Chart Type")
                .HasColumnName("chart_type");
            entity.Property(e => e.Colors)
                .HasMaxLength(500)
                .HasComment("Colors")
                .HasColumnName("colors");
            entity.Property(e => e.CompareSign)
                .HasMaxLength(500)
                .HasComment("Compare Sign")
                .HasColumnName("compare_sign");
            entity.Property(e => e.ComparedValue)
                .HasMaxLength(250)
                .HasComment("Compared Value")
                .HasColumnName("compared_value");
            entity.Property(e => e.Dataset1Color)
                .HasMaxLength(10)
                .HasComment("Dataset 1 Color")
                .HasColumnName("dataset_1_color");
            entity.Property(e => e.Dataset1FreeWhere)
                .HasMaxLength(250)
                .HasComment("Dataset 1 Free Where")
                .HasColumnName("dataset_1_free_where");
            entity.Property(e => e.Dataset1Label)
                .HasMaxLength(250)
                .HasComment("Dataset 1 Label")
                .HasColumnName("dataset_1_label");
            entity.Property(e => e.Dataset1Opacity)
                .HasDefaultValueSql("'100'")
                .HasComment("Dataset 1 Opacity")
                .HasColumnType("int(11)")
                .HasColumnName("dataset_1_opacity");
            entity.Property(e => e.Dataset1State)
                .HasMaxLength(500)
                .HasDefaultValueSql("'Not Deleted'")
                .HasComment("Dataset 1 State")
                .HasColumnName("dataset_1_state");
            entity.Property(e => e.Dataset2Color)
                .HasMaxLength(10)
                .HasComment("Dataset 2 Color")
                .HasColumnName("dataset_2_color");
            entity.Property(e => e.Dataset2FreeWhere)
                .HasMaxLength(250)
                .HasComment("Dataset 2 Free Where")
                .HasColumnName("dataset_2_free_where");
            entity.Property(e => e.Dataset2Label)
                .HasMaxLength(250)
                .HasComment("Dataset 2 Label")
                .HasColumnName("dataset_2_label");
            entity.Property(e => e.Dataset2Opacity)
                .HasDefaultValueSql("'100'")
                .HasComment("Dataset 2 Opacity")
                .HasColumnType("int(11)")
                .HasColumnName("dataset_2_opacity");
            entity.Property(e => e.Dataset2State)
                .HasMaxLength(500)
                .HasDefaultValueSql("'Not Deleted'")
                .HasComment("Dataset 2 State")
                .HasColumnName("dataset_2_state");
            entity.Property(e => e.Dataset3Color)
                .HasMaxLength(10)
                .HasComment("Dataset 3 Color")
                .HasColumnName("dataset_3_color");
            entity.Property(e => e.Dataset3FreeWhere)
                .HasMaxLength(250)
                .HasComment("Dataset 3 Free Where")
                .HasColumnName("dataset_3_free_where");
            entity.Property(e => e.Dataset3Label)
                .HasMaxLength(250)
                .HasComment("Dataset 3 Label")
                .HasColumnName("dataset_3_label");
            entity.Property(e => e.Dataset3Opacity)
                .HasDefaultValueSql("'100'")
                .HasComment("Dataset 3 Opacity")
                .HasColumnType("int(11)")
                .HasColumnName("dataset_3_opacity");
            entity.Property(e => e.Dataset3State)
                .HasMaxLength(500)
                .HasDefaultValueSql("'Not Deleted'")
                .HasComment("Dataset 3 State")
                .HasColumnName("dataset_3_state");
            entity.Property(e => e.Dataset4Color)
                .HasMaxLength(10)
                .HasComment("Dataset 4 Color")
                .HasColumnName("dataset_4_color");
            entity.Property(e => e.Dataset4FreeWhere)
                .HasMaxLength(250)
                .HasComment("Dataset 4 Free Where")
                .HasColumnName("dataset_4_free_where");
            entity.Property(e => e.Dataset4Label)
                .HasMaxLength(250)
                .HasComment("Dataset 4 Label")
                .HasColumnName("dataset_4_label");
            entity.Property(e => e.Dataset4Opacity)
                .HasDefaultValueSql("'100'")
                .HasComment("Dataset 4 Opacity")
                .HasColumnType("int(11)")
                .HasColumnName("dataset_4_opacity");
            entity.Property(e => e.Dataset4State)
                .HasMaxLength(500)
                .HasDefaultValueSql("'Not Deleted'")
                .HasComment("Dataset 4 State")
                .HasColumnName("dataset_4_state");
            entity.Property(e => e.Dataset5Color)
                .HasMaxLength(10)
                .HasComment("Dataset 5 Color")
                .HasColumnName("dataset_5_color");
            entity.Property(e => e.Dataset5FreeWhere)
                .HasMaxLength(250)
                .HasComment("Dataset 5 Free Where")
                .HasColumnName("dataset_5_free_where");
            entity.Property(e => e.Dataset5Label)
                .HasMaxLength(250)
                .HasComment("Dataset 5 Label")
                .HasColumnName("dataset_5_label");
            entity.Property(e => e.Dataset5Opacity)
                .HasDefaultValueSql("'100'")
                .HasComment("Dataset 5 Opacity")
                .HasColumnType("int(11)")
                .HasColumnName("dataset_5_opacity");
            entity.Property(e => e.Dataset5State)
                .HasMaxLength(500)
                .HasDefaultValueSql("'Not Deleted'")
                .HasComment("Dataset 5 State")
                .HasColumnName("dataset_5_state");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Days)
                .HasComment("Days")
                .HasColumnType("int(11)")
                .HasColumnName("days");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Fill)
                .HasDefaultValueSql("'0'")
                .HasComment("Fill")
                .HasColumnName("fill");
            entity.Property(e => e.FreeWhere)
                .HasMaxLength(250)
                .HasComment("Free Where")
                .HasColumnName("free_where");
            entity.Property(e => e.HideZeros)
                .HasDefaultValueSql("'1'")
                .HasComment("Hide Zeros")
                .HasColumnName("hide_zeros");
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .HasComment("Icon")
                .HasColumnName("icon");
            entity.Property(e => e.Live)
                .HasDefaultValueSql("'0'")
                .HasComment("Live")
                .HasColumnName("live");
            entity.Property(e => e.ModuleField)
                .HasComment("Module Field")
                .HasColumnType("int(11)")
                .HasColumnName("module_field");
            entity.Property(e => e.ModulePrefix)
                .HasComment("Module Prefix")
                .HasColumnType("int(11)")
                .HasColumnName("module_prefix");
            entity.Property(e => e.OrderNumber)
                .HasComment("Order Number")
                .HasColumnType("int(11)")
                .HasColumnName("order_number");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Size)
                .HasMaxLength(500)
                .HasComment("Size")
                .HasColumnName("size");
            entity.Property(e => e.Stacked)
                .HasDefaultValueSql("'0'")
                .HasComment("Stacked")
                .HasColumnName("stacked");
            entity.Property(e => e.Subline)
                .HasMaxLength(250)
                .HasComment("Subline")
                .HasColumnName("subline");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
            entity.Property(e => e.Type)
                .HasMaxLength(500)
                .HasComment("Type")
                .HasColumnName("type");
            entity.Property(e => e.VsTime)
                .HasDefaultValueSql("'0'")
                .HasComment("Vs Time")
                .HasColumnName("vs_time");
        });

        modelBuilder.Entity<StatisticsBox8324>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("statistics_box_8324")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Css)
                .HasComment("Css")
                .HasColumnType("text")
                .HasColumnName("css");
            entity.Property(e => e.Dashboard)
                .HasDefaultValueSql("'0'")
                .HasComment("Dashboard")
                .HasColumnName("dashboard");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Ids)
                .HasMaxLength(250)
                .HasComment("IDs")
                .HasColumnName("ids");
            entity.Property(e => e.OrderNumber)
                .HasComment("Order Number")
                .HasColumnType("int(11)")
                .HasColumnName("order_number");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Shortname)
                .HasMaxLength(250)
                .HasComment("Shortname")
                .HasColumnName("shortname");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<SyndicateGoals8364>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("syndicate_goals_8364")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasComment("Title")
                .HasColumnType("text")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Tester1565720578>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tester_1565720578")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.RawPost)
                .HasComment("Raw Post")
                .HasColumnType("text")
                .HasColumnName("raw_post");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.SpecificData)
                .HasComment("Specific Data")
                .HasColumnType("text")
                .HasColumnName("specific_data");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Token>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("tokens")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.ModulePrefix, "module_prefix");

            entity.HasIndex(e => e.Token1, "token");

            entity.HasIndex(e => e.UserId, "user_id");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.AppVersion)
                .HasMaxLength(250)
                .HasDefaultValueSql("'0'")
                .HasComment("App Version")
                .HasColumnName("app_version");
            entity.Property(e => e.Browser)
                .HasComment("Browser")
                .HasColumnType("text")
                .HasColumnName("browser");
            entity.Property(e => e.BrowserName)
                .HasMaxLength(250)
                .HasComment("Browser Name")
                .HasColumnName("browser_name");
            entity.Property(e => e.D)
                .HasComment("Device")
                .HasColumnType("int(11)")
                .HasColumnName("_d");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.DeviceModel)
                .HasMaxLength(250)
                .HasComment("Device Model")
                .HasColumnName("device_model");
            entity.Property(e => e.Language)
                .HasComment("Language")
                .HasColumnType("int(11)")
                .HasColumnName("language");
            entity.Property(e => e.ModulePrefix)
                .HasMaxLength(250)
                .HasComment("Module Prefix")
                .HasColumnName("module_prefix");
            entity.Property(e => e.OsVersion)
                .HasMaxLength(250)
                .HasComment("OS Version")
                .HasColumnName("os_version");
            entity.Property(e => e.PlayerId)
                .HasMaxLength(250)
                .HasComment("Player ID")
                .HasColumnName("player_id");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Token1)
                .HasMaxLength(280)
                .HasComment("Token")
                .HasColumnName("token");
            entity.Property(e => e.UserId)
                .HasComment("User ID")
                .HasColumnType("int(11)")
                .HasColumnName("user_id");
        });

        modelBuilder.Entity<TrainingsAndWorkshops8419>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("trainings_and_workshops_8419")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.Content)
                .HasComment("Content")
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Photo)
                .HasMaxLength(1000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.PublishDate)
                .HasComment("Publish Date")
                .HasColumnName("publish_date");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Summary)
                .HasComment("Summary")
                .HasColumnType("text")
                .HasColumnName("summary");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<TypeOfEmployment8400>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("type_of_employment_8400");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<UndergraduateDegree8371>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("undergraduate_degree_8371");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<UniversityCountry8371>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("university_country_8371")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(250)
                .HasComment("Title")
                .HasColumnName("title");
        });

        modelBuilder.Entity<Uploader1585790561>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("uploader_1585790561")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.File)
                .HasMaxLength(2000)
                .HasComment("File")
                .HasColumnName("file");
            entity.Property(e => e.Photo)
                .HasMaxLength(2000)
                .HasComment("Photo")
                .HasColumnName("photo");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
        });

        modelBuilder.Entity<Users8400>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("users_8400")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.HasIndex(e => e.Username, "username").IsUnique();

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Active)
                .HasDefaultValueSql("'0'")
                .HasComment("Active")
                .HasColumnName("active");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.BusinessType)
                .HasComment("Business type")
                .HasColumnType("int(11)")
                .HasColumnName("business_type");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.DateOfBirth)
                .HasComment("Date of Birth")
                .HasColumnName("date_of_birth");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.EmailAddress)
                .HasMaxLength(250)
                .HasComment("Email Address")
                .HasColumnName("email_address");
            entity.Property(e => e.EmploymentStatus)
                .HasComment("Employment Status")
                .HasColumnType("int(11)")
                .HasColumnName("employment_status");
            entity.Property(e => e.FullName)
                .HasMaxLength(250)
                .HasComment("Full Name")
                .HasColumnName("full_name");
            entity.Property(e => e.FullNameEn)
                .HasMaxLength(250)
                .HasColumnName("full_name_en");
            entity.Property(e => e.Gender)
                .HasComment("Gender")
                .HasColumnType("int(11)")
                .HasColumnName("gender");
            entity.Property(e => e.IdNumber)
                .HasComment("Id Number")
                .HasColumnType("int(11)")
                .HasColumnName("id_number");
            entity.Property(e => e.Organisation)
                .HasMaxLength(250)
                .HasComment("Organisation")
                .HasColumnName("organisation");
            entity.Property(e => e.Password)
                .HasMaxLength(250)
                .HasComment("Password")
                .HasColumnName("password");
            entity.Property(e => e.ProfilePhoto)
                .HasMaxLength(1000)
                .HasComment("Profile Photo")
                .HasColumnName("profile_photo");
            entity.Property(e => e.Province)
                .HasComment("Province")
                .HasColumnType("int(11)")
                .HasColumnName("province");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Username)
                .HasMaxLength(250)
                .HasComment("Username")
                .HasColumnName("username");
            entity.Property(e => e.WorkNature)
                .HasMaxLength(250)
                .HasComment("work nature")
                .HasColumnName("work_nature");
        });

        modelBuilder.Entity<VideoGallery8367>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("video_gallery_8367")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.Title)
                .HasMaxLength(1000)
                .HasComment("Title")
                .HasColumnName("title");
            entity.Property(e => e.YoutubeLink)
                .HasMaxLength(1000)
                .HasComment("Youtube Link")
                .HasColumnName("youtube_link");
        });

        modelBuilder.Entity<WebNotifications1644647708>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity
                .ToTable("web_notifications_1644647708")
                .HasCharSet("utf8")
                .UseCollation("utf8_general_ci");

            entity.HasIndex(e => e.Deleted, "deleted");

            entity.Property(e => e.Id)
                .HasComment("ID")
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.ActionId)
                .HasComment("Action ID")
                .HasColumnType("int(11)")
                .HasColumnName("action_id");
            entity.Property(e => e.AdminAddId)
                .HasColumnType("int(11)")
                .HasColumnName("admin_add_id");
            entity.Property(e => e.CustomLink)
                .HasMaxLength(250)
                .HasComment("Custom Link")
                .HasColumnName("custom_link");
            entity.Property(e => e.CustomTitle)
                .HasMaxLength(250)
                .HasComment("Custom Title")
                .HasColumnName("custom_title");
            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasColumnName("date_created");
            entity.Property(e => e.DateModified)
                .HasColumnType("datetime")
                .HasColumnName("date_modified");
            entity.Property(e => e.Deleted).HasColumnName("deleted");
            entity.Property(e => e.ModuleId)
                .HasComment("Module ID")
                .HasColumnType("int(11)")
                .HasColumnName("module_id");
            entity.Property(e => e.RelatedId)
                .HasComment("Related ID")
                .HasColumnType("int(11)")
                .HasColumnName("related_id");
            entity.Property(e => e.Restricted).HasColumnName("restricted");
            entity.Property(e => e.Seen)
                .HasDefaultValueSql("'0'")
                .HasComment("Seen")
                .HasColumnName("seen");
            entity.Property(e => e.TimeStamp)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("time_stamp");
            entity.Property(e => e.User)
                .HasComment("User")
                .HasColumnType("int(11)")
                .HasColumnName("user");
            entity.Property(e => e.UserModule)
                .HasComment("User Module")
                .HasColumnType("int(11)")
                .HasColumnName("user_module");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
