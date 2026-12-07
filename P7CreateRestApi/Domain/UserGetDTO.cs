namespace P7CreateRestApi.Domain
{
          public class UserGetDTO
        {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        

        public IList<string>? Role { get; set; }
       
        }
    
}
