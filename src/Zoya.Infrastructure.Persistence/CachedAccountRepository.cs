using Avvr.Kappusta.Zoya.Application.Accounts.Responses;
using Avvr.Kappusta.Zoya.Domain;
using Avvr.Kappusta.Zoya.Domain.Entities;
using NRedisStack.RedisStackCommands;
using StackExchange.Redis;

namespace Avvr.Kappusta.Zoya.Infrastructure.Persistence;

public class CachedAccountRepository
{
    private const    string    CacheKey = "Accounts"; // Temporary
    private readonly IDatabase _database;

    public CachedAccountRepository(IDatabase database) => _database = database;

    public async Task<IReadOnlyCollection<Account>> GetAccountsAsync()
    {
        await AddAccountsAsync(Account.Create("dupe", Currency.Pln));
        var json = _database.JSON();

        return await json.GetAsync<List<Account>>(CacheKey) ?? [];
    }

    public async Task<IReadOnlyCollection<Account>> AddAccountsAsync(Account account)
    {
        var json = _database.JSON();

        var accounts = await json.GetAsync<List<Account>>(CacheKey) ?? [];

        accounts.Add(account);

        await json.SetAsync(CacheKey, "$", accounts);
        return accounts;
    }
}