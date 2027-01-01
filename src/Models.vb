Imports System.Text.Json.Serialization

Public NotInheritable Class Item(Of T)
    <JsonRequired>
    Public Property Data As T
    Public Property Version As Long?
End Class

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
    Public Property Description As String
    Public Property ClassificationId As Long?
    Public Property VatGroupId As Long?
    Public Property Channels As IReadOnlyList(Of String)
    Public Property SellingOptions As IReadOnlyList(Of SellingOption)
    Public Property Modifiers As IReadOnlyList(Of ProductModifier)
    Public Property PhotoIds As IReadOnlyList(Of Long)
    Public Property BundlePhotoId As Long?
    Public Property ContainsAllergens As String
    Public Property CrossContact As String
    Public Property ContainsCodes As IReadOnlyList(Of String)
    Public Property MayContainCodes As IReadOnlyList(Of String)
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
    Public Property OrderId As Long?
    Public Property ProductId As Long?
    Public Property Classification As String
    Public Property SellingUnit As String
    Public Property TotalUnits As Long?
    Public Property VatBasisPoints As Long?
    Public Property Source As String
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
    Public Property Source As String
    Public Property AmountPence As Long?
    Public Property ReceivedPence As Long?
    Public Property CashPence As Long?
    Public Property CardPence As Long?
    Public Property UpdatedAt As String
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
    Public Property CreatedAt As String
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
    Public Property Barcode As String
    Public Property Classification As String
    Public Property ClassificationId As Long?
    Public Property LowStock As Boolean?
    Public Property LowStockThreshold As Long?
End Class

Public NotInheritable Class OrderItem
    <JsonRequired>
    Public Property ProductId As Long?
    <JsonRequired>
    Public Property Name As String
    <JsonRequired>
    Public Property Quantity As Long?
    Public Property Sku As String
    Public Property PricePence As Long?
    Public Property LinePence As Long?
    Public Property TotalUnits As Long?
    Public Property SellingUnit As String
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
    Public Property CatalogueReleaseId As Long?
    Public Property ItemCount As Long?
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
    Public Property CreatedAt As String
    Public Property ShowOnMenu As Boolean?
    Public Property ShowOnSignage As Boolean?
    Public Property ShowOnMedia As Boolean?
    Public Property ShowOnShelf As Boolean?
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
    Public Property CreatedAt As String
    Public Property Method As String
    Public Property YieldUnits As Long?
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
    Public Property IngredientId As Long?
    Public Property Position As Long?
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

Public NotInheritable Class SellingOption
    Public Property Code As String
    Public Property Type As String
    Public Property Label As String
    Public Property Units As Long?
    Public Property PricePence As Long?
    Public Property ScanCode As String
End Class

Public NotInheritable Class ProductModifier
    Public Property Id As String
    Public Property Name As String
    Public Property Kind As String
    Public Property Component As String
    Public Property ChargePence As Long?
    Public Property Allergens As IReadOnlyList(Of String)
    Public Property Choice As ModifierChoice
    <JsonPropertyName("default")>
    Public Property IsDefault As Boolean?
End Class

Public NotInheritable Class ModifierChoice
    Public Property Name As String
    Public Property Min As Long?
    Public Property Max As Long?
End Class
