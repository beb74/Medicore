namespace MediCore.Data.Model.Dtos
{
    public class RegisterPatientDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string Phone { get; set; }
        public string Ssn { get; set; }
        public string Gender { get; set; }
        public string Location { get; set; }
        public string Specialization { get; set; }
    }
}
