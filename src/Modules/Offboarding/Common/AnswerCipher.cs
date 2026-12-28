using System.Security.Cryptography;
using HRM.Offboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Offboarding.Common;

/// <summary>AES-256-GCM for exit-interview answers (BR-OFB-16). Layout: nonce (12), tag (16), cipher text.</summary>
internal sealed class AnswerCipher
{
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private const int KeySize = 32;

    private readonly byte[]? _key;

    public AnswerCipher(IOptions<OffboardingOptions> options)
    {
        if (string.IsNullOrWhiteSpace(options.Value.ExitInterviewKey))
        {
            return;
        }

        var buffer = new byte[KeySize];
        if (!Convert.TryFromBase64String(options.Value.ExitInterviewKey, buffer, out var length) || length != KeySize)
        {
            throw new InvalidOperationException("Offboarding:ExitInterviewKey must be the base64 text of 32 bytes.");
        }

        _key = buffer;
    }

    /// <summary>False when no key is set: answers must then be refused, never stored as plain text.</summary>
    public bool IsConfigured => _key is not null;

    public byte[] Encrypt(byte[] plain)
    {
        var result = new byte[NonceSize + TagSize + plain.Length];
        RandomNumberGenerator.Fill(result.AsSpan(0, NonceSize));
        using var aes = new AesGcm(Key, TagSize);
        aes.Encrypt(result.AsSpan(0, NonceSize), plain, result.AsSpan(NonceSize + TagSize), result.AsSpan(NonceSize, TagSize));
        return result;
    }

    public byte[] Decrypt(byte[] data)
    {
        var plain = new byte[data.Length - NonceSize - TagSize];
        using var aes = new AesGcm(Key, TagSize);
        aes.Decrypt(data.AsSpan(0, NonceSize), data.AsSpan(NonceSize + TagSize), data.AsSpan(NonceSize, TagSize), plain);
        return plain;
    }

    private byte[] Key => _key ?? throw new InvalidOperationException("Offboarding:ExitInterviewKey is not set.");
}
