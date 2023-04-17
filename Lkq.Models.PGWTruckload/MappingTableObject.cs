
using System;

namespace Lkq.Models.PGWTruckload
{
    [Serializable()]
    public class TLMappingTableObject
    {
        public long MappingObjectId { get; set; }
        public string TableName { get; set; }
        public string ObjectName { get; set; }
    }
}
