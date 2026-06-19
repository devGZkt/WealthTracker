public class LoggingHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Console.WriteLine("================ OUTGOING REQUEST ================");
        Console.WriteLine($"{request.Method} {request.RequestUri}");

        // 1. Print Request Headers
        Console.WriteLine("--- Request Headers ---");
        foreach (var header in request.Headers)
        {
            Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
        }

        // 2. Print Content Headers & Body (if any)
        if (request.Content != null)
        {
            foreach (var header in request.Content.Headers)
            {
                Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
            }

            Console.WriteLine("--- Request Body ---");
            string body = await request.Content.ReadAsStringAsync(cancellationToken);
            Console.WriteLine(body);
        }
        Console.WriteLine("==================================================");

        // Let the request proceed to the server
        return await base.SendAsync(request, cancellationToken);
    }
}
