-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[sP_CreateTask] 
	-- Add the parameters for the stored procedure here
	@WorkerId int,
	@task nvarchar(200)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	insert into dbo.Tasks(WorkerId,Task)values(@WorkerId,@task)
	select * from dbo.Tasks where Id=SCOPE_IDENTITY()
END