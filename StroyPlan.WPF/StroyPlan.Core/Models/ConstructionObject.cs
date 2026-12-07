using System;

namespace StroyPlan.Core.Models
{
    public class ConstructionObject
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ResponsiblePerson { get; set; } = string.Empty;
    }
}