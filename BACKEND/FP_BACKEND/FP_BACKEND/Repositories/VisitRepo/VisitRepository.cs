using FP_BACKEND.DBhelper.Connection;
using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FP_BACKEND.Repositories.VisitRepo
{
    public class VisitRepository : IVisitRepository
    {
        private readonly ISqlConnectionFactory _factory;

        public VisitRepository(ISqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<CreateVisitResponse> CreateVisitAsync(CreateVisitRequest request)
        {
            var response = new CreateVisitResponse();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_CreateVisit", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@AppointmentId", request.AppointmentId);
                cmd.Parameters.AddWithValue("@Notes", request.Notes ?? (object)DBNull.Value);

                await conn.OpenAsync();
                int newId = (int)await cmd.ExecuteNonQueryAsync();

                response.VisitId = newId;
                response.Success = true;
                response.Message = "Visit created successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error creating visit: {ex.Message}";
            }
            return response;
        }

        public async Task<UpdateVisitResponse> UpdateVisitAsync(UpdateVisitRequest request)
        {
            var response = new UpdateVisitResponse();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_UpdateVisit", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@VisitId", request.VisitId);
                cmd.Parameters.AddWithValue("@Notes", request.Notes ?? (object)DBNull.Value);

                await conn.OpenAsync();
                int rows = await cmd.ExecuteNonQueryAsync();

                response.Success = rows > 0;
                response.Message = rows > 0 ? "Visit updated successfully." : "Visit not found or finalized.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error updating visit: {ex.Message}";
            }
            return response;
        }

        public async Task<FinalizeVisitResponse> FinalizeVisitAsync(FinalizeVisitRequest request)
        {
            var response = new FinalizeVisitResponse();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_FinalizeVisit", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@VisitId", request.VisitId);

                await conn.OpenAsync();
                int rows = await cmd.ExecuteNonQueryAsync();

                response.Success = rows > 0;
                response.Message = rows > 0 ? "Visit finalized successfully." : "Visit not found.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error finalizing visit: {ex.Message}";
            }
            return response;
        }

        public async Task<GetVisitResponse?> GetVisitByAppointmentIdAsync(int appointmentId)
        {
            GetVisitResponse? visit = null;
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_GetVisitByAppointmentId", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    visit = new GetVisitResponse
                    {
                        VisitId = reader.GetInt32(0),
                        AppointmentId = reader.GetInt32(1),
                        Notes = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        IsFinalized = reader.GetBoolean(3)
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching visit: {ex.Message}");
            }
            return visit;
        }

        public async Task<IEnumerable<Visit>> GetAllVisitsAsync()
        {
            var visits = new List<Visit>();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_GetAllVisits", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    visits.Add(new Visit
                    {
                        VisitId = reader.GetInt32(0),
                        AppointmentId = reader.GetInt32(1),
                        Notes = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        IsFinalized = reader.GetBoolean(3)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching visits: {ex.Message}");
            }
            return visits;
        }
    }
}
