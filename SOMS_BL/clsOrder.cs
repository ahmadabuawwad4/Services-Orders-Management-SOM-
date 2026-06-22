using Mysqlx.Crud;
using SOMS_DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOMS_BL
{
    public class clsOrder
    {
        private enum enMode { Add=1, Update=2}
        private enMode _Mode = enMode.Add;
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public clsCustomer CustomerInfo { get; set; }
        public byte ServiceID { get; set; }
        public clsService ServiceInfo { get; set; }
        public byte StatusID { get; set; }
        public StatusDTO StatusInfo { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }

        public OrderDTO OrderInfo
        {
            get
            {
                return new OrderDTO(OrderID, CustomerID, ServiceID, StatusID, StartDate, DueDate, Notes, CreatedAt);
            }
            set
            {
                this.OrderID = value.OrderID;
                this.CustomerID = value.CustomerID;
                this.ServiceID = value.ServiceID;
                this.StatusID = value.StatusID;
                this.StartDate = value.StartDate;
                this.DueDate = value.DueDate;
                this.Notes = value.Notes;
                this.CreatedAt = value.CreatedAt;
            }
        }

        public clsOrder(OrderDTO orderInfo)
        {
            _Mode = enMode.Add;
            OrderInfo = orderInfo;
        }

        private clsOrder(int orderID, int customerID, byte serviceID, byte statusID, DateTime startDate, DateTime dueDate, string notes, DateTime createdAt)
        {
            _Mode = enMode.Update;
            OrderID = orderID;
            CustomerID = customerID;
            CustomerInfo = clsCustomer.Find(customerID);
            ServiceID = serviceID;
            ServiceInfo = clsService.Find(serviceID);
            StatusID = statusID;
            StatusInfo = clsStatusData.GetStatusByID(statusID);
            StartDate = startDate;
            DueDate = dueDate;
            Notes = notes;
            CreatedAt = createdAt;
        }

        public static clsOrder? FindByID(int orderID)
        {
            var dto = clsOrderData.GetOrdersByOrderID(orderID);
            if (dto != null)
            {
                return new clsOrder(dto.OrderID, dto.CustomerID, dto.ServiceID, dto.StatusID, dto.StartDate, dto.DueDate, dto.Notes, dto.CreatedAt);
            }
            return null;
        }
        public static clsOrder? FindByCustomerID(int CustomerID)
        {
            var dto = clsOrderData.GetOrdersByCustomerID(CustomerID);
            if (dto != null)
            {
                return new clsOrder(dto.OrderID, dto.CustomerID, dto.ServiceID, dto.StatusID, dto.StartDate, dto.DueDate, dto.Notes, dto.CreatedAt);
            }
            return null;
        }

        private bool _Add()
        {
            this.OrderID = clsOrderData.CreateOrder(this.OrderInfo);
            return this.OrderID > 0;
        }

        private bool _Update()
        {
            return clsOrderData.UpdateOrder(this.OrderInfo);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.Add:
                    if (_Add())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    return false;
                case enMode.Update:
                    return _Update();
            }
            return false;
        }

        public static bool DeleteOrder(int OrderID)
        {
            return clsOrderData.DeleteOrder(OrderID);
        }

        public static List<OrderDTO> GetAllOrders()
        {
            return clsOrderData.GetAllOrders();
        }




    }
}
