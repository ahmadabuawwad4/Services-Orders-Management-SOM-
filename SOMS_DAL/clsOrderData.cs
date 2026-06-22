using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOMS_DAL
{
    public class OrderDTO
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public CustomerDTO CustomerInfo { get; set; }
        public byte ServiceID { get; set; }
        public ServiceDTO ServiceInfo { get; set; }
        public byte StatusID { get; set; }
        public StatusDTO StatusInfo { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }

        public OrderDTO(int OrderID,int CustomerID,byte ServiceID,byte StatusID,DateTime StartDate,DateTime DueDate,string Notes,DateTime CreatedAt)
        {
            this.OrderID = OrderID;
            this.CustomerID = CustomerID;
            this.CustomerInfo = clsCustomerData.GetCustomerByID(CustomerID)!;
            this.ServiceID = ServiceID;
            this.ServiceInfo = clsServiceData.GetServiceByID(ServiceID)!;
            this.StatusID = StatusID;
            this.StatusInfo = clsStatusData.GetStatusByID(StatusID)!;
            this.StartDate = StartDate;
            this.DueDate = DueDate;
            this.Notes = Notes;
            this.CreatedAt = CreatedAt;

        }

    }

    public class clsOrderData
    {
        private static OrderDTO _MapOrder(MySqlDataReader reader)
        {
            return new OrderDTO(
                reader.GetInt32(reader.GetOrdinal("OrderID")),
                reader.GetInt32(reader.GetOrdinal("CustomerID")),
                reader.GetByte(reader.GetOrdinal("ServiceID")),
                reader.GetByte(reader.GetOrdinal("StatusID")),
                reader.GetDateTime(reader.GetOrdinal("StartDate")),
                reader.GetDateTime(reader.GetOrdinal("DueDate")),
                reader.GetString(reader.GetOrdinal("Notes")),
                reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            );
        }

        public static OrderDTO? GetOrdersByOrderID(int OrderID)
        {
            
            using (MySqlConnection conn = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_GetOrderByOrderID(@OrderID)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", OrderID);
                    try
                    {
                        conn.Open();
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                                return _MapOrder(reader);

                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting order from database.", ex);
                    }
                }
            }
        }
        public static OrderDTO? GetOrdersByCustomerID(int customerID)
        {
            
            using (MySqlConnection conn = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_GetOrderByCustomerID(@CustomerID)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);

                    try
                    {
                        conn.Open();
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return _MapOrder(reader);
                            }
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting order from database.", ex);
                    }
                }
            }
        }

        public static List<OrderDTO> GetAllOrders()
        {
            List<OrderDTO> orders = new List<OrderDTO>();
            using (MySqlConnection connection = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_GetAllOrders();";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                orders.Add(_MapOrder(reader));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error getting orders from database.", ex);
                    }
                }
            }
            return orders;
        }

        public static int CreateOrder(OrderDTO NewOrderInfo)
        {
            using (MySqlConnection conn = new MySqlConnection(clsConnection.ConnectionString))
            {

                string query = "CALL SP_AddOrder(@StartDate, @DueDate, @Notes,@CustomerID, @ServiceID, @StatusID,@NewOrderID)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", NewOrderInfo.CustomerID);
                    cmd.Parameters.AddWithValue("@ServiceID", NewOrderInfo.ServiceID);
                    cmd.Parameters.AddWithValue("@StatusID", NewOrderInfo.StatusID);
                    cmd.Parameters.AddWithValue("@StartDate", NewOrderInfo.StartDate);
                    cmd.Parameters.AddWithValue("@DueDate", NewOrderInfo.DueDate);
                    cmd.Parameters.AddWithValue("@Notes", NewOrderInfo.Notes);
                    MySqlParameter outputIdParam = new MySqlParameter("@NewOrderID", MySqlDbType.Int32)
                    {
                        Direction = System.Data.ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputIdParam);
                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        return Convert.ToInt32(outputIdParam.Value);

                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error creating order in database.", ex);
                    }
                }
            }
        }

        public static bool DeleteOrder(int OrderID)
        {
            using(MySqlConnection conn = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_DeleteOrder(@OrderID)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", OrderID);
                    try
                    {
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error deleting order from database.", ex);
                    }
                }
            }
        }

        public static bool UpdateOrderStatus(int OrderID, byte StatusID)
        {
            using (MySqlConnection conn = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_UpdateOrderStatus(@OrderID, @StatusID)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", OrderID);
                    cmd.Parameters.AddWithValue("@StatusID", StatusID);
                    try
                    {
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error updating order status in database.", ex);
                    }
                }
            }
        }

        public static bool UpdateOrder(OrderDTO UpdatedOrder)
        {
            using(MySqlConnection conn = new MySqlConnection(clsConnection.ConnectionString))
            {
                string query = "CALL SP_UpdateOrder(@OrderID,@StartDate, @DueDate, @Notes,@CustomerID, @ServiceID, @StatusID)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", UpdatedOrder.OrderID);
                    cmd.Parameters.AddWithValue("@CustomerID", UpdatedOrder.CustomerID);
                    cmd.Parameters.AddWithValue("@ServiceID", UpdatedOrder.ServiceID);
                    cmd.Parameters.AddWithValue("@StatusID", UpdatedOrder.StatusID);
                    cmd.Parameters.AddWithValue("@StartDate", UpdatedOrder.StartDate);
                    cmd.Parameters.AddWithValue("@DueDate", UpdatedOrder.DueDate);
                    cmd.Parameters.AddWithValue("@Notes", UpdatedOrder.Notes);
                    try
                    {
                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        //clsLogger.Log(ex.Message);
                        throw new InvalidOperationException("Error updating order in database.", ex);
                    }
                }
            }
        }

    }
}
