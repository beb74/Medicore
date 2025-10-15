namespace MediCore.Data.Model.Dtos
{
    public class RegisterManagerDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string Address { get; set; }
        public DateTime? Dob { get; set; }
        public decimal? Salary { get; set; }
        public string Phones { get; set; }
    }
}
