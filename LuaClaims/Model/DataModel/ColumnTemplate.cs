using LuaClaims.ClassHelper;
using LuaClaims.Data.Repo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuaClaims.Model.DataModel
{
    public class ColumnTemplate : IEntity
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        //  public List<string> Columns { get; set; } = new List<string>();
        public string ColumnsData { get; set; } = "[]";


        // Это свойство для вашего UI, оно не сохраняется в БД напрямую
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public List<string> Columns
        {
            get => Mapers.StringToColumns(ColumnsData);
            set => ColumnsData = Mapers.ColumnsToString(value);
        }
    }
}
