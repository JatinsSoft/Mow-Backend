using AutoMapper;
using iTextSharp.text.pdf;
using iTextSharp.text;
using MealsOnWheels.Business.IBusinessServices.Client;
using MealsOnWheels.Data.IRepository.Client;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Data.RequestEnum.RequestEnum;
using MealsOnWheels.Shared.DTO.Request.Client;


namespace MealsOnWheels.Business.BusinessServices.Client
{
    public class ClientService(IClientRepository clientRepository, IMapper mapper) : IClientService
    {

        public async Task<ServiceOperationResult<List<ClientDetailsResponseDto>>> GetDataAsync(CancellationToken ct)
        {
            var clientList = await clientRepository.GetAll(ct);
            if (clientList != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<ClientDetailsResponseDto>>(clientList), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<List<ClientDetailsResponseDto>>(ResponseMessages.NoDataFound.GetDescription());
        }

        public async Task<ServiceOperationPaginatedResult<IList<ClientDetailsResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (applicationList, pageInfo) = await clientRepository.GetFilteredData(paginationParams, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<ClientDetailsResponseDto>>(applicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }


        public async Task<ServiceOperationResult<long>> CreateOrUpdateClient(ClientDetailRequestDto entity, CancellationToken ct)
        {
            var result = await clientRepository.CreateOrUpdateClient(mapper.Map<ClientDetailRequestDto>(entity), ct);
            var data = ServiceOperationResult.CreateWithSuccess(result, result < 0 ? ResponseMessages.OracleId.GetDescription(): string.Empty);

            return data;
        }




        public async Task<ServiceOperationResult<ClientDetailsResponseDto>> ClientBaseDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var clientData = await clientRepository.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(clientData, string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<ClientDetailsResponseDto>(ResponseMessages.NoDataFound.GetDescription());
        }


        public async Task<ServiceOperationResult<long>> AddClientMealInfo(ClientMealDetailsDto entity, CancellationToken ct)
        {
            var result = await clientRepository.CreateOrUpdateMealDetails(mapper.Map<ClientMealDetailsDto>(entity), ct);
            var data = ServiceOperationResult.CreateWithSuccess(result, string.Empty);
            return data;
        }

        public async Task<ServiceOperationResult<ClientMealDetailsDto>> GetMealDetailsByClientId(RequestIdDto clientId, CancellationToken ct)
        {
            var mealDetails = await clientRepository.GetMealDetailsByClientId(clientId, ct);
            return ServiceOperationResult.CreateWithSuccess(mealDetails);
        }

        public async Task<ServiceOperationPaginatedResult<IList<MealHistoryResponseDto>, PaginationInformationDto>> GetMealHistoryRecordsByClientId(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await clientRepository.GetMealHistoryRecordsByClientId(paginationParams, paginationRequestDto.SearchByEntity!, Isactive,
                                                                    paginationRequestDto.Search, paginationRequestDto.StartDate, paginationRequestDto.EndDate, paginationRequestDto.CreatedBy, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<MealHistoryResponseDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }

        public async Task<ServiceOperationResult<bool>> AddFeedback(MealHistorySmartqFeedbackDto feedback, CancellationToken ct)
        {
            var result = await clientRepository.AddFeedback(feedback, ct);
            return ServiceOperationResult.CreateWithSuccess(result, result ? ResponseMessages.FeedbackSave.GetDescription() : ResponseMessages.Failed.GetDescription());
        }
        public async Task<ServiceOperationResult<bool>> DeleteFeedback(RequestOrderIdDto deleteOrderId, CancellationToken ct)
        {
            var result = await clientRepository.DeleteFeedback(deleteOrderId, ct);
            return ServiceOperationResult.CreateWithSuccess(result, result ? ResponseMessages.FeedbackDeleted.GetDescription() : ResponseMessages.FeedbackNotFound.GetDescription());
        }

        public async Task<ServiceOperationResult<List<MealInfoDto>>> GetMealInfo(MealInfoRequestDto id, CancellationToken ct)
        {
            var result = await clientRepository.GetMealInfo(id, ct);
            return ServiceOperationResult.CreateWithSuccess(result, string.Empty);


        }
        public async Task<ServiceOperationResult<byte[]?>> LabelList(MealInfoRequestDto request, CancellationToken ct)
        {

            if (request.ClientId == 0)
            {
                return ServiceOperationResult.CreateWithFailure<byte[]?>(ResponseMessages.NoDataFound.GetDescription());
            }

            try
            {
                var generatedPdf = await GenerateLabelPdf(request, ct, new RequestIdDto());
                if (generatedPdf != null && generatedPdf.Length > 0)
                {
                    return ServiceOperationResult.CreateWithSuccess<byte[]?>(generatedPdf, string.Empty);
                }
                else
                {
                    return ServiceOperationResult.CreateWithFailure<byte[]?>(ResponseMessages.NoDataFound.GetDescription());
                }
            }
            catch (Exception ex)
            {
                return ServiceOperationResult.CreateWithFailure<byte[]?>(ResponseMessages.NoDataFound.GetDescription());
            }
        }

        public async Task<ServiceOperationResult<List<MowKitchen>>> GetKitchenByDhbId(long id, CancellationToken ct)
        {
            var result = await clientRepository.GetKitchenByDhbId(id, ct);
            if (result != null)
            {
                return ServiceOperationResult.CreateWithSuccess(result, "Kitchen fetched successfully.");
            }
            return ServiceOperationResult.CreateWithFailure<List<MowKitchen>>("Failed to deactivate kitchen.");
        }
         public async Task<ServiceOperationResult<List<MowRoute>>> GetRoutesByKitchenId(long id, CancellationToken ct)
        {
            var result = await clientRepository.GetRoutesByKitchenId(id, ct);
            if (result != null)
            {
                var sorted = result.OrderBy(r => (r.RouteName ?? "").ToLower()).ToList();
                return ServiceOperationResult.CreateWithSuccess(sorted, "Routes fetched successfully.");
            }
            return ServiceOperationResult.CreateWithFailure<List<MowRoute>>("Failed to deactivate kitchen.");
        }
        public async Task<ServiceOperationResult<List<MowClient>>> GetClientsByRouteId(long routeId, CancellationToken ct)
        {
            try
            {
                var clients = await clientRepository.GetClientsByRouteId(routeId, ct);

                if (clients != null && clients.Any())
                {
                    var sortedClients = clients.OrderBy(c => c.SequenceNo).ToList();

                    return ServiceOperationResult.CreateWithSuccess(sortedClients, "Clients fetched successfully.");
                }

                return ServiceOperationResult.CreateWithFailure<List<MowClient>>("No clients found for the given kitchen and its routes.");
            }
            catch (Exception ex)
            {
                return ServiceOperationResult.CreateWithFailure<List<MowClient>>($"An error occurred: {ex.Message}");
            }
        }



        private class LabelTemplate
        {
            public float X { get; set; }
            public float Y { get; set; }
            public float Width { get; set; }
            public float Height { get; set; }
        }
        private static List<LabelTemplate> GetLabelTemplates()
        {
            return new List<LabelTemplate>
                {
                    new LabelTemplate { X = 21.36f, Y = 25.68f, Width = 180f, Height = 131.76f },
                    new LabelTemplate { X = 207.60f, Y = 25.68f, Width = 180f, Height = 131.76f },
                    new LabelTemplate { X = 396.08f, Y = 25.68f, Width = 180f, Height = 131.76f },
                    new LabelTemplate { X = 21.36f, Y = 157.44f, Width = 180f, Height = 131.76f }
                };
        }
        public async Task<byte[]> GenerateLabelPdf(MealInfoRequestDto listRequest, CancellationToken ct, RequestIdDto id)
        {
            var labels = await clientRepository.GetMealInfo(listRequest, ct);

            using var ms = new MemoryStream();
            var doc = new Document(PageSize.A4, 0, 0, 0, 0);
            var writer = PdfWriter.GetInstance(doc, ms);
            doc.Open();

            if (labels == null || labels.Count == 0)
            {
                // Return a PDF with a single blank page
                doc.Add(new Paragraph(" ")); // 👈 This ensures a page is added
                writer.Flush(); // Optional
                doc.Close();
                return ms.ToArray();
            }



            PdfContentByte cb = writer.DirectContent;

            var regularFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, iTextSharp.text.Font.NORMAL);
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, iTextSharp.text.Font.BOLD);

            var labelTemplates = GetLabelTemplates();
            int labelsPerPage = labelTemplates.Count;

            string currentCategory = null;
            int labelIndex = 0;

            for (int i = 0; i < labels.Count; i++)
            {
                var item = labels[i];
                string itemCategory = item.MealName;
                var pos = labelTemplates[labelIndex];
                float WALKERx = pos.X;
                float labelWidth = pos.Width;
                float labelHeight = pos.Height;
                float labelTopY = doc.PageSize.Height - pos.Y;
                float contentHeight = 40f;
                float y = labelTopY - (labelHeight * 0.1f);
                string dateText = DateTime.Now.ToString(DateFormat.DdMmmYyDddd.GetDescription());
                float textWidth = boldFont.BaseFont.GetWidthPoint(dateText, 10f);
                float textHeight = boldFont.BaseFont.GetAscentPoint(dateText, 10f) - boldFont.BaseFont.GetDescentPoint(dateText, 10f);
                float paddingX = 0.5f * 2.83465f;
                float paddingY = 0.3f * 2.83465f;
                float dateBorderWidth = textWidth + paddingX * 2;
                float dateBorderHeight = textHeight + paddingY * 2;
                float dateX = WALKERx + labelWidth - dateBorderWidth - 2.83465f - 1f;
                float dateY = y - dateBorderHeight - 2.83465f * 1.5f;

                cb.SetLineWidth(0.8f);
                cb.Rectangle(WALKERx, labelTopY - labelHeight, labelWidth, labelHeight);
                cb.Stroke();

                cb.SetLineWidth(0.8f);
                cb.Rectangle(dateX, dateY, dateBorderWidth, dateBorderHeight);
                cb.Stroke();

                cb.BeginText();
                cb.SetFontAndSize(boldFont.BaseFont, 10f);
                cb.ShowTextAligned(PdfContentByte.ALIGN_RIGHT, dateText, dateX + dateBorderWidth - paddingX, dateY + paddingY, 0);
                cb.EndText();
                cb.SetFontAndSize(regularFont.BaseFont, 10f);
                float textX = WALKERx + 2.83465f * 2.5f;
                float textY = dateY - 2.83465f;

                void DrawLine(string text, bool bold = false)
                {
                    if (!string.IsNullOrWhiteSpace(text) && textY > (labelTopY - labelHeight) + 2.83465f * 2f)
                    {
                        var font = bold ? boldFont : regularFont;
                        var column = new ColumnText(cb);
                        column.SetSimpleColumn(textX, (labelTopY - labelHeight) + 2.83465f * 2f, WALKERx + labelWidth - 2.83465f * 2.5f, textY);
                        column.SetLeading(0, 1.0f);
                        column.SetText(new Phrase(text, font));
                        column.Go();

                        textY = column.YLine;
                    }
                }
                if (!string.IsNullOrEmpty(item.OtherDetails))
                {
                    item.SpecialInstructions += ", Other(" + item.OtherDetails + ")";
                }
                DrawLine(item.RouteName, bold: false);
                DrawLine(item.FirstName, bold: false);
                DrawLine($"{item.Quantity}-{item.MealCategory} {item.MealName}");
                DrawLine(item.SpecialInstructions, bold: false);

                labelIndex++;

               
            }

            doc.Close();
            return ms.ToArray();
        }

        public async Task<ServiceOperationResult<List<EmergencyRelationshipDto>>> GetEmergencyRelationship(CancellationToken ct)
        {
            var emergencyRelationshipList = await clientRepository.GetEmergencyRelationship(ct);
            if (emergencyRelationshipList != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<EmergencyRelationshipDto>>(emergencyRelationshipList), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<List<EmergencyRelationshipDto>>(ResponseMessages.NoDataFound.GetDescription());
        }

<<<<<<< HEAD
        public async Task<ServiceOperationResult<bool>> AddCreditMeal(MealHistoryCreditMealDto request, CancellationToken ct)
        {
            var result = await clientRepository.AddCreditMealAsync(request, ct);
            return ServiceOperationResult.CreateWithSuccess(result, result ? ResponseMessages.FeedbackSave.GetDescription() : ResponseMessages.Failed.GetDescription());
        }
=======

>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
    }
}
