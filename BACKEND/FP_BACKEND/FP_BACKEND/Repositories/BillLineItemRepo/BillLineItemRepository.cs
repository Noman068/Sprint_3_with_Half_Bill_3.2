using FP_BACKEND.DBhelper.Connection;
using FP_BACKEND.Models.DTOs;
using FP_BACKEND.Models.Domain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FP_BACKEND.Repositories.BillLineItemRepo
{
    public class BillLineItemRepository : IBillLineItemRepository
    {
        private readonly ISqlConnectionFactory _factory;

        public BillLineItemRepository(ISqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<CreateBillLineItemResponse> CreateBillLineItemAsync(CreateBillLineItemRequest request)
        {
            var response = new CreateBillLineItemResponse();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_AddBillLineItem", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@BillId", request.BillId);
                cmd.Parameters.AddWithValue("@Description", request.Description);
                cmd.Parameters.AddWithValue("@Quantity", request.Quantity);
                cmd.Parameters.AddWithValue("@UnitPrice", request.UnitPrice);

                var outputParam = new SqlParameter("@NewLineItemId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                response.LineItemId = (int)outputParam.Value;
                response.Success = true;
                response.Message = "Bill line item created successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error creating line item: {ex.Message}";
            }
            return response;
        }

        public async Task<IEnumerable<BillLineItem>> GetBillLineItemsByBillIdAsync(int billId)
        {
            var items = new List<BillLineItem>();
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_GetBillLineItemsByBillId", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@BillId", billId);
                await conn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    items.Add(new BillLineItem
                    {
                        LineItemId = reader.GetInt32(0),
                        BillId = reader.GetInt32(1),
                        Description = reader.GetString(2),
                        Quantity = reader.GetInt32(3),
                        UnitPrice = reader.GetDecimal(4),
                        Total = reader.GetDecimal(5)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching bill line items: {ex.Message}");
            }
            return items;
        }


        public async Task<UpdateBillLineItemResponse> UpdateBillLineItemAsync(UpdateBillLineItemRequest req)
        {
           
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_UpdateBillLineItem", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@LineItemId", req.LineItemId);
                cmd.Parameters.AddWithValue("@Description", (object?)req.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Quantity", (object?)req.Quantity ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UnitPrice", (object?)req.UnitPrice ?? DBNull.Value);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new UpdateBillLineItemResponse
                    {
                        LineItemId = reader.GetInt32(0),
                        BillId = reader.GetInt32(1),
                        Description = reader.GetString(2),
                        Quantity = reader.GetInt32(3),
                        UnitPrice = reader.GetDecimal(4),
                        Total = reader.GetDecimal(5),
                        Success = true,
                        Message = "Line item updated successfully."
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating line item: {ex.Message}");
            }
            return null;
        }

        public async Task<bool> DeleteBillLineItemAsync(int lineItemId)
        {
            try
            {
                using var conn = _factory.CreateConnection();
                using var cmd = new SqlCommand("sp_DeleteBillLineItem", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@LineItemId", lineItemId);

                await conn.OpenAsync();
                int rowsAffected=(int)await cmd.ExecuteNonQueryAsync();
                return rowsAffected>0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting line item: {ex.Message}");
                return false;
            }
        }


    }
}
