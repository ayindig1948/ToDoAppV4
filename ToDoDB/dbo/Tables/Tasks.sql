CREATE TABLE [dbo].[Tasks] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [WorkerId]    INT            NOT NULL,
    [Task]        NVARCHAR (200) NOT NULL,
    [IsActive]    BIT            CONSTRAINT [DF_Tasks_IsActive] DEFAULT ((1)) NOT NULL,
    [IsCompleted] BIT            CONSTRAINT [DF_Tasks_IsCompleted] DEFAULT ((0)) NOT NULL
);

