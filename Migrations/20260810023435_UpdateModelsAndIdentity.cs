using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectIssueTracker.api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModelsAndIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppUserIssue_AspNetUsers_AssigneesId",
                table: "AppUserIssue");

            migrationBuilder.DropForeignKey(
                name: "FK_AppUserIssue_Issues_AssignedIssuesId",
                table: "AppUserIssue");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppUserIssue",
                table: "AppUserIssue");

            migrationBuilder.DropIndex(
                name: "IX_AppUserIssue_AssigneesId",
                table: "AppUserIssue");

            migrationBuilder.RenameTable(
                name: "AppUserIssue",
                newName: "IssueAssignees");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Projects",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "AssignedIssuesId",
                table: "IssueAssignees",
                newName: "IssueId");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "Created",
                table: "Issues",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated",
                table: "Issues",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedById",
                table: "Issues",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Designation",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IssueAssignees",
                table: "IssueAssignees",
                columns: new[] { "AssigneesId", "IssueId" });

            migrationBuilder.CreateTable(
                name: "IssueMentionedUsers",
                columns: table => new
                {
                    Issue1Id = table.Column<int>(type: "int", nullable: false),
                    MentionedUsersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueMentionedUsers", x => new { x.Issue1Id, x.MentionedUsersId });
                    table.ForeignKey(
                        name: "FK_IssueMentionedUsers_AspNetUsers_MentionedUsersId",
                        column: x => x.MentionedUsersId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IssueMentionedUsers_Issues_Issue1Id",
                        column: x => x.Issue1Id,
                        principalTable: "Issues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectMembers",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "int", nullable: false),
                    ProjectMembersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectMembers", x => new { x.ProjectId, x.ProjectMembersId });
                    table.ForeignKey(
                        name: "FK_ProjectMembers_AspNetUsers_ProjectMembersId",
                        column: x => x.ProjectMembersId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectMembers_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Issues_UpdatedById",
                table: "Issues",
                column: "UpdatedById");

            migrationBuilder.CreateIndex(
                name: "IX_IssueAssignees_IssueId",
                table: "IssueAssignees",
                column: "IssueId");

            migrationBuilder.CreateIndex(
                name: "IX_IssueMentionedUsers_MentionedUsersId",
                table: "IssueMentionedUsers",
                column: "MentionedUsersId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectMembers_ProjectMembersId",
                table: "ProjectMembers",
                column: "ProjectMembersId");

            migrationBuilder.AddForeignKey(
                name: "FK_IssueAssignees_AspNetUsers_AssigneesId",
                table: "IssueAssignees",
                column: "AssigneesId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IssueAssignees_Issues_IssueId",
                table: "IssueAssignees",
                column: "IssueId",
                principalTable: "Issues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Issues_AspNetUsers_UpdatedById",
                table: "Issues",
                column: "UpdatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IssueAssignees_AspNetUsers_AssigneesId",
                table: "IssueAssignees");

            migrationBuilder.DropForeignKey(
                name: "FK_IssueAssignees_Issues_IssueId",
                table: "IssueAssignees");

            migrationBuilder.DropForeignKey(
                name: "FK_Issues_AspNetUsers_UpdatedById",
                table: "Issues");

            migrationBuilder.DropTable(
                name: "IssueMentionedUsers");

            migrationBuilder.DropTable(
                name: "ProjectMembers");

            migrationBuilder.DropIndex(
                name: "IX_Issues_UpdatedById",
                table: "Issues");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IssueAssignees",
                table: "IssueAssignees");

            migrationBuilder.DropIndex(
                name: "IX_IssueAssignees_IssueId",
                table: "IssueAssignees");

            migrationBuilder.DropColumn(
                name: "Created",
                table: "Issues");

            migrationBuilder.DropColumn(
                name: "Updated",
                table: "Issues");

            migrationBuilder.DropColumn(
                name: "UpdatedById",
                table: "Issues");

            migrationBuilder.DropColumn(
                name: "Designation",
                table: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "IssueAssignees",
                newName: "AppUserIssue");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Projects",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "IssueId",
                table: "AppUserIssue",
                newName: "AssignedIssuesId");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppUserIssue",
                table: "AppUserIssue",
                columns: new[] { "AssignedIssuesId", "AssigneesId" });

            migrationBuilder.CreateIndex(
                name: "IX_AppUserIssue_AssigneesId",
                table: "AppUserIssue",
                column: "AssigneesId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppUserIssue_AspNetUsers_AssigneesId",
                table: "AppUserIssue",
                column: "AssigneesId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppUserIssue_Issues_AssignedIssuesId",
                table: "AppUserIssue",
                column: "AssignedIssuesId",
                principalTable: "Issues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
