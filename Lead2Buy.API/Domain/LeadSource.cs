using System;

namespace Lead2Buy.API.Domain
{
    public class LeadSource
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}
