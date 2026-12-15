using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;

namespace DesignApp.Application.UseCases;

/// <summary>Shows a design to everyone in the gallery, or takes it out again.</summary>
/// <param name="designs">Loads and saves the design.</param>
/// <param name="currentUser">Whose designs may be changed.</param>
/// <param name="clock">Stamps the change.</param>
public sealed class SetDesignPublic(IDesignRepository designs, ICurrentUser currentUser, TimeProvider clock)
{
    /// <summary>Makes the design public or private.</summary>
    /// <param name="id">The design.</param>
    /// <param name="isPublic">Whether it should be public.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The design, or <c>null</c> when the user has no such design.</returns>
    public async Task<Design?> HandleAsync(Guid id, bool isPublic, CancellationToken cancellationToken)
    {
        var design = await designs.FindAsync(id, currentUser.Id, cancellationToken);

        if (design is null)
        {
            return null;
        }

        design.SetPublic(isPublic, clock.GetUtcNow());
        await designs.SaveChangesAsync(cancellationToken);

        return design;
    }
}
