using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOMS_DAL
{
    public class StatusDTO
    {
        public byte StatusID { get; set; }
        public string StatusName { get; set; }
        public string StatusDescription { get; set; }
        public StatusDTO(byte StatusID,string StatusName,string StatusDescription)
        {
            this.StatusID = StatusID;
            this.StatusName = StatusName;
            this.StatusDescription = StatusDescription;
        }
    }

    public class clsStatusData
    {
        private static StatusDTO _MapStatus(MySqlDataReader reader)
        {
            return new StatusDTO(
                reader.GetByte(reader.GetOrdinal("StatusID")),
                reader.GetString(reader.GetOrdinal("StatusName")),
                reader.GetString(reader.GetOrdinal("StatusDescription"))
            );
        }
        public static List<StatusDTO> GetServiceStatuses()
        {
            List<StatusDTO> statuses = new List<StatusDTO>();
            using (MySqlConnection connection=new MySqlConnection(clsConnection.ConnectionString))
            {
                using (MySqlCommand command = new MySqlCommand("CALL SP_GetServiceStatuses", connection)) 
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    try
                    {
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                statuses.Add(_MapStatus(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting statuses from database.", ex);
                    }
                }
            }
            return statuses;
        }
        public static List<StatusDTO> GetOrderStatuses()
        {
            List<StatusDTO> statuses = new List<StatusDTO>();
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                using (MySqlCommand command = new MySqlCommand("CALL SP_GetOrderStatuses", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    try
                    {
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                statuses.Add(_MapStatus(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting statuses from database.", ex);
                    }
                }
            }
            return statuses;
        }
        public static List<StatusDTO> GetPaymentStatuses()
        {
            List<StatusDTO> statuses = new List<StatusDTO>();
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                using (MySqlCommand command = new MySqlCommand("CALL SP_GetPaymentStatuses", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    try
                    {
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                statuses.Add(_MapStatus(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting statuses from database.", ex);
                    }
                }
            }
            return statuses;
        }
        public static StatusDTO? GetStatusByID(byte statusID)
        {
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_GetStatusByStatusID(@statusID);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@statusID", statusID);
                    try
                    {
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return _MapStatus(reader);
                            }
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting status from database.", ex);
                    }
                }
            }
        }

    }
}
