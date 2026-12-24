using System;
using System.Security.Cryptography;
namespace ScottishGlenApp.Services;
// Password hashing approach informed by OWASP Password Storage Cheat Sheet.
//PBKDF2-HMAC-SHA256 iwth 600000 iterations and a random pre-password salt.
// https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html
public class PasswordHasher : IPasswordHasher{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 600000;
    public string HashPassword(string password){
        ArgumentException.ThrowIfNullOrEmpty(password);
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize
        );
        return $"PBKDF2-SHA256${Iterations}$" +
        $"{Convert.ToBase64String(salt)}$" +
        $"{Convert.ToBase64String(hash)}";
    }
    public bool VerifyPassword(string password, string storedHash){
        if (string.IsNullOrEmpty(password)||string.IsNullOrWhiteSpace(storedHash)){
            return false;
        }
        string[] parts = storedHash.Split('$');
        if(parts.Length !=4 || parts[0] != "PBKDF2-SHA256"|| !int.TryParse(parts[1], out int iterations) || iterations != Iterations){
            return false;
        }
        try{
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expectedHash = Convert.FromBase64String(parts[3]);
            if(salt.Length != SaltSize || expectedHash.Length != HashSize){
                return false;
            }
        
        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, iterations, HashAlgorithmName.SHA256,
            HashSize
        );
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    
    } catch (FormatException){
        return false;
    }
    }
}
