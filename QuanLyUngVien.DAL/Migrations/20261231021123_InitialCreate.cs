using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyUngVien.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Candidate",
                columns: table => new
                {
                    CVNo = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkExperienceYear = table.Column<int>(type: "int", nullable: true),
                    ExpectedSalary = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Candidate", x => x.CVNo);
                });

            migrationBuilder.CreateTable(
                name: "Skill",
                columns: table => new
                {
                    SkillNo = table.Column<int>(type: "int", nullable: false),
                    SkillName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skill", x => x.SkillNo);
                });

            migrationBuilder.CreateTable(
                name: "CandidateSkill",
                columns: table => new
                {
                    CVNo = table.Column<int>(type: "int", nullable: false),
                    SkillNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidateSkill", x => new { x.CVNo, x.SkillNo });
                    table.ForeignKey(
                        name: "FK_CandidateSkill_Candidate_CVNo",
                        column: x => x.CVNo,
                        principalTable: "Candidate",
                        principalColumn: "CVNo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CandidateSkill_Skill_SkillNo",
                        column: x => x.SkillNo,
                        principalTable: "Skill",
                        principalColumn: "SkillNo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Job",
                columns: table => new
                {
                    JobId = table.Column<int>(type: "int", nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequiredSkillId = table.Column<int>(type: "int", nullable: false),
                    RequiredExperience = table.Column<int>(type: "int", nullable: false),
                    RequiredMaxSalary = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Job", x => x.JobId);
                    table.ForeignKey(
                        name: "FK_Job_Skill_RequiredSkillId",
                        column: x => x.RequiredSkillId,
                        principalTable: "Skill",
                        principalColumn: "SkillNo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CandidateSkill_SkillNo",
                table: "CandidateSkill",
                column: "SkillNo");

            migrationBuilder.CreateIndex(
                name: "IX_Job_RequiredSkillId",
                table: "Job",
                column: "RequiredSkillId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CandidateSkill");

            migrationBuilder.DropTable(
                name: "Job");

            migrationBuilder.DropTable(
                name: "Candidate");

            migrationBuilder.DropTable(
                name: "Skill");
        }
    }
}
