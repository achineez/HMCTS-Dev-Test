using System.Data;
using Dapper;
using HmctsTaskManager.DAL.Enum;
using HmctsTaskManager.DAL.Interfaces;
using HmctsTaskManager.DAL.Models;
using Microsoft.Data.SqlClient;

namespace HmctsTaskManager.DAL.Repositories
{
    public class DapperTaskRepository : ITaskRepository
    {
        private readonly Func<IDbConnection> _connectionFactory;

        public DapperTaskRepository(Func<IDbConnection> connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<TaskEntity> CreateTaskAsync(TaskEntity task)
        {
            using var conn = _connectionFactory();
            var parameters = new DynamicParameters();
            parameters.Add("@Title", task.Title, DbType.String, size: 200);
            parameters.Add("@Description", task.Description, DbType.String, size: 1000);
            parameters.Add("@Status", (int)task.Status, DbType.Int32);
            parameters.Add("@DueDateTime", task.DueDateTime, DbType.DateTime2);
            parameters.Add("@Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("dbo.InsertTask", parameters, commandType: CommandType.StoredProcedure);
            task.Id = parameters.Get<int>("@Id");
            var now = DateTime.UtcNow;
            task.CreatedAt = now;
            task.UpdatedAt = now;
            return task;
        }

        public async Task<TaskEntity?> GetTaskByIdAsync(int id)
        {
            using var conn = _connectionFactory();
            var task = await conn.QueryFirstOrDefaultAsync<TaskEntity>(
                "dbo.GetTaskById",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
            return task;
        }

        public async Task<IEnumerable<TaskEntity>> GetAllTasksAsync()
        {
            using var conn = _connectionFactory();
            var tasks = await conn.QueryAsync<TaskEntity>(
                "dbo.GetAllTasks",
                commandType: CommandType.StoredProcedure);
            return tasks;
        }

        public async Task<TaskEntity?> UpdateTaskStatusAsync(int id, TaskState status)
        {
            using var conn = _connectionFactory();
            var task = await conn.QueryFirstOrDefaultAsync<TaskEntity>(
                "dbo.UpdateTask",
                new { Id = id, Status = (int)status },
                commandType: CommandType.StoredProcedure);
            return task;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            using var conn = _connectionFactory();
            var rows = await conn.ExecuteAsync(
                "dbo.DeleteTask",
                new { Id = id },
                commandType: CommandType.StoredProcedure);
            return rows > 0;
        }

        public async Task<bool> TaskExistsAsync(int id)
        {
            using var conn = _connectionFactory();
            var exists = await conn.ExecuteScalarAsync<int>(
                "dbo.IsTaskExist",
                new { Id = id });
            return exists == 1;
        }
    }
}
