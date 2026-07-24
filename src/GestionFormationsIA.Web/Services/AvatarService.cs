using Microsoft.Extensions.Options;

namespace GestionFormationsIA.Web.Services;

public class AnamOptions
{
    public bool Enabled { get; set; }
    public string? AgentId { get; set; }
}

public record AvatarSession(bool IsConfigured, string? AgentId, string Message);

public interface IAvatarService
{
    Task<AvatarSession> CreateSessionAsync(string moduleTitle);
}

public class AvatarService(IOptions<AnamOptions> options) : IAvatarService
{
    public Task<AvatarSession> CreateSessionAsync(string moduleTitle)
    {
        var config = options.Value;
        var configured = config.Enabled && !string.IsNullOrWhiteSpace(config.AgentId);
        var message = configured
            ? $"Le formateur vocal est prêt pour le module « {moduleTitle} »."
            : "Le formateur IA est temporairement indisponible. Activez Anam et renseignez un AgentId publié dans la configuration de l’application.";

        return Task.FromResult(new AvatarSession(configured, configured ? config.AgentId : null, message));
    }
}
