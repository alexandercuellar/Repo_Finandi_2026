using Domain.Common;

namespace Domain.Entities
{
    public class Region:AuditableBaseEntity
    {
        public int? ExternalId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int State { get; set; }
    }
}
