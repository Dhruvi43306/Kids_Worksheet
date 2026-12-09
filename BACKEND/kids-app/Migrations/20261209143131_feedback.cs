using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace kids_app.Migrations
{
    /// <inheritdoc />
    public partial class feedback : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedQuestions_GeneratedWorksheets_GeneratedWorksheetId",
                table: "GeneratedQuestions");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedQuestions_QuestionTypes_QuestionTypeId",
                table: "GeneratedQuestions");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedWorksheets_Difficulties_DifficultyId",
                table: "GeneratedWorksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedWorksheets_LearningLevels_LevelId",
                table: "GeneratedWorksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedWorksheets_VisualStyles_VisualStyleId",
                table: "GeneratedWorksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_GeneratedWorksheets_WorksheetTopics_TopicId",
                table: "GeneratedWorksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_PreGeneratedWorksheets_TopicLevelDifficulties_TopicLevelConf~",
                table: "PreGeneratedWorksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_PreGeneratedWorksheets_worksheetCategories_WorksheetCategory~",
                table: "PreGeneratedWorksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_QuestionCountOptions_TopicLevelConfigurations_TopicLevelConf~",
                table: "QuestionCountOptions");

            migrationBuilder.DropForeignKey(
                name: "FK_QuestionTypes_worksheetCategories_WorksheetCategoryId",
                table: "QuestionTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicLevelConfigurations_LearningLevels_LevelId",
                table: "TopicLevelConfigurations");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicLevelConfigurations_WorksheetTopics_TopicId",
                table: "TopicLevelConfigurations");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicLevelDifficulties_Difficulties_DifficultyId",
                table: "TopicLevelDifficulties");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicLevelDifficulties_TopicLevelConfigurations_TopicLevelCo~",
                table: "TopicLevelDifficulties");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicLevelQuestionTypes_QuestionTypes_QuestionTypeId",
                table: "TopicLevelQuestionTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicLevelQuestionTypes_TopicLevelConfigurations_TopicLevelC~",
                table: "TopicLevelQuestionTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicLevelVisualStyles_TopicLevelConfigurations_TopicLevelCo~",
                table: "TopicLevelVisualStyles");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicLevelVisualStyles_VisualStyles_VisualStyleId",
                table: "TopicLevelVisualStyles");

            migrationBuilder.DropForeignKey(
                name: "FK_VisualStyleItems_VisualStyles_VisualStyleId",
                table: "VisualStyleItems");

            migrationBuilder.DropForeignKey(
                name: "FK_worksheetCategories_WorksheetTopics_TopicId",
                table: "worksheetCategories");

            migrationBuilder.DropForeignKey(
                name: "FK_WorksheetTopics_Subjects_SubjectId",
                table: "WorksheetTopics");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorksheetTopics",
                table: "WorksheetTopics");

            migrationBuilder.DropPrimaryKey(
                name: "PK_worksheetCategories",
                table: "worksheetCategories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VisualStyles",
                table: "VisualStyles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VisualStyleItems",
                table: "VisualStyleItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TopicLevelVisualStyles",
                table: "TopicLevelVisualStyles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TopicLevelQuestionTypes",
                table: "TopicLevelQuestionTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TopicLevelDifficulties",
                table: "TopicLevelDifficulties");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TopicLevelConfigurations",
                table: "TopicLevelConfigurations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Subjects",
                table: "Subjects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_QuestionTypes",
                table: "QuestionTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_QuestionCountOptions",
                table: "QuestionCountOptions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PreGeneratedWorksheets",
                table: "PreGeneratedWorksheets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LearningLevels",
                table: "LearningLevels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GeneratedWorksheets",
                table: "GeneratedWorksheets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GeneratedQuestions",
                table: "GeneratedQuestions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Difficulties",
                table: "Difficulties");

            migrationBuilder.RenameTable(
                name: "WorksheetTopics",
                newName: "worksheettopics");

            migrationBuilder.RenameTable(
                name: "worksheetCategories",
                newName: "worksheetcategories");

            migrationBuilder.RenameTable(
                name: "VisualStyles",
                newName: "visualstyles");

            migrationBuilder.RenameTable(
                name: "VisualStyleItems",
                newName: "visualstyleitems");

            migrationBuilder.RenameTable(
                name: "TopicLevelVisualStyles",
                newName: "topiclevelvisualstyles");

            migrationBuilder.RenameTable(
                name: "TopicLevelQuestionTypes",
                newName: "topiclevelquestiontypes");

            migrationBuilder.RenameTable(
                name: "TopicLevelDifficulties",
                newName: "topicleveldifficulties");

            migrationBuilder.RenameTable(
                name: "TopicLevelConfigurations",
                newName: "topiclevelconfigurations");

            migrationBuilder.RenameTable(
                name: "Subjects",
                newName: "subjects");

            migrationBuilder.RenameTable(
                name: "QuestionTypes",
                newName: "questiontypes");

            migrationBuilder.RenameTable(
                name: "QuestionCountOptions",
                newName: "questioncountoptions");

            migrationBuilder.RenameTable(
                name: "PreGeneratedWorksheets",
                newName: "pregeneratedworksheets");

            migrationBuilder.RenameTable(
                name: "LearningLevels",
                newName: "learninglevels");

            migrationBuilder.RenameTable(
                name: "GeneratedWorksheets",
                newName: "generatedworksheets");

            migrationBuilder.RenameTable(
                name: "GeneratedQuestions",
                newName: "generatedquestions");

            migrationBuilder.RenameTable(
                name: "Difficulties",
                newName: "difficulties");

            migrationBuilder.RenameIndex(
                name: "IX_WorksheetTopics_SubjectId_Slug",
                table: "worksheettopics",
                newName: "IX_worksheettopics_SubjectId_Slug");

            migrationBuilder.RenameIndex(
                name: "IX_worksheetCategories_TopicId_code",
                table: "worksheetcategories",
                newName: "IX_worksheetcategories_TopicId_code");

            migrationBuilder.RenameIndex(
                name: "IX_VisualStyles_Name",
                table: "visualstyles",
                newName: "IX_visualstyles_Name");

            migrationBuilder.RenameIndex(
                name: "IX_VisualStyleItems_VisualStyleId_ItemName",
                table: "visualstyleitems",
                newName: "IX_visualstyleitems_VisualStyleId_ItemName");

            migrationBuilder.RenameIndex(
                name: "IX_TopicLevelVisualStyles_VisualStyleId",
                table: "topiclevelvisualstyles",
                newName: "IX_topiclevelvisualstyles_VisualStyleId");

            migrationBuilder.RenameIndex(
                name: "IX_TopicLevelQuestionTypes_QuestionTypeId",
                table: "topiclevelquestiontypes",
                newName: "IX_topiclevelquestiontypes_QuestionTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_TopicLevelDifficulties_DifficultyId",
                table: "topicleveldifficulties",
                newName: "IX_topicleveldifficulties_DifficultyId");

            migrationBuilder.RenameIndex(
                name: "IX_TopicLevelConfigurations_TopicId_LevelId",
                table: "topiclevelconfigurations",
                newName: "IX_topiclevelconfigurations_TopicId_LevelId");

            migrationBuilder.RenameIndex(
                name: "IX_TopicLevelConfigurations_LevelId",
                table: "topiclevelconfigurations",
                newName: "IX_topiclevelconfigurations_LevelId");

            migrationBuilder.RenameIndex(
                name: "IX_Subjects_slug",
                table: "subjects",
                newName: "IX_subjects_slug");

            migrationBuilder.RenameIndex(
                name: "IX_QuestionTypes_WorksheetCategoryId",
                table: "questiontypes",
                newName: "IX_questiontypes_WorksheetCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_QuestionTypes_Code",
                table: "questiontypes",
                newName: "IX_questiontypes_Code");

            migrationBuilder.RenameIndex(
                name: "IX_QuestionCountOptions_TopicLevelConfigurationId_QuestionCount",
                table: "questioncountoptions",
                newName: "IX_questioncountoptions_TopicLevelConfigurationId_QuestionCount");

            migrationBuilder.RenameIndex(
                name: "IX_PreGeneratedWorksheets_WorksheetCategoryId",
                table: "pregeneratedworksheets",
                newName: "IX_pregeneratedworksheets_WorksheetCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_PreGeneratedWorksheets_TopicLevelConfigurationId_DifficultyI~",
                table: "pregeneratedworksheets",
                newName: "IX_pregeneratedworksheets_TopicLevelConfigurationId_DifficultyI~");

            migrationBuilder.RenameIndex(
                name: "IX_PreGeneratedWorksheets_IsActive",
                table: "pregeneratedworksheets",
                newName: "IX_pregeneratedworksheets_IsActive");

            migrationBuilder.RenameIndex(
                name: "IX_PreGeneratedWorksheets_DisplayOrder",
                table: "pregeneratedworksheets",
                newName: "IX_pregeneratedworksheets_DisplayOrder");

            migrationBuilder.RenameIndex(
                name: "IX_LearningLevels_LevelName",
                table: "learninglevels",
                newName: "IX_learninglevels_LevelName");

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedWorksheets_VisualStyleId",
                table: "generatedworksheets",
                newName: "IX_generatedworksheets_VisualStyleId");

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedWorksheets_TopicId",
                table: "generatedworksheets",
                newName: "IX_generatedworksheets_TopicId");

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedWorksheets_LevelId",
                table: "generatedworksheets",
                newName: "IX_generatedworksheets_LevelId");

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedWorksheets_DifficultyId",
                table: "generatedworksheets",
                newName: "IX_generatedworksheets_DifficultyId");

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedQuestions_QuestionTypeId",
                table: "generatedquestions",
                newName: "IX_generatedquestions_QuestionTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_GeneratedQuestions_GeneratedWorksheetId",
                table: "generatedquestions",
                newName: "IX_generatedquestions_GeneratedWorksheetId");

            migrationBuilder.RenameIndex(
                name: "IX_Difficulties_Name",
                table: "difficulties",
                newName: "IX_difficulties_Name");

            migrationBuilder.AddColumn<string>(
                name: "GenerationMode",
                table: "questiontypes",
                type: "longtext",
                nullable: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_worksheettopics",
                table: "worksheettopics",
                column: "TopicId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_worksheetcategories",
                table: "worksheetcategories",
                column: "WorksheetCategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_visualstyles",
                table: "visualstyles",
                column: "VisualStyleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_visualstyleitems",
                table: "visualstyleitems",
                column: "VisualStyleItemId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_topiclevelvisualstyles",
                table: "topiclevelvisualstyles",
                columns: new[] { "TopicLevelConfigurationId", "VisualStyleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_topiclevelquestiontypes",
                table: "topiclevelquestiontypes",
                columns: new[] { "TopicLevelConfigurationId", "QuestionTypeId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_topicleveldifficulties",
                table: "topicleveldifficulties",
                columns: new[] { "TopicLevelConfigurationId", "DifficultyId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_topiclevelconfigurations",
                table: "topiclevelconfigurations",
                column: "TopicLevelConfigurationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_subjects",
                table: "subjects",
                column: "SubjectId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_questiontypes",
                table: "questiontypes",
                column: "QuestionTypeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_questioncountoptions",
                table: "questioncountoptions",
                column: "QuestionCountOptionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_pregeneratedworksheets",
                table: "pregeneratedworksheets",
                column: "PreGeneratedWorksheetId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_learninglevels",
                table: "learninglevels",
                column: "LevelId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_generatedworksheets",
                table: "generatedworksheets",
                column: "GeneratedWorksheetId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_generatedquestions",
                table: "generatedquestions",
                column: "GeneratedQuestionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_difficulties",
                table: "difficulties",
                column: "DifficultyId");

            migrationBuilder.CreateTable(
                name: "userfeedbacks",
                columns: table => new
                {
                    FeedbackId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    UserRole = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    FeedbackCategory = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Message = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_userfeedbacks", x => x.FeedbackId);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_generatedquestions_generatedworksheets_GeneratedWorksheetId",
                table: "generatedquestions",
                column: "GeneratedWorksheetId",
                principalTable: "generatedworksheets",
                principalColumn: "GeneratedWorksheetId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_generatedquestions_questiontypes_QuestionTypeId",
                table: "generatedquestions",
                column: "QuestionTypeId",
                principalTable: "questiontypes",
                principalColumn: "QuestionTypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_generatedworksheets_difficulties_DifficultyId",
                table: "generatedworksheets",
                column: "DifficultyId",
                principalTable: "difficulties",
                principalColumn: "DifficultyId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_generatedworksheets_learninglevels_LevelId",
                table: "generatedworksheets",
                column: "LevelId",
                principalTable: "learninglevels",
                principalColumn: "LevelId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_generatedworksheets_visualstyles_VisualStyleId",
                table: "generatedworksheets",
                column: "VisualStyleId",
                principalTable: "visualstyles",
                principalColumn: "VisualStyleId");

            migrationBuilder.AddForeignKey(
                name: "FK_generatedworksheets_worksheettopics_TopicId",
                table: "generatedworksheets",
                column: "TopicId",
                principalTable: "worksheettopics",
                principalColumn: "TopicId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_pregeneratedworksheets_topicleveldifficulties_TopicLevelConf~",
                table: "pregeneratedworksheets",
                columns: new[] { "TopicLevelConfigurationId", "DifficultyId" },
                principalTable: "topicleveldifficulties",
                principalColumns: new[] { "TopicLevelConfigurationId", "DifficultyId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_pregeneratedworksheets_worksheetcategories_WorksheetCategory~",
                table: "pregeneratedworksheets",
                column: "WorksheetCategoryId",
                principalTable: "worksheetcategories",
                principalColumn: "WorksheetCategoryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_questioncountoptions_topiclevelconfigurations_TopicLevelConf~",
                table: "questioncountoptions",
                column: "TopicLevelConfigurationId",
                principalTable: "topiclevelconfigurations",
                principalColumn: "TopicLevelConfigurationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_questiontypes_worksheetcategories_WorksheetCategoryId",
                table: "questiontypes",
                column: "WorksheetCategoryId",
                principalTable: "worksheetcategories",
                principalColumn: "WorksheetCategoryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_topiclevelconfigurations_learninglevels_LevelId",
                table: "topiclevelconfigurations",
                column: "LevelId",
                principalTable: "learninglevels",
                principalColumn: "LevelId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_topiclevelconfigurations_worksheettopics_TopicId",
                table: "topiclevelconfigurations",
                column: "TopicId",
                principalTable: "worksheettopics",
                principalColumn: "TopicId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_topicleveldifficulties_difficulties_DifficultyId",
                table: "topicleveldifficulties",
                column: "DifficultyId",
                principalTable: "difficulties",
                principalColumn: "DifficultyId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_topicleveldifficulties_topiclevelconfigurations_TopicLevelCo~",
                table: "topicleveldifficulties",
                column: "TopicLevelConfigurationId",
                principalTable: "topiclevelconfigurations",
                principalColumn: "TopicLevelConfigurationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_topiclevelquestiontypes_questiontypes_QuestionTypeId",
                table: "topiclevelquestiontypes",
                column: "QuestionTypeId",
                principalTable: "questiontypes",
                principalColumn: "QuestionTypeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_topiclevelquestiontypes_topiclevelconfigurations_TopicLevelC~",
                table: "topiclevelquestiontypes",
                column: "TopicLevelConfigurationId",
                principalTable: "topiclevelconfigurations",
                principalColumn: "TopicLevelConfigurationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_topiclevelvisualstyles_topiclevelconfigurations_TopicLevelCo~",
                table: "topiclevelvisualstyles",
                column: "TopicLevelConfigurationId",
                principalTable: "topiclevelconfigurations",
                principalColumn: "TopicLevelConfigurationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_topiclevelvisualstyles_visualstyles_VisualStyleId",
                table: "topiclevelvisualstyles",
                column: "VisualStyleId",
                principalTable: "visualstyles",
                principalColumn: "VisualStyleId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_visualstyleitems_visualstyles_VisualStyleId",
                table: "visualstyleitems",
                column: "VisualStyleId",
                principalTable: "visualstyles",
                principalColumn: "VisualStyleId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_worksheetcategories_worksheettopics_TopicId",
                table: "worksheetcategories",
                column: "TopicId",
                principalTable: "worksheettopics",
                principalColumn: "TopicId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_worksheettopics_subjects_SubjectId",
                table: "worksheettopics",
                column: "SubjectId",
                principalTable: "subjects",
                principalColumn: "SubjectId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_generatedquestions_generatedworksheets_GeneratedWorksheetId",
                table: "generatedquestions");

            migrationBuilder.DropForeignKey(
                name: "FK_generatedquestions_questiontypes_QuestionTypeId",
                table: "generatedquestions");

            migrationBuilder.DropForeignKey(
                name: "FK_generatedworksheets_difficulties_DifficultyId",
                table: "generatedworksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_generatedworksheets_learninglevels_LevelId",
                table: "generatedworksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_generatedworksheets_visualstyles_VisualStyleId",
                table: "generatedworksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_generatedworksheets_worksheettopics_TopicId",
                table: "generatedworksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_pregeneratedworksheets_topicleveldifficulties_TopicLevelConf~",
                table: "pregeneratedworksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_pregeneratedworksheets_worksheetcategories_WorksheetCategory~",
                table: "pregeneratedworksheets");

            migrationBuilder.DropForeignKey(
                name: "FK_questioncountoptions_topiclevelconfigurations_TopicLevelConf~",
                table: "questioncountoptions");

            migrationBuilder.DropForeignKey(
                name: "FK_questiontypes_worksheetcategories_WorksheetCategoryId",
                table: "questiontypes");

            migrationBuilder.DropForeignKey(
                name: "FK_topiclevelconfigurations_learninglevels_LevelId",
                table: "topiclevelconfigurations");

            migrationBuilder.DropForeignKey(
                name: "FK_topiclevelconfigurations_worksheettopics_TopicId",
                table: "topiclevelconfigurations");

            migrationBuilder.DropForeignKey(
                name: "FK_topicleveldifficulties_difficulties_DifficultyId",
                table: "topicleveldifficulties");

            migrationBuilder.DropForeignKey(
                name: "FK_topicleveldifficulties_topiclevelconfigurations_TopicLevelCo~",
                table: "topicleveldifficulties");

            migrationBuilder.DropForeignKey(
                name: "FK_topiclevelquestiontypes_questiontypes_QuestionTypeId",
                table: "topiclevelquestiontypes");

            migrationBuilder.DropForeignKey(
                name: "FK_topiclevelquestiontypes_topiclevelconfigurations_TopicLevelC~",
                table: "topiclevelquestiontypes");

            migrationBuilder.DropForeignKey(
                name: "FK_topiclevelvisualstyles_topiclevelconfigurations_TopicLevelCo~",
                table: "topiclevelvisualstyles");

            migrationBuilder.DropForeignKey(
                name: "FK_topiclevelvisualstyles_visualstyles_VisualStyleId",
                table: "topiclevelvisualstyles");

            migrationBuilder.DropForeignKey(
                name: "FK_visualstyleitems_visualstyles_VisualStyleId",
                table: "visualstyleitems");

            migrationBuilder.DropForeignKey(
                name: "FK_worksheetcategories_worksheettopics_TopicId",
                table: "worksheetcategories");

            migrationBuilder.DropForeignKey(
                name: "FK_worksheettopics_subjects_SubjectId",
                table: "worksheettopics");

            migrationBuilder.DropTable(
                name: "userfeedbacks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_worksheettopics",
                table: "worksheettopics");

            migrationBuilder.DropPrimaryKey(
                name: "PK_worksheetcategories",
                table: "worksheetcategories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_visualstyles",
                table: "visualstyles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_visualstyleitems",
                table: "visualstyleitems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_topiclevelvisualstyles",
                table: "topiclevelvisualstyles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_topiclevelquestiontypes",
                table: "topiclevelquestiontypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_topicleveldifficulties",
                table: "topicleveldifficulties");

            migrationBuilder.DropPrimaryKey(
                name: "PK_topiclevelconfigurations",
                table: "topiclevelconfigurations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_subjects",
                table: "subjects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_questiontypes",
                table: "questiontypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_questioncountoptions",
                table: "questioncountoptions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_pregeneratedworksheets",
                table: "pregeneratedworksheets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_learninglevels",
                table: "learninglevels");

            migrationBuilder.DropPrimaryKey(
                name: "PK_generatedworksheets",
                table: "generatedworksheets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_generatedquestions",
                table: "generatedquestions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_difficulties",
                table: "difficulties");

            migrationBuilder.DropColumn(
                name: "GenerationMode",
                table: "questiontypes");

            migrationBuilder.RenameTable(
                name: "worksheettopics",
                newName: "WorksheetTopics");

            migrationBuilder.RenameTable(
                name: "worksheetcategories",
                newName: "worksheetCategories");

            migrationBuilder.RenameTable(
                name: "visualstyles",
                newName: "VisualStyles");

            migrationBuilder.RenameTable(
                name: "visualstyleitems",
                newName: "VisualStyleItems");

            migrationBuilder.RenameTable(
                name: "topiclevelvisualstyles",
                newName: "TopicLevelVisualStyles");

            migrationBuilder.RenameTable(
                name: "topiclevelquestiontypes",
                newName: "TopicLevelQuestionTypes");

            migrationBuilder.RenameTable(
                name: "topicleveldifficulties",
                newName: "TopicLevelDifficulties");

            migrationBuilder.RenameTable(
                name: "topiclevelconfigurations",
                newName: "TopicLevelConfigurations");

            migrationBuilder.RenameTable(
                name: "subjects",
                newName: "Subjects");

            migrationBuilder.RenameTable(
                name: "questiontypes",
                newName: "QuestionTypes");

            migrationBuilder.RenameTable(
                name: "questioncountoptions",
                newName: "QuestionCountOptions");

            migrationBuilder.RenameTable(
                name: "pregeneratedworksheets",
                newName: "PreGeneratedWorksheets");

            migrationBuilder.RenameTable(
                name: "learninglevels",
                newName: "LearningLevels");

            migrationBuilder.RenameTable(
                name: "generatedworksheets",
                newName: "GeneratedWorksheets");

            migrationBuilder.RenameTable(
                name: "generatedquestions",
                newName: "GeneratedQuestions");

            migrationBuilder.RenameTable(
                name: "difficulties",
                newName: "Difficulties");

            migrationBuilder.RenameIndex(
                name: "IX_worksheettopics_SubjectId_Slug",
                table: "WorksheetTopics",
                newName: "IX_WorksheetTopics_SubjectId_Slug");

            migrationBuilder.RenameIndex(
                name: "IX_worksheetcategories_TopicId_code",
                table: "worksheetCategories",
                newName: "IX_worksheetCategories_TopicId_code");

            migrationBuilder.RenameIndex(
                name: "IX_visualstyles_Name",
                table: "VisualStyles",
                newName: "IX_VisualStyles_Name");

            migrationBuilder.RenameIndex(
                name: "IX_visualstyleitems_VisualStyleId_ItemName",
                table: "VisualStyleItems",
                newName: "IX_VisualStyleItems_VisualStyleId_ItemName");

            migrationBuilder.RenameIndex(
                name: "IX_topiclevelvisualstyles_VisualStyleId",
                table: "TopicLevelVisualStyles",
                newName: "IX_TopicLevelVisualStyles_VisualStyleId");

            migrationBuilder.RenameIndex(
                name: "IX_topiclevelquestiontypes_QuestionTypeId",
                table: "TopicLevelQuestionTypes",
                newName: "IX_TopicLevelQuestionTypes_QuestionTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_topicleveldifficulties_DifficultyId",
                table: "TopicLevelDifficulties",
                newName: "IX_TopicLevelDifficulties_DifficultyId");

            migrationBuilder.RenameIndex(
                name: "IX_topiclevelconfigurations_TopicId_LevelId",
                table: "TopicLevelConfigurations",
                newName: "IX_TopicLevelConfigurations_TopicId_LevelId");

            migrationBuilder.RenameIndex(
                name: "IX_topiclevelconfigurations_LevelId",
                table: "TopicLevelConfigurations",
                newName: "IX_TopicLevelConfigurations_LevelId");

            migrationBuilder.RenameIndex(
                name: "IX_subjects_slug",
                table: "Subjects",
                newName: "IX_Subjects_slug");

            migrationBuilder.RenameIndex(
                name: "IX_questiontypes_WorksheetCategoryId",
                table: "QuestionTypes",
                newName: "IX_QuestionTypes_WorksheetCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_questiontypes_Code",
                table: "QuestionTypes",
                newName: "IX_QuestionTypes_Code");

            migrationBuilder.RenameIndex(
                name: "IX_questioncountoptions_TopicLevelConfigurationId_QuestionCount",
                table: "QuestionCountOptions",
                newName: "IX_QuestionCountOptions_TopicLevelConfigurationId_QuestionCount");

            migrationBuilder.RenameIndex(
                name: "IX_pregeneratedworksheets_WorksheetCategoryId",
                table: "PreGeneratedWorksheets",
                newName: "IX_PreGeneratedWorksheets_WorksheetCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_pregeneratedworksheets_TopicLevelConfigurationId_DifficultyI~",
                table: "PreGeneratedWorksheets",
                newName: "IX_PreGeneratedWorksheets_TopicLevelConfigurationId_DifficultyI~");

            migrationBuilder.RenameIndex(
                name: "IX_pregeneratedworksheets_IsActive",
                table: "PreGeneratedWorksheets",
                newName: "IX_PreGeneratedWorksheets_IsActive");

            migrationBuilder.RenameIndex(
                name: "IX_pregeneratedworksheets_DisplayOrder",
                table: "PreGeneratedWorksheets",
                newName: "IX_PreGeneratedWorksheets_DisplayOrder");

            migrationBuilder.RenameIndex(
                name: "IX_learninglevels_LevelName",
                table: "LearningLevels",
                newName: "IX_LearningLevels_LevelName");

            migrationBuilder.RenameIndex(
                name: "IX_generatedworksheets_VisualStyleId",
                table: "GeneratedWorksheets",
                newName: "IX_GeneratedWorksheets_VisualStyleId");

            migrationBuilder.RenameIndex(
                name: "IX_generatedworksheets_TopicId",
                table: "GeneratedWorksheets",
                newName: "IX_GeneratedWorksheets_TopicId");

            migrationBuilder.RenameIndex(
                name: "IX_generatedworksheets_LevelId",
                table: "GeneratedWorksheets",
                newName: "IX_GeneratedWorksheets_LevelId");

            migrationBuilder.RenameIndex(
                name: "IX_generatedworksheets_DifficultyId",
                table: "GeneratedWorksheets",
                newName: "IX_GeneratedWorksheets_DifficultyId");

            migrationBuilder.RenameIndex(
                name: "IX_generatedquestions_QuestionTypeId",
                table: "GeneratedQuestions",
                newName: "IX_GeneratedQuestions_QuestionTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_generatedquestions_GeneratedWorksheetId",
                table: "GeneratedQuestions",
                newName: "IX_GeneratedQuestions_GeneratedWorksheetId");

            migrationBuilder.RenameIndex(
                name: "IX_difficulties_Name",
                table: "Difficulties",
                newName: "IX_Difficulties_Name");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorksheetTopics",
                table: "WorksheetTopics",
                column: "TopicId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_worksheetCategories",
                table: "worksheetCategories",
                column: "WorksheetCategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VisualStyles",
                table: "VisualStyles",
                column: "VisualStyleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VisualStyleItems",
                table: "VisualStyleItems",
                column: "VisualStyleItemId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TopicLevelVisualStyles",
                table: "TopicLevelVisualStyles",
                columns: new[] { "TopicLevelConfigurationId", "VisualStyleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_TopicLevelQuestionTypes",
                table: "TopicLevelQuestionTypes",
                columns: new[] { "TopicLevelConfigurationId", "QuestionTypeId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_TopicLevelDifficulties",
                table: "TopicLevelDifficulties",
                columns: new[] { "TopicLevelConfigurationId", "DifficultyId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_TopicLevelConfigurations",
                table: "TopicLevelConfigurations",
                column: "TopicLevelConfigurationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Subjects",
                table: "Subjects",
                column: "SubjectId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_QuestionTypes",
                table: "QuestionTypes",
                column: "QuestionTypeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_QuestionCountOptions",
                table: "QuestionCountOptions",
                column: "QuestionCountOptionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PreGeneratedWorksheets",
                table: "PreGeneratedWorksheets",
                column: "PreGeneratedWorksheetId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LearningLevels",
                table: "LearningLevels",
                column: "LevelId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GeneratedWorksheets",
                table: "GeneratedWorksheets",
                column: "GeneratedWorksheetId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GeneratedQuestions",
                table: "GeneratedQuestions",
                column: "GeneratedQuestionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Difficulties",
                table: "Difficulties",
                column: "DifficultyId");

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedQuestions_GeneratedWorksheets_GeneratedWorksheetId",
                table: "GeneratedQuestions",
                column: "GeneratedWorksheetId",
                principalTable: "GeneratedWorksheets",
                principalColumn: "GeneratedWorksheetId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedQuestions_QuestionTypes_QuestionTypeId",
                table: "GeneratedQuestions",
                column: "QuestionTypeId",
                principalTable: "QuestionTypes",
                principalColumn: "QuestionTypeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedWorksheets_Difficulties_DifficultyId",
                table: "GeneratedWorksheets",
                column: "DifficultyId",
                principalTable: "Difficulties",
                principalColumn: "DifficultyId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedWorksheets_LearningLevels_LevelId",
                table: "GeneratedWorksheets",
                column: "LevelId",
                principalTable: "LearningLevels",
                principalColumn: "LevelId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedWorksheets_VisualStyles_VisualStyleId",
                table: "GeneratedWorksheets",
                column: "VisualStyleId",
                principalTable: "VisualStyles",
                principalColumn: "VisualStyleId");

            migrationBuilder.AddForeignKey(
                name: "FK_GeneratedWorksheets_WorksheetTopics_TopicId",
                table: "GeneratedWorksheets",
                column: "TopicId",
                principalTable: "WorksheetTopics",
                principalColumn: "TopicId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PreGeneratedWorksheets_TopicLevelDifficulties_TopicLevelConf~",
                table: "PreGeneratedWorksheets",
                columns: new[] { "TopicLevelConfigurationId", "DifficultyId" },
                principalTable: "TopicLevelDifficulties",
                principalColumns: new[] { "TopicLevelConfigurationId", "DifficultyId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PreGeneratedWorksheets_worksheetCategories_WorksheetCategory~",
                table: "PreGeneratedWorksheets",
                column: "WorksheetCategoryId",
                principalTable: "worksheetCategories",
                principalColumn: "WorksheetCategoryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QuestionCountOptions_TopicLevelConfigurations_TopicLevelConf~",
                table: "QuestionCountOptions",
                column: "TopicLevelConfigurationId",
                principalTable: "TopicLevelConfigurations",
                principalColumn: "TopicLevelConfigurationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QuestionTypes_worksheetCategories_WorksheetCategoryId",
                table: "QuestionTypes",
                column: "WorksheetCategoryId",
                principalTable: "worksheetCategories",
                principalColumn: "WorksheetCategoryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicLevelConfigurations_LearningLevels_LevelId",
                table: "TopicLevelConfigurations",
                column: "LevelId",
                principalTable: "LearningLevels",
                principalColumn: "LevelId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicLevelConfigurations_WorksheetTopics_TopicId",
                table: "TopicLevelConfigurations",
                column: "TopicId",
                principalTable: "WorksheetTopics",
                principalColumn: "TopicId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicLevelDifficulties_Difficulties_DifficultyId",
                table: "TopicLevelDifficulties",
                column: "DifficultyId",
                principalTable: "Difficulties",
                principalColumn: "DifficultyId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicLevelDifficulties_TopicLevelConfigurations_TopicLevelCo~",
                table: "TopicLevelDifficulties",
                column: "TopicLevelConfigurationId",
                principalTable: "TopicLevelConfigurations",
                principalColumn: "TopicLevelConfigurationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicLevelQuestionTypes_QuestionTypes_QuestionTypeId",
                table: "TopicLevelQuestionTypes",
                column: "QuestionTypeId",
                principalTable: "QuestionTypes",
                principalColumn: "QuestionTypeId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicLevelQuestionTypes_TopicLevelConfigurations_TopicLevelC~",
                table: "TopicLevelQuestionTypes",
                column: "TopicLevelConfigurationId",
                principalTable: "TopicLevelConfigurations",
                principalColumn: "TopicLevelConfigurationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicLevelVisualStyles_TopicLevelConfigurations_TopicLevelCo~",
                table: "TopicLevelVisualStyles",
                column: "TopicLevelConfigurationId",
                principalTable: "TopicLevelConfigurations",
                principalColumn: "TopicLevelConfigurationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicLevelVisualStyles_VisualStyles_VisualStyleId",
                table: "TopicLevelVisualStyles",
                column: "VisualStyleId",
                principalTable: "VisualStyles",
                principalColumn: "VisualStyleId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VisualStyleItems_VisualStyles_VisualStyleId",
                table: "VisualStyleItems",
                column: "VisualStyleId",
                principalTable: "VisualStyles",
                principalColumn: "VisualStyleId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_worksheetCategories_WorksheetTopics_TopicId",
                table: "worksheetCategories",
                column: "TopicId",
                principalTable: "WorksheetTopics",
                principalColumn: "TopicId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorksheetTopics_Subjects_SubjectId",
                table: "WorksheetTopics",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "SubjectId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
