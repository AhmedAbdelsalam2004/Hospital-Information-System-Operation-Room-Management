namespace operationRoom.Models;

public class DoctorRegisterRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public string Department { get; set; }
    public string Gender { get; set; }
    public string BirthYear { get; set; }
    public string BirthMonth { get; set; }
    public string BirthDay { get; set; }
}