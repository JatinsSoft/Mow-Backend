using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Common;
using MealsOnWheels.Business.IBusinessServices.Report.Client;
using MealsOnWheels.Data.IRepository.Report.Client;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.Request.Client;
using MealsOnWheels.Shared.OperationResult;
using System.Net.Mail;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Business.Services.Report.Client
{
    public class ClientReportService : IClientReportService
    {
        private readonly IClientReportRepository _clientReportRepository;
        private readonly ICommonService _commonService;
        private readonly IMapper mapper;

        public ClientReportService(IClientReportRepository clientReportRepository, ICommonService commonService, IMapper map)
        {
            _clientReportRepository = clientReportRepository;
            _commonService = commonService;
            mapper = map;
        }
        public async Task<ServiceOperationResult<byte[]?>> GetClientsCsvByKitchenIdAsync(RequestIdDto request, CancellationToken ct)
        {
            try
            {
                

                // Fetch data from the repository  
                var clients = await _clientReportRepository.GetClientsByKitchenIdAsync(request, ct);

                // Handle case where no clients are found  
                if (clients == null)
                {
                    clients = [];
                }

                // Generate CSV attachment  
                var attachmentResult = await GenerateCsvAttachment(clients);

                if (!attachmentResult.Success || attachmentResult.Payload?.ContentStream == null)
                {
                    return ServiceOperationResult.CreateWithFailure<byte[]?>(ResponseMessagesList.CSVAttachmentFailed.GetDescription());
                }

           

                // Use a MemoryStream to read the ContentStream into a byte array  
                using (var memoryStream = new MemoryStream())
                {
                    await attachmentResult.Payload.ContentStream.CopyToAsync(memoryStream, ct);
                    var csvBytes = memoryStream.ToArray();

             

                    // Return the CSV file as a byte array
                    return ServiceOperationResult.CreateWithSuccess<byte[]?>(csvBytes, ResponseMessagesList.CSVSuccessfully.GetDescription());
                }
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                Console.WriteLine($"An error occurred: {ex.Message}");
                return ServiceOperationResult.CreateWithFailure<byte[]?>(ResponseMessagesList.ErrorRretrievingException.GetDescription());
            }
        }


        public async Task<ServiceOperationResult<byte[]?>> GetDriverlistAssociationCsvByKitchenIdAsync(RequestIdDto request, CancellationToken ct)
        {
            try
            {


                // Fetch data from the repository  
                var clients = await _clientReportRepository.GetDriverlistAssociationByKitchenIdAsync(request, ct);

                // Handle case where no clients are found  
                if (clients == null)
                {
                    clients = [];
                }

                // Generate CSV attachment  
                var attachmentResult = await GenerateCsvAttachmentforDriversAssociation(clients);

                if (!attachmentResult.Success || attachmentResult.Payload?.ContentStream == null)
                {
                    return ServiceOperationResult.CreateWithFailure<byte[]?>(ResponseMessagesList.CSVAttachmentFailed.GetDescription());
                }

              

                // Use a MemoryStream to read the ContentStream into a byte array  
                using (var memoryStream = new MemoryStream())
                {
                    await attachmentResult.Payload.ContentStream.CopyToAsync(memoryStream, ct);
                    var csvBytes = memoryStream.ToArray();

                    // If MailSend is 1, send the email
                
                    // Return the CSV file as a byte array
                    return ServiceOperationResult.CreateWithSuccess<byte[]?>(csvBytes, ResponseMessagesList.CSVSuccessfully.GetDescription());
                }
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                Console.WriteLine($"An error occurred: {ex.Message}");
                return ServiceOperationResult.CreateWithFailure<byte[]?>(ResponseMessagesList.ErrorRretrievingException.GetDescription());
            }
        }
        public async Task<ServiceOperationResult<byte[]?>> GetExceptionsCsvByKitchenIdAsync(RequestIdDto request, CancellationToken ct)
        {
            try
            {
                // Validate kitchen ID
                if (request.Id <= 0)
                {
                    return ServiceOperationResult.CreateWithFailure<byte[]?>(ResponseMessagesList.InvalidField.GetDescription());
                }

                // Fetch data from the repository
                var exceptions = await _clientReportRepository.GetExceptionListingByKitchenIdAsync(request, ct);

                // Handle case where no exceptions are found
                if (exceptions == null)
                {
                    exceptions = [];
                }

                // Generate CSV attachment
                var attachmentResult = await GenerateCsvAttachmentForExceptions(exceptions);

                if (!attachmentResult.Success || attachmentResult.Payload?.ContentStream == null)
                {
                    return ServiceOperationResult.CreateWithFailure<byte[]?>(ResponseMessagesList.CSVAttachmentFailed.GetDescription());
                }

                // Use a MemoryStream to read the ContentStream into a byte array
               
                using (var memoryStream = new MemoryStream())
                {
                    await attachmentResult.Payload.ContentStream.CopyToAsync(memoryStream,ct);
                    var csvBytes = memoryStream.ToArray();

                    // If MailSend is 1, send the email
                 

                    // Return the CSV file as a byte array
                    return ServiceOperationResult.CreateWithSuccess<byte[]?>(csvBytes, ResponseMessagesList.CSVSuccessfully.GetDescription());
                }
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                Console.WriteLine($"An error occurred: {ex.Message}");
                return ServiceOperationResult.CreateWithFailure<byte[]?>(ResponseMessagesList.ErrorRretrievingException.GetDescription());
            }
        }
        private async Task<ServiceOperationResult<Attachment>> GenerateCsvAttachmentForExceptions(List<ExceptionReportDto> exceptions)
        {
            var columnMappings = new List<CsvColumnMapping>
                {
                    new CsvColumnMapping { Header = "Client Id", PropertyName = "ClientId" },
                    new CsvColumnMapping { Header = "First Name", PropertyName = "FirstName" },
                    new CsvColumnMapping { Header = "Last Name", PropertyName = "LastName" },
                    new CsvColumnMapping { Header = "Route ID", PropertyName = "RouteName" },
                    new CsvColumnMapping { Header = "Change Type", PropertyName = "ChangeType" },
                    new CsvColumnMapping { Header = "Meal Category", PropertyName = "MealCategory" },
                    new CsvColumnMapping { Header = "Meal Type", PropertyName = "MealName" },
                    new CsvColumnMapping { Header = "Quantity", PropertyName = "Quantity" },
                    new CsvColumnMapping { Header = "Special Instruction", PropertyName = "Spl_inst_name" },
                    new CsvColumnMapping { Header = "Other Details", PropertyName = "Details" }
                };
            var columnMappingDict = columnMappings.ToDictionary(m => m.Header, m => m.PropertyName);
            return await _commonService.ConvertToCsvAttachment(exceptions, columnMappingDict, "ExceptionDetails");
        }

 

        private async Task<ServiceOperationResult<Attachment>> GenerateCsvAttachment(List<ClientReportDto> clients)
        {
            var columnMappings = new List<CsvColumnMapping>
                        {
                            new CsvColumnMapping { Header = "User Id", PropertyName = "User_Id" },
                            new CsvColumnMapping { Header = "Old Id", PropertyName = "Old_Id" },
                            new CsvColumnMapping { Header = "Last Name", PropertyName = "Last_Name" },
                            new CsvColumnMapping { Header = "First Name", PropertyName = "First_Name" },
                            new CsvColumnMapping { Header = "Address 1", PropertyName = "Address_1" },
                            new CsvColumnMapping { Header = "Address 2", PropertyName = "Address_2" },
                            new CsvColumnMapping { Header = "Suburb", PropertyName = "Suburb" },
                            new CsvColumnMapping { Header = "City", PropertyName = "City" },
                            new CsvColumnMapping { Header = "District Name", PropertyName = "DHB_Name" },
                            new CsvColumnMapping { Header = "Kitchen Name", PropertyName = "Kitchen_Name" },
                            new CsvColumnMapping { Header = "Route Name", PropertyName = "Route_Name" },
                            new CsvColumnMapping { Header = "Meal Status", PropertyName = "Status" },
                            new CsvColumnMapping { Header = "Contact Number", PropertyName = "Phone_Number" },
                            new CsvColumnMapping { Header = "Gender", PropertyName = "Gender" },
                            new CsvColumnMapping { Header = "DOB", PropertyName = "DOB" },
                            new CsvColumnMapping { Header = "Ethnicity", PropertyName = "Ethnicity_Names" },
                            new CsvColumnMapping { Header = "Referral Id", PropertyName = "Referral_Id" },
                            new CsvColumnMapping { Header = "Referral Date", PropertyName = "Referral_Date" },
                            new CsvColumnMapping { Header = "Meal Start Date", PropertyName = "Start_Date" }
                        };

            var columnMappingDict = columnMappings.ToDictionary(m => m.Header, m => m.PropertyName);
            return await _commonService.ConvertToCsvAttachment(clients, columnMappingDict, "ClientsDetails");
        }

        private async Task<ServiceOperationResult<Attachment>> GenerateCsvAttachmentforDriversAssociation(List<ClientReportDto> clients)
        {
            var columnMappings = new List<CsvColumnMapping>
                        {
                        new CsvColumnMapping { Header = "Route Name", PropertyName = "Route_Name" },
                        new CsvColumnMapping { Header = "Sequence", PropertyName = "Sequence"},
                            new CsvColumnMapping { Header = "Client Id", PropertyName = "User_Id" },
                            new CsvColumnMapping { Header = "Last Name", PropertyName = "Last_Name" },
                            new CsvColumnMapping { Header = "First Name", PropertyName = "First_Name" },
                            new CsvColumnMapping { Header = "Address1", PropertyName = "Address_1" },
                            new CsvColumnMapping { Header = "Address2", PropertyName = "Address_2" },
                            new CsvColumnMapping { Header = "Suburb", PropertyName = "Suburb" },
                            new CsvColumnMapping { Header = "City", PropertyName = "City" },
                            new CsvColumnMapping { Header = "District Name", PropertyName = "DHB_Name" },
                            new CsvColumnMapping { Header = "Kitchen Name", PropertyName = "Kitchen_Name" },
                            new CsvColumnMapping { Header = "Meal Status", PropertyName = "Status" },
                        };

            var columnMappingDict = columnMappings.ToDictionary(m => m.Header, m => m.PropertyName);
            return await _commonService.ConvertToCsvAttachment(clients, columnMappingDict, "ClientsDetails");
        }



    }
}
