using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Dataibrary.DataAcseass;
using Dataibrary.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TodoApi.Models;

namespace TodoApi.services;

    public static class DataEndPoints
    {
    public static void MapDataEndPoints(this WebApplication app)
    {
        app.MapGet("/api/workers", async ([FromServices] ISqlDataAccess db, [FromServices] IMapper mapper) =>
        {
            var result = await db.GetWorkersWithTasks();
            var resultDto = mapper.Map<List<WorkerDto>>(result);
            return Results.Ok(resultDto);
        }).CacheOutput("TaskPolicy");
        app.MapGet("/api/tasks", async ([FromBody] WorkerLog log, [FromServices] ISqlDataAccess db, [FromServices] IMapper mapper) =>
        {
            var result = await db.GetTasks(log.FirstName, log.LastName);
            var resultDto = mapper.Map<List<TasksModelDto>>(result);
            return Results.Ok(resultDto);
        }).CacheOutput("TaskPolicy");
        app.MapGet("/api/Active/asks", async ([FromBody] WorkerLog log, [FromServices] ISqlDataAccess db, [FromServices] IMapper mapper) =>
        {
            var result = await db.GetActiveTasksById(log.FirstName, log.LastName);
            var resultDto = mapper.Map<List<TasksModelDto>>(result);
            return Results.Ok(resultDto);
        }).CacheOutput("TaskPolicy");
        app.MapPost("/api/tasks", async ([FromServices] ISqlDataAccess db, [FromServices] IMapper mapper, IOutputCacheStore cash, [FromBody] TaskRequest request) =>
        {
            var result = await db.AddTask(request.FirstName, request.LastName, request.Task);
            await cash.EvictByTagAsync("tasks",default);
            var resultDto = mapper.Map<TasksModelDto>(result);
            return Results.Ok(resultDto);
        });

        app.MapDelete("/api/tasks/completed", async (ISqlDataAccess db) =>
        {
            await db.DeleteCompletedTasks();
            return Results.Ok();
        });

        app.MapPut("/api/tasks/complete", async ([FromBody] string task, ISqlDataAccess db) =>
            {

                await db.MarkComplete(task);
                return Results.Ok();
            });
        app.MapPost("/api/workers", async ([FromServices] ISqlDataAccess db, [FromBody] WorkerLog log) =>
        {
            await db.CreateWorker(log.FirstName, log.LastName);
           
            return Results.Ok();
        });
    }
    
    
       public record TaskRequest([Required,MaxLength (50)]string FirstName, string LastName,[MaxLength(100 ,ErrorMessage ="to many chars")] string Task);
        internal record WorkerLog(string FirstName, string LastName);
    }

