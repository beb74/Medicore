namespace MediCore.Data.Model.Dtos
{
    public class RegisterReceptionistDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string Phones { get; set; }
        public int? ManagerId { get; set; }
    }
}
