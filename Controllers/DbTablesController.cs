using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AugAI.Data;

namespace AugAI.Controllers
{
    [ApiController]
    [Route("api/database")]
    public class DatabaseController : ControllerBase
    {
        private readonly AugAIDbContext  _context;

        public DatabaseController(AugAIDbContext context)
        {
            _context = context;
        }

        // ✅ Get all table names from DbContext
        [HttpGet("tables")]
        public IActionResult GetTables()
        {
            var tables = _context.Model.GetEntityTypes()
                .Select(t => new { name = t.GetTableName() })
                .Distinct()
                .ToList();

            return Ok(tables);
        }

        // ✅ Get top 50 rows from a specific table
        [HttpGet("tables/{tableName}")]
        public async Task<IActionResult> GetTableData(string tableName)
        {
            try
            {
                using var conn = _context.Database.GetDbConnection();
                await conn.OpenAsync();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"SELECT TOP 50 * FROM [{tableName}]"; // ⚠️ be careful with SQL injection
                using var reader = await cmd.ExecuteReaderAsync();

                var result = new List<Dictionary<string, object>>();
                while (await reader.ReadAsync())
                {
                    var row = new Dictionary<string, object>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    }
                    result.Add(row);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error fetching data", error = ex.Message });
            }
        }
    }
}

