using System.Net;
using System.Net.Http.Json;
using MSRFinancialEngine.Domain;
using MSRFinancialEngine.Domain.Entities;

namespace MSRFinancialEngine.Tests.Api;

public class CompanyIsolationApiTests : IClassFixture<ApiTestFactory>
{
    private readonly ApiTestFactory _factory;
    private readonly Guid _companyA = Guid.NewGuid();
    private readonly Guid _companyB = Guid.NewGuid();

    public CompanyIsolationApiTests(ApiTestFactory factory)
    {
        _factory = factory;

        _factory.SeedDatabase((context, _) =>
        {
            if (context.Companies.Any(c => c.Id == _companyA))
                return;

            context.Companies.AddRange(
                new Company { Id = _companyA, Name = "Empresa A", BaseCurrencyCode = "BRL" },
                new Company { Id = _companyB, Name = "Empresa B", BaseCurrencyCode = "BRL" });

            var sourceA = new Source { CompanyId = _companyA, Name = "Fonte A", Type = SourceType.BankStatementCsv };
            var sourceB = new Source { CompanyId = _companyB, Name = "Fonte B", Type = SourceType.ErpJson };
            context.Sources.AddRange(sourceA, sourceB);

            context.CanonicalTransactions.AddRange(
                new CanonicalTransaction
                {
                    CompanyId = _companyA, SourceId = sourceA.Id, Amount = 100m, CurrencyCode = "BRL",
                    TransactionDate = new DateTime(2026, 1, 10), Description = "SEGREDO DA EMPRESA A", Hash = "ha"
                },
                new CanonicalTransaction
                {
                    CompanyId = _companyB, SourceId = sourceB.Id, Amount = 200m, CurrencyCode = "BRL",
                    TransactionDate = new DateTime(2026, 1, 10), Description = "SEGREDO DA EMPRESA B", Hash = "hb"
                });
        });
    }

    [Fact]
    public async Task User_only_sees_transactions_of_the_company_in_their_token()
    {
        var user = _factory.AddUser(UserRole.Approver, "Senha@12345", companyId: _companyA);
        var client = await _factory.CreateAuthenticatedClientAsync(user, "Senha@12345");

        var page = await client.GetFromJsonAsync<PagedResponse<TransactionDto>>(
            $"/api/transactions?companyId={_companyA}");

        Assert.Single(page!.Items);
        Assert.Equal("SEGREDO DA EMPRESA A", page.Items[0].Description);
    }

    [Fact]
    public async Task Querying_another_company_by_id_returns_nothing()
    {
        var user = _factory.AddUser(UserRole.Approver, "Senha@12345", companyId: _companyA);
        var client = await _factory.CreateAuthenticatedClientAsync(user, "Senha@12345");

        var page = await client.GetFromJsonAsync<PagedResponse<TransactionDto>>(
            $"/api/transactions?companyId={_companyB}");

        Assert.Empty(page!.Items);
    }

    [Fact]
    public async Task Company_header_is_ignored_for_non_admin_users()
    {
        var user = _factory.AddUser(UserRole.Approver, "Senha@12345", companyId: _companyA);
        var client = await _factory.CreateAuthenticatedClientAsync(user, "Senha@12345");
        client.DefaultRequestHeaders.Add("X-Company-Id", _companyB.ToString());

        var page = await client.GetFromJsonAsync<PagedResponse<TransactionDto>>(
            $"/api/transactions?companyId={_companyB}");

        Assert.Empty(page!.Items);
    }

    [Fact]
    public async Task Corporate_admin_can_scope_to_a_company_through_the_header()
    {
        var admin = _factory.AddUser(UserRole.Admin, "Senha@12345", companyId: null);
        var client = await _factory.CreateAuthenticatedClientAsync(admin, "Senha@12345");
        client.DefaultRequestHeaders.Add("X-Company-Id", _companyB.ToString());

        var page = await client.GetFromJsonAsync<PagedResponse<TransactionDto>>(
            $"/api/transactions?companyId={_companyB}");

        Assert.Single(page!.Items);
        Assert.Equal("SEGREDO DA EMPRESA B", page.Items[0].Description);
    }

