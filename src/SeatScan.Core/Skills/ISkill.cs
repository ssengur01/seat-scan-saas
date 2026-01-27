namespace SeatScan.Core.Skills;

public interface ISkill<TInput, TOutput>
{
    string Name { get; }
    string Description { get; }
    Task<TOutput> ExecuteAsync(TInput input, CancellationToken cancellationToken = default);
}
