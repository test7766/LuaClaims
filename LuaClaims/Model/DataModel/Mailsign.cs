using LuaClaims.Data.Repo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuaClaims.Model.DataModel
{
    public class Mailsign : IEntity
    {
        [Key]
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? Textsignature { get; set; }
        public byte?[] Image { get; set; }

    }
}
