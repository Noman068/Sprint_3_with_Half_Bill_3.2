using FP_BACKEND.DBhelper.Connection;
using FP_BACKEND.Models.Domain;
using FP_BACKEND.Models.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FP_BACKEND.Repositories.ProviderRepo
{
    public class ProviderRepository : IProviderRepository
    {
        private readonly ISqlConnectionFactory _factory;

        public ProviderRepository(ISqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<CreateProviderResponse> CreateProviderAsync(CreateProviderRequest request)
        {
            var response = new CreateProviderResponse();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("STP_ADD_PROVIDER", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@FIRSTNAME", request.FirstName);
                cmd.Parameters.AddWithValue("@LASTNAME", request.LastName);
                cmd.Parameters.AddWithValue("@EMAIL", request.Email);
                cmd.Parameters.AddWithValue("@PHONE", request.Phone);
                cmd.Parameters.AddWithValue("@EmergencyPhone", request.EmergencyPhone);



                await conn.OpenAsync();
                int id= (int)await cmd.ExecuteScalarAsync();

                response.Success = id > 0;
                response.ProviderId = id;
                response.Message = id > 0 ? "Provider created successfully." : "Failed to create provider.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error creating provider: {ex.Message}";
            }

            return response;
        }

        public async Task<UpdateProviderResponse> UpdateProviderAsync(UpdateProviderRequest request)
        {
            var response = new UpdateProviderResponse();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("STP_UPDATE_PROVIDER", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@PROVIDERID", request.ProviderId);
                cmd.Parameters.AddWithValue("@FIRSTNAME", request.FirstName);
                cmd.Parameters.AddWithValue("@LASTNAME", request.LastName);
                cmd.Parameters.AddWithValue("@EMAIL", request.Email);
                cmd.Parameters.AddWithValue("@PHONE", request.Phone);
                cmd.Parameters.AddWithValue("@EMERGENCYPHONE", request.EmergencyPhone);

                await conn.OpenAsync();
                int rows = await cmd.ExecuteNonQueryAsync();

                response.Success = rows > 0;
                response.Message = rows > 0 ? "Provider updated successfully." : "Failed to update provider.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error updating provider: {ex.Message}";
            }

            return response;
        }


        public async Task<IEnumerable<Provider>> SearchProviderByNameAsync(string fullname)
        {
            var providers = new List<Provider>();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("STP_SEARCH_PROVIDER_BY_NAME", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@FULLNAME", fullname);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    providers.Add(new Provider
                    {
                        ProviderId = reader.GetInt32(0),
                        FullName = reader.GetString(1) + " " + reader.GetString(2),
                        Email = reader.GetString(3),
                        Phone = reader.GetString(4),
                        EmergencyPhone = reader.GetString(5),
                        StartTime = reader.GetTimeSpan(6),
                        EndTime = reader.GetTimeSpan(7),
                        BreakStart = reader.GetTimeSpan(8),
                        BreakEnd = reader.GetTimeSpan(9)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching patient: {ex.Message}");
            }
            return providers;
        }
        public async Task<DeleteProviderResponse> DeleteProviderAsync(DeleteProviderRequest request)
        {
            var response = new DeleteProviderResponse();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("STP_DELETE_PROVIDER", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@PROVIDERID", request.ProviderId);

                await conn.OpenAsync();
                int rows = await cmd.ExecuteNonQueryAsync();

                response.Success = rows > 0;
                response.Message = rows > 0 ? "Provider deleted successfully." : "Failed to delete provider.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error deleting provider: {ex.Message}";
            }

            return response;
        }

        public async Task<IEnumerable<ProviderDto>> GetAllProvidersAsync()
        {
            var providers = new List<ProviderDto>();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("STP_GET_PROVIDERS", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    providers.Add(new ProviderDto
                    {
                        ProviderId = reader.GetInt32(0),
                        FullName = reader.GetString(1) + " " + reader.GetString(2),
                        Email = reader.GetString(3),
                        Phone = reader.GetString(4),
                        EmergencyPhone = reader.GetString(5),
                        StartTime = reader.GetTimeSpan(6),
                        EndTime = reader.GetTimeSpan(7),
                        BreakStart = reader.GetTimeSpan(8),
                        BreakEnd = reader.GetTimeSpan(9)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching providers: {ex.Message}");
            }
            return providers;
        }

        public async Task<ProviderDto?> GetProviderByIdAsync(int providerId)
        {
            ProviderDto? provider = null;
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("STP_GET_PROVIDER_BY_ID", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@PROVIDERID", providerId);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    provider = new ProviderDto
                    {
                        ProviderId = reader.GetInt32(0),
                        FullName = reader.GetString(1) + " " + reader.GetString(2),
                        Email = reader.GetString(3),
                        Phone = reader.GetString(4),
                        EmergencyPhone = reader.GetString(5),
                        StartTime = reader.GetTimeSpan(6),
                        EndTime = reader.GetTimeSpan(7),
                        BreakStart = reader.GetTimeSpan(8),
                        BreakEnd = reader.GetTimeSpan(9)
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching provider by id: {ex.Message}");
            }
            return provider;
        }
    }
}
