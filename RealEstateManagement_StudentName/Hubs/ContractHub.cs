using Microsoft.AspNetCore.SignalR;

namespace RealEstateManagement_StudentName.Hubs
{
    public class ContractHub : Hub
    {
        public async Task NotifyContractDeleted()
        {
            await Clients.All.SendAsync("ContractDeleted");
        }
    }
}
