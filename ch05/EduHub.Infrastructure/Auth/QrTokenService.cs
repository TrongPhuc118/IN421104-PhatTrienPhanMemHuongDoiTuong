using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using EduHub.Application.CheckIns;
using Microsoft.Extensions.Configuration;

namespace EduHub.Infrastructure.Auth;

/// <summary>
/// Payload QR = base64url(json{eventId, issuedAt}) + "." + base64url(HMAC-SHA256).
/// Sống 15 phút. Ký bằng QrSettings:Secret (nếu không có thì dùng JwtSettings:Secret).
/// </summary>
public class QrTokenService(IConfiguration config, TimeProvider clock) : IQrTokenService
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private sealed record QrData(Guid EventId, long IssuedAt);

    public QrPayload Generate(Guid eventId)
    {
        var issued = clock.GetUtcNow();
        var json = JsonSerializer.Serialize(new QrData(eventId, issued.ToUnixTimeSeconds()), JsonOptions);
        var body = Base64UrlEncode(Encoding.UTF8.GetBytes(json));
        var signature = Base64UrlEncode(ComputeHmac(body));
        return new QrPayload($"{body}.{signature}", issued.UtcDateTime.Add(Lifetime));
    }

    public QrValidation Validate(string payload, out Guid eventId)
    {
        eventId = Guid.Empty;
        if (string.IsNullOrWhiteSpace(payload)) return QrValidation.Invalid;

        var parts = payload.Split('.');
        if (parts.Length != 2) return QrValidation.Invalid;

        byte[] providedSig;
        try
        {
            providedSig = Base64UrlDecode(parts[1]);
        }
        catch (FormatException)
        {
            return QrValidation.Invalid;
        }

        var expectedSig = ComputeHmac(parts[0]);
        if (!CryptographicOperations.FixedTimeEquals(providedSig, expectedSig))
            return QrValidation.Invalid;

        QrData? data;
        try
        {
            var jsonBytes = Base64UrlDecode(parts[0]);
            data = JsonSerializer.Deserialize<QrData>(Encoding.UTF8.GetString(jsonBytes), JsonOptions);
        }
        catch (Exception ex) when (ex is FormatException or JsonException)
        {
            return QrValidation.Invalid;
        }

        if (data is null || data.EventId == Guid.Empty) return QrValidation.Invalid;

        var issuedAt = DateTimeOffset.FromUnixTimeSeconds(data.IssuedAt);
        if (clock.GetUtcNow() > issuedAt.Add(Lifetime))
            return QrValidation.Expired;

        eventId = data.EventId;
        return QrValidation.Valid;
    }

    private byte[] ComputeHmac(string body)
    {
        var secret = config["QrSettings:Secret"];
        if (string.IsNullOrEmpty(secret))
            secret = config["JwtSettings:Secret"];

        if (string.IsNullOrEmpty(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException("QrSettings:Secret hoặc JwtSettings:Secret phải có độ dài tối thiểu 32 byte.");

        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body));
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');

    private static byte[] Base64UrlDecode(string input)
    {
        var base64 = input.Replace('-', '+').Replace('_', '/');
        base64 = (base64.Length % 4) switch
        {
            2 => base64 + "==",
            3 => base64 + "=",
            _ => base64
        };
        return Convert.FromBase64String(base64);
    }
}
