using SOMS_DAL;
namespace SOMS_BL
{
    public class clsService
    {
        private enum enMode { Add=1, Update=2 }
        private enMode _Mode = enMode.Add;
        public byte ServiceID { get; set; }
        public string ServiceName { get; set; }
        public string ServiceDescription { get; set; }
        public string Deliverables { get; set; }
        public string Process { get; set; }
        public decimal Price { get; set; }
        public byte DeliveryTime { get; set; }
        public string Support { get; set; }
        public byte StatusID { get; set; }
        public ServiceDTO ServiceInfo
        {
            get
            {
                return new ServiceDTO(ServiceID, ServiceName, ServiceDescription, Deliverables, Process, Price, DeliveryTime, Support, StatusID);
            }
            set
            {
                ServiceID = value.ServiceID;
                ServiceName = value.ServiceName;
                ServiceDescription = value.ServiceDescription;
                Deliverables = value.Deliverables;
                Process = value.Process;
                Price = value.Price;
                DeliveryTime = value.DeliveryTime;
                Support = value.Support;
                StatusID = value.StatusID;
            }
        }


        public clsService()
        {
            _Mode = enMode.Add;
            ServiceID = 0;
            ServiceName = "";
            ServiceDescription = "";
            Deliverables = "";
            Process = "";
            Price = -1;
            DeliveryTime = 0;
            Support = "";
            StatusID = 0;
        }
        private clsService(byte serviceID, string serviceName, string serviceDescription, string deliverables, string process, decimal price, byte deliveryTime, string support, byte statusID)
        {
            _Mode = enMode.Update;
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

        public static clsService? Find(byte serviceID)
        {
            ServiceDTO? serviceDTO = clsServiceData.GetServiceByID(serviceID);
            if (serviceDTO != null)
            {
                return new clsService(serviceDTO.ServiceID, serviceDTO.ServiceName, serviceDTO.ServiceDescription, serviceDTO.Deliverables, serviceDTO.Process, serviceDTO.Price, serviceDTO.DeliveryTime, serviceDTO.Support, serviceDTO.StatusID);
            }
            return null;
        }

        private bool _Add()
        {
            this.ServiceID =  clsServiceData.AddService(this.ServiceInfo);
            return this.ServiceID > 0;
        }

        private bool _Update()
        {
            return clsServiceData.UpdateService(this.ServiceInfo);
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

        public static bool delete(byte serviceID)
        {
            return clsServiceData.DeleteService(serviceID);
        }

        public static List<ServiceDTO> GetAllServices()
        {
            return clsServiceData.GetAllServices();
        }



    }
}
