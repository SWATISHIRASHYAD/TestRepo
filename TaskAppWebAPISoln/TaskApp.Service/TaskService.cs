using System;
using System.Collections.Generic;
using System.Text;
using TaskApp.DAL;
using TaskApp.Model;
namespace TaskApp.Service
{
    public class TaskService
    {
        public readonly TaskApplicationContext instanceTaskApplicationContext;
        public TaskService(TaskApplicationContext _context)
        {
            instanceTaskApplicationContext = _context;
        }
        public List<TaskModel> GetTasksInPage(int pageIndex,int PageSize)
        {
            var tasks = new List<TaskModel>();
            tasks= instanceTaskApplicationContext.Tasks.Skip(pageIndex).Take(PageSize).ToList();
            return tasks;
        }
    }
}
