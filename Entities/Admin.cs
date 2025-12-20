using DelvinPakhshBackend.Entities.Base;

namespace DelvinPakhshBackend.Entities
{
    public class Admin : Thing
    {
       
        public required string Username { get; set; }
        public string? Password { get; set; }
        public string? Fullname { get; set; }
    }
    }
