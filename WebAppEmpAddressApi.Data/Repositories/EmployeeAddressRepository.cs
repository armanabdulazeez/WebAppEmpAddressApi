using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WebAppEmpAddressApi.Data.Entities;
using WebAppEmpAddressApi.Domain.Models;
using WebAppEmpAddressApi.Domain.Repositories;

namespace WebAppEmpAddressApi.Data.Repositories
{
    public class EmployeeAddressRepository:IEmployeeAddressRepository
    {
        private readonly string _connectionString;

        public EmployeeAddressRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private async Task<int> ExecuteNonQueryAsync(string sql,params SqlParameter[] parameters)
        {
            using var con=new SqlConnection(_connectionString);
            await con.OpenAsync();
            using var cmd=new SqlCommand(sql, con);
            cmd.Parameters.AddRange(parameters);
            return await cmd.ExecuteNonQueryAsync();
        }

        private async Task<List<EmployeesAddressModel>> ExecuteReaderAsync(string sql,params SqlParameter[] parameters)
        {
            var list=new List<EmployeesAddressModel>();
            using var con = new SqlConnection(_connectionString);
            await con.OpenAsync();
            using var cmd=new SqlCommand(sql, con);
            cmd.Parameters.AddRange(parameters);

            using var reader=await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(MapReaderToModel(reader));
            }
            return list;
        }

        public async Task<object?> ExecuteScalarAsync(string sql,params SqlParameter[] parameters)
        {
            using var con = new SqlConnection(_connectionString);
            await con.OpenAsync();

            using var cmd=new SqlCommand(sql, con);
            cmd.Parameters.AddRange(parameters);

            return await cmd.ExecuteScalarAsync();
        }

