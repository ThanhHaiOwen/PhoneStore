using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace PhoneStore.Services
{
    public class VoucherCleanupService : BackgroundService
    {
        private readonly IServiceProvider _sp;
        public VoucherCleanupService(IServiceProvider sp) => _sp = sp;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _sp.CreateScope())
                {
                    var service = scope.ServiceProvider.GetRequiredService<IVoucherService>();
                    await service.DeactivateExpiredAsync();
                }
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
        }
    }
} 