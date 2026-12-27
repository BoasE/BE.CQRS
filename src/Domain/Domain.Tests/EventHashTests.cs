using System;
using System.Security.Cryptography;
using System.Text;
using BE.CQRS.Domain.Events;
using Xunit;

namespace BE.CQRS.Domain.Tests;

public class EventHashTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(24)]
    [InlineData(1024)]
    public void StoredHashMatchesOriginalUtf8Format(int length)
    {
        const string secret = "sample";
        var body = new string('ü', length);
        var expected = SHA256.HashData(Encoding.UTF8.GetBytes(body + secret));
        var sut = new ShaEventHash(secret);

        Assert.Equal(expected, sut.Hash(body));
        Assert.Equal(Convert.ToHexString(expected), sut.HashString(body));
    }
}
