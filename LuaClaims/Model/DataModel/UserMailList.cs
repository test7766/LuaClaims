using LuaClaims.Data.Repo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuaClaims.Model.DataModel
{
    public class UserMailList : IEntity
    {
        [Key]
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? Userlist { get; set; }
      
    }
}
