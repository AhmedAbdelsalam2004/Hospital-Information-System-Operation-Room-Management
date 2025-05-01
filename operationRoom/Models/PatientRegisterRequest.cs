namespace operationRoom.Models;

public class PatientRegisterRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public string Gender { get; set; }
    public string BirthYear { get; set; }
    public string BirthMonth { get; set; }
    public string BirthDay { get; set; }
    public string Insurance { get; set; }
    public string MaritalStatus  { get; set; }
    public string MedicalHistory { get; set; }
    public string BloodGroup { get; set; }
    
}