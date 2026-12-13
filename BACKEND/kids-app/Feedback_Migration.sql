CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
);

START TRANSACTION;
CREATE TABLE `Subjects` (
    `SubjectId` int NOT NULL AUTO_INCREMENT,
    `SubjectName` longtext NOT NULL,
    `slug` longtext NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`SubjectId`)
);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260818125334_subjects', '10.0.11');

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260818130317_nullable', '10.0.11');

ALTER TABLE `Subjects` MODIFY `slug` varchar(255) NOT NULL;

CREATE TABLE `Difficulties` (
    `DifficultyId` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(255) NOT NULL,
    `DisplayOrder` int NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`DifficultyId`)
);

CREATE TABLE `LearningLevels` (
    `LevelId` int NOT NULL AUTO_INCREMENT,
    `LevelName` varchar(255) NOT NULL,
    `Description` longtext NULL,
    `MinAge` int NULL,
    `MaxAge` int NULL,
    `DisplayOrder` int NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`LevelId`)
);

CREATE TABLE `QuestionTemplates` (
    `QuestionTemplateId` bigint NOT NULL AUTO_INCREMENT,
    `TopicId` int NOT NULL,
    `QuestionTypeId` int NOT NULL,
    `TemplateName` longtext NOT NULL,
    `TemplateText` longtext NULL,
    `TemplateDataJson` longtext NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`QuestionTemplateId`)
);

CREATE TABLE `QuestionTypes` (
    `QuestionTypeId` int NOT NULL AUTO_INCREMENT,
    `TypeName` longtext NOT NULL,
    `Code` varchar(255) NOT NULL,
    `Description` longtext NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`QuestionTypeId`)
);

CREATE TABLE `VisualStyles` (
    `VisualStyleId` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(255) NOT NULL,
    `Icon` longtext NULL,
    `Description` longtext NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`VisualStyleId`)
);

CREATE TABLE `WorksheetTopics` (
    `TopicId` int NOT NULL AUTO_INCREMENT,
    `SubjectId` int NOT NULL,
    `TopicName` longtext NOT NULL,
    `Slug` varchar(255) NOT NULL,
    `Description` longtext NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`TopicId`),
    CONSTRAINT `FK_WorksheetTopics_Subjects_SubjectId` FOREIGN KEY (`SubjectId`) REFERENCES `Subjects` (`SubjectId`) ON DELETE RESTRICT
);

CREATE TABLE `GeneratedWorksheets` (
    `GeneratedWorksheetId` bigint NOT NULL AUTO_INCREMENT,
    `TopicId` int NOT NULL,
    `LevelId` int NOT NULL,
    `DifficultyId` int NOT NULL,
    `VisualStyleId` int NULL,
    `QuestionCount` int NOT NULL,
    `WorksheetTitle` longtext NOT NULL,
    `SchoolName` longtext NULL,
    `StudentName` longtext NULL,
    `GradeName` longtext NULL,
    `Section` longtext NULL,
    `TeacherName` longtext NULL,
    `CreatedAt` datetime(6) NOT NULL,
    PRIMARY KEY (`GeneratedWorksheetId`),
    CONSTRAINT `FK_GeneratedWorksheets_Difficulties_DifficultyId` FOREIGN KEY (`DifficultyId`) REFERENCES `Difficulties` (`DifficultyId`) ON DELETE CASCADE,
    CONSTRAINT `FK_GeneratedWorksheets_LearningLevels_LevelId` FOREIGN KEY (`LevelId`) REFERENCES `LearningLevels` (`LevelId`) ON DELETE CASCADE,
    CONSTRAINT `FK_GeneratedWorksheets_VisualStyles_VisualStyleId` FOREIGN KEY (`VisualStyleId`) REFERENCES `VisualStyles` (`VisualStyleId`),
    CONSTRAINT `FK_GeneratedWorksheets_WorksheetTopics_TopicId` FOREIGN KEY (`TopicId`) REFERENCES `WorksheetTopics` (`TopicId`) ON DELETE CASCADE
);

CREATE TABLE `TopicLevelConfigurations` (
    `TopicLevelConfigurationId` int NOT NULL AUTO_INCREMENT,
    `TopicId` int NOT NULL,
    `LevelId` int NOT NULL,
    `MinNumber` int NULL,
    `MaxNumber` int NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`TopicLevelConfigurationId`),
    CONSTRAINT `FK_TopicLevelConfigurations_LearningLevels_LevelId` FOREIGN KEY (`LevelId`) REFERENCES `LearningLevels` (`LevelId`) ON DELETE RESTRICT,
    CONSTRAINT `FK_TopicLevelConfigurations_WorksheetTopics_TopicId` FOREIGN KEY (`TopicId`) REFERENCES `WorksheetTopics` (`TopicId`) ON DELETE RESTRICT
);

