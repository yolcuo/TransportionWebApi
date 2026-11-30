using System;
using System.Collections.Generic;
using System.Text;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.Entities.Entities
{
    public class Personnel : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string? GovernmentId { get; set; }
        public string? PassportNo { get; set; }

        public string? Telephone { get; set; }
        public string? Mail { get; set; }
        public string? DialCode { get; set; }

        public Gender? Gender { get; set; }
        public DateTime? BirthDay { get; set; }

        public string? Title { get; set; }

        public Guid RoleId { get; set; }

        // Navigation Property
        public Role Role { get; set; } = null!;
    }
}
