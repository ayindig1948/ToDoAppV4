-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[sP_CreateUser]
	-- Add the parameters for the stored procedure here
	@firstName nvarchar(50),
	@lastName nvarchar(50)
AS

if not exists (select 1 from dbo.Worker where FirstName = @firstName and LastName = @lastName)	
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	insert into dbo.Worker (FirstName,LastName) values(@firstName,@lastName)
END