using System;
using System.Collections.Generic;
using System.Text;
using BikeServicePOS.Domain.Common;

namespace BikeServicePOS.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
    }
}
