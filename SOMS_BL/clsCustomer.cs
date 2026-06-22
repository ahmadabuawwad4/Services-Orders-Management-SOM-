using SOMS_DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOMS_BL
{
    public class clsCustomer
    {
        private enum enMode { Add=1, Update=2 }
        private enMode _Mode = enMode.Add;
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public byte ProjectTypeID { get; set; }
        public string ProjectName
        {
            get
            {
                switch (ProjectTypeID)
                {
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

        public CustomerDTO CustomerInfo
        {
            get
            {
                return new CustomerDTO(
                    this.CustomerID,
                    this.Name,
                    this.Email,
                    this.ProjectTypeID
                );
            }
        }

        public clsCustomer(CustomerDTO NewCustomer)
        {
            _Mode = enMode.Add;
            CustomerID = NewCustomer.CustomerID;
            Name = NewCustomer.Name;
            Email = NewCustomer.Email;
            ProjectTypeID = NewCustomer.ProjectTypeID;
        }

        private clsCustomer(int CustomerID,string Name,string Email,byte ProjectTypeID)
        {
            _Mode = enMode.Update;
            this.CustomerID = CustomerID;
            this.Name = Name;
            this.Email = Email;
            this.ProjectTypeID = ProjectTypeID;
        }

        public static clsCustomer? Find(int CustomerID)
        {
            var customer = clsCustomerData.GetCustomerByID(CustomerID);
            if (customer != null)
            {
                return new clsCustomer(
                    customer.CustomerID,
                    customer.Name,
                    customer.Email,
                    customer.ProjectTypeID
                );
            }
            return null;
        }
        public static clsCustomer? Find(string Email)
        {
            var customer = clsCustomerData.GetCustomerByEmail(Email);
            if (customer != null)
            {
                return new clsCustomer(
                    customer.CustomerID,
                    customer.Name,
                    customer.Email,
                    customer.ProjectTypeID
                );
            }
            return null;
        }

        private bool _Add()
        {
            this.CustomerID = clsCustomerData.AddCustomer(this.CustomerInfo);
            return this.CustomerID > 0;
        }
        private bool _Update()
        {
            return clsCustomerData.UpdateCustomer(this.CustomerInfo);
        }

        public bool Save()
        {
            switch(_Mode)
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

        public static List<CustomerDTO> GetAllCustomers()
        {
            return clsCustomerData.GetAllCustomers();
        }

        public static bool Delete(int CustomerID)
        {
            return clsCustomerData.DeleteCustomer(CustomerID);
        }





    }
}
