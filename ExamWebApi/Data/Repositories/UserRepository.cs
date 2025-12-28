using ExamWebApi.Domain.Models;
using ExamWebApi.Domain.Repositories;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ExamWebApi.Data.Repositories;

public class UserRepository(IConfiguration configuration) : IUserRepository
{
    private string _connectionString = configuration.GetSection("ConnectionStrings")["BarbatosConnection"]!;

    /// <summary>
    /// Create usuarios
    /// </summary>
    /// <param name="user"></param>
    /// <param name="name"></param>
    /// <param name="passwordHasher"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public async Task<Result<User>> CreateUser(string user, string name, string passwordHasher)
    {
        try
        {
            int newId = 0;
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand("dbo.UserCreate", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Email", user);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@PasswordHash", passwordHasher);

                SqlParameter outputIdParam = new SqlParameter("@NewId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputIdParam);

                try
                {
                    connection.Open();
                    await command.ExecuteNonQueryAsync();

                    if (outputIdParam.Value != DBNull.Value)
                    {
                        newId = (int)outputIdParam.Value;
                    }
                }
                catch (SqlException ex)
                {
                    return Result<User>.Failure(ex.Message);
                }

                return Result<User>.Success(new User
                {
                    Id = newId,
                    Email = user,
                    Name = name,
                });
            }
        }
        catch (Exception ex) 
        {
            return Result<User>.Failure(ex.Message);
        }
    }

    public async Task<Result<User>> GetUserAsync(string email)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand("dbo.UserGetByEmail", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Email", email);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("Id"));
                            string userEmail = reader.GetString(reader.GetOrdinal("Email"));
                            string name = reader.GetString(reader.GetOrdinal("Name"));
                            string passwordHash = reader.GetString(reader.GetOrdinal("PasswordHash"));
                            bool active = reader.GetBoolean(reader.GetOrdinal("Active"));

                            return Result<User>.Success(new User
                            {
                                Id = id,
                                Email = userEmail,
                                Name = name,
                                PasswordHash = passwordHash,
                                Active = active,
                            });
                        }
                        else
                        {
                            return Result<User>.Failure("User not found.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    return Result<User>.Failure(ex.Message);
                }
            }
        }
        catch (Exception ex)
        {
            return Result<User>.Failure(ex.Message);
        }
    }
}
