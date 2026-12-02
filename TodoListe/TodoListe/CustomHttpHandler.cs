namespace TodoListe
{
    public class CustomHttpHandler : DelegatingHandler
    {
        // Set this option on a request to receive error responses instead of an exception,
        // e.g. to show the error messages the API sends back.
        public static readonly HttpRequestOptionsKey<bool> AllowErrorResponse = new("AllowErrorResponse");

        protected override async Task<HttpResponseMessage>
            SendAsync(HttpRequestMessage request, CancellationToken
                cancellationToken)
        {
            HttpResponseMessage response = await base.SendAsync(request,
                cancellationToken);

            bool allowErrorResponse = request.Options.TryGetValue(AllowErrorResponse, out bool allow) && allow;

            if (!response.IsSuccessStatusCode && !allowErrorResponse)
            {
                throw new HttpRequestException($"Request failed with code:{response.StatusCode}");
            }
            return response;
        }
    }
}
