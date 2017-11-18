USE [heartlandvet_staging]
GO

/****** Object:  Table [dbo].[Vets]    Script Date: 02/19/2017 12:31:11 ******/
IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Vets]') AND type in (N'U'))
DROP TABLE [dbo].[Vets]
GO

USE [heartlandvet_staging]
GO

/****** Object:  Table [dbo].[Vets]    Script Date: 02/19/2017 12:31:14 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Vets](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[VeterinarianName] [nvarchar](100) NULL,
	[Phone] [nvarchar](50) NULL,
	[Fax] [nvarchar](50) NULL,
	[CustomerID] [int] NOT NULL,
	[ContactType] [nvarchar](100) NULL
 CONSTRAINT [PK_Vets] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

