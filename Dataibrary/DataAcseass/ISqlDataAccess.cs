using Dataibrary.Models;

namespace Dataibrary.DataAcseass
{
    public interface ISqlDataAccess
    {
        Task<TasksModel> AddTask(string firstName, string lastName, string task);
        Task CreateWorker(string firstName, string lastName);
        Task DeleteCompletedTasks();
        Task<List<TasksModel>> GetActiveTasksById(string firstName, string lastName);
        Task<List<TasksModel>> GetTasks(string firstName, string lastName);
        Task<List<Worker>> GetWorkersWithTasks();
        Task MarkComplete(string task);
    }
}