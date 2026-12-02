using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class CreateBorrowerDto
    {
        public string FullName { get; set; } = "";

        public string Phone { get; set; } = "";

        public string City { get; set; } = "";
    }
}
