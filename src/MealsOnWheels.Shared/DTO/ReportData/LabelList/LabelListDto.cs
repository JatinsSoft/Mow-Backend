namespace MealsOnWheels.Shared.DTO.ReportData.LabelList
{
public class LabelListDto
{

    public int? Quantity;
    public string? Label;
    public string? OrderDate;
    public string? RouteName;       
    public string? FullName; 
    public string? MealName { get; set; }
 
}

public class SpecialInstruction
{
    public int SplInstId;
    public string SplInstName;
}

public class MealType
{
    public int MealId;
    public string MealCategory;
    public string MealName;
}

public class Client
{
    public int UserId;
    public int Id;
    public string FullName;
}

public class ClientRoute
{
    public int ClientId;
    public int RouteId;
}

public class Route
{
    public int Id;
    public string RouteName;
}
}

