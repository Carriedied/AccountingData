using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Moq;

namespace Infrastructure.Data;

public class DbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        
        var connectionString = "Host=localhost;Port=5432;Database=DataAccounting;Username=postgres;Password=123456";
        
        optionsBuilder.UseNpgsql(connectionString);


        var tenantProviderMock = new Mock<ITenantProvider>();
        tenantProviderMock.Setup(x => x.GetTenantId()).Returns(Guid.Empty);

        var publisherMock = new Mock<IPublisher>();

        return new ApplicationDbContext(optionsBuilder.Options, tenantProviderMock.Object, publisherMock.Object);
    }
}