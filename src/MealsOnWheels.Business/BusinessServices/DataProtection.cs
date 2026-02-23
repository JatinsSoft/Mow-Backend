using MealsOnWheels.Shared.Config;

using Microsoft.AspNetCore.DataProtection;
using MealsOnWheels.Business.IBusinessServices;
using MealsOnWheels.Shared.CommonHelper;
namespace MealsOnWheels.Business.BusinessServices
{
    public class DataProtection : IDataProtection
    {               
        private readonly IDataProtector _protector;      
        public DataProtection(ConfigurationOptions configurationOptions, IDataProtectionProvider dataProtectionProvider)
        {           
            _protector = dataProtectionProvider.CreateProtector(MethodHelper.Unzip(configurationOptions.DataProtections.Purpose));
        }
               
        public string Encrypt(string data)
        {
            return _protector.Protect(data);
        }        
        public string? Decrypt(string data)
        {            
            return _protector.Unprotect(data);           
           
        }
    }
}
