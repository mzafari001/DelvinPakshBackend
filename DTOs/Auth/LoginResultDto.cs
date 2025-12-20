namespace DelvinPakhshBackend.DTOs.Auth
{
    public class LoginResultDto
    {
        public bool Successfull { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
    }
}
//نتیجه لاگین این سه مورد رو برمیگردووه