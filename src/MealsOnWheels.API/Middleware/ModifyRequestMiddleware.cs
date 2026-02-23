using System.Text.Json.Nodes;

namespace MealsOnWheels.API.Middleware
{
    public class ModifyRequestMiddleware
    {
        private readonly RequestDelegate _next;

        public ModifyRequestMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);
        }

        private void UpdateJsonFields(JsonNode node, string userId, bool isPost)
        {
            if (node is not JsonObject jsonObject)
                return;

            UpdateUserFields(jsonObject, userId);
            ProcessNestedFields(jsonObject, userId, isPost);
        }

        private void UpdateUserFields(JsonObject jsonObject, string userId)
        {
            if (jsonObject.ContainsKey("createdBy"))
            {
                var createdByValue = jsonObject["createdBy"]?.ToJsonString();

                if (string.IsNullOrWhiteSpace(createdByValue) || createdByValue == "0")
                {
                    jsonObject["createdBy"] = userId;
                    return;
                }
            }

            if (jsonObject.ContainsKey("updatedBy"))
            {
                jsonObject["updatedBy"] = userId;
            }
        }

        private void ProcessNestedFields(JsonObject jsonObject, string userId, bool isPost)
        {
            foreach (var property in jsonObject)
            {
                switch (property.Value)
                {
                    case JsonObject nestedObject:
                        UpdateJsonFields(nestedObject, userId, isPost);
                        break;

                    case JsonArray jsonArray:
                        foreach (var item in jsonArray)
                        {
                            if (item is JsonObject arrayObject)
                            {
                                UpdateJsonFields(arrayObject, userId, isPost);
                            }
                        }
                        break;
                }
            }
        }

    }
}