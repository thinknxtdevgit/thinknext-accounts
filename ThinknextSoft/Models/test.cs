//using Microsoft.AspNetCore.Http.HttpResults;
//using System.Collections.Generic;
//using System.Diagnostics.Metrics;
//using System.Runtime.Intrinsics.X86;

//namespace ThinknextSoft.Models
//{
//    public class test
//    {
//        USE[DBSmartCampusTHK]
//        GO

///****** Object:  Table [dbo].[UserMaster]    Script Date: 7/4/2025 6:03:53 PM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE[dbo].[UserMaster]
//        (

//    [UserName][bigint] NOT NULL,

//    [Password] [varchar] (100) NOT NULL,

//    [LoginType] [varchar] (100) NOT NULL,

//    [ApplicationType] [varchar] (100) NOT NULL,

//    [ApplicationName] [varchar] (100) NOT NULL,

//    [CollegeName] [varchar] (255) NOT NULL,

//    [RightsLevel] [varchar] (50) NULL,
//	[RememberPSW][varchar] (50) NULL,
//	[IsLoggedIn][bit] NULL,
//	[SessionId][nvarchar] (200) NULL
//) ON[PRIMARY]
//GO

//ALTER TABLE[dbo].[UserMaster] ADD DEFAULT((0)) FOR[IsLoggedIn]
//GO



//    }
////}
//USE [DBSmartCampusTHK]
//GO

///****** Object:  Table [dbo].[Teacher]    Script Date: 7/5/2025 11:12:37 AM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE [dbo].[Teacher](
//	[TeacherId] [int] IDENTITY(1,1) NOT NULL,
//	[TeacherName] [nvarchar](100) NOT NULL,
//PRIMARY KEY CLUSTERED 
//(
//	[TeacherId] ASC
//)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
//) ON [PRIMARY]
//GO


//USE [DBSmartCampusTHK]
//GO

///****** Object:  Table [dbo].[Subjects]    Script Date: 7/5/2025 11:12:15 AM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE [dbo].[Subjects](
//	[SubjectId] [int] IDENTITY(1,1) NOT NULL,
//	[SubjectName] [nvarchar](50) NOT NULL,
//	[ClassId] [int] NOT NULL,
//	[TeacherId] [int] NOT NULL,
//PRIMARY KEY CLUSTERED 
//(
//	[SubjectId] ASC
//)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
//) ON [PRIMARY]
//GO

//ALTER TABLE [dbo].[Subjects]  WITH CHECK ADD FOREIGN KEY([ClassId])
//REFERENCES [dbo].[Class] ([ClassId])
//GO

//ALTER TABLE [dbo].[Subjects]  WITH CHECK ADD FOREIGN KEY([TeacherId])
//REFERENCES [dbo].[Teacher] ([TeacherId])
//GO


//USE [DBSmartCampusTHK]
//GO

///****** Object:  Table [dbo].[Class]    Script Date: 7/5/2025 11:11:41 AM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE [dbo].[Class](
//	[ClassId] [int] IDENTITY(1,1) NOT NULL,
//	[ClassName] [nvarchar](50) NOT NULL,
//PRIMARY KEY CLUSTERED 
//(
//	[ClassId] ASC
//)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
//) ON [PRIMARY]
//GO


//USE [DBSmartCampusTHK]
//GO

///****** Object:  Table [dbo].[Student]    Script Date: 7/5/2025 11:11:13 AM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE [dbo].[Student](
//	[StudentId] [int] IDENTITY(1,1) NOT NULL,
//	[RollNo] [nvarchar](20) NOT NULL,
//	[StudentName] [nvarchar](100) NOT NULL,
//	[ClassId] [int] NOT NULL,
//PRIMARY KEY CLUSTERED 
//(
//	[StudentId] ASC
//)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
//) ON [PRIMARY]
//GO

//ALTER TABLE [dbo].[Student]  WITH CHECK ADD FOREIGN KEY([ClassId])
//REFERENCES [dbo].[Class] ([ClassId])
//GO


//USE [DBSmartCampusTHK]
//GO

///****** Object:  Table [dbo].[Marks]    Script Date: 7/5/2025 11:59:24 AM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE [dbo].[Marks](
//	[MarkId] [int] IDENTITY(1,1) NOT NULL,
//	[StudentId] [int] NOT NULL,
//	[SubjectId] [int] NOT NULL,
//	[MarksObtained] [int] NOT NULL,
//PRIMARY KEY CLUSTERED 
//(
//	[MarkId] ASC
//)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
//) ON [PRIMARY]
//GO

//ALTER TABLE [dbo].[Marks]  WITH CHECK ADD FOREIGN KEY([StudentId])
//REFERENCES [dbo].[Student] ([StudentId])
//GO

//ALTER TABLE [dbo].[Marks]  WITH CHECK ADD FOREIGN KEY([StudentId])
//REFERENCES [dbo].[Student] ([StudentId])
//GO