CREATE TABLE `GeneratedQuestions` (
    `GeneratedQuestionId` bigint NOT NULL AUTO_INCREMENT,
    `GeneratedWorksheetId` bigint NOT NULL,
    `QuestionNumber` int NOT NULL,
    `QuestionTypeId` int NOT NULL,
    `QuestionText` longtext NOT NULL,
    `QuestionDataJson` longtext NULL,
    `CorrectAnswer` longtext NOT NULL,
    `Marks` int NOT NULL,
    PRIMARY KEY (`GeneratedQuestionId`),
    CONSTRAINT `FK_GeneratedQuestions_GeneratedWorksheets_GeneratedWorksheetId` FOREIGN KEY (`GeneratedWorksheetId`) REFERENCES `GeneratedWorksheets` (`GeneratedWorksheetId`) ON DELETE CASCADE,
    CONSTRAINT `FK_GeneratedQuestions_QuestionTypes_QuestionTypeId` FOREIGN KEY (`QuestionTypeId`) REFERENCES `QuestionTypes` (`QuestionTypeId`) ON DELETE CASCADE
);

CREATE TABLE `QuestionCountOptions` (
    `QuestionCountOptionId` int NOT NULL AUTO_INCREMENT,
    `TopicLevelConfigurationId` int NOT NULL,
    `QuestionCount` int NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`QuestionCountOptionId`),
    CONSTRAINT `FK_QuestionCountOptions_TopicLevelConfigurations_TopicLevelConf~` FOREIGN KEY (`TopicLevelConfigurationId`) REFERENCES `TopicLevelConfigurations` (`TopicLevelConfigurationId`) ON DELETE RESTRICT
);

CREATE TABLE `TopicLevelDifficulties` (
    `TopicLevelConfigurationId` int NOT NULL,
    `DifficultyId` int NOT NULL,
    PRIMARY KEY (`TopicLevelConfigurationId`, `DifficultyId`),
    CONSTRAINT `FK_TopicLevelDifficulties_Difficulties_DifficultyId` FOREIGN KEY (`DifficultyId`) REFERENCES `Difficulties` (`DifficultyId`) ON DELETE RESTRICT,
    CONSTRAINT `FK_TopicLevelDifficulties_TopicLevelConfigurations_TopicLevelCo~` FOREIGN KEY (`TopicLevelConfigurationId`) REFERENCES `TopicLevelConfigurations` (`TopicLevelConfigurationId`) ON DELETE RESTRICT
);

CREATE TABLE `TopicLevelQuestionTypes` (
    `TopicLevelConfigurationId` int NOT NULL,
    `QuestionTypeId` int NOT NULL,
    PRIMARY KEY (`TopicLevelConfigurationId`, `QuestionTypeId`),
    CONSTRAINT `FK_TopicLevelQuestionTypes_QuestionTypes_QuestionTypeId` FOREIGN KEY (`QuestionTypeId`) REFERENCES `QuestionTypes` (`QuestionTypeId`) ON DELETE RESTRICT,
    CONSTRAINT `FK_TopicLevelQuestionTypes_TopicLevelConfigurations_TopicLevelC~` FOREIGN KEY (`TopicLevelConfigurationId`) REFERENCES `TopicLevelConfigurations` (`TopicLevelConfigurationId`) ON DELETE RESTRICT
);

CREATE TABLE `TopicLevelVisualStyles` (
    `TopicLevelConfigurationId` int NOT NULL,
    `VisualStyleId` int NOT NULL,
    PRIMARY KEY (`TopicLevelConfigurationId`, `VisualStyleId`),
    CONSTRAINT `FK_TopicLevelVisualStyles_TopicLevelConfigurations_TopicLevelCo~` FOREIGN KEY (`TopicLevelConfigurationId`) REFERENCES `TopicLevelConfigurations` (`TopicLevelConfigurationId`) ON DELETE RESTRICT,
    CONSTRAINT `FK_TopicLevelVisualStyles_VisualStyles_VisualStyleId` FOREIGN KEY (`VisualStyleId`) REFERENCES `VisualStyles` (`VisualStyleId`) ON DELETE RESTRICT
);

CREATE UNIQUE INDEX `IX_Subjects_slug` ON `Subjects` (`slug`);

CREATE UNIQUE INDEX `IX_Difficulties_Name` ON `Difficulties` (`Name`);

CREATE INDEX `IX_GeneratedQuestions_GeneratedWorksheetId` ON `GeneratedQuestions` (`GeneratedWorksheetId`);