        private EmployeesAddressModel MapReaderToModel(SqlDataReader reader)
        {
            return new EmployeesAddressModel
            {
                Id = reader.GetInt32(0),
                HouseNo = reader["HouseNo"]?.ToString(),
                HouseName = reader["HouseName"] == DBNull.Value ? null : reader["HouseName"].ToString(),
                Place = reader["Place"]?.ToString(),
                City = reader["City"]?.ToString(),
                State = reader["State"]?.ToString(),
                EmployeeId = (int)reader["EmployeeId"],
                CreatedBy = (int)reader["CreatedBy"],
                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                UpdatedBy = reader["UpdatedBy"] == DBNull.Value ? null : (int)reader["UpdatedBy"],
                UpdatedDate = reader["UpdatedDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedDate"])
            };
        }

        public async Task<List<EmployeesAddressModel>> GetAllAsync()
        {
            return await ExecuteReaderAsync("SELECT * FROM EmployeesAddress");
        }


        //public async Task<List<EmployeesAddressModel>> GetAllAsync()
        //{
        //    var list = new List<EmployeesAddressModel>();
        //    using (SqlConnection con = new SqlConnection(_connectionString))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("SELECT * FROM EmployeesAddress", con))
        //        {
        //            await con.OpenAsync();

        //            using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
        //            {
        //                while (await reader.ReadAsync())
        //                {
        //                    list.Add(new EmployeesAddressModel
        //                    {
        //                        Id = reader.GetInt32(0),
        //                        HouseNo = reader["HouseNo"]?.ToString(),
        //                        HouseName = reader["HouseName"] == DBNull.Value ? null : reader["HouseName"].ToString(),
        //                        Place = reader["Place"]?.ToString(),
        //                        City = reader["City"]?.ToString(),
        //                        State = reader["State"]?.ToString(),
        //                        EmployeeId = (int)reader["EmployeeId"],
        //                        CreatedBy = (int)reader["CreatedBy"],
        //                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
        //                        UpdatedBy = reader["UpdatedBy"] == DBNull.Value ? null : (int)reader["UpdatedBy"],
        //                        UpdatedDate = reader["UpdatedDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedDate"]),
        //                    });
        //                }
        //            }
        //        }
        //    }
        //    return list;
        //}

        public async Task<EmployeesAddressModel> GetByIdAsync(int id)
        {
            var result=await ExecuteReaderAsync("SELECT * FROM EmployeesAddress WHERE Id= @Id", new SqlParameter("@Id", id));
            return result.FirstOrDefault();
        }

        //public async Task<EmployeesAddressModel> GetByIdAsync(int id)
        //{
        //    EmployeesAddressModel address = null;
        //    using (SqlConnection con = new SqlConnection(_connectionString))
        //    {
        //        using (SqlCommand cmd = new SqlCommand("SELECT * FROM EmployeesAddress WHERE Id= @Id", con))
        //        {
        //            cmd.Parameters.AddWithValue("@Id", id);
        //            await con.OpenAsync();
        //            using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
        //            {
        //                if (await reader.ReadAsync())
        //                {
        //                    address = new EmployeesAddressModel
        //                    {
        //                        Id = (int)reader["Id"],
        //                        HouseNo = reader["HouseNo"]?.ToString(),
        //                        HouseName = reader["HouseName"] == DBNull.Value ? null : reader["HouseName"].ToString(),
        //                        Place = reader["Place"]?.ToString(),
        //                        City = reader["City"]?.ToString(),
        //                        State = reader["State"]?.ToString(),
        //                        EmployeeId = (int)reader["EmployeeId"],
        //                        CreatedBy = (int)reader["CreatedBy"],
        //                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
        //                        UpdatedBy = reader["UpdatedBy"] == DBNull.Value ? null : (int)reader["UpdatedBy"],
        //                        UpdatedDate = reader["UpdatedDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedDate"])
        //                    };
        //                }
        //            }
        //        }
        //    }
        //    return address;
        //}

        public async Task<EmployeesAddressModel> AddAsync(EmployeesAddressModel model)
        {
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("AddEmployeesAddress", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@HouseNo", model.HouseNo);
            cmd.Parameters.AddWithValue("@HouseName", (object?)model.HouseName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Place", model.Place);
            cmd.Parameters.AddWithValue("@City", model.City);
            cmd.Parameters.AddWithValue("@State", model.State);
            cmd.Parameters.AddWithValue("@EmployeeId", model.EmployeeId);
            cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy);
            cmd.Parameters.AddWithValue("@CreatedDate", model.CreatedDate);

            await con.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapReaderToModel(reader);
            }
            throw new Exception("Insert failed");
        }

        public async Task<bool> UpdateAsync(EmployeesAddressModel model)
        {
            using(SqlConnection con=new SqlConnection(_connectionString))
            {
                await con.OpenAsync();
                string sql = @"
                    UPDATE EmployeesAddress
                    SET 
                        HouseNo = @HouseNo,
                        HouseName = @HouseName,
                        Place = @Place,
                        City = @City,
                        State = @State,
                        EmployeeId = @EmployeeId,
                        UpdatedBy = @UpdatedBy,
                        UpdatedDate = @UpdatedDate
                    WHERE Id = @Id";
                using (SqlCommand cmd=new SqlCommand(sql,con))
                {
                    cmd.Parameters.AddWithValue("@Id", model.Id);
                    cmd.Parameters.AddWithValue("@HouseNo", model.HouseNo);
                    cmd.Parameters.AddWithValue("@HouseName", model.HouseName);
                    cmd.Parameters.AddWithValue("@Place", model.Place);
                    cmd.Parameters.AddWithValue("@City", model.City);
                    cmd.Parameters.AddWithValue("@State", model.State);
                    cmd.Parameters.AddWithValue("@EmployeeId", model.EmployeeId);
                    cmd.Parameters.AddWithValue("@UpdatedBy", model.UpdatedBy);
                    cmd.Parameters.AddWithValue("@UpdatedDate", model.UpdatedDate);

                    int rowsAffected = await cmd.ExecuteNonQueryAsync();

                    return rowsAffected > 0;
                }
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (SqlConnection  con=new SqlConnection(_connectionString))
            {
                await con.OpenAsync();
                using(SqlCommand cmd=new SqlCommand(@"DELETE FROM EmployeesAddress WHERE Id = @Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    int affectedRows= await cmd.ExecuteNonQueryAsync();
                    return affectedRows > 0;
                }
            }
        }

        public async Task<List<EmployeesAddressModel>> GetAddressByEmpId(int id)
        {
            var list = new List<EmployeesAddressModel>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM EmployeesAddress WHERE EmployeeId=@EmployeeId", con))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", id);
                    await con.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            list.Add(new EmployeesAddressModel
                            {
                                Id = (int)reader["Id"],
                                HouseNo = reader["HouseNo"]?.ToString(),
                                HouseName = reader["HouseName"] == DBNull.Value ? null : reader["HouseName"].ToString(),
                                Place = reader["Place"]?.ToString(),
                                City = reader["City"]?.ToString(),
                                State = reader["State"]?.ToString(),
                                EmployeeId = (int)reader["EmployeeId"],
                                CreatedBy = (int)reader["CreatedBy"],
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                                UpdatedBy = reader["UpdatedBy"] == DBNull.Value ? null : (int)reader["UpdatedBy"],
                                UpdatedDate = reader["UpdatedDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedDate"]),
                            });
                        }
                    }
                }
            }
            return list;
        }

        
    }
}
