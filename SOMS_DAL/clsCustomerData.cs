using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOMS_DAL
{
    public class CustomerDTO
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public byte ProjectTypeID { get; set; }
        public string ProjectName
        {
            get
            {
                switch (ProjectTypeID){
                    case 1:
                        return "E-commerce Store";
                    case 2:
                        return "Online Coach/Trainer";
                    case 3:
                        return "Service Provider";
                    case 4:
                        return "Other";
                    default:
                        return "Unknown Project Type";
                }
            }
        }

        public CustomerDTO(int CustomerID,string Name,string Email,byte ProjectTypeID)
        {
            this.CustomerID = CustomerID;
            this.Name = Name;
            this.Email = Email;
            this.ProjectTypeID = ProjectTypeID;
        }
    }
    public class clsCustomerData
    {
        private static CustomerDTO _MapCustomer(MySqlDataReader reader)
        {
            return new CustomerDTO(
                reader.GetInt32(reader.GetOrdinal("CustomerID")),
                reader.GetString(reader.GetOrdinal("Name")),
                reader.GetString(reader.GetOrdinal("Email")),
                reader.GetByte(reader.GetOrdinal("ProjectTypeID"))
            );
        }

        public static List<CustomerDTO> GetAllCustomers()
        {
            List<CustomerDTO> customers = new List<CustomerDTO>();
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_GetAllCustomers();";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                customers.Add(_MapCustomer(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting customer from database.", ex);
                    }
                }
            }
            return customers;
        }

        public static CustomerDTO? GetCustomerByID(int customerID)
        {
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_GetCustomerByCustomerID(@CustomerID);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", customerID);
                    try
                    {
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return _MapCustomer(reader);
                            }
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting customer from database.", ex);
                    }
                }
            }
        }

        public static CustomerDTO? GetCustomerByEmail(string Email)
        {
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_GetCustomerByEmail(@Email);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", Email);
                    try
                    {
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return _MapCustomer(reader);
                            }
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting customer from database.", ex);
                    }
                }
            }
        }

        public static int AddCustomer(CustomerDTO NewCustomer)
        {
            using(MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_AddCustomer(@Name, @Email, @ProjectTypeID,@NewCustomerID);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", NewCustomer.Name);
                    command.Parameters.AddWithValue("@Email", NewCustomer.Email);
                    command.Parameters.AddWithValue("@ProjectTypeID", NewCustomer.ProjectTypeID);
                    MySqlParameter outputIdParam = new MySqlParameter("@NewCustomerID", MySqlDbType.Int32)
                    {
                        Direction = System.Data.ParameterDirection.Output
                    };
                    command.Parameters.Add(outputIdParam);
                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        return Convert.ToInt32(outputIdParam.Value);
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error adding customer to database.", ex);
                    }
                }
            }
        }

        public static bool UpdateCustomer(CustomerDTO UpdatedCustomer)
        {
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_UpdateCustomer(@CustomerID, @Name, @Email, @ProjectTypeID);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", UpdatedCustomer.CustomerID);
                    command.Parameters.AddWithValue("@Name", UpdatedCustomer.Name);
                    command.Parameters.AddWithValue("@Email", UpdatedCustomer.Email);
                    command.Parameters.AddWithValue("@ProjectTypeID", UpdatedCustomer.ProjectTypeID);
                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error updating customer in database.", ex);
                    }
                }
            }
        }

        public static bool DeleteCustomer(int CustomerID)
        {
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_DeleteCustomer(@CustomerID);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", CustomerID);
                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error deleting customer from database.", ex);
                    }
                }
            }
        }



    }
}
