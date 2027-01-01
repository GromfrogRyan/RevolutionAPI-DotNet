Imports System.Globalization
Imports System.Net
Imports System.Text
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text.Encodings.Web
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports System.Threading

Public NotInheritable Class RevolutionClient
    Implements IDisposable

    Private Shared ReadOnly Origin As New Uri("https://api.revolutionpos.co.uk/")
    Private Shared ReadOnly ResponseJson As New JsonSerializerOptions With {.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower}
    ' HQ allows 22 nested containers within data, plus the event envelope.
    Private Shared ReadOnly EventJson As New JsonSerializerOptions With {
        .MaxDepth = 23,
        .Encoder = JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All)
    }
    Private Shared ReadOnly EventToken As New Regex("\A[A-Za-z0-9_.:-]{1,80}\z")
    Private ReadOnly Key As String
    Private ReadOnly Http As HttpClient

    Public Sub New(Optional key As String = Nothing, Optional timeout As TimeSpan? = Nothing)
        Me.New(New SocketsHttpHandler With {
            .AllowAutoRedirect = False,
            .UseCookies = False,
            .PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        }, key, timeout)
    End Sub

    Friend Sub New(handler As HttpMessageHandler, key As String, Optional timeout As TimeSpan? = Nothing)
        If key IsNot Nothing AndAlso (key.Length = 0 OrElse key.Any(Function(c) AscW(c) < 33 OrElse AscW(c) > 126)) Then
            Throw New ArgumentException("A key must contain only visible ASCII characters.", NameOf(key))
        End If
        If timeout.HasValue AndAlso timeout.Value <= TimeSpan.Zero Then Throw New ArgumentOutOfRangeException(NameOf(timeout))
        Me.Key = key
        Http = New HttpClient(handler) With {.BaseAddress = Origin, .Timeout = If(timeout, TimeSpan.FromSeconds(15))}
    End Sub

    Public Function GetStatusAsync(Optional cancellationToken As CancellationToken = Nothing) As Task(Of ServiceStatus)
        Return SendAsync(Of ServiceStatus)("v1/status", Nothing, cancellationToken)
    End Function

    Public Function ListProductsAsync(Optional page As Integer = 1, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Product))
        Return ListAsync(Of Product)("v1/products", page, cancellationToken)
    End Function

    Public Function ListProductsAsync(Of TFilters As IReadOnlyDictionary(Of String, String))(
        page As Integer, filters As TFilters, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Product))
        Return ListAsync(Of Product)("v1/products", page, cancellationToken, filters)
    End Function

    Public Function GetProductAsync(id As Long, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Item(Of Product))
        Return GetAsync(Of Product)("v1/products", id, Function(row) row.Id, cancellationToken)
    End Function

    Public Function ListSalesAsync(Optional page As Integer = 1, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of SaleLine))
        Return ListAsync(Of SaleLine)("v1/sales", page, cancellationToken)
    End Function

    Public Function ListSalesAsync(Of TFilters As IReadOnlyDictionary(Of String, String))(
        page As Integer, filters As TFilters, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of SaleLine))
        Return ListAsync(Of SaleLine)("v1/sales", page, cancellationToken, filters)
    End Function

    Public Function GetSaleAsync(id As Long, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Item(Of SaleLine))
        Return GetAsync(Of SaleLine)("v1/sales", id, Function(row) row.Id, cancellationToken)
    End Function

    Public Function ListTransactionsAsync(Optional page As Integer = 1, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Transaction))
        Return ListAsync(Of Transaction)("v1/transactions", page, cancellationToken)
    End Function

    Public Function ListTransactionsAsync(Of TFilters As IReadOnlyDictionary(Of String, String))(
        page As Integer, filters As TFilters, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Transaction))
        Return ListAsync(Of Transaction)("v1/transactions", page, cancellationToken, filters)
    End Function

    Public Function GetTransactionAsync(id As Long, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Item(Of Transaction))
        Return GetAsync(Of Transaction)("v1/transactions", id, Function(row) row.Id, cancellationToken)
    End Function

    Public Function ListRecipesAsync(Optional page As Integer = 1, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Recipe))
        Return ListAsync(Of Recipe)("v1/recipes", page, cancellationToken)
    End Function

    Public Function ListRecipesAsync(Of TFilters As IReadOnlyDictionary(Of String, String))(
        page As Integer, filters As TFilters, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Recipe))
        Return ListAsync(Of Recipe)("v1/recipes", page, cancellationToken, filters)
    End Function

    Public Function GetRecipeAsync(id As Long, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Item(Of Recipe))
        Return GetAsync(Of Recipe)("v1/recipes", id, Function(row) row.Id, cancellationToken)
    End Function

    Public Function ListCustomersAsync(Optional page As Integer = 1, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Customer))
        Return ListAsync(Of Customer)("v1/customers", page, cancellationToken)
    End Function

    Public Function ListCustomersAsync(Of TFilters As IReadOnlyDictionary(Of String, String))(
        page As Integer, filters As TFilters, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Customer))
        Return ListAsync(Of Customer)("v1/customers", page, cancellationToken, filters)
    End Function

    Public Function GetCustomerAsync(id As Long, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Item(Of Customer))
        Return GetAsync(Of Customer)("v1/customers", id, Function(row) row.Id, cancellationToken)
    End Function

    Public Function ListStockLevelsAsync(Optional page As Integer = 1, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of StockLevel))
        Return ListAsync(Of StockLevel)("v1/stock", page, cancellationToken)
    End Function

    Public Function ListStockLevelsAsync(Of TFilters As IReadOnlyDictionary(Of String, String))(
        page As Integer, filters As TFilters, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of StockLevel))
        Return ListAsync(Of StockLevel)("v1/stock", page, cancellationToken, filters)
    End Function

    Public Function GetStockLevelAsync(id As Long, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Item(Of StockLevel))
        Return GetAsync(Of StockLevel)("v1/stock", id, Function(row) row.ProductId, cancellationToken)
    End Function

    Public Function ListOrdersAsync(Optional page As Integer = 1, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Order))
        Return ListAsync(Of Order)("v1/orders", page, cancellationToken)
    End Function

    Public Function ListOrdersAsync(Of TFilters As IReadOnlyDictionary(Of String, String))(
        page As Integer, filters As TFilters, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Order))
        Return ListAsync(Of Order)("v1/orders", page, cancellationToken, filters)
    End Function

    Public Function GetOrderAsync(id As Long, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Item(Of Order))
        Return GetAsync(Of Order)("v1/orders", id, Function(row) row.Id, cancellationToken)
    End Function

    Public Function ListPromotionsAsync(Optional page As Integer = 1, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Promotion))
        Return ListAsync(Of Promotion)("v1/promotions", page, cancellationToken)
    End Function

    Public Function ListPromotionsAsync(Of TFilters As IReadOnlyDictionary(Of String, String))(
        page As Integer, filters As TFilters, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Page(Of Promotion))
        Return ListAsync(Of Promotion)("v1/promotions", page, cancellationToken, filters)
    End Function

    Public Function GetPromotionAsync(id As Long, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Item(Of Promotion))
        Return GetAsync(Of Promotion)("v1/promotions", id, Function(row) row.Id, cancellationToken)
    End Function

    ' Use a path relative to v1 to retrieve the full response, including metadata.
    Public Function CallApiAsync(method As String, resource As String,
        Optional query As IReadOnlyDictionary(Of String, String) = Nothing, Optional body As Object = Nothing,
        Optional idempotencyKey As String = Nothing, Optional cancellationToken As CancellationToken = Nothing
    ) As Task(Of System.Text.Json.Nodes.JsonObject)
        If resource Is Nothing OrElse Not Regex.IsMatch(resource, "\A(?:sandbox/)?[a-z][a-z0-9-]*(?:/[1-9][0-9]{0,18})?\z") OrElse
            (resource = "status" AndAlso (method <> "GET" OrElse (query IsNot Nothing AndAlso query.Count > 0))) Then
            Throw New ArgumentException("Invalid relative API resource.", NameOf(resource))
        End If
        Dim path = New StringBuilder("v1/").Append(resource)
        If query IsNot Nothing Then
            Dim separator = "?"
            For Each entry In query
                If entry.Key Is Nothing OrElse Not Regex.IsMatch(entry.Key, "\A[a-z][a-z0-9_]*\z") OrElse entry.Value Is Nothing Then
                    Throw New ArgumentException("Invalid query parameter.", NameOf(query))
                End If
                path.Append(separator).Append(entry.Key).Append("=").Append(Uri.EscapeDataString(entry.Value))
                separator = "&"
            Next
        End If
        Dim payload As Byte() = Nothing
        If method = "GET" Then
            If body IsNot Nothing OrElse idempotencyKey IsNot Nothing Then Throw New ArgumentException("GET takes query parameters only.")
        ElseIf method = "POST" OrElse method = "PATCH" Then
            If query IsNot Nothing AndAlso query.Count > 0 Then Throw New ArgumentException("Only GET accepts query parameters.", NameOf(query))
            Dim target = If(resource.StartsWith("sandbox/", StringComparison.Ordinal), resource.Substring(8), resource)
            If (target <> "quote" OrElse idempotencyKey IsNot Nothing) AndAlso
               Not Regex.IsMatch(If(idempotencyKey, ""), "\A[A-Za-z0-9_.:-]{8,100}\z") Then
                Throw New ArgumentException("Supply an idempotency key for writes.", NameOf(idempotencyKey))
            End If
            payload = JsonSerializer.SerializeToUtf8Bytes(body, EventJson)
            If payload.Length > If(target = "images", 3145728, 131072) Then Throw New ArgumentException("Request exceeds the body limit.", NameOf(body))
            Using parsed = JsonDocument.Parse(payload)
                If parsed.RootElement.ValueKind <> JsonValueKind.Object Then Throw New ArgumentException("Expected a JSON object.", NameOf(body))
            End Using
        Else
            Throw New ArgumentException("Unsupported method.", NameOf(method))
        End If
        Return SendAsync(Of System.Text.Json.Nodes.JsonObject)(path.ToString(), payload, cancellationToken, New HttpMethod(method), idempotencyKey)
    End Function

    Public Function SubmitEventAsync(id As String, type As String, data As Object,
                                     Optional cancellationToken As CancellationToken = Nothing) As Task(Of EventReceipt)
        If id Is Nothing OrElse Not EventToken.IsMatch(id) Then Throw New ArgumentException("Invalid event ID.", NameOf(id))
        If type Is Nothing OrElse Not EventToken.IsMatch(type) Then Throw New ArgumentException("Invalid event type.", NameOf(type))
        Dim body As Byte()
        Try
            body = JsonSerializer.SerializeToUtf8Bytes(New With {.id = id, .type = type, .data = data}, EventJson)
            If body.Length > 16384 Then Throw New ArgumentException("Event exceeds 16,384 bytes.", NameOf(data))
            ' Check the final representation too, including values supplied by custom converters.
            Using document = JsonDocument.Parse(body, New JsonDocumentOptions With {.MaxDepth = EventJson.MaxDepth})
                Dim kind = document.RootElement.GetProperty("data").ValueKind
                If kind <> JsonValueKind.Object AndAlso kind <> JsonValueKind.Array Then
                    Throw New ArgumentException("Event data must be an object or array.", NameOf(data))
                End If
            End Using
        Catch ex As JsonException
            Throw New ArgumentException("Event data must be valid JSON with at most 22 levels of arrays or objects.", NameOf(data))
        End Try
        Return SendAsync(Of EventReceipt)("v1/webhooks", body, cancellationToken)
    End Function

    Private Async Function GetAsync(Of T As Class)(path As String, id As Long, recordId As Func(Of T, Long),
                                                    token As CancellationToken) As Task(Of Item(Of T))
        If id <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(id))
        Dim result = Await SendAsync(Of Item(Of T))(path & "/" & id.ToString(CultureInfo.InvariantCulture), Nothing, token).ConfigureAwait(False)
        If result.Data Is Nothing OrElse recordId(result.Data) <> id Then Throw New JsonException("Invalid RevolutionAPI record.")
        Return result
    End Function

    Private Async Function ListAsync(Of T As Class)(path As String, page As Integer, token As CancellationToken,
        Optional filters As IReadOnlyDictionary(Of String, String) = Nothing) As Task(Of Page(Of T))
        If page < 1 OrElse page > 100000 Then Throw New ArgumentOutOfRangeException(NameOf(page))
        Dim query = New StringBuilder(path).Append("?page=").Append(page.ToString(CultureInfo.InvariantCulture))
        If filters IsNot Nothing Then
            For Each entry In filters
                If entry.Key Is Nothing OrElse Not Regex.IsMatch(entry.Key, "\A[a-zA-Z][a-zA-Z0-9_]*\z") OrElse
                   entry.Key.Equals("page", StringComparison.OrdinalIgnoreCase) OrElse entry.Value Is Nothing Then
                    Throw New ArgumentException("Invalid filter. Supply page separately.", NameOf(filters))
                End If
                query.Append("&").Append(Uri.EscapeDataString(entry.Key)).Append("=").Append(Uri.EscapeDataString(entry.Value))
            Next
        End If
        Dim result = Await SendAsync(Of Page(Of T))(query.ToString(), Nothing, token).ConfigureAwait(False)
        If result.PageNumber <> page OrElse result.Data Is Nothing OrElse result.Data.Count > 50 OrElse result.Data.Any(Function(item) item Is Nothing) Then
            Throw New JsonException("Invalid RevolutionAPI page.")
        End If
        Return result
    End Function

    Private Async Function SendAsync(Of T As Class)(path As String, body As Byte(), token As CancellationToken,
        Optional method As HttpMethod = Nothing, Optional idempotencyKey As String = Nothing) As Task(Of T)
        Using request As New HttpRequestMessage(If(method, If(body Is Nothing, HttpMethod.Get, HttpMethod.Post)), path)
            If idempotencyKey IsNot Nothing Then request.Headers.Add("Idempotency-Key", idempotencyKey)
            request.Headers.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
            If path <> "v1/status" Then
                If Key Is Nothing Then Throw New InvalidOperationException("This operation requires a shop key.")
                request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", Key)
            End If
            If body IsNot Nothing Then
                request.Content = New ByteArrayContent(body)
                request.Content.Headers.ContentType = New MediaTypeHeaderValue("application/json")
            End If

            Using response = Await Http.SendAsync(request, token).ConfigureAwait(False)
                Dim bytes = Await response.Content.ReadAsByteArrayAsync(token).ConfigureAwait(False)
                If response.StatusCode <> HttpStatusCode.OK AndAlso Not (body IsNot Nothing AndAlso (response.StatusCode = HttpStatusCode.Accepted OrElse response.StatusCode = HttpStatusCode.Created)) Then
                    Throw New RevolutionException(response.StatusCode, bytes, response.Headers.RetryAfter?.Delta)
                End If

                Dim result As T
                Try
                    result = JsonSerializer.Deserialize(Of T)(bytes, ResponseJson)
                Catch ex As JsonException
                    Throw New JsonException("Invalid RevolutionAPI response.")
                End Try
                If result Is Nothing Then Throw New JsonException("Missing RevolutionAPI response.")
                Dim receipt = TryCast(result, EventReceipt)
                If receipt IsNot Nothing AndAlso receipt.Status <> If(response.StatusCode = HttpStatusCode.Accepted, "received", "duplicate") Then
                    Throw New JsonException("Invalid webhook receipt.")
                End If
                Dim status = TryCast(result, ServiceStatus)
                If status IsNot Nothing AndAlso (status.Service <> "RevolutionAPI" OrElse status.Version <> 1) Then
                    Throw New JsonException("Invalid service status.")
                End If
                Return result
            End Using
        End Using
    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        Http.Dispose()
    End Sub
End Class
