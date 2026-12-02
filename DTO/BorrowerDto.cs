using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class BorrowerDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";

        public string City { get; set; } = "";
        public string DisplayText { get; set; } = "";
    }

}

