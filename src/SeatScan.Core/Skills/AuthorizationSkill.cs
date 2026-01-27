using SeatScan.Core.Contexts;
using SeatScan.Core.Enums;

namespace SeatScan.Core.Skills;

public class AuthorizationInput
{
    public SecurityContext SecurityContext { get; set; } = null!;
    public string Resource { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public Guid? ResourceTenantId { get; set; }
}

public class AuthorizationOutput
{
    public bool IsAuthorized { get; set; }
    public string? DenialReason { get; set; }
}

public interface IAuthorizationSkill : ISkill<AuthorizationInput, AuthorizationOutput>
{
}
