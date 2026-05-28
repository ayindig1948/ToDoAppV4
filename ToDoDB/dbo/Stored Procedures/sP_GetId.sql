CREATE PROCEDURE [dbo].[sP_GetId]
@firstName NVARCHAR(50),	
@lastName NVARCHAR(50)
AS
	SELECT w.Id from dbo.Worker w where w.FirstName = @firstName and w.LastName = @lastName
RETURN 0