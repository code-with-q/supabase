// User.cs
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace SupabaseCrudApp
{
    [Table("users")]
    public class User : BaseModel
    {
        [PrimaryKey("id")]
        public long Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;
    }
}