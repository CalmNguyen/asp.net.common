using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NNPN.Framework.Helpers;

namespace NNPN.Framework.Internal.Service
{
    public class ServiceManager
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ServiceManager(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public void InitializeHelper()
        {
            var scope = _scopeFactory.CreateScope();

            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            AppHelpers.Initialize(configuration);
        }
    }
    //public class InitializationService : IHostedService
    //{
    //    private readonly IServiceScopeFactory _serviceScopeFactory;

    //    public InitializationService(IServiceScopeFactory serviceScopeFactory)
    //    {
    //        _serviceScopeFactory = serviceScopeFactory;
    //    }

    //    public async Task StartAsync(CancellationToken cancellationToken)
    //    {
    //        using (var scope = _serviceScopeFactory.CreateScope())
    //        {
    //            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    //            AppHelpers.Initialize(configuration);
    //        }
    //    }

    //    public Task StopAsync(CancellationToken cancellationToken)
    //    {
    //        return Task.CompletedTask;
    //    }
    //}
}