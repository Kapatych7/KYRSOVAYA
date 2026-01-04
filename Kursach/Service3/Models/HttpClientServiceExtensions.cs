namespace TicketService.Models
{
    public static class HttpClientServiceExtensions
    {
        public static IServiceCollection AddEventServiceHttpClient(this IServiceCollection services)
        {
            services.AddHttpClient("EventService", client =>
            {
                client.BaseAddress = new Uri("http://localhost:5125");
                client.DefaultRequestHeaders.Add("X-Service-Key", "TicketServiceSecretKey123");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            return services;
        }
    }
}
