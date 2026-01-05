using Avvr.Kappusta.Zoya.Domain;
using Avvr.Kappusta.Zoya.Domain.Entities;

namespace Avvr.Kappusta.Zoya.Infrastructure.Persistence;

public class AccountRepository : IAccountRepository
{
    private readonly CachedAccountRepository _cachedAccountRepository;

    public AccountRepository(CachedAccountRepository cachedAccountRepository)
        => _cachedAccountRepository = cachedAccountRepository;

    public async Task<IReadOnlyCollection<Account>> GetAccountsAsync(CancellationToken cancellationToken)
    {
        var accounts = await _cachedAccountRepository.GetAccountsAsync();

        return accounts;
    }
}