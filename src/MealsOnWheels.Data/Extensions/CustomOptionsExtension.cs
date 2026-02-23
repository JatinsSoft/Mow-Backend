using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace MealsOnWheels.Data.Extensions
{
    public class CustomOptionsExtension : IDbContextOptionsExtension
    {
        private readonly DbContextOptionsExtensionInfo _info;
        private readonly Dictionary<string, object> _customValues;

        public CustomOptionsExtension()
        {
            _info = new ExtensionInfo(this);
            _customValues = new Dictionary<string, object>();
        }

        public CustomOptionsExtension(Dictionary<string, object> customValues)
        {
            _info = new ExtensionInfo(this);
            _customValues = new Dictionary<string, object>(customValues);
        }

        public DbContextOptionsExtensionInfo Info => _info;

        public void AddCustomValue(string key, object value)
        {
            _customValues[key] = value;
        }

        public object GetCustomValue(string key)
        {
            return _customValues.TryGetValue(key, out var value) ? value : new object();
        }

        public void ApplyServices(IServiceCollection services)
        {
            // No services to add
        }

        public void Validate(IDbContextOptions options)
        {
            // No specific validation required
        }

        public CustomOptionsExtension Clone()
        {
            return new CustomOptionsExtension(_customValues);
        }

        private sealed class ExtensionInfo(CustomOptionsExtension extension) : DbContextOptionsExtensionInfo(extension)
        {
            public override bool IsDatabaseProvider => false;

            public override string LogFragment => "Custom options extension";

            public override int GetServiceProviderHashCode() => 0;

            public override void PopulateDebugInfo(IDictionary<string, string> debugInfo)
            {
                // Populate debug info
                debugInfo["CustomOptions"] = "true";
            }

            public override bool ShouldUseSameServiceProvider(DbContextOptionsExtensionInfo other)
            {
                return true;
            }
        }
    }
}