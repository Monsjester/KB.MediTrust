using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KB.MediTrust.Migrations
{
    /// <inheritdoc />
    public partial class MediTrustDbV1Updateds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AboutPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExperienceCount = table.Column<int>(type: "int", nullable: false),
                    ExperienceTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PatientsCount = table.Column<int>(type: "int", nullable: false),
                    PatientsTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeftButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeftButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MainImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MainImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeftImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeftImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CertificationTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CertificationDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AboutPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info1IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info1Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info1Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info2IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info2Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info2Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info3IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info3Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info3Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HotlineTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HotlineDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FormButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Certifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Certifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsReaded = table.Column<bool>(type: "bit", nullable: false),
                    SendDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkingHours = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MapEmbedUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FormTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FormDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FormButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subtitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Specialization = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Experience = table.Column<byte>(type: "tinyint", nullable: true),
                    ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkedInUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TwitterUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FaqPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneTitle = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FaqPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HomePages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BannerUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerLeftButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerLeftButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerRightButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerRightButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerEmergencyLineTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerEmergencyLinePhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerEmergencyLineIconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerWorkingHoursTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerWorkingHoursDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerWorkingHoursIconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerFeature1IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerFeature1Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerFeature1Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerFeature2IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerFeature2Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerFeature2Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerFeature3IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerFeature3Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerFeature3Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutLeftCardTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutLeftCardDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutLeftCardIconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutRightCardTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutRightCardDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutRightCardIconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutLeftButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutLeftButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutRightButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutRightButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutExperienceTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutExperienceYear = table.Column<byte>(type: "tinyint", nullable: true),
                    AccreditionTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentsTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentsDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServicesTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServicesDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoctorsTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoctorsDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CATitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CADescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CALeftButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CALeftButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CARightButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CARightButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ELTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ELDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ELIconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ELButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ELButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyAlertTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyAlertDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyAlertIconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyAlertButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyAlertButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyQuickActionsTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyTipsTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyTips = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomePages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ImageCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServicePages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeftButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeftButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicePages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Testimonials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorJob = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AuthorImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Testimonials", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentProcessItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemOrder = table.Column<byte>(type: "tinyint", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentProcessItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppointmentProcessItems_Appointments_PageId",
                        column: x => x.PageId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DepartmentDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Service1Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service1Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service1IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service2Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service2Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service2IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service3Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service3Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Service3IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PatientCount = table.Column<int>(type: "int", nullable: false),
                    PatientTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoctorCount = table.Column<int>(type: "int", nullable: false),
                    DoctorTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SuccessRate = table.Column<int>(type: "int", nullable: false),
                    SuccessTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceCount = table.Column<int>(type: "int", nullable: false),
                    ServiceTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServicesTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServicesDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Services = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepartmentDetails_Departments_Id",
                        column: x => x.Id,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Faqs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Question = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Answer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faqs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Faqs_FaqPages_PageId",
                        column: x => x.PageId,
                        principalTable: "FaqPages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CAItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CAItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CAItems_HomePages_PageId",
                        column: x => x.PageId,
                        principalTable: "HomePages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Line2Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Line2Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShowLine2Icon = table.Column<bool>(type: "bit", nullable: false),
                    Line3Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmergencyItems_HomePages_PageId",
                        column: x => x.PageId,
                        principalTable: "HomePages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyQAItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyQAItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmergencyQAItems_HomePages_PageId",
                        column: x => x.PageId,
                        principalTable: "HomePages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GalleryImages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GalleryImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GalleryImages_ImageCategories_ImageCategoryId",
                        column: x => x.ImageCategoryId,
                        principalTable: "ImageCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Benefits = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Services_ServiceCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ServiceCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ServiceCards",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceCards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceCards_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ServiceDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IncludesTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Includes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IncludesLeftButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IncludesLeftButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IncludesRightButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IncludesRightButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentHours = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppointmentLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingContactTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceDetails_Services_Id",
                        column: x => x.Id,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentProcessItems_PageId",
                table: "AppointmentProcessItems",
                column: "PageId");

            migrationBuilder.CreateIndex(
                name: "IX_CAItems_PageId",
                table: "CAItems",
                column: "PageId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyItems_PageId",
                table: "EmergencyItems",
                column: "PageId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyQAItems_PageId",
                table: "EmergencyQAItems",
                column: "PageId");

            migrationBuilder.CreateIndex(
                name: "IX_Faqs_PageId",
                table: "Faqs",
                column: "PageId");

            migrationBuilder.CreateIndex(
                name: "IX_GalleryImages_ImageCategoryId",
                table: "GalleryImages",
                column: "ImageCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCards_ServiceId",
                table: "ServiceCards",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_CategoryId",
                table: "Services",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AboutPages");

            migrationBuilder.DropTable(
                name: "AppointmentMessages");

            migrationBuilder.DropTable(
                name: "AppointmentProcessItems");

            migrationBuilder.DropTable(
                name: "CAItems");

            migrationBuilder.DropTable(
                name: "Certifications");

            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "ContactPages");

            migrationBuilder.DropTable(
                name: "DepartmentDetails");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "EmergencyItems");

            migrationBuilder.DropTable(
                name: "EmergencyQAItems");

            migrationBuilder.DropTable(
                name: "Faqs");

            migrationBuilder.DropTable(
                name: "GalleryImages");

            migrationBuilder.DropTable(
                name: "ServiceCards");

            migrationBuilder.DropTable(
                name: "ServiceDetails");

            migrationBuilder.DropTable(
                name: "ServicePages");

            migrationBuilder.DropTable(
                name: "Testimonials");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "HomePages");

            migrationBuilder.DropTable(
                name: "FaqPages");

            migrationBuilder.DropTable(
                name: "ImageCategories");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "ServiceCategories");
        }
    }
}
