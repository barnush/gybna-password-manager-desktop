using System.Collections.Generic;
using System.Threading.Tasks;
using Npgsql;

namespace gybna_password_manager_desktop
{
    public class ActivityLogReader
    {
        private const string selectPart =
            "SELECT activity_logs.id, activity_logs.user_id, users.name, users.email, " +
            "activity_logs.event, activity_logs.ip_address, activity_logs.user_agent, activity_logs.created_at " +
            "FROM activity_logs LEFT JOIN users ON users.id = activity_logs.user_id ";

        private readonly string connectionString;

        public ActivityLogReader(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public async Task<List<ActivityLog>> LoadLatestAsync(int count)
        {
            string sql = selectPart + "ORDER BY activity_logs.id DESC LIMIT @count";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("count", count);
                    return await ReadLogsAsync(command);
                }
            }
        }

        public async Task<List<ActivityLog>> LoadNewerThanAsync(long lastId)
        {
            string sql = selectPart + "WHERE activity_logs.id > @lastId ORDER BY activity_logs.id ASC";

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("lastId", lastId);
                    return await ReadLogsAsync(command);
                }
            }
        }

        private async Task<List<ActivityLog>> ReadLogsAsync(NpgsqlCommand command)
        {
            List<ActivityLog> logs = new List<ActivityLog>();

            using (NpgsqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    ActivityLog log = new ActivityLog();
                    log.Id = reader.GetInt64(0);
                    log.UserId = reader.IsDBNull(1) ? (long?)null : reader.GetInt64(1);
                    log.UserName = reader.IsDBNull(2) ? null : reader.GetString(2);
                    log.UserEmail = reader.IsDBNull(3) ? null : reader.GetString(3);
                    log.Event = reader.GetString(4);
                    log.IpAddress = reader.GetString(5);
                    log.UserAgent = reader.GetString(6);
                    log.CreatedAt = reader.GetDateTime(7);
                    logs.Add(log);
                }
            }

            return logs;
        }
    }
}
