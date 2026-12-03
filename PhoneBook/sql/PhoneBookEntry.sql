USE [Hamiran_Price]
GO

/****** Object:  Table [dbo].[TM_PhoneBookEntry]    Script Date: 12/3/2026 12:03:33 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[TM_PhoneBookEntry](
	[PBE_Id] [nvarchar](450) NOT NULL,
	[PBE_FirstName] [nvarchar](100) NOT NULL,
	[PBE_LastName] [nvarchar](100) NOT NULL,
	[PBE_Unit] [nvarchar](150) NULL,
	[PBE_InternalPhone] [nvarchar](20) NOT NULL,
	[PBE_PhoneNumber] [nvarchar](30) NULL,
	[PBE_MobileNumber] [nvarchar](30) NULL,
	[PBE_Is_deleted] [bit] NOT NULL,
	[PBE_Version] [bigint] NOT NULL,
	[PBE_CreatedAt] [datetime2](7) NOT NULL,
	[PBE_CreatedByUserId_Fk] [nvarchar](450) NULL,
 CONSTRAINT [PK_TM_PhoneBookEntry] PRIMARY KEY CLUSTERED 
(
	[PBE_Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[TM_PhoneBookEntry] ADD  CONSTRAINT [DF_PBE_Is_deleted]  DEFAULT ((0)) FOR [PBE_Is_deleted]
GO

ALTER TABLE [dbo].[TM_PhoneBookEntry] ADD  CONSTRAINT [DF_PBE_Version]  DEFAULT ((1)) FOR [PBE_Version]
GO

ALTER TABLE [dbo].[TM_PhoneBookEntry] ADD  CONSTRAINT [DF_PBE_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [PBE_CreatedAt]
GO

ALTER TABLE [dbo].[TM_PhoneBookEntry]  WITH CHECK ADD  CONSTRAINT [FK_PBE_CreatedByUser] FOREIGN KEY([PBE_CreatedByUserId_Fk])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO

ALTER TABLE [dbo].[TM_PhoneBookEntry] CHECK CONSTRAINT [FK_PBE_CreatedByUser]
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'شناسه یکتای سطر دفترچه؛ برای کاربران قدیمی همان شناسه AspNetUsers است' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_Id'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'نام شخص' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_FirstName'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'نام خانوادگی شخص' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_LastName'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'واحد سازمانی؛ برای کاربران قدیمی از UserOffice خوانده می‌شود' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_Unit'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'شماره داخلی، به صورت متن برای حفظ صفر ابتدا' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_InternalPhone'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'تلفن تماس' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_PhoneNumber'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'شماره همراه' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_MobileNumber'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'حذف منطقی؛ مقدار یک یعنی نمایش داده نشود' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_Is_deleted'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'نسخه رکورد برای جلوگیری از ویرایش همزمان' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_Version'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'تاریخ و ساعت ثبت رکورد به وقت UTC' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_CreatedAt'
GO

EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'شناسه کاربر ثبت‌کننده؛ به دلیل حذف ورود، در ثبت ناشناس تهی است' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'TM_PhoneBookEntry', @level2type=N'COLUMN',@level2name=N'PBE_CreatedByUserId_Fk'
GO


