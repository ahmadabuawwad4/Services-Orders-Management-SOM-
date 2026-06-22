using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOMS_DAL
{
    public class ServiceDTO
    {
        public byte ServiceID { get; set; }
        public string ServiceName { get; set; }
        public string ServiceDescription { get; set; }
        public string Deliverables { get; set; }
        public string Process { get; set; }
        public decimal Price { get; set; }
        public byte DeliveryTime { get; set; }
        public string Support { get; set; }
        public byte StatusID { get; set; }

        public ServiceDTO(byte serviceID, string serviceName, string serviceDescription,
                      string deliverables, string process, decimal price,
                      byte deliveryTime, string support, byte statusID)
        {
            ServiceID = serviceID;
            ServiceName = serviceName;
            ServiceDescription = serviceDescription;
            Deliverables = deliverables;
            Process = process;
            Price = price;
            DeliveryTime = deliveryTime;
            Support = support;
            StatusID = statusID;
        }
    }
    public class clsServiceData
    {
        private static ServiceDTO _MapService(MySqlDataReader reader)
        {
            return new ServiceDTO(
                reader.GetByte(reader.GetOrdinal("ServiceID")),
                reader.GetString(reader.GetOrdinal("ServiceName")),
                reader.GetString(reader.GetOrdinal("ServiceDescription")),
                reader.GetString(reader.GetOrdinal("Deliverables")),
                reader.GetString(reader.GetOrdinal("Process")),
                reader.GetDecimal(reader.GetOrdinal("Price")),
                reader.GetByte(reader.GetOrdinal("DeliveryTime")),
                reader.GetString(reader.GetOrdinal("Support")),
                reader.GetByte(reader.GetOrdinal("StatusID"))
            );
        }
        public static List<ServiceDTO> GetAllServices()
        {
            List<ServiceDTO> services = new List<ServiceDTO>();
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_GetAllServices();";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                services.Add(_MapService(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting service from database.", ex);
                    }
                }
            }
            return services;
        }

        public static ServiceDTO? GetServiceByID(byte serviceID)
        {
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_GetServiceByServiceID(@ServiceID);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ServiceID", serviceID);
                    try
                    {
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return _MapService(reader);
                            }
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting service from database.", ex);
                    }
                }
            }
        }

        public static byte AddService(ServiceDTO service)
        {
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_AddService(@ServiceName, @ServiceDescription, @Deliverables, @Process, @Price, @DeliveryTime, @Support, @StatusID, @NewServiceID);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ServiceName", service.ServiceName);
                    command.Parameters.AddWithValue("@ServiceDescription", service.ServiceDescription);
                    command.Parameters.AddWithValue("@Deliverables", service.Deliverables);
                    command.Parameters.AddWithValue("@Process", service.Process);
                    command.Parameters.AddWithValue("@Price", service.Price);
                    command.Parameters.AddWithValue("@DeliveryTime", service.DeliveryTime);
                    command.Parameters.AddWithValue("@Support", service.Support);
                    command.Parameters.AddWithValue("@StatusID", service.StatusID);
                    MySqlParameter outputIdParam = new MySqlParameter("@NewServiceID", MySqlDbType.Byte)
                    {
                        Direction = System.Data.ParameterDirection.Output
                    };
                    command.Parameters.Add(outputIdParam);
                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        return Convert.ToByte(outputIdParam.Value);
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error adding service to database.", ex);
                    }
                }
            }
        }
        public static bool UpdateServiceStatus(byte serviceID, byte statusID)
        {
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_UpdateServiceStatus(@ServiceID, @StatusID);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ServiceID", serviceID);
                    command.Parameters.AddWithValue("@StatusID", statusID);
                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error updating service status in database.", ex);
                    }
                }
            }
        }

        public static bool UpdateService(ServiceDTO service)
        {
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_UpdateService(@ServiceID, @ServiceName, @ServiceDescription, @Deliverables, @Process, @Price, @DeliveryTime, @Support, @StatusID);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ServiceID", service.ServiceID);
                    command.Parameters.AddWithValue("@ServiceName", service.ServiceName);
                    command.Parameters.AddWithValue("@ServiceDescription", service.ServiceDescription);
                    command.Parameters.AddWithValue("@Deliverables", service.Deliverables);
                    command.Parameters.AddWithValue("@Process", service.Process);
                    command.Parameters.AddWithValue("@Price", service.Price);
                    command.Parameters.AddWithValue("@DeliveryTime", service.DeliveryTime);
                    command.Parameters.AddWithValue("@Support", service.Support);
                    command.Parameters.AddWithValue("@StatusID", service.StatusID);
                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error updating service in database.", ex);
                    }
                }
            }
        }

        public static bool DeleteService(byte serviceID)
        {
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_DeleteService(@ServiceID);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ServiceID", serviceID);
                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error deleting service from database.", ex);
                    }
                }
            }
        }

    }
}
