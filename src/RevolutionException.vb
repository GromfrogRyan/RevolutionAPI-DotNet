Imports System.Net
Imports System.Net.Http
Imports System.Text.Json

Public NotInheritable Class RevolutionException
    Inherits HttpRequestException

    Public ReadOnly Property ErrorCode As String
    Public ReadOnly Property RetryAfter As TimeSpan?

    Friend Sub New(status As HttpStatusCode, body As Byte(), retryAfter As TimeSpan?)
        MyBase.New($"RevolutionAPI returned HTTP {CInt(status)}.", Nothing, status)
        Me.RetryAfter = retryAfter
        Try
            Using json = JsonDocument.Parse(body)
                Dim code As JsonElement
                If json.RootElement.ValueKind = JsonValueKind.Object AndAlso
                   json.RootElement.TryGetProperty("error", code) AndAlso code.ValueKind = JsonValueKind.String Then
                    Select Case code.GetString()
                        Case "https_required", "invalid_key", "access_disabled", "scope_required", "not_found",
                             "invalid_page", "invalid_filter", "rate_limited", "temporarily_unavailable", "expected_json_up_to_16kb", "invalid_event"
                            ErrorCode = code.GetString()
                    End Select
                End If
            End Using
        Catch ex As JsonException
            ' Preserve the HTTP status for non-JSON error pages.
        End Try
    End Sub
End Class
