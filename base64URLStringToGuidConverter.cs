using System.Security.Cryptography;

namespace _4LvlCatTSQLvsEF;

public static class base64URLStringToGuidConverter
{
    public static Guid Base64UrlToGuid(ReadOnlySpan<char> base64Url)
    {
        Span<char> base64 = stackalloc char[24]; 
        int length = base64Url.Length;

        
        for (int i = 0; i < length; i++)
            base64[i] = base64Url[i] switch
            {
                '-' => '+',
                '_' => '/',
                _ => base64Url[i]
            };

        while (length % 4 != 0)
            base64[length++] = '=';

        Span<byte> bytes = stackalloc byte[16];
        Convert.TryFromBase64Chars(base64[..length], bytes, out _);

        return new Guid(bytes);
    }

    public static string GenerateBase64Url(int length = 16)
    {
        var bytes = RandomNumberGenerator.GetBytes(length);
        var base64 = Convert.ToBase64String(bytes);

        return base64
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "");
    }

}

