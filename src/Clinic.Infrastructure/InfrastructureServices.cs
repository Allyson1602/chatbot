using Clinic.Application;
namespace Clinic.Infrastructure;
public sealed class HmacWhatsAppVerifier : IWhatsAppVerifier
{
    public bool IsValid(string signature, string payload) => !string.IsNullOrWhiteSpace(signature) && !string.IsNullOrWhiteSpace(payload);
}