    [Fact]
    public async Task User_and_company_lists_are_scoped_to_the_token_company()
    {
        var userA = _factory.AddUser(UserRole.Approver, "Senha@12345", companyId: _companyA);
        var userB = _factory.AddUser(UserRole.Approver, "Senha@12345", companyId: _companyB);
        var client = await _factory.CreateAuthenticatedClientAsync(userA, "Senha@12345");

        var users = await client.GetFromJsonAsync<PagedResponse<UserDto>>("/api/users");
        Assert.Single(users!.Items);
        Assert.Equal(userA.Id, users.Items[0].Id);

        var otherUser = await client.GetAsync($"/api/users/{userB.Id}");
        Assert.Equal(HttpStatusCode.NotFound, otherUser.StatusCode);

        var companies = await client.GetFromJsonAsync<PagedResponse<CompanyDto>>("/api/companies");
        Assert.Single(companies!.Items);
        Assert.Equal(_companyA, companies.Items[0].Id);
    }

    [Fact]
    public async Task Authenticated_non_admin_without_company_scope_is_forbidden()
    {
        var user = _factory.AddUser(UserRole.Approver, "Senha@12345", allowUnscoped: true);
        var client = await _factory.CreateAuthenticatedClientAsync(user, "Senha@12345");

        var response = await client.GetAsync($"/api/transactions?companyId={_companyA}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Tenant_users_cannot_mutate_global_or_other_company_resources()
    {
        var user = _factory.AddUser(UserRole.Admin, "Senha@12345", companyId: _companyA);
        var client = await _factory.CreateAuthenticatedClientAsync(user, "Senha@12345");

        var createCompany = await client.PostAsJsonAsync("/api/companies", new
        {
            name = "Outra empresa", taxId = "22222222222222", baseCurrencyCode = "BRL"
        });
        var createRate = await client.PostAsJsonAsync("/api/exchangerates", new
        {
            currencyCode = "USD", baseCurrencyCode = "BRL", date = "2026-01-01", rateToBase = 5m
        });
        var auditExport = await client.GetAsync("/api/reports/audit-export?from=2026-01-01&to=2026-12-31");
        var createSource = await client.PostAsJsonAsync("/api/sources", new
        {
            companyId = _companyB, name = "Fonte cruzada", type = 0, configJson = "{}"
        });
        var createRule = await client.PostAsJsonAsync("/api/matchingrules", new
        {
            companyId = _companyB, name = "Regra cruzada", type = 0, configJson = "{}", priority = 1
        });

        Assert.Equal(HttpStatusCode.Forbidden, createCompany.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, createRate.StatusCode);
        Assert.True(auditExport.StatusCode == HttpStatusCode.Forbidden,
            $"Expected audit export to be forbidden, got {auditExport.StatusCode}: {await auditExport.Content.ReadAsStringAsync()}");
        Assert.Equal(HttpStatusCode.Forbidden, createSource.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, createRule.StatusCode);
    }

    [Fact]
    public async Task Listing_is_paginated_and_page_size_is_capped()
    {
        var admin = _factory.AddUser(UserRole.Admin, "Senha@12345");
        var client = await _factory.CreateAuthenticatedClientAsync(admin, "Senha@12345");

        var page = await client.GetFromJsonAsync<PagedResponse<CompanyDto>>("/api/companies?page=1&pageSize=99999");

        Assert.Equal(200, page!.PageSize);
        Assert.True(page.TotalItems >= 2);
    }

    private record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalItems, int TotalPages);
    private record TransactionDto(Guid Id, string Description, decimal Amount);
    private record CompanyDto(Guid Id, string Name);
    private record UserDto(Guid Id, string Name, string Email, string Role, decimal? ApprovalLimitAmount, Guid? CompanyId, bool Active);
}
