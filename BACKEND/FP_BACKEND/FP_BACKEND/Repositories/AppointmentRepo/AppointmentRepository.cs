using FP_BACKEND.DBhelper.Connection;
using FP_BACKEND.Models.DTOs;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace FP_BACKEND.Repositories.AppointmentRepo
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly ISqlConnectionFactory _factory;

        public AppointmentRepository(ISqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<CreateAppointmentResponse> CreateAppointmentAsync(CreateAppointmentDto request)
        {
            var response = new CreateAppointmentResponse();

            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("STP_ManageAppointment", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@PatientId", request.PatientId);
                cmd.Parameters.AddWithValue("@ProviderId", request.ProviderId);
                cmd.Parameters.AddWithValue("@AppointmentDate", request.AppointmentDate);
                cmd.Parameters.AddWithValue("@StartTime", request.StartTime);
                cmd.Parameters.AddWithValue("@EndTime", request.EndTime);
                cmd.Parameters.AddWithValue("@Status", request.Status);

                await conn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var msg = reader.GetString(0);
                    response.Success = msg.StartsWith("Success");
                    response.Message = msg;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error creating appointment: {ex.Message}";
            }

            return response;
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync()
        {
            var appointments = new List<AppointmentDto>();

            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("GetAllAppointments", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    appointments.Add(new AppointmentDto
                    {
                        AppointmentId = reader.GetInt32(0),
                        AppointmentDate = reader.GetDateTime(1),
                        StartTime = reader.GetTimeSpan(2),
                        EndTime = reader.GetTimeSpan(3),
                        PatientName = reader.GetString(4),
                        ProviderName = reader.GetString(5),
                        Status = reader.GetString(6)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching appointments: {ex.Message}");
            }

            return appointments;
        }

        public async Task<UpdateAppointmentStatusResponse> UpdateAppointmentStatusAsync(UpdateAppointmentStatusDto req)
        {
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("STP_CHANGE_STATUS", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@AppointmentId", req.AppointmentId);
                cmd.Parameters.AddWithValue("@NewStatus", req.Status);
                await conn.OpenAsync();
                int rows = await cmd.ExecuteNonQueryAsync();
                if (rows > 0)
                {
                    return new UpdateAppointmentStatusResponse
                    {
                        Success = true,
                        Message = "Appointment status updated successfully."
                    };
                }
                else
                {
                    return new UpdateAppointmentStatusResponse
                    {
                        Success = false,
                        Message = "Appointment not found."
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating appointment status: {ex.Message}");
                return new UpdateAppointmentStatusResponse { 
                     
                    Success = false,
                    Message = $"Error updating appointment status: {ex.Message}"
                };
            }
        }


    }
}
