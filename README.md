# RevolutionAPI for .NET

[API Documentation](https://api.revolutionpos.co.uk/docs) · [OpenAPI Contract](https://api.revolutionpos.co.uk/openapi.json) · [GitHub Releases](https://github.com/GromfrogRyan/RevolutionAPI-DotNet/releases)

This .NET 8 class library is written in Visual Basic and can be used by VB.NET, C# and F# applications. The example uses VB.NET. It uses the .NET runtime libraries and has no external dependencies.

## Quick Start

Install the .NET 8 SDK. Run these commands in a directory where you want to create a sample application.

```sh
git clone --branch v1.3.0 https://github.com/GromfrogRyan/RevolutionAPI-DotNet.git
dotnet new console --language 'VB' --framework net8.0 --name Sample
dotnet add Sample/Sample.vbproj reference RevolutionAPI-DotNet/src/RevolutionAPI.DotNet.vbproj
```

In **HQ → Integrations → RevolutionAPI**, issue a key for your shop with **Read Products** selected. Load it privately into the `REVOLUTION_KEY` environment variable. Keep keys out of source files and logs. This call reads your shop’s published products and uses one request from its allowance.

Replace `Sample/Program.vb` with the following code and run `dotnet run --project Sample`.

```vbnet
Imports RevolutionAPI.DotNet

Module Program
    Sub Main()
        RunAsync().GetAwaiter().GetResult()
    End Sub

    Private Async Function RunAsync() As Task
        Dim key = Environment.GetEnvironmentVariable("REVOLUTION_KEY")
        If String.IsNullOrWhiteSpace(key) Then Throw New InvalidOperationException("Missing REVOLUTION_KEY.")
        Using api As New RevolutionClient(key)
            Dim products = Await api.ListProductsAsync(1)
            For Each item In products.Data
                Console.WriteLine($"{item.Name}   £{item.PricePence / 100D:F2}")
            Next
        End Using
    End Function
End Module
```

## Query Categories and Try a Sandbox Write

Reuse the authenticated client above with the categories and sandbox permissions. The first call reads real category IDs and names with pagination totals. The second creates a fictional customer in the key's sandbox. To use sample data throughout, change `categories` to `sandbox/categories` in the first call.

```vb
Dim query = New System.Collections.Generic.Dictionary(Of String, String) From {
    {"fields", "id,name"}, {"meta", "true"}
}
Dim categories = Await api.CallApiAsync("GET", "categories", query)
Dim created = Await api.CallApiAsync("POST", "sandbox/customers", Nothing,
    New With {.name = "Example"}, "customer-041")
```

Pass a path relative to `/v1/`, such as `products/42`. GET accepts unencoded query values. Use `page` and `per_page` to paginate, `sort` with `order` for sorting and comma-separated `fields` or `ids` to select records. For products, `include=stock,images,promotions` needs the corresponding permissions on live data. The response preserves the full JSON envelope. See the [operation list](sdk.json) and [API documentation](https://api.revolutionpos.co.uk/docs) for supported parameters.

For POST and PATCH, leave the query empty and send a JSON object. Give each new write a unique `Idempotency-Key` of 8–100 ASCII letters, digits or `._:-`. Retry the same path and method with the same key and identical JSON bytes. Reusing the key for a different request returns HTTP 409. The JSON limit is 128 KiB, or 3 MiB for image uploads including base64. Quotes require no idempotency key. Keep using the event helper for incoming events.

## API Calls

| Method | HTTP Operation | Shop Permission |
| --- | --- | --- |
| `GetStatusAsync()` | GET /v1/status | Public |
| `ListProductsAsync(page)` | GET /v1/products | Read Products (`products`) |
| `GetProductAsync(id)` | GET /v1/products/{id} | Read Products (`products`) |
| `ListSalesAsync(page)` | GET /v1/sales | Read Sales (`sales`) |
| `GetSaleAsync(id)` | GET /v1/sales/{id} | Read Sales (`sales`) |
| `ListTransactionsAsync(page)` | GET /v1/transactions | Read Transactions (`transactions`) |
| `GetTransactionAsync(id)` | GET /v1/transactions/{id} | Read Transactions (`transactions`) |
| `ListRecipesAsync(page)` | GET /v1/recipes | Read Recipes (`recipes`) |
| `GetRecipeAsync(id)` | GET /v1/recipes/{id} | Read Recipes (`recipes`) |
| `ListCustomersAsync(page)` | GET /v1/customers | Read Customers (`customers`) |
| `GetCustomerAsync(id)` | GET /v1/customers/{id} | Read Customers (`customers`) |
| `ListStockLevelsAsync(page)` | GET /v1/stock | Read Stock (`stock`) |
| `GetStockLevelAsync(id)` | GET /v1/stock/{id} | Read Stock (`stock`) |
| `ListOrdersAsync(page)` | GET /v1/orders | Read Orders (`orders`) |
| `GetOrderAsync(id)` | GET /v1/orders/{id} | Read Orders (`orders`) |
| `ListPromotionsAsync(page)` | GET /v1/promotions | Read Promotions (`promotions`) |
| `GetPromotionAsync(id)` | GET /v1/promotions/{id} | Read Promotions (`promotions`) |
| `SubmitEventAsync(id, type, data)` | POST /v1/webhooks | Submit to Inbox (`incoming`) |

Reuse one client per key and dispose of it when finished. For service checks you can use `New RevolutionClient()`. Status calls always omit the key.

Lists start at page 1 and return up to 50 items in `Data`. While `More` is true, request `PageNumber + 1` up to page 100000. Restart a product import if `Version` changes between pages. Money is in pence. A missing historical `NetPence` is unknown. Ingredient quantities are decimals.

## Find a Record or Filter a List

Each lookup takes a positive integer ID. Use the product ID to look up a stock level. Read the record from `Data` and the optional catalogue version from `Version`. A 404 means the record was unavailable to this shop.

All eight list methods also accept an `IReadOnlyDictionary(Of String, String)` after the page number. Supply plain values and the SDK handles UTF-8 encoding. Pass the same filters on each subsequent page. Keep `page` outside the filters. Use `per_page` to request 1–50 records. Use `true` or `false` for Boolean fields. Unsupported filters return HTTP 422 with `invalid_filter`. Check the [API documentation](https://api.revolutionpos.co.uk/docs) for fields and values accepted by each endpoint.

Use these calls with the client from Quick Start. Replace the sample values with ones from your shop. The last call also needs **Read Stock** and RevolutionInventory.

```vbnet
Dim filters As New Dictionary(Of String, String) From {
    {"q", "Flat White"},
    {"sku", "COFFEE-FW"},
    {"classification_id", "3"},
    {"min_price_pence", "100"}
}
Dim matches = Await api.ListProductsAsync(1, filters)
If matches.Data.Count > 0 Then
    Dim product = Await api.GetProductAsync(matches.Data(0).Id)
    Console.WriteLine(product.Data.Name)
End If
Dim soldOut = Await api.ListStockLevelsAsync(1, New Dictionary(Of String, String) From {{"out_of_stock", "true"}})
```

Product results now include published selling options, modifiers, channels and photo IDs when available. Missing allergen codes mean the declaration is unknown. Sale and order lines can include pack quantities. Additional fields are optional so clients can also read earlier responses.

Ultimate includes customer, stock, order and promotion reads by default. Shop overrides still apply. Grant each key only the permissions it needs. Keep contact details and customer searches private.

Stock levels can have no known cap. In that case available units are null. Check the sold-out flag for the smallest pack and restart paging if the catalogue version changes. Promotions require RevolutionPromotions. Check the effective dates and qualifying items. Percentage values are in basis points and monetary values are in pence.

## Submit an Event

For event delivery use a key with **Submit to Inbox** selected. This optional call delivers a real event to your shop’s inbox. A matching published workflow can act on it. Use a unique ID for each new event and keep that ID when retrying.

```vbnet
Dim receipt = Await api.SubmitEventAsync("stock-01", "stock.checked", New With {.sku = "BREAD", .count = 12})
```

An event ID and type each accept 1–80 letters A–Z or a–z, digits, dots, dashes, underscores and colons. Send a JSON object or array as data. Each path through `data` may contain up to 22 arrays or objects, including the root of `data`. The entire JSON request must fit in 16,384 UTF-8 bytes. `Status` is `received` for a new event or `duplicate` for one already recorded.

## Errors and Timeouts

Catch `RevolutionException` to inspect `StatusCode`, `ErrorCode` and `RetryAfter`. Check your key on 401, check its permissions and plan on 403, and wait for the supplied delay on 429. The client uses HTTPS, rejects redirects and makes no application-level retries. Network failures raise `HttpRequestException`. Timeouts and cancellations raise `OperationCanceledException`. Invalid JSON raises `JsonException`.

The second constructor argument accepts a positive `TimeSpan`, defaulting to 15 seconds. Each method takes an optional final `CancellationToken`.

## Test Locally

Run these commands from the repository root. The tests use an in-memory HTTP handler and require no shop key.

```sh
dotnet run --project tests
dotnet pack src --configuration Release
```

[API reference and examples](https://api.revolutionpos.co.uk/docs) · [Postman collection](https://api.revolutionpos.co.uk/docs?download=postman)
