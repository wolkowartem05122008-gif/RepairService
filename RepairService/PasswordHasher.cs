using System;
using System.Security.Cryptography;
namespace RepairService
{
 public static class PasswordHasher
 {
  private const int Iterations=120000;
  public static string Hash(string password)
  {
   byte[] salt=new byte[16];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(salt);
   using(var derive=new Rfc2898DeriveBytes(password??"",salt,Iterations)){byte[] key=derive.GetBytes(32);return "PBKDF2$"+Iterations+"$"+Convert.ToBase64String(salt)+"$"+Convert.ToBase64String(key);}
  }
  public static bool Verify(string password,string stored)
  {
   if(string.IsNullOrEmpty(stored))return false;
   if(!IsCurrentHash(stored))return string.Equals(password,stored,StringComparison.Ordinal);
   try{string[] parts=stored.Split('$');int rounds=int.Parse(parts[1]);byte[] salt=Convert.FromBase64String(parts[2]);byte[] expected=Convert.FromBase64String(parts[3]);using(var derive=new Rfc2898DeriveBytes(password??"",salt,rounds)){byte[] actual=derive.GetBytes(expected.Length);int diff=actual.Length^expected.Length;for(int i=0;i<actual.Length&&i<expected.Length;i++)diff|=actual[i]^expected[i];return diff==0;}}
   catch{return false;}
  }
  public static bool IsCurrentHash(string value){return !string.IsNullOrEmpty(value)&&value.StartsWith("PBKDF2$",StringComparison.Ordinal);}
 }
}
