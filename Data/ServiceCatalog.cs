using System.Collections.Generic;

namespace BrgyAQMS.Data;

public static class ServiceCatalog
{
    public static readonly Dictionary<string, List<string>> ServicesByCategory = new Dictionary<string, List<string>>(System.StringComparer.OrdinalIgnoreCase)
    {
        { "Certificates", new List<string>
            {
                "Barangay Clearance",
                "Certificate of Residency",
                "Certificate of Indigency",
                "Certificate of Good Moral Character",
                "First-Time Jobseeker (RA 11261)"
            }
        },
        { "Permits & IDs", new List<string>
            {
                "Business Permit",
                "Barangay ID",
                "Community Tax Certificate (Cedula)"
            }
        },
        { "Legal & Social Services", new List<string>
            {
                "Blotter Report"
            }
        }
    };
}
