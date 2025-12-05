namespace SporSalonuRandevuSistemi.Application.Interfaces;

/// <summary>
/// Service for encrypting and decrypting sensitive data such as passwords
/// </summary>
public interface IEncryptionService
{
    /// <summary>
    /// Encrypts a plain text string using AES-256 encryption
    /// </summary>
    /// <param name="plainText">The plain text to encrypt</param>
    /// <returns>The encrypted text as a base64 string</returns>
    Task<string> EncryptAsync(string plainText);

    /// <summary>
    /// Decrypts an encrypted text string using AES-256 encryption
    /// </summary>
    /// <param name="encryptedText">The encrypted text as a base64 string</param>
    /// <returns>The decrypted plain text</returns>
    Task<string> DecryptAsync(string encryptedText);
}
