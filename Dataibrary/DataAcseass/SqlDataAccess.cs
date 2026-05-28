using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;
using Dapper;
using Dataibrary.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Dataibrary.DataAcseass;

public class SqlDataAccess : ISqlDataAccess
{
    // Store injected configuration dependency
    private readonly IConfig _dapconfig;
    private readonly IConfiguration _configuration;
    private string cs;

    // Fixed constructor: use the known type IConfig and provide a parameter name.
    // Assign to the private field and perform a null check.
    public SqlDataAccess(IConfig config, IConfiguration configuration)
    {
        _dapconfig = config ?? throw new ArgumentNullException(nameof(config));
        _configuration = configuration;
        cs = _configuration.GetConnectionString("SqlDb");
    }
    public async Task<List<TasksModel>> GetTasks(string firstName, string lastName)
    {
        int id = await GetWorkerId(firstName, lastName);
        var tasks = await _dapconfig.LoadData<TasksModel, dynamic>("sP_GetAllTasks", new { Id = id }, cs);
        return tasks;


    }



    public async Task<List<Worker>> GetWorkersWithTasks()
    {
        using var connection = new SqlConnection(cs);
        var AlQ = await connection.QueryMultipleAsync("dbo.sP_GetAllTaksAndNams", commandType: CommandType.StoredProcedure);
        var otput = await AlQ.ReadAsync<Worker>();
        var tasks = await AlQ.ReadAsync<TasksModel>();
        var taskByWorker = tasks.GroupBy(t => t.WorkerId).ToDictionary(g => g.Key, g => g.ToList());
        foreach (var w in otput)
        {
            if (taskByWorker.TryGetValue(w.Id, out var tasksList))
            {
                w.Tasks = tasksList;
            }
        }
        return otput.ToList();




    }
    public async Task<List<TasksModel>> GetActiveTasksById(string firstName, string lastName)
    {
        var id = await GetWorkerId(firstName, lastName);
        var tasks = await _dapconfig.LoadData<TasksModel, dynamic>("dbo.sP_GetActiveTasks", new { WorkerId = id }, cs);
        return tasks;
    }
    public async Task MarkComplete(string task)
    {
        await _dapconfig.SaveData("dbo.sP_MarkComplete", new { task}, cs);
        return;
    }
    public async Task DeleteCompletedTasks()
    {
        await _dapconfig.SaveData("dbo.sP_DeleteCompleted", new { }, cs);
        return;
    }
    public async Task<TasksModel> AddTask(string firstName, string lastName, string task)
    {
        var id = await GetWorkerId(firstName, lastName);
        if (id == 0)
        {
            throw new Exception("worker not found");

        }
        var rows = await _dapconfig.LoadData<TasksModel, dynamic>("dbo.sP_CreateTask", new { WorkerId = id, task }, cs);
        var output = rows.FirstOrDefault();
        return output!;
    }
    public async Task CreateWorker(string firstName, string lastName)
    {
        await _dapconfig.SaveData("dbo.sP_CreateUser", new { firstName, lastName }, cs);
        return;
    }
    private async Task<int> GetWorkerId(string firstName, string lastName)
    {
        var workerIds = await _dapconfig.LoadData<int, dynamic>("sP_GetId", new { FirstName = firstName, LastName = lastName }, cs);
        if (workerIds == null || workerIds.Count == 0)
            return 0;
        var id = workerIds.First();
        return id;
    }
}