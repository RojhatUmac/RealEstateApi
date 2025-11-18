namespace RealEstate.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }  // Ödev için plain olabilir
        public string Email { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
