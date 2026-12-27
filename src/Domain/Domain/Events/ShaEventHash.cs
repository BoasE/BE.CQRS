using System;
using System.Security.Cryptography;
using System.Text;

namespace BE.CQRS.Domain.Events;

public sealed class ShaEventHash : IEventHash
{
    private readonly string secret;

    public ShaEventHash(string secret)
    {
        this.secret = secret;
    }

    public byte[] Hash(string body)
    {
        var digest = new byte[SHA256.HashSizeInBytes];
        WriteHash(body, digest);
        return digest;
    }

    public string HashString(string body)
    {
        Span<byte> digest = stackalloc byte[SHA256.HashSizeInBytes];
        WriteHash(body, digest);
        return Convert.ToHexString(digest);
    }

    private void WriteHash(string body, Span<byte> digest)
    {
        var content = body + secret;
        var length = Encoding.UTF8.GetByteCount(content);
        Span<byte> bytes = length <= 512 ? stackalloc byte[length] : new byte[length];
        Encoding.UTF8.GetBytes(content, bytes);
        SHA256.HashData(bytes, digest);
    }
}