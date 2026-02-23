using MealsOnWheels.Data.Entities.Abstractions;
namespace MealsOnWheels.Data.Entities.Escalation
{
    public class EmailTemplate : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string Body { get; set; } = null!;
        public string EmailTemplateType { get; set; } = null!;

    }
}
