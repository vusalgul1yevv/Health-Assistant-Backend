using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Domain.Entities
{
    public sealed class County:IBaseEntity
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;   
        public string Code { get; set; } = null!;   

    }
}
