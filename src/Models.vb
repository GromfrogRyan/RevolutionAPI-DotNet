Imports System.Text.Json.Serialization

Public NotInheritable Class Page(Of T)
    <JsonRequired>
    Public Property Data As IReadOnlyList(Of T)
    <JsonRequired, JsonPropertyName("page")>
    Public Property PageNumber As Integer
    <JsonRequired>
    Public Property More As Boolean
    Public Property Version As Long?
End Class

Public NotInheritable Class Product
    <JsonRequired>
    Public Property Id As Long
    <JsonRequired>
    Public Property Name As String
    Public Property Sku As String
    Public Property Revision As Long?
    Public Property Barcode As String
    Public Property Classification As String
    <JsonRequired>
    Public Property PricePence As Long
    Public Property VatBasisPoints As Long?
End Class

Public NotInheritable Class SaleLine
    <JsonRequired>
    Public Property Id As Long
    <JsonRequired>
    Public Property Reference As String
    <JsonRequired>
    Public Property SoldAt As String
    <JsonRequired>
    Public Property Sku As String
    <JsonRequired>
    Public Property Name As String
    <JsonRequired>
    Public Property Quantity As Long
    <JsonRequired>
    Public Property GrossPence As Long
    <JsonRequired>
    Public Property NetPence As Long?
End Class

Public NotInheritable Class Transaction
    <JsonRequired>
    Public Property Id As Long
    <JsonRequired>
    Public Property Reference As String
    <JsonRequired>
    Public Property TotalPence As Long
    <JsonRequired>
    Public Property CreatedAt As String
    <JsonRequired>
    Public Property Method As String
    <JsonRequired>
    Public Property TipPence As Long
    <JsonRequired>
    Public Property State As String
End Class

Public NotInheritable Class Customer
    <JsonRequired>
    Public Property Id As Long
    <JsonRequired>
    Public Property Name As String
    <JsonRequired>
    Public Property Email As String
    <JsonRequired>
    Public Property Phone As String
    <JsonRequired>
    Public Property UpdatedAt As String
End Class

Public NotInheritable Class StockLevel
    <JsonRequired>
    Public Property ProductId As Long
    <JsonRequired>
    Public Property Sku As String
    <JsonRequired>
    Public Property Name As String
    <JsonRequired>
    Public Property Tracked As Boolean
    <JsonRequired>
    Public Property AvailableUnits As Long?
    <JsonRequired>
    Public Property MinimumUnits As Long
    <JsonRequired>
    Public Property OutOfStock As Boolean
End Class

Public NotInheritable Class OrderItem
    <JsonRequired>
    Public Property ProductId As Long?
    <JsonRequired>
    Public Property Name As String
    <JsonRequired>
    Public Property Quantity As Long?
End Class

Public NotInheritable Class Order
    <JsonRequired>
    Public Property Id As Long
    <JsonRequired>
    Public Property Reference As String
    <JsonRequired>
    Public Property Source As String
    <JsonRequired>
    Public Property State As String
    <JsonRequired>
    Public Property CustomerId As Long?
    <JsonRequired>
    Public Property TotalPence As Long
    <JsonRequired>
    Public Property CreatedAt As String
    <JsonRequired>
    Public Property UpdatedAt As String
    <JsonRequired>
    Public Property Items As IReadOnlyList(Of OrderItem)
End Class

Public NotInheritable Class Promotion
    <JsonRequired>
    Public Property Id As Long
    <JsonRequired>
    Public Property Name As String
    <JsonRequired>
    Public Property Kind As String
    <JsonRequired>
    Public Property Value As Long
    <JsonRequired>
    Public Property Minimum As Long
    <JsonRequired>
    Public Property ProductId As Long?
    <JsonRequired>
    Public Property ClassificationId As Long?
    <JsonRequired>
    Public Property SellingOption As String
    <JsonRequired>
    Public Property StartsOn As String
    <JsonRequired>
    Public Property EndsOn As String
    <JsonRequired>
    Public Property Active As Boolean
    <JsonRequired>
    Public Property InEffect As Boolean
    <JsonRequired>
    Public Property UpdatedAt As String
End Class

Public NotInheritable Class Recipe
    <JsonRequired>
    Public Property Id As Long
    <JsonRequired>
    Public Property Name As String
    <JsonRequired>
    Public Property Revision As Long
    <JsonRequired>
    Public Property UpdatedAt As String
    <JsonRequired>
    Public Property Ingredients As IReadOnlyList(Of Ingredient)
End Class

Public NotInheritable Class Ingredient
    <JsonRequired>
    Public Property RecipeId As Long
    <JsonRequired>
    Public Property Name As String
    <JsonRequired, JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)>
    Public Property Quantity As Decimal
    <JsonRequired>
    Public Property Unit As String
End Class

Public NotInheritable Class ServiceStatus
    <JsonRequired>
    Public Property Service As String
    <JsonRequired>
    Public Property Version As Long
End Class

Public NotInheritable Class EventReceipt
    <JsonRequired>
    Public Property Status As String
End Class
