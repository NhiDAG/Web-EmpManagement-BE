using EmployeeManagement.Configuration;
using Microsoft.AspNetCore.SignalR;
using StackExchange.Redis;
using System.Text.Json;

namespace EmployeeManagement.Services.Caching
{
    public class RedisStreamService : BackgroundService
    {
        private readonly IHubContext<RealTimeHub> _hubContext;
        private readonly ConnectionMultiplexer _redis;
        private readonly IDatabase _db;
        private const string StreamKey = "redisStream";
        private const string ConsumerGroup = "empGroup";
        private const string ConsumerName = "emp";

        private static List<EmployeeData> ActiveEmployees = new List<EmployeeData>();
        private static List<EmployeeData> InactiveEmployees = new List<EmployeeData>();

        public RedisStreamService(IHubContext<RealTimeHub> hubContext)
        {
            _hubContext = hubContext;
            _redis = ConnectionMultiplexer.Connect("localhost:6379");
            _db = _redis.GetDatabase();

            try
            {
                _db.StreamCreateConsumerGroup(StreamKey, ConsumerGroup, "0-0", true);
            }
            catch (RedisServerException ex) when (ex.Message.Contains("BUSYGROUP"))
            {
                Console.WriteLine("Consumer Group already exists. Continuing...");
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var entries = _db.StreamReadGroup(StreamKey, ConsumerGroup, ConsumerName, ">", count: 10);

                foreach (var entry in entries)
                {
                    var data = entry.Values[0].Value;
                    try
                    {
                        var employeeCheckIn = JsonSerializer.Deserialize<EmployeeData>(data);
                        if (employeeCheckIn != null)
                        {
                            ActiveEmployees.RemoveAll(e => (DateTime.UtcNow - e.timestamp).TotalMinutes > 30);
                            InactiveEmployees.RemoveAll(e => (DateTime.UtcNow - e.timestamp).TotalMinutes > 30);

                            if (employeeCheckIn.status == "active")
                            {
                                if (!ActiveEmployees.Any(e => e.employeeId == employeeCheckIn.employeeId))
                                {
                                    ActiveEmployees.Add(employeeCheckIn);
                                }
                            }
                            else 
                            {
                                if (!InactiveEmployees.Any(e => e.employeeId == employeeCheckIn.employeeId))
                                {
                                    InactiveEmployees.Add(employeeCheckIn);
                                }
                            }

                            var report = new
                            {
                                activeCount = ActiveEmployees.Count,
                                inactiveCount = InactiveEmployees.Count
                            };

                            await _hubContext.Clients.Group("Active").SendAsync("ReceiveMessage", report);
                            await _hubContext.Clients.Group("Inactive").SendAsync("ReceiveMessage", report);

                            Console.WriteLine($"[LOG] Active: {ActiveEmployees.Count}, Inactive: {InactiveEmployees.Count}");
                        }

                        _db.StreamAcknowledge(StreamKey, ConsumerGroup, entry.Id);
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"JSON Error: {ex.Message}");
                    }
                }

                await Task.Delay(1000, stoppingToken);
            }
        }
    }

    public class EmployeeData
    {
        public int employeeId { get; set; }
        public string name { get; set; }
        public DateTime timestamp { get; set; }
        public string status { get; set; }
    }
}
