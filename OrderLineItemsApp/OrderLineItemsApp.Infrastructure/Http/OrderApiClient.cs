using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OrderLineItemsApp.Application.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;

namespace OrderLineItemsApp.Infrastructure.Http
{
    public class OrderApiClient : IOrderApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<OrderApiClient> _logger;
        private readonly OrderApiSettings _settings;

        public OrderApiClient(
            HttpClient httpClient,
            IOptions<OrderApiSettings> settings,
            ILogger<OrderApiClient> logger)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task UpdateOrderStatusAsync(
            Guid orderId, 
            string status, 
            string correlationId, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Put, $"/api/orders/{orderId}/status");
                request.Headers.Add("Idempotency-Key", correlationId);
                request.Headers.Add("X-Correlation-Id", correlationId);
                
                var payload = new { status };
                request.Content = JsonContent.Create(payload);

                _logger.LogInformation(
                    "Updating order status via API. OrderId: {OrderId}, Status: {Status}, CorrelationId: {CorrelationId}",
                    orderId, status, correlationId);

                var response = await _httpClient.SendAsync(request, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation(
                        "Successfully updated order status. OrderId: {OrderId}, Status: {Status}",
                        orderId, status);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    _logger.LogWarning(
                        "Order status update conflict (idempotent request). OrderId: {OrderId}, Status: {Status}",
                        orderId, status);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError(
                        "Failed to update order status. OrderId: {OrderId}, StatusCode: {StatusCode}, Error: {Error}",
                        orderId, response.StatusCode, errorContent);
                    response.EnsureSuccessStatusCode();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Exception calling order API. OrderId: {OrderId}, Status: {Status}",
                    orderId, status);
                throw;
            }
        }
    }

    public class OrderApiSettings
    {
        public string BaseUrl { get; set; } = "http://localhost:5000";
        public int TimeoutSeconds { get; set; } = 30;
    }
}
