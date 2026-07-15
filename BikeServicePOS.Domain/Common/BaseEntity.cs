using System;
using System.Collections.Generic;
using System.Text;

namespace BikeServicePOS.Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; }
    }
}
