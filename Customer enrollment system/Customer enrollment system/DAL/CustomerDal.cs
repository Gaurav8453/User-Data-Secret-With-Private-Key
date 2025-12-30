using Customer_enrollment_system.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace Customer_enrollment_system.DAL
{
    public class CustomerDal
    {
        string DataConnectionString = "Server=GKRATHOR\\SQLEXPRESS;Database=CustomerDB;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";
        //string secretKey = "gkrathor";
        public async Task<string> InsertCustomer(CustomerModels model)
        {
            try
            {
                using (var conn = new SqlConnection(DataConnectionString))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Name", Convert.FromBase64String(model.Name));
                    parameters.Add("@Mobile", Convert.FromBase64String(model.Mobile));
                    parameters.Add("@Email", Convert.FromBase64String(model.Email));
                    parameters.Add("@ProofType", model.ProofType);
                    parameters.Add("@ProofRefNumber", Convert.FromBase64String(model.ProofRefNumber));
                    parameters.Add("@Address", Convert.FromBase64String(model.Address));
                    await conn.ExecuteAsync("sp_InsertCustomer", parameters, commandType: CommandType.StoredProcedure);
                }
                return "1";
            }
            catch (Exception ex)
            {
                return "0";
            }
        }
        public async Task<string> UpdateCustomer(CustomerModels model)
        {
            try
            {                
                using (var conn = new SqlConnection(DataConnectionString))
                {                   
                    var parameters = new DynamicParameters();
                    parameters.Add("@Name", Convert.FromBase64String(model.Name));
                    parameters.Add("@Mobile", Convert.FromBase64String(model.Mobile));
                    parameters.Add("@Email", Convert.FromBase64String(model.Email));
                    parameters.Add("@ProofType", model.ProofType);
                    parameters.Add("@ProofRefNumber", Convert.FromBase64String(model.ProofRefNumber));
                    parameters.Add("@Address", Convert.FromBase64String(model.Address));
                    parameters.Add("@CustomerId", model.CustomerId);
                    await conn.ExecuteAsync("sp_UpdateCustomer", parameters, commandType: CommandType.StoredProcedure);
                }

                return "1";
            }
            catch (Exception ex)
            {
                return "0";
            }
        }

        public async Task<CustomerModels> GetDataByCustomerId(int customerId,string secretKey)
        {
            try
            {
                var model1 = new CustomerModels();
                using (var conn = new SqlConnection(DataConnectionString))
                {
                    var parameters = new { CustomerId = customerId };
                    var model = await conn.QueryFirstOrDefaultAsync<dynamic>("sp_GetCustomerById",parameters,commandType: CommandType.StoredProcedure);
                    model1.Name = Decrypt((byte[])model.Name, secretKey);
                    model1.ProofRefNumber = Decrypt((byte[])model.ProofRefNumber, secretKey);
                    model1.Email = Decrypt((byte[])model.Email, secretKey);
                    model1.Mobile = Decrypt((byte[])model.Mobile, secretKey);
                    model1.Address = Decrypt((byte[])model.Address, secretKey);
                    model1.ProofType = model.ProofType;
                    model1.CustomerId = model.CustomerId;
                    return model1;
                }
            }
            catch (Exception ex)
            {
                return new CustomerModels();
            }
        }
        public static string Decrypt(byte[] encryptedData, string passphrase)
        {
            byte[] saltHeader = new byte[8];
            Array.Copy(encryptedData, 0, saltHeader, 0, 8);
            string headerStr = Encoding.ASCII.GetString(saltHeader);
            if (headerStr != "Salted__")
                throw new Exception("Invalid data format. Missing 'Salted__' header.");

            byte[] salt = new byte[8];
            Array.Copy(encryptedData, 8, salt, 0, 8);

            byte[] key, iv;
            DeriveKeyAndIV(Encoding.UTF8.GetBytes(passphrase), salt, out key, out iv);

            byte[] cipherText = new byte[encryptedData.Length - 16];
            Array.Copy(encryptedData, 16, cipherText, 0, cipherText.Length);

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var decryptor = aes.CreateDecryptor())
                {
                    byte[] decrypted = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
                    return Encoding.UTF8.GetString(decrypted);
                }
            }
        }

        private static void DeriveKeyAndIV(byte[] password, byte[] salt, out byte[] key, out byte[] iv)
        {
            List<byte> result = new List<byte>();
            byte[] previous = new byte[0];

            using (var md5 = MD5.Create())
            {
                while (result.Count < 48)
                {
                    byte[] data = new byte[previous.Length + password.Length + salt.Length];
                    Buffer.BlockCopy(previous, 0, data, 0, previous.Length);
                    Buffer.BlockCopy(password, 0, data, previous.Length, password.Length);
                    Buffer.BlockCopy(salt, 0, data, previous.Length + password.Length, salt.Length);

                    previous = md5.ComputeHash(data);
                    result.AddRange(previous);
                }
            }

            key = result.Take(32).ToArray(); // AES-256
            iv = result.Skip(32).Take(16).ToArray();
        }

        public async Task<List<dynamic>> GetCustomerListData()
        {
            try
            {
               
                using (var conn = new SqlConnection(DataConnectionString))
                {
                    var result = (await conn.QueryAsync<dynamic>("sp_GetAllCustomers", commandType: CommandType.StoredProcedure)).ToList();
                    return result;
                }
            }
            catch (Exception ex)
            {
                return new List<dynamic>();
            }
        }
        
        public async Task<string> DeleteCustomerById(int customerId)
        {
            try
            {
                using (var conn = new SqlConnection(DataConnectionString))
                {
                    var parameters = new { CustomerId = customerId };
                    await conn.ExecuteAsync("sp_DeleteCustomer", parameters, commandType: CommandType.StoredProcedure);
                    return "1";
                }
            }
            catch (Exception ex)
            {
                return "0";
            }
        }
    }
}