CREATE INDEX `IX_GeneratedQuestions_QuestionTypeId` ON `GeneratedQuestions` (`QuestionTypeId`);

CREATE INDEX `IX_GeneratedWorksheets_DifficultyId` ON `GeneratedWorksheets` (`DifficultyId`);

CREATE INDEX `IX_GeneratedWorksheets_LevelId` ON `GeneratedWorksheets` (`LevelId`);

CREATE INDEX `IX_GeneratedWorksheets_TopicId` ON `GeneratedWorksheets` (`TopicId`);

CREATE INDEX `IX_GeneratedWorksheets_VisualStyleId` ON `GeneratedWorksheets` (`VisualStyleId`);

CREATE UNIQUE INDEX `IX_LearningLevels_LevelName` ON `LearningLevels` (`LevelName`);

CREATE UNIQUE INDEX `IX_QuestionCountOptions_TopicLevelConfigurationId_QuestionCount` ON `QuestionCountOptions` (`TopicLevelConfigurationId`, `QuestionCount`);

CREATE UNIQUE INDEX `IX_QuestionTypes_Code` ON `QuestionTypes` (`Code`);

CREATE INDEX `IX_TopicLevelConfigurations_LevelId` ON `TopicLevelConfigurations` (`LevelId`);

CREATE UNIQUE INDEX `IX_TopicLevelConfigurations_TopicId_LevelId` ON `TopicLevelConfigurations` (`TopicId`, `LevelId`);

CREATE INDEX `IX_TopicLevelDifficulties_DifficultyId` ON `TopicLevelDifficulties` (`DifficultyId`);

CREATE INDEX `IX_TopicLevelQuestionTypes_QuestionTypeId` ON `TopicLevelQuestionTypes` (`QuestionTypeId`);

CREATE INDEX `IX_TopicLevelVisualStyles_VisualStyleId` ON `TopicLevelVisualStyles` (`VisualStyleId`);

CREATE UNIQUE INDEX `IX_VisualStyles_Name` ON `VisualStyles` (`Name`);