//ALTER TABLE [dbo].[Marks]  WITH CHECK ADD FOREIGN KEY([SubjectId])
//REFERENCES [dbo].[Subjects] ([SubjectId])
//GO

//ALTER TABLE [dbo].[Marks]  WITH CHECK ADD  CONSTRAINT [FK_Marks_Subjects] FOREIGN KEY([SubjectId])
//REFERENCES [dbo].[Subjects] ([SubjectId])
//GO

//ALTER TABLE [dbo].[Marks] CHECK CONSTRAINT [FK_Marks_Subjects]
//GO


//USE [DBSmartCampusTHK]
//GO

///****** Object:  Table [dbo].[Teacher]    Script Date: 7/5/2025 11:12:37 AM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE [dbo].[Teacher](
//	[TeacherId] [int] IDENTITY(1,1) NOT NULL,
//	[TeacherName] [nvarchar](100) NOT NULL,
//PRIMARY KEY CLUSTERED 
//(
//	[TeacherId] ASC
//)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
//) ON [PRIMARY]
//GO


//USE [DBSmartCampusTHK]
//GO

///****** Object:  Table [dbo].[Subjects]    Script Date: 7/5/2025 11:12:15 AM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE [dbo].[Subjects](
//	[SubjectId] [int] IDENTITY(1,1) NOT NULL,
//	[SubjectName] [nvarchar](50) NOT NULL,
//	[ClassId] [int] NOT NULL,
//	[TeacherId] [int] NOT NULL,
//PRIMARY KEY CLUSTERED 
//(
//	[SubjectId] ASC
//)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
//) ON [PRIMARY]
//GO

//ALTER TABLE [dbo].[Subjects]  WITH CHECK ADD FOREIGN KEY([ClassId])
//REFERENCES [dbo].[Class] ([ClassId])
//GO

//ALTER TABLE [dbo].[Subjects]  WITH CHECK ADD FOREIGN KEY([TeacherId])
//REFERENCES [dbo].[Teacher] ([TeacherId])
//GO


//USE [DBSmartCampusTHK]
//GO

///****** Object:  Table [dbo].[Class]    Script Date: 7/5/2025 11:11:41 AM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE [dbo].[Class](
//	[ClassId] [int] IDENTITY(1,1) NOT NULL,
//	[ClassName] [nvarchar](50) NOT NULL,
//PRIMARY KEY CLUSTERED 
//(
//	[ClassId] ASC
//)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
//) ON [PRIMARY]
//GO


//USE [DBSmartCampusTHK]
//GO

///****** Object:  Table [dbo].[Student]    Script Date: 7/5/2025 11:11:13 AM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE [dbo].[Student](
//	[StudentId] [int] IDENTITY(1,1) NOT NULL,
//	[RollNo] [nvarchar](20) NOT NULL,
//	[StudentName] [nvarchar](100) NOT NULL,
//	[ClassId] [int] NOT NULL,
//PRIMARY KEY CLUSTERED 
//(
//	[StudentId] ASC
//)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
//) ON [PRIMARY]
//GO

//ALTER TABLE [dbo].[Student]  WITH CHECK ADD FOREIGN KEY([ClassId])
//REFERENCES [dbo].[Class] ([ClassId])
//GO


//USE [DBSmartCampusTHK]
//GO

///****** Object:  Table [dbo].[Marks]    Script Date: 7/5/2025 11:59:24 AM ******/
//SET ANSI_NULLS ON
//GO

//SET QUOTED_IDENTIFIER ON
//GO

//CREATE TABLE [dbo].[Marks](
//	[MarkId] [int] IDENTITY(1,1) NOT NULL,
//	[StudentId] [int] NOT NULL,
//	[SubjectId] [int] NOT NULL,
//	[MarksObtained] [int] NOT NULL,
//PRIMARY KEY CLUSTERED 
//(
//	[MarkId] ASC
//)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
//) ON [PRIMARY]
//GO

//ALTER TABLE [dbo].[Marks]  WITH CHECK ADD FOREIGN KEY([StudentId])
//REFERENCES [dbo].[Student] ([StudentId])
//GO

//ALTER TABLE [dbo].[Marks]  WITH CHECK ADD FOREIGN KEY([StudentId])
//REFERENCES [dbo].[Student] ([StudentId])
//GO

//ALTER TABLE [dbo].[Marks]  WITH CHECK ADD FOREIGN KEY([SubjectId])
//REFERENCES [dbo].[Subjects] ([SubjectId])
//GO

//ALTER TABLE [dbo].[Marks]  WITH CHECK ADD  CONSTRAINT [FK_Marks_Subjects] FOREIGN KEY([SubjectId])
//REFERENCES [dbo].[Subjects] ([SubjectId])
//GO

//ALTER TABLE [dbo].[Marks] CHECK CONSTRAINT [FK_Marks_Subjects]
//GO


