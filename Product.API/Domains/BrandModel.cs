using System.ComponentModel;
using System.Data;

namespace Product.API.Domains
{
    public class BrandModel
    {
    //    Brand_Id INT NOT NULL IDENTITY(1, 1)
    //    CONSTRAINT PK_Brand_Brand_Id PRIMARY KEY,

    //[Name] VARCHAR(100),
    //[Description] VARCHAR(MAX),
    //Logo_Url VARCHAR(100),
    //Is_Active INT,
    //Created_At DATETIME

        public int Brand_Id { get; set; } 
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Logo_Url { get; set; }
        public int Is_Active { get; set; }
        public DateTime Created_At { get; set; }

    }
}
