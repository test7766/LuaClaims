using LuaClaims.Data.Repo;
using System.ComponentModel.DataAnnotations;

namespace LuaClaims.Model.DataModel
{
    public class Mailsign : IEntity
    {
        [Key]
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? Textsignature { get; set; }
        public byte[]? Image { get; set; }

    }
}
