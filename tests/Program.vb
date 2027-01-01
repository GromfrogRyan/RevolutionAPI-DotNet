Imports System.Net
Imports System.Net.Http
Imports System.Text.Json
Imports System.Threading
Imports RevolutionAPI.DotNet

Module Program
    Sub Main()
        RunAsync().GetAwaiter().GetResult()
    End Sub

    Private Async Function RunAsync() As Task
        Dim mock As New LocalHandler()
        Using api As New RevolutionClient(mock, "mock-key")
            mock.Expect("/v1/status", "{""service"":""RevolutionAPI"",""version"":1}")
            Check((Await api.GetStatusAsync()).Version = 1)
            mock.Expect("/v1/products?page=1", "{""data"":[{""id"":42,""name"":""Flat White"",""price_pence"":245}],""page"":1,""more"":true,""version"":3}")
            Dim first = Await api.ListProductsAsync()
            Check(first.More AndAlso first.Version.GetValueOrDefault() = 3 AndAlso first.Data.Single().PricePence = 245)
            mock.Expect("/v1/products?page=2", "{""data"":[],""page"":2,""more"":false,""version"":3}")
            Check(Not (Await api.ListProductsAsync(first.PageNumber + 1)).More)
            mock.Expect("/v1/sales?page=1", "{""data"":[{""id"":88,""reference"":""TR-0810"",""sold_at"":null,""sku"":""FW"",""name"":""Flat White"",""quantity"":2,""gross_pence"":490,""net_pence"":null}],""page"":1,""more"":false}")
            Check(Not (Await api.ListSalesAsync()).Data.Single().NetPence.HasValue)
            mock.Expect("/v1/transactions?page=100000", "{""data"":[{""id"":37,""reference"":""TR-0810"",""total_pence"":490,""created_at"":null,""method"":""cash"",""tip_pence"":50,""state"":""paid""}],""page"":100000,""more"":false}")
            Check((Await api.ListTransactionsAsync(100000)).Data.Single().TipPence = 50)
            mock.Expect("/v1/recipes?page=1", "{""data"":[{""id"":4,""name"":""Flat White"",""revision"":2,""updated_at"":null,""ingredients"":[{""recipe_id"":4,""name"":""Coffee"",""quantity"":""18.000"",""unit"":""g""},{""recipe_id"":4,""name"":""Milk"",""quantity"":125.5,""unit"":""ml""}]}],""page"":1,""more"":false}")
            Check((Await api.ListRecipesAsync()).Data.Single().Ingredients.Sum(Function(i) i.Quantity) = 143.5D)
            mock.Expect("/v1/customers?page=1", "{""data"":[{""id"":32,""name"":""Example Customer"",""email"":""customer@example.com"",""phone"":""+44 1632 960123"",""updated_at"":""2026-10-08 10:21:00""}],""page"":1,""more"":false}")
            Check((Await api.ListCustomersAsync()).Data.Single().Email = "customer@example.com")
            mock.Expect("/v1/stock?page=1", "{""data"":[{""product_id"":24,""sku"":""COFFEE-FW"",""name"":""Flat White"",""tracked"":true,""available_units"":6,""minimum_units"":1,""out_of_stock"":false}],""page"":1,""more"":false,""version"":7}")
            Check((Await api.ListStockLevelsAsync()).Data.Single().AvailableUnits.Value = 6)
            mock.Expect("/v1/stock?page=2", "{""data"":[{""product_id"":24,""sku"":""COFFEE-FW"",""name"":""Flat White"",""tracked"":false,""available_units"":null,""minimum_units"":1,""out_of_stock"":false}],""page"":2,""more"":false,""version"":7}")
            Check(Not (Await api.ListStockLevelsAsync(2)).Data.Single().AvailableUnits.HasValue)
            mock.Expect("/v1/orders?page=1", "{""data"":[{""id"":88,""reference"":""TR-0810-00010001"",""source"":""pos"",""state"":""ready"",""customer_id"":32,""total_pence"":490,""created_at"":""2026-10-08 11:23:05"",""updated_at"":""2026-10-08 11:25:00"",""items"":[{""product_id"":24,""name"":""Flat White"",""quantity"":2}]}],""page"":1,""more"":false}")
            Check((Await api.ListOrdersAsync()).Data.Single().Items.Single().Quantity.Value = 2)
            mock.Expect("/v1/promotions?page=1", "{""data"":[{""id"":18,""name"":""Autumn Coffee"",""kind"":""percent"",""value"":1250,""minimum"":1,""product_id"":24,""classification_id"":null,""selling_option"":null,""starts_on"":""2026-10-01"",""ends_on"":""2026-10-31"",""active"":true,""in_effect"":true,""updated_at"":""2026-10-01 08:00:00""}],""page"":1,""more"":false}")
            Check((Await api.ListPromotionsAsync()).Data.Single().InEffect = True)

            Using records = JsonDocument.Parse(System.IO.File.ReadAllBytes(System.IO.Path.Combine(AppContext.BaseDirectory, "records.json")))
                Dim record As Func(Of String, String) = Function(name) records.RootElement.GetProperty(name).GetRawText()
                mock.Expect("/v1/products/42", record("products"))
                Dim product = Await api.GetProductAsync(42)
                mock.Expect("/v1/sales/88", record("sales"))
                Dim sale = Await api.GetSaleAsync(88)
                mock.Expect("/v1/transactions/37", record("transactions"))
                Dim payment = Await api.GetTransactionAsync(37)
                mock.Expect("/v1/recipes/4", record("recipes"))
                Dim recipe = Await api.GetRecipeAsync(4)
                mock.Expect("/v1/customers/32", record("customers"))
                Dim customer = Await api.GetCustomerAsync(32)
                mock.Expect("/v1/stock/24", record("stock"))
                Dim stockLevel = Await api.GetStockLevelAsync(24)
                mock.Expect("/v1/orders/88", record("orders"))
                Dim orderRecord = Await api.GetOrderAsync(88)
                mock.Expect("/v1/promotions/18", record("promotions"))
                Dim promotion = Await api.GetPromotionAsync(18)

                Check(product.Version.Value = 3 AndAlso product.Data.Modifiers.Single().Choice.Min.Value = 1)
                Check(product.Data.Modifiers.Single().IsDefault.Value AndAlso product.Data.SellingOptions.Single().ScanCode = "001")
                Check(product.Data.ContainsCodes Is Nothing AndAlso product.Data.MayContainCodes.Single() = "gluten")
                Check(sale.Data.OrderId.Value = 37 AndAlso payment.Data.CashPence.Value = 490 AndAlso Not payment.Data.CardPence.HasValue)
                Check(recipe.Data.Ingredients.First().IngredientId.Value = 7 AndAlso customer.Data.CreatedAt = "2026-10-01 09:00:00")
                Check(stockLevel.Version.Value = 7 AndAlso stockLevel.Data.ProductId = 24 AndAlso Not stockLevel.Data.LowStock.Value)
                Check(orderRecord.Data.Items.Single().LinePence.Value = 490 AndAlso promotion.Data.ShowOnShelf.Value)
                mock.Expect("/v1/products/1", record("products"))
                Await Throws(Of JsonException)(Function() api.GetProductAsync(1))
            End Using
            mock.Expect("/v1/products/1", "{""data"":null}")
            Await Throws(Of JsonException)(Function() api.GetProductAsync(1))
            mock.Expect("/v1/stock/1", "{""error"":""not_found""}", 404)
            Check((Await Throws(Of RevolutionException)(Function() api.GetStockLevelAsync(1))).ErrorCode = "not_found")
            Await Throws(Of ArgumentOutOfRangeException)(Function() api.GetProductAsync(0))
            Await Throws(Of ArgumentOutOfRangeException)(Function() api.GetStockLevelAsync(-1))

            Const emptyPage As String = "{""data"":[],""page"":2,""more"":false,""version"":3}"
            mock.Expect("/v1/products?page=2&q=T%C3%A9a%20%2B%20%26page%3D7%23%3F%2F%25&sku=001&classification_id=7&min_price_pence=100", emptyPage)
            Check((Await api.ListProductsAsync(2, New Dictionary(Of String, String) From {{"q", "Téa + &page=7#?/%"}, {"sku", "001"}, {"classification_id", "7"}, {"min_price_pence", "100"}})).PageNumber = 2)
            mock.Expect("/v1/sales?page=2&order_id=37", emptyPage)
            Check((Await api.ListSalesAsync(2, New Dictionary(Of String, String) From {{"order_id", "37"}})).PageNumber = 2)
            mock.Expect("/v1/transactions?page=2&method=cash", emptyPage)
            Check((Await api.ListTransactionsAsync(2, New Dictionary(Of String, String) From {{"method", "cash"}})).PageNumber = 2)
            mock.Expect("/v1/recipes?page=2&ingredient_id=7", emptyPage)
            Check((Await api.ListRecipesAsync(2, New Dictionary(Of String, String) From {{"ingredient_id", "7"}})).PageNumber = 2)
            mock.Expect("/v1/customers?page=2&q=Example%20Customer", emptyPage)
            Check((Await api.ListCustomersAsync(2, New Dictionary(Of String, String) From {{"q", "Example Customer"}})).PageNumber = 2)
            mock.Expect("/v1/stock?page=2&out_of_stock=true", emptyPage)
            Check((Await api.ListStockLevelsAsync(2, New Dictionary(Of String, String) From {{"out_of_stock", "true"}})).PageNumber = 2)
            mock.Expect("/v1/orders?page=2&state=ready", emptyPage)
            Check((Await api.ListOrdersAsync(2, New Dictionary(Of String, String) From {{"state", "ready"}})).PageNumber = 2)
            mock.Expect("/v1/promotions?page=2&in_effect=false", emptyPage)
            Check((Await api.ListPromotionsAsync(2, New Dictionary(Of String, String) From {{"in_effect", "false"}})).PageNumber = 2)

            mock.Expect("/v1/orders?page=2", emptyPage)
            Await api.ListOrdersAsync(2, Nothing)
            For Each reserved In New String() {"page", "PAGE", "page[]", "q&page"}
                Dim badFilters = New Dictionary(Of String, String) From {{reserved, "7"}}
                Await Throws(Of ArgumentException)(Function() api.ListOrdersAsync(2, badFilters))
            Next
            mock.Expect("/v1/orders?page=1&unknown=1", "{""error"":""invalid_filter""}", 422)
            Dim filterError = Await Throws(Of RevolutionException)(Function() api.ListOrdersAsync(1, New Dictionary(Of String, String) From {{"unknown", "1"}}))
            Check(filterError.ErrorCode = "invalid_filter")

            mock.Expect("/v1/webhooks", "{""status"":""received""}", 202)
            Check((Await api.SubmitEventAsync("ticket-42", "kitchen.ready", New With {.order_id = 42})).Status = "received")
            mock.Expect("/v1/webhooks", "{""status"":""duplicate""}")
            Check((Await api.SubmitEventAsync("ticket-42", "kitchen.ready", New With {.order_id = 42})).Status = "duplicate")

            ' 22 containers inside data are accepted. Adding one object around it is refused.
            Dim nested = New String("["c, 22) & "0" & New String("]"c, 22)
            Using nestedJson = JsonDocument.Parse(nested)
                mock.ExpectedEvent = "{""id"":""id"",""type"":""test"",""data"":" & nested & "}"
                mock.Expect("/v1/webhooks", "{""status"":""received""}", 202)
                Await api.SubmitEventAsync("id", "test", nestedJson.RootElement)
                Await Throws(Of ArgumentException)(Function() api.SubmitEventAsync("id", "test", New With {.extra = nestedJson.RootElement}))
            End Using
            ' The envelope and quotes take 37 bytes. 8173 two-byte characters and one ASCII byte fill the rest.
            Dim full = New String("é"c, 8173) & "a"
            mock.ExpectedEvent = "{""id"":""id"",""type"":""test"",""data"":[""" & full & """]}"
            mock.Expect("/v1/webhooks", "{""status"":""received""}", 202)
            Await api.SubmitEventAsync("id", "test", New String() {full})
            Await Throws(Of ArgumentException)(Function() api.SubmitEventAsync("id", "test", New String() {full & "b"}))
            mock.Expect("/v1/products?page=1", "{""error"":""mock-key"",""detail"":""private-detail""}", 403)
            Dim denied = Await Throws(Of RevolutionException)(Function() api.ListProductsAsync())
            Check(denied.ErrorCode Is Nothing AndAlso Not denied.ToString().Contains("mock-key") AndAlso Not denied.ToString().Contains("private-detail"))
            mock.Expect("/v1/sales?page=1", "{""data"":[],""page"":""mock-key"",""more"":false}")
            Dim invalid = Await Throws(Of JsonException)(Function() api.ListSalesAsync())
            Check(Not invalid.ToString().Contains("mock-key"))

            mock.Expect("/v1/products?page=1", "{""error"":""rate_limited""}", 429)
            Dim limited = Await Throws(Of RevolutionException)(Function() api.ListProductsAsync())
            Check(limited.StatusCode.GetValueOrDefault() = HttpStatusCode.TooManyRequests AndAlso limited.ErrorCode = "rate_limited")
            Check(limited.RetryAfter.GetValueOrDefault() = TimeSpan.FromSeconds(60))
            mock.Expect("/v1/products?page=1", "ignored", 302)
            Dim redirect = Await Throws(Of RevolutionException)(Function() api.ListProductsAsync())
            Check(redirect.StatusCode.GetValueOrDefault() = HttpStatusCode.Redirect)
            mock.Expect("/v1/sales?page=1", "{""data"":[],""page"":1}")
            Await Throws(Of JsonException)(Function() api.ListSalesAsync())
            mock.Expect("/v1/categories?fields=id%2Cname&page=2", "{""total"":0}")
            Dim query = New Dictionary(Of String, String) From {{"fields", "id,name"}, {"page", "2"}}
            Dim response = Await api.CallApiAsync("GET", "categories", query)
            Check(response("total").GetValue(Of Integer)() = 0)
            mock.Expect("/v1/sandbox/customers", "{""id"":4}", 201)
            Await api.CallApiAsync("POST", "sandbox/customers", Nothing, New With {.name = "Alice"}, "customer-041")
            mock.Expect("/v1/sandbox/customers/4", "{""id"":4}")
            Await api.CallApiAsync("PATCH", "sandbox/customers/4", Nothing, New With {.name = "Alice"}, "customer-041")
            Await Throws(Of ArgumentException)(Function() api.CallApiAsync("GET", "../products"))
            Await Throws(Of ArgumentException)(Function() api.CallApiAsync("GET", "https://example.com"))
            Await Throws(Of ArgumentException)(Function() api.CallApiAsync("POST", "customers", Nothing, New Object()))
            Await Throws(Of ArgumentException)(Function() api.CallApiAsync("PATCH", "customers/4", Nothing, New Object(), "abc12345" & vbLf & "Bad: value"))

            Await Throws(Of ArgumentOutOfRangeException)(Function() api.ListProductsAsync(0))
            Await Throws(Of ArgumentOutOfRangeException)(Function() api.ListSalesAsync(100001))
            Await Throws(Of ArgumentException)(Function() api.SubmitEventAsync("bad id", "test", New Object()))
            Await Throws(Of ArgumentException)(Function() api.SubmitEventAsync("id", "test", 123))
            Await Throws(Of ArgumentException)(Function() api.SubmitEventAsync("id", "test", New With {.huge = New String("a"c, 16384)}))
            Check(mock.Done)
        End Using

        Using guest As New RevolutionClient(New LocalHandler(), Nothing)
            Await Throws(Of InvalidOperationException)(Function() guest.ListRecipesAsync())
        End Using
        Using slow As New RevolutionClient(New SlowHandler(), "mock-key", TimeSpan.FromMilliseconds(25))
            Await Throws(Of OperationCanceledException)(Function() slow.GetStatusAsync())
        End Using
        Console.WriteLine("All RevolutionAPI .NET checks passed.")
    End Function

    Private Sub Check(ok As Boolean)
        If Not ok Then Throw New Exception("Assertion failed.")
    End Sub

    Private Async Function Throws(Of T As Exception)(action As Func(Of Task)) As Task(Of T)
        Try
            Await action()
        Catch ex As Exception When TypeOf ex Is T
            Return DirectCast(ex, T)
        End Try
        Throw New Exception($"Expected {GetType(T).Name}.")
    End Function
End Module

Friend Class LocalHandler
    Inherits HttpMessageHandler
    Private ReadOnly Calls As New Queue(Of (Path As String, Body As String, Status As Integer))

    Public Property ExpectedEvent As String
    Public ReadOnly Property Done As Boolean
        Get
            Return Calls.Count = 0
        End Get
    End Property

    Public Sub Expect(path As String, body As String, Optional status As Integer = 200)
        Calls.Enqueue((path, body, status))
    End Sub

    Protected Overrides Async Function SendAsync(request As HttpRequestMessage, token As CancellationToken) As Task(Of HttpResponseMessage)
        If Done Then Throw New Exception("Unexpected HTTP call.")
        Dim expected = Calls.Dequeue()
        Dim post = expected.Path = "/v1/webhooks"
        Dim write = expected.Path.StartsWith("/v1/sandbox/")
        If request.RequestUri.AbsoluteUri <> "https://api.revolutionpos.co.uk" & expected.Path OrElse
           request.Method <> If(write, If(expected.Path.EndsWith("/4"), HttpMethod.Patch, HttpMethod.Post), If(post, HttpMethod.Post, HttpMethod.Get)) OrElse
           request.Headers.Authorization?.ToString() <> If(expected.Path = "/v1/status", Nothing, "Bearer mock-key") Then
            Throw New Exception("Unexpected request.")
        End If
        If write Then
            If request.Headers.GetValues("Idempotency-Key").Single() <> "customer-041" OrElse
                Await request.Content.ReadAsStringAsync(token) <> "{""name"":""Alice""}" Then Throw New Exception("Invalid write.")
        End If
        If post Then
            Using json = JsonDocument.Parse(Await request.Content.ReadAsByteArrayAsync(token))
                Dim evt = json.RootElement
                If request.Content.Headers.ContentType.MediaType <> "application/json" Then Throw New Exception("Expected JSON.")
                If ExpectedEvent IsNot Nothing Then
                    If evt.GetRawText() <> ExpectedEvent Then Throw New Exception("Unexpected boundary payload.")
                    ExpectedEvent = Nothing
                ElseIf evt.GetProperty("id").GetString() <> "ticket-42" OrElse evt.GetProperty("type").GetString() <> "kitchen.ready" OrElse
                   evt.GetProperty("data").GetProperty("order_id").GetInt32() <> 42 Then
                    Throw New Exception("Unexpected JSON event.")
                End If
            End Using
        End If
        Dim response As New HttpResponseMessage(CType(expected.Status, HttpStatusCode)) With {.Content = New StringContent(expected.Body)}
        If expected.Status = 429 Then response.Headers.Add("Retry-After", "60")
        If expected.Status = 302 Then response.Headers.Location = New Uri("https://example.invalid/")
        Return response
    End Function
End Class

Friend Class SlowHandler
    Inherits HttpMessageHandler

    Protected Overrides Async Function SendAsync(request As HttpRequestMessage, token As CancellationToken) As Task(Of HttpResponseMessage)
        Await Task.Delay(Timeout.Infinite, token)
        Throw New Exception("Unreachable.")
    End Function
End Class
