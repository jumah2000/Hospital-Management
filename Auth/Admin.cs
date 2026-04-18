namespace Hopital_Management.Auth;

public static class Admin
{
    public static string AdminId { get; set; } = "ADM/1234";
    public static string Password { get; set; } = "1234";
    
    //Validate Admin
    public static bool ValidateAdmin(string adminId, string password)
    { 
        return AdminId == adminId && Password == password;
    }
}