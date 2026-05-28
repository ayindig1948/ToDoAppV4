using AutoMapper;
using Dataibrary.Models;

namespace TodoApi.Models
{
    public class WorkerProfile :Profile
    {
        public WorkerProfile()
        {
            CreateMap<Worker, WorkerDto>();
             CreateMap<TasksModel, TasksModelDto>();
        }
    }
}
