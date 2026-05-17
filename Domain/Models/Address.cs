using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class Address
    {
        public int Id { get; init; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
        public string State { get; set; }
        public string StreetLine1 { get; set; }
        public string StreetLine2 { get; set; }

        public bool Validate()
        {
            var isValid = true;

            if(PostalCode is null)
            {
                isValid = false;
            }

            return isValid;
        }

    }
}
