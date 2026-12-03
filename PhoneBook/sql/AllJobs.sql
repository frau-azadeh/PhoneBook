USE [Hamiran_Price]
GO

/****** Object:  Table [dbo].[TM_AllJobs]    Script Date: 12/3/2026 12:02:46 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[TM_AllJobs](
	[Job_ID] [int] IDENTITY(1,1) NOT NULL,
	[Job_Title] [nvarchar](max) NULL,
	[Company_Id_Fk] [int] NULL,
	[Branch_Id_Fk] [int] NULL,
	[Office_Id_FK] [int] NULL,
	[Part_Id_Fk] [int] NULL,
	[Post_Id_Fk] [int] NULL,
	[Parent_Id_FK] [int] NULL,
	[Job_Full_Name] [nvarchar](max) NULL,
	[Job_CreateDate] [datetime] NULL,
	[Job_Creator_User_Id_Fk] [nvarchar](max) NULL,
	[Job_IsHeader] [bit] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[TM_AllJobs] ADD  CONSTRAINT [DF_TM_AllJobs_Job_IsHeader]  DEFAULT ((0)) FOR [Job_IsHeader]
GO


