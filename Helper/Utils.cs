namespace Hopital_Management.Helper;

public static class Utils
{
  public static string GenerateId(string prefix)
  {
    int randomNumber = new Random().Next(1000, 9999);
    return $"{prefix}{randomNumber}";
  }  
}