CREATE UNIQUE INDEX `IX_WorksheetTopics_SubjectId_Slug` ON `WorksheetTopics` (`SubjectId`, `Slug`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260818180507_alltables', '10.0.11');

ALTER TABLE `QuestionTypes` ADD `WorksheetCategoryId` int NULL;

CREATE TABLE `worksheetCategories` (
    `WorksheetCategoryId` int NOT NULL AUTO_INCREMENT,
    `TopicId` int NOT NULL,
    `categoryName` longtext NOT NULL,
    `code` varchar(255) NOT NULL,
    `description` longtext NOT NULL,
    `displayorder` int NOT NULL,
    `isActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`WorksheetCategoryId`),
    CONSTRAINT `FK_worksheetCategories_WorksheetTopics_TopicId` FOREIGN KEY (`TopicId`) REFERENCES `WorksheetTopics` (`TopicId`) ON DELETE RESTRICT
);

INSERT INTO `worksheetCategories` (`WorksheetCategoryId`, `TopicId`, `categoryName`, `code`, `description`, `displayorder`, `isActive`)
VALUES (1, 2, 'Adding with Objects/Pictures', 'ADDING_OBJECTS_PICTURES', 'Addition using objects and pictures', 1, TRUE);
SELECT ROW_COUNT();

INSERT INTO `worksheetCategories` (`WorksheetCategoryId`, `TopicId`, `categoryName`, `code`, `description`, `displayorder`, `isActive`)
VALUES (2, 2, 'Number Lines', 'NUMBER_LINES', 'Addition using number lines', 2, TRUE);
SELECT ROW_COUNT();

INSERT INTO `worksheetCategories` (`WorksheetCategoryId`, `TopicId`, `categoryName`, `code`, `description`, `displayorder`, `isActive`)
VALUES (3, 2, 'Mental Addition', 'MENTAL_ADDITION', 'Mental addition practice', 3, TRUE);
SELECT ROW_COUNT();

INSERT INTO `worksheetCategories` (`WorksheetCategoryId`, `TopicId`, `categoryName`, `code`, `description`, `displayorder`, `isActive`)
VALUES (4, 2, 'Number Bonds', 'NUMBER_BONDS', 'Addition using number bonds', 4, TRUE);
SELECT ROW_COUNT();

INSERT INTO `worksheetCategories` (`WorksheetCategoryId`, `TopicId`, `categoryName`, `code`, `description`, `displayorder`, `isActive`)
VALUES (5, 2, 'Doubles', 'DOUBLES', 'Doubles and near doubles', 5, TRUE);
SELECT ROW_COUNT();


    UPDATE QuestionTypes
    SET WorksheetCategoryId = 1
    WHERE Code IN (
        'ADDING_PICTURES',
        'VERTICAL_OBJECTS',
        'PICTURE_ADDITION'
    );

    UPDATE QuestionTypes
    SET WorksheetCategoryId = 5
    WHERE Code IN (
        'DOUBLES',
        'DOUBLES_PLUS_1',
        'DOUBLES_PLUS_2',
        'DOUBLES_MINUS_1',
        'NEAR_DOUBLES'
    );

CREATE INDEX `IX_QuestionTypes_WorksheetCategoryId` ON `QuestionTypes` (`WorksheetCategoryId`);

CREATE UNIQUE INDEX `IX_worksheetCategories_TopicId_code` ON `worksheetCategories` (`TopicId`, `code`);

ALTER TABLE `QuestionTypes` ADD CONSTRAINT `FK_QuestionTypes_worksheetCategories_WorksheetCategoryId` FOREIGN KEY (`WorksheetCategoryId`) REFERENCES `worksheetCategories` (`WorksheetCategoryId`) ON DELETE RESTRICT;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260827125435_WorksheetTopicCategory', '10.0.11');

ALTER TABLE `QuestionTypes` MODIFY `WorksheetCategoryId` int NULL;

CREATE TABLE `VisualStyleItems` (
    `VisualStyleItemId` int NOT NULL AUTO_INCREMENT,
    `VisualStyleId` int NOT NULL,
    `ItemName` varchar(100) NULL,
    `Icon` varchar(20) NULL,
    `DisplayOrder` int NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    PRIMARY KEY (`VisualStyleItemId`),
    CONSTRAINT `FK_VisualStyleItems_VisualStyles_VisualStyleId` FOREIGN KEY (`VisualStyleId`) REFERENCES `VisualStyles` (`VisualStyleId`) ON DELETE CASCADE
);

CREATE UNIQUE INDEX `IX_VisualStyleItems_VisualStyleId_ItemName` ON `VisualStyleItems` (`VisualStyleId`, `ItemName`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260828104447_VisualstyleItem', '10.0.11');

ALTER TABLE `QuestionTypes` ADD `RendererKey` longtext NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261003134012_AddRendererKeyToQuestionType', '10.0.11');

CREATE TABLE `PreGeneratedWorksheets` (
    `PreGeneratedWorksheetId` int NOT NULL AUTO_INCREMENT,
    `QuestionTypeId` int NOT NULL,
    `LevelId` int NOT NULL,
    `DifficultyId` int NOT NULL,
    `SubjectId` int NOT NULL,
    `WorksheetTitle` varchar(200) NOT NULL,
    `WorksheetUrl` varchar(2000) NOT NULL,
    `ThumbnailUrl` varchar(2000) NULL,
    `FileType` varchar(10) NOT NULL,
    `DisplayOrder` int NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NOT NULL,
    PRIMARY KEY (`PreGeneratedWorksheetId`),
    CONSTRAINT `FK_PreGeneratedWorksheets_Difficulties_DifficultyId` FOREIGN KEY (`DifficultyId`) REFERENCES `Difficulties` (`DifficultyId`) ON DELETE RESTRICT,
    CONSTRAINT `FK_PreGeneratedWorksheets_LearningLevels_LevelId` FOREIGN KEY (`LevelId`) REFERENCES `LearningLevels` (`LevelId`) ON DELETE RESTRICT,
    CONSTRAINT `FK_PreGeneratedWorksheets_QuestionTypes_QuestionTypeId` FOREIGN KEY (`QuestionTypeId`) REFERENCES `QuestionTypes` (`QuestionTypeId`) ON DELETE RESTRICT
);

CREATE INDEX `IX_PreGeneratedWorksheets_DifficultyId` ON `PreGeneratedWorksheets` (`DifficultyId`);

CREATE INDEX `IX_PreGeneratedWorksheets_DisplayOrder` ON `PreGeneratedWorksheets` (`DisplayOrder`);

CREATE INDEX `IX_PreGeneratedWorksheets_IsActive` ON `PreGeneratedWorksheets` (`IsActive`);

CREATE INDEX `IX_PreGeneratedWorksheets_LevelId` ON `PreGeneratedWorksheets` (`LevelId`);

CREATE INDEX `IX_PreGeneratedWorksheets_QuestionTypeId_LevelId_DifficultyId` ON `PreGeneratedWorksheets` (`QuestionTypeId`, `LevelId`, `DifficultyId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261104045247_SyncPrintableWorksheetModel', '10.0.11');

ALTER TABLE `PreGeneratedWorksheets` DROP CONSTRAINT `FK_PreGeneratedWorksheets_Difficulties_DifficultyId`;

ALTER TABLE `PreGeneratedWorksheets` DROP CONSTRAINT `FK_PreGeneratedWorksheets_LearningLevels_LevelId`;

ALTER TABLE `PreGeneratedWorksheets` DROP CONSTRAINT `FK_PreGeneratedWorksheets_QuestionTypes_QuestionTypeId`;

DROP INDEX IX_PreGeneratedWorksheets_DifficultyId ON PreGeneratedWorksheets;

DROP INDEX IX_PreGeneratedWorksheets_LevelId ON PreGeneratedWorksheets;

DROP INDEX IX_PreGeneratedWorksheets_QuestionTypeId_LevelId_DifficultyId ON PreGeneratedWorksheets;

ALTER TABLE `PreGeneratedWorksheets` DROP COLUMN `LevelId`;

ALTER TABLE `PreGeneratedWorksheets` DROP COLUMN `QuestionTypeId`;

ALTER TABLE `PreGeneratedWorksheets` CHANGE `SubjectId` `TopicLevelConfigurationId` int NOT NULL DEFAULT 0;

CREATE INDEX `IX_PreGeneratedWorksheets_TopicLevelConfigurationId_DifficultyId` ON `PreGeneratedWorksheets` (`TopicLevelConfigurationId`, `DifficultyId`);

ALTER TABLE `PreGeneratedWorksheets` ADD CONSTRAINT `FK_PreGeneratedWorksheets_TopicLevelDifficulties_TopicLevelConf~` FOREIGN KEY (`TopicLevelConfigurationId`, `DifficultyId`) REFERENCES `TopicLevelDifficulties` (`TopicLevelConfigurationId`, `DifficultyId`) ON DELETE RESTRICT;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261116061804_UpdatePreGeneratedWorksheetStructures', '10.0.11');

ALTER TABLE `PreGeneratedWorksheets` MODIFY `WorksheetCategoryId` int NULL;

UPDATE `PreGeneratedWorksheets` SET `WorksheetCategoryId` = NULL WHERE `WorksheetCategoryId` = 0;

ALTER TABLE `PreGeneratedWorksheets` ADD CONSTRAINT `FK_PreGeneratedWorksheets_worksheetCategories_WorksheetCategory~` FOREIGN KEY (`WorksheetCategoryId`) REFERENCES `worksheetCategories` (`WorksheetCategoryId`) ON DELETE RESTRICT;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261116082906_AddCategoryToPreGeneratedWorksheets', '10.0.11');

ALTER TABLE `GeneratedQuestions` DROP CONSTRAINT `FK_GeneratedQuestions_GeneratedWorksheets_GeneratedWorksheetId`;

ALTER TABLE `GeneratedQuestions` DROP CONSTRAINT `FK_GeneratedQuestions_QuestionTypes_QuestionTypeId`;

ALTER TABLE `GeneratedWorksheets` DROP CONSTRAINT `FK_GeneratedWorksheets_Difficulties_DifficultyId`;

ALTER TABLE `GeneratedWorksheets` DROP CONSTRAINT `FK_GeneratedWorksheets_LearningLevels_LevelId`;

ALTER TABLE `GeneratedWorksheets` DROP CONSTRAINT `FK_GeneratedWorksheets_VisualStyles_VisualStyleId`;

ALTER TABLE `GeneratedWorksheets` DROP CONSTRAINT `FK_GeneratedWorksheets_WorksheetTopics_TopicId`;

ALTER TABLE `PreGeneratedWorksheets` DROP CONSTRAINT `FK_PreGeneratedWorksheets_TopicLevelDifficulties_TopicLevelConf~`;

ALTER TABLE `PreGeneratedWorksheets` DROP CONSTRAINT `FK_PreGeneratedWorksheets_worksheetCategories_WorksheetCategory~`;

ALTER TABLE `QuestionCountOptions` DROP CONSTRAINT `FK_QuestionCountOptions_TopicLevelConfigurations_TopicLevelConf~`;

ALTER TABLE `QuestionTypes` DROP CONSTRAINT `FK_QuestionTypes_worksheetCategories_WorksheetCategoryId`;

ALTER TABLE `TopicLevelConfigurations` DROP CONSTRAINT `FK_TopicLevelConfigurations_LearningLevels_LevelId`;

ALTER TABLE `TopicLevelConfigurations` DROP CONSTRAINT `FK_TopicLevelConfigurations_WorksheetTopics_TopicId`;

ALTER TABLE `TopicLevelDifficulties` DROP CONSTRAINT `FK_TopicLevelDifficulties_Difficulties_DifficultyId`;

ALTER TABLE `TopicLevelDifficulties` DROP CONSTRAINT `FK_TopicLevelDifficulties_TopicLevelConfigurations_TopicLevelCo~`;

ALTER TABLE `TopicLevelQuestionTypes` DROP CONSTRAINT `FK_TopicLevelQuestionTypes_QuestionTypes_QuestionTypeId`;

ALTER TABLE `TopicLevelQuestionTypes` DROP CONSTRAINT `FK_TopicLevelQuestionTypes_TopicLevelConfigurations_TopicLevelC~`;

ALTER TABLE `TopicLevelVisualStyles` DROP CONSTRAINT `FK_TopicLevelVisualStyles_TopicLevelConfigurations_TopicLevelCo~`;

ALTER TABLE `TopicLevelVisualStyles` DROP CONSTRAINT `FK_TopicLevelVisualStyles_VisualStyles_VisualStyleId`;

ALTER TABLE `VisualStyleItems` DROP CONSTRAINT `FK_VisualStyleItems_VisualStyles_VisualStyleId`;

ALTER TABLE `worksheetCategories` DROP CONSTRAINT `FK_worksheetCategories_WorksheetTopics_TopicId`;

ALTER TABLE `WorksheetTopics` DROP CONSTRAINT `FK_WorksheetTopics_Subjects_SubjectId`;

ALTER TABLE WorksheetTopics RENAME worksheettopics;

ALTER TABLE worksheetCategories RENAME worksheetcategories;

ALTER TABLE VisualStyles RENAME visualstyles;

ALTER TABLE VisualStyleItems RENAME visualstyleitems;

ALTER TABLE TopicLevelVisualStyles RENAME topiclevelvisualstyles;

ALTER TABLE TopicLevelQuestionTypes RENAME topiclevelquestiontypes;

ALTER TABLE TopicLevelDifficulties RENAME topicleveldifficulties;

ALTER TABLE TopicLevelConfigurations RENAME topiclevelconfigurations;

ALTER TABLE Subjects RENAME subjects;

ALTER TABLE QuestionTypes RENAME questiontypes;

ALTER TABLE QuestionCountOptions RENAME questioncountoptions;

ALTER TABLE PreGeneratedWorksheets RENAME pregeneratedworksheets;

ALTER TABLE LearningLevels RENAME learninglevels;

ALTER TABLE GeneratedWorksheets RENAME generatedworksheets;

ALTER TABLE GeneratedQuestions RENAME generatedquestions;

ALTER TABLE Difficulties RENAME difficulties;

ALTER TABLE `worksheettopics` RENAME INDEX `IX_WorksheetTopics_SubjectId_Slug` TO `IX_worksheettopics_SubjectId_Slug`;

ALTER TABLE `worksheetcategories` RENAME INDEX `IX_worksheetCategories_TopicId_code` TO `IX_worksheetcategories_TopicId_code`;

ALTER TABLE `visualstyles` RENAME INDEX `IX_VisualStyles_Name` TO `IX_visualstyles_Name`;

ALTER TABLE `visualstyleitems` RENAME INDEX `IX_VisualStyleItems_VisualStyleId_ItemName` TO `IX_visualstyleitems_VisualStyleId_ItemName`;

ALTER TABLE `topiclevelvisualstyles` RENAME INDEX `IX_TopicLevelVisualStyles_VisualStyleId` TO `IX_topiclevelvisualstyles_VisualStyleId`;

ALTER TABLE `topiclevelquestiontypes` RENAME INDEX `IX_TopicLevelQuestionTypes_QuestionTypeId` TO `IX_topiclevelquestiontypes_QuestionTypeId`;

ALTER TABLE `topicleveldifficulties` RENAME INDEX `IX_TopicLevelDifficulties_DifficultyId` TO `IX_topicleveldifficulties_DifficultyId`;

ALTER TABLE `topiclevelconfigurations` RENAME INDEX `IX_TopicLevelConfigurations_TopicId_LevelId` TO `IX_topiclevelconfigurations_TopicId_LevelId`;

ALTER TABLE `topiclevelconfigurations` RENAME INDEX `IX_TopicLevelConfigurations_LevelId` TO `IX_topiclevelconfigurations_LevelId`;

ALTER TABLE `subjects` RENAME INDEX `IX_Subjects_slug` TO `IX_subjects_slug`;

ALTER TABLE `questiontypes` RENAME INDEX `IX_QuestionTypes_WorksheetCategoryId` TO `IX_questiontypes_WorksheetCategoryId`;

ALTER TABLE `questiontypes` RENAME INDEX `IX_QuestionTypes_Code` TO `IX_questiontypes_Code`;

ALTER TABLE `questioncountoptions` RENAME INDEX `IX_QuestionCountOptions_TopicLevelConfigurationId_QuestionCount` TO `IX_questioncountoptions_TopicLevelConfigurationId_QuestionCount`;

ALTER TABLE `pregeneratedworksheets` RENAME INDEX `IX_PreGeneratedWorksheets_WorksheetCategoryId` TO `IX_pregeneratedworksheets_WorksheetCategoryId`;

ALTER TABLE `pregeneratedworksheets` RENAME INDEX `IX_PreGeneratedWorksheets_TopicLevelConfigurationId_DifficultyI~` TO `IX_pregeneratedworksheets_TopicLevelConfigurationId_DifficultyI~`;

ALTER TABLE `pregeneratedworksheets` RENAME INDEX `IX_PreGeneratedWorksheets_IsActive` TO `IX_pregeneratedworksheets_IsActive`;

ALTER TABLE `pregeneratedworksheets` RENAME INDEX `IX_PreGeneratedWorksheets_DisplayOrder` TO `IX_pregeneratedworksheets_DisplayOrder`;

ALTER TABLE `learninglevels` RENAME INDEX `IX_LearningLevels_LevelName` TO `IX_learninglevels_LevelName`;

ALTER TABLE `generatedworksheets` RENAME INDEX `IX_GeneratedWorksheets_VisualStyleId` TO `IX_generatedworksheets_VisualStyleId`;

ALTER TABLE `generatedworksheets` RENAME INDEX `IX_GeneratedWorksheets_TopicId` TO `IX_generatedworksheets_TopicId`;

ALTER TABLE `generatedworksheets` RENAME INDEX `IX_GeneratedWorksheets_LevelId` TO `IX_generatedworksheets_LevelId`;

ALTER TABLE `generatedworksheets` RENAME INDEX `IX_GeneratedWorksheets_DifficultyId` TO `IX_generatedworksheets_DifficultyId`;

ALTER TABLE `generatedquestions` RENAME INDEX `IX_GeneratedQuestions_QuestionTypeId` TO `IX_generatedquestions_QuestionTypeId`;

ALTER TABLE `generatedquestions` RENAME INDEX `IX_GeneratedQuestions_GeneratedWorksheetId` TO `IX_generatedquestions_GeneratedWorksheetId`;

ALTER TABLE `difficulties` RENAME INDEX `IX_Difficulties_Name` TO `IX_difficulties_Name`;

ALTER TABLE `questiontypes` ADD `GenerationMode` longtext NOT NULL;

CREATE TABLE `userfeedbacks` (
    `FeedbackId` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(100) NOT NULL,
    `Email` varchar(150) NOT NULL,
    `UserRole` varchar(30) NOT NULL,
    `Rating` int NOT NULL,
    `FeedbackCategory` varchar(50) NOT NULL,
    `Message` varchar(2000) NOT NULL,
    `Status` varchar(20) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    PRIMARY KEY (`FeedbackId`)
);

ALTER TABLE `generatedquestions` ADD CONSTRAINT `FK_generatedquestions_generatedworksheets_GeneratedWorksheetId` FOREIGN KEY (`GeneratedWorksheetId`) REFERENCES `generatedworksheets` (`GeneratedWorksheetId`) ON DELETE CASCADE;

ALTER TABLE `generatedquestions` ADD CONSTRAINT `FK_generatedquestions_questiontypes_QuestionTypeId` FOREIGN KEY (`QuestionTypeId`) REFERENCES `questiontypes` (`QuestionTypeId`) ON DELETE CASCADE;

ALTER TABLE `generatedworksheets` ADD CONSTRAINT `FK_generatedworksheets_difficulties_DifficultyId` FOREIGN KEY (`DifficultyId`) REFERENCES `difficulties` (`DifficultyId`) ON DELETE CASCADE;

ALTER TABLE `generatedworksheets` ADD CONSTRAINT `FK_generatedworksheets_learninglevels_LevelId` FOREIGN KEY (`LevelId`) REFERENCES `learninglevels` (`LevelId`) ON DELETE CASCADE;

ALTER TABLE `generatedworksheets` ADD CONSTRAINT `FK_generatedworksheets_visualstyles_VisualStyleId` FOREIGN KEY (`VisualStyleId`) REFERENCES `visualstyles` (`VisualStyleId`);

ALTER TABLE `generatedworksheets` ADD CONSTRAINT `FK_generatedworksheets_worksheettopics_TopicId` FOREIGN KEY (`TopicId`) REFERENCES `worksheettopics` (`TopicId`) ON DELETE CASCADE;

ALTER TABLE `pregeneratedworksheets` ADD CONSTRAINT `FK_pregeneratedworksheets_topicleveldifficulties_TopicLevelConf~` FOREIGN KEY (`TopicLevelConfigurationId`, `DifficultyId`) REFERENCES `topicleveldifficulties` (`TopicLevelConfigurationId`, `DifficultyId`) ON DELETE RESTRICT;

ALTER TABLE `pregeneratedworksheets` ADD CONSTRAINT `FK_pregeneratedworksheets_worksheetcategories_WorksheetCategory~` FOREIGN KEY (`WorksheetCategoryId`) REFERENCES `worksheetcategories` (`WorksheetCategoryId`) ON DELETE RESTRICT;

ALTER TABLE `questioncountoptions` ADD CONSTRAINT `FK_questioncountoptions_topiclevelconfigurations_TopicLevelConf~` FOREIGN KEY (`TopicLevelConfigurationId`) REFERENCES `topiclevelconfigurations` (`TopicLevelConfigurationId`) ON DELETE RESTRICT;

ALTER TABLE `questiontypes` ADD CONSTRAINT `FK_questiontypes_worksheetcategories_WorksheetCategoryId` FOREIGN KEY (`WorksheetCategoryId`) REFERENCES `worksheetcategories` (`WorksheetCategoryId`) ON DELETE RESTRICT;

ALTER TABLE `topiclevelconfigurations` ADD CONSTRAINT `FK_topiclevelconfigurations_learninglevels_LevelId` FOREIGN KEY (`LevelId`) REFERENCES `learninglevels` (`LevelId`) ON DELETE RESTRICT;

ALTER TABLE `topiclevelconfigurations` ADD CONSTRAINT `FK_topiclevelconfigurations_worksheettopics_TopicId` FOREIGN KEY (`TopicId`) REFERENCES `worksheettopics` (`TopicId`) ON DELETE RESTRICT;

ALTER TABLE `topicleveldifficulties` ADD CONSTRAINT `FK_topicleveldifficulties_difficulties_DifficultyId` FOREIGN KEY (`DifficultyId`) REFERENCES `difficulties` (`DifficultyId`) ON DELETE RESTRICT;

ALTER TABLE `topicleveldifficulties` ADD CONSTRAINT `FK_topicleveldifficulties_topiclevelconfigurations_TopicLevelCo~` FOREIGN KEY (`TopicLevelConfigurationId`) REFERENCES `topiclevelconfigurations` (`TopicLevelConfigurationId`) ON DELETE RESTRICT;

ALTER TABLE `topiclevelquestiontypes` ADD CONSTRAINT `FK_topiclevelquestiontypes_questiontypes_QuestionTypeId` FOREIGN KEY (`QuestionTypeId`) REFERENCES `questiontypes` (`QuestionTypeId`) ON DELETE RESTRICT;

ALTER TABLE `topiclevelquestiontypes` ADD CONSTRAINT `FK_topiclevelquestiontypes_topiclevelconfigurations_TopicLevelC~` FOREIGN KEY (`TopicLevelConfigurationId`) REFERENCES `topiclevelconfigurations` (`TopicLevelConfigurationId`) ON DELETE RESTRICT;

ALTER TABLE `topiclevelvisualstyles` ADD CONSTRAINT `FK_topiclevelvisualstyles_topiclevelconfigurations_TopicLevelCo~` FOREIGN KEY (`TopicLevelConfigurationId`) REFERENCES `topiclevelconfigurations` (`TopicLevelConfigurationId`) ON DELETE RESTRICT;

ALTER TABLE `topiclevelvisualstyles` ADD CONSTRAINT `FK_topiclevelvisualstyles_visualstyles_VisualStyleId` FOREIGN KEY (`VisualStyleId`) REFERENCES `visualstyles` (`VisualStyleId`) ON DELETE RESTRICT;

ALTER TABLE `visualstyleitems` ADD CONSTRAINT `FK_visualstyleitems_visualstyles_VisualStyleId` FOREIGN KEY (`VisualStyleId`) REFERENCES `visualstyles` (`VisualStyleId`) ON DELETE CASCADE;

ALTER TABLE `worksheetcategories` ADD CONSTRAINT `FK_worksheetcategories_worksheettopics_TopicId` FOREIGN KEY (`TopicId`) REFERENCES `worksheettopics` (`TopicId`) ON DELETE RESTRICT;

ALTER TABLE `worksheettopics` ADD CONSTRAINT `FK_worksheettopics_subjects_SubjectId` FOREIGN KEY (`SubjectId`) REFERENCES `subjects` (`SubjectId`) ON DELETE RESTRICT;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261209143131_feedback', '10.0.11');

COMMIT;

