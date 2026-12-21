using System.Security.Cryptography;
using System.Text;

namespace QuantFold.Api.Infrastructure;

/// <summary>
/// 客户 token 明文的可逆加密，用于「我的账户」页展示完整 token。
/// 密钥由 Jwt:Key 派生（稳定，重启后仍可解密）；AES-GCM 输出 base64(nonce‖tag‖ciphertext)。
/// 鉴权仍走 SHA-256 哈希，本服务只负责展示用的密文存取。
/// </summary>
public sealed class TokenCipher(IConfiguration configuration)
{
    private static readonly int NonceSize = AesGcm.NonceByteSizes.MaxSize; // 12
    private static readonly int TagSize = AesGcm.TagByteSizes.MaxSize;     // 16
    private readonly byte[] _key = DeriveKey(configuration["Jwt:Key"]);

    private static byte[] DeriveKey(string? jwtKey)
    {
        if (string.IsNullOrWhiteSpace(jwtKey))
            throw new InvalidOperationException("Jwt:Key is required to derive the token cipher key.");
        // HMAC 派生，避免直接使用 JWT 签名密钥本体作为 AES 密钥。
        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(jwtKey), Encoding.UTF8.GetBytes("qf-client-token-cipher"));
    }

    /// <summary>加密明文 token，返回 base64 字符串。</summary>
    public string Encrypt(string plain)
    {
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var plaintext = Encoding.UTF8.GetBytes(plain);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[TagSize];
        using var aes = new AesGcm(_key, TagSize);
        aes.Encrypt(nonce, plaintext, ciphertext, tag);

        var packed = new byte[NonceSize + TagSize + ciphertext.Length];
        nonce.CopyTo(packed, 0);
        tag.CopyTo(packed, NonceSize);
        ciphertext.CopyTo(packed, NonceSize + TagSize);
        return Convert.ToBase64String(packed);
    }

    /// <summary>解密密文；密文为空或非法时返回 null（兼容历史无密文的 token）。</summary>
    public string? Decrypt(string? cipher)
    {
        if (string.IsNullOrWhiteSpace(cipher)) return null;
        try
        {
            var packed = Convert.FromBase64String(cipher);
            if (packed.Length < NonceSize + TagSize) return null;
            var nonce = packed[..NonceSize];
            var tag = packed[NonceSize..(NonceSize + TagSize)];
            var ciphertext = packed[(NonceSize + TagSize)..];
            var plaintext = new byte[ciphertext.Length];
            using var aes = new AesGcm(_key, TagSize);
            aes.Decrypt(nonce, ciphertext, tag, plaintext);
            return Encoding.UTF8.GetString(plaintext);
        }
        catch (CryptographicException)
        {
            return null;
        }
        catch (FormatException)
        {
            return null;
        }
    }
}
