using FP_BACKEND.DBhelper.Connection;
using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FP_BACKEND.Repositories.BillRepo
{
    public class BillRepository : IBillRepository
    {
        private readonly ISqlConnectionFactory _factory;

        public BillRepository(ISqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<CreateBillResponse> CreateBillAsync(CreateBillRequest request)
        {
            var response = new CreateBillResponse();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_GenerateBillFromVisit", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@VisitId", request.VisitId);

                var outputParam = new SqlParameter("@NewBillId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                response.BillId = (int)outputParam.Value;
                response.Success = true;
                response.Message = "Bill created successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error creating bill: {ex.Message}";
            }
            return response;
        }

        public async Task<FinalizeBillResponse> FinalizeBillAsync(FinalizeBillRequest request)
        {
            var response = new FinalizeBillResponse();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_FinalizeBill", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@BillId", request.BillId);
                await conn.OpenAsync();
                int rows = await cmd.ExecuteNonQueryAsync();

                response.Success = rows > 0;
                response.Message = rows > 0 ? "Bill finalized successfully." : "Bill not found.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error finalizing bill: {ex.Message}";
            }
            return response;
        }

        public async Task<GetBillResponse?> GetBillByVisitIdAsync(int visitId)
        {
            GetBillResponse? bill = null;
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_GetBillByVisit", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@VisitId", visitId);
                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    bill = new GetBillResponse
                    {
                        BillId = reader.GetInt32(0),
                        VisitId = reader.GetInt32(1),
                        IsFinalized = reader.GetBoolean(2),
                        TotalAmount = reader.GetDecimal(3)
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching bill: {ex.Message}");
            }
            return bill;
        }

        public async Task<IEnumerable<Bill>> GetAllBillsAsync()
        {
            var bills = new List<Bill>();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_GetAllBills", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    bills.Add(new Bill
                    {
                        BillId = reader.GetInt32(0),
                        VisitId = reader.GetInt32(1),
                        IsFinalized = reader.GetBoolean(2),
                        TotalAmount = reader.GetDecimal(3)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching bills: {ex.Message}");
            }
            return bills;
        }


        public async Task<UpdateBillResponse> UpdateBillAsync(UpdateBillRequest req)
        {
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_UpdateBill", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@BillId", req.BillId);
                cmd.Parameters.AddWithValue("@IsFinalized", (object?)req.IsFinalized ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TotalAmount", (object?)req.TotalAmount ?? DBNull.Value);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new UpdateBillResponse
                    {
                        BillId = reader.GetInt32(0),
                        VisitId = reader.GetInt32(1),
                        IsFinalized = reader.GetBoolean(2),
                        TotalAmount = reader.GetDecimal(3),
                        Success = true,
                        Message = "Bill updated successfully."
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating bill: {ex.Message}");
            }
            return null;
        }

        public async Task<bool> DeleteBillAsync(int billId)
        {
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_DeleteBill", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@BillId", billId);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting bill: {ex.Message}");
                return false;
            }
        }

    }
}
