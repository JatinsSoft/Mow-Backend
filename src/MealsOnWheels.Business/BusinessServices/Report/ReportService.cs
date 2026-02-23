using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Report;
using MealsOnWheels.Data.IRepository.Report;
using MealsOnWheels.Shared.DTO.ReportData.TrayList;
using MealsOnWheels.Shared.OperationResult;
using System.Text;
using static MealsOnWheels.Shared.Enums.Enum;
using MealsOnWheels.Business.IBusinessServices.Common;
using MealsOnWheels.Shared.DTO.Request;
using iTextSharp.text.pdf;
using iTextSharp.text;
using MealsOnWheels.Shared.CommonHelper;
using System.Globalization;



namespace MealsOnWheels.Business.BusinessServices.Report

{
    public class ReportService(IReportRepository reportRepository, IMapper mapper, ICommonService _commonService) : IReportService
    {
        public async Task<ServiceOperationResult<List<byte[]?>>> TrayList(TrayListRequest listRequest, CancellationToken ct)
        {
            if (listRequest == null)
            {
                return ServiceOperationResult.CreateWithFailure<List<byte[]?>>(
                    "Invalid request: listRequest cannot be null.");
            }

            var generatedPdf = new List<byte[]?>();

            if (listRequest.Type == 4)
            {
                var from = listRequest.FromDate;
                var to = listRequest.ToDate;

                if (from == null || to == null)
                {
                    return ServiceOperationResult.CreateWithFailure<List<byte[]?>>(
                        "FromDate and ToDate must not be null when Type is 4.");
                }

                for (var date = from.Value.Date; date <= to.Value.Date; date = date.AddDays(1))
                {
                    listRequest.FromDate = date;
                    listRequest.ToDate = date;
                    var pdf = await GeneratePdf(listRequest, ct);
                    if (pdf != null && pdf.Length > 0)
                    {
                        generatedPdf.Add(pdf);
                    }
                }
            }
            else
            {
                var pdf = await GeneratePdf(listRequest, ct);
                if (pdf != null && pdf.Length > 0)
                {
                    generatedPdf.Add(pdf);
                }
            }

            if (generatedPdf.Count > 0)
            {
                return ServiceOperationResult.CreateWithSuccess(generatedPdf, string.Empty);
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<List<byte[]?>>(
                    ResponseMessagesList.NoRecordFound.GetDescription());
            }
        }

        private async Task<byte[]> GeneratePdf(TrayListRequest listRequest,  CancellationToken ct)
        {
            string fromDate = listRequest.FromDate?.ToString("yyyy-MM-dd") ?? "";
            string toDate = listRequest.ToDate?.ToString("yyyy-MM-dd") ?? "";
            var trayListData = await reportRepository.GetTrayListAsync(listRequest, ct);

            if (trayListData.Count > 0)
            {
                StringBuilder dynamicHtml = new StringBuilder();
                const int itemsPerPage = 10;
                int totalItems = trayListData.Count;
                int pageCount = (int)Math.Ceiling((double)totalItems / itemsPerPage);

                for (int page = 0; page < pageCount; page++)
                {
                    var itemsOnPage = trayListData.Skip(page * itemsPerPage).Take(itemsPerPage).ToList();

                    if (page > 0)
                    {
                        dynamicHtml.Append("<div style=\"page-break-before: always;\"></div>");
                    }

                    // Add the header with the provided design and font style
                    dynamicHtml.Append($@"
                    <table style=""width: 100%; border-collapse: collapse; padding: 0; border: none; max-width: 100%; margin: 0; font-family:'Arial', sans-serif;"">
                    <tr>
                    <td style=""padding: 0; margin: 0;"">
                    <table style=""width: 100%; border-bottom: 3px solid #000; padding: 0; border-spacing: 0;"">
                    <tr>
                    <td style=""font-size: 43px; line-height: 45px; font-weight: 700; text-transform: uppercase;"">Tray List</td>
                    <td style=""font-size: 30px; line-height: 30px; font-weight: 700; text-align: right;"">
                    {(listRequest.Type == 3
                    ? DateTime.Parse(fromDate, CultureInfo.InvariantCulture).ToString("yyyy-MM")
                    : DateTime.Parse(fromDate, CultureInfo.InvariantCulture).ToString("dd MMMM yy, dddd"))}
                    </td>
                    </tr>
                    </table>
                    </td>
                    </tr>
                    </table>");

                    dynamicHtml.Append("<table style=\"width: 100%; border-spacing: 0;\">");
                    foreach (var tray in itemsOnPage)
                    {
                        int maxMeals = new int[] {
                    tray.Mains?.Count ?? 0,
                    tray.Desserts?.Count ?? 0,
                    tray.FrozenMains?.Count ?? 0,
                    tray.FrozenDesserts?.Count ?? 0
                }.Max();

                        dynamicHtml.Append($@"<tr>
                <td>
                <table style=""width: 100%; border-spacing: 0; margin-top: 5px; font-family:'Arial', sans-serif;"">
                <tr>
                <td style=""font-size: 16px; line-height: 24px; color: #000; background-color: #ddd; border-top: 2px solid #000; border-bottom: 2px solid #000; padding: 5px;""> {tray.RouteName}
                </td>
                </tr>
                </table>
                </td>
                </tr>
                <tr>
                <td>
                <table style=""width: 100%; border-spacing: 0; font-family:'Arial', sans-serif;"">");

                        // First row with totals, with adjusted spacing
                        dynamicHtml.Append($@"
                <tr style=""font-weight: 700;"">
                    <td style=""width: 30px; text-align: right;"">{tray.TotalMains}</td>
                    <td style=""width: 150px; padding-left: 10px;"">{nameof(tray.Mains)}</td>
                    <td style=""width: 30px; text-align: right; padding-left: 50px;"">{tray.TotalDesserts}</td>
                    <td style=""width: 150px; padding-left: 10px;"">{nameof(tray.Desserts)}</td>
                    <td style=""width: 30px; text-align: right; padding-left: 50px;"">{tray.TotalFrozenMains}</td>
                    <td style=""width: 150px; padding-left: 10px;"">{nameof(tray.FrozenMains)}</td>
                    <td style=""width: 30px; text-align: right; padding-left: 50px;"">{tray.TotalFrozenDesserts}</td>
                    <td style=""width: 150px; padding-left: 10px;"">{nameof(tray.FrozenDesserts)}</td>
                </tr>");

                        for (var i = 0; i < maxMeals; i++)
                        {
                            var mainMeals = tray.Mains?
                                .OrderBy(m => !(m.MealName?.IndexOf("Standard", StringComparison.OrdinalIgnoreCase) >= 0))
                                .ToList();

                            var dessertMeals = tray.Desserts?
                                .OrderBy(m => !(m.MealName?.IndexOf("Standard", StringComparison.OrdinalIgnoreCase) >= 0))
                                .ToList();

                            var frozenMainMeals = tray.FrozenMains?
                                .OrderBy(m => !(m.MealName?.IndexOf("Standard", StringComparison.OrdinalIgnoreCase) >= 0))
                                .ToList();

                            var frozenDessertMeals = tray.FrozenDesserts?
                                .OrderBy(m => !(m.MealName?.IndexOf("Standard", StringComparison.OrdinalIgnoreCase) >= 0))
                                .ToList();

                            var mainQty = i < (mainMeals?.Count ?? 0) ? mainMeals![i].Quantity.ToString() : "";
                            var mainName = i < (mainMeals?.Count ?? 0) ? mainMeals![i].MealName : "";

                            var dessertQty = i < (dessertMeals?.Count ?? 0) ? dessertMeals![i].Quantity.ToString() : "";
                            var dessertName = i < (dessertMeals?.Count ?? 0) ? dessertMeals![i].MealName : "";

                            var frozenMainQty = i < (frozenMainMeals?.Count ?? 0) ? frozenMainMeals![i].Quantity.ToString() : "";
                            var frozenMainName = i < (frozenMainMeals?.Count ?? 0) ? frozenMainMeals![i].MealName : "";

                            var frozenDessertQty = i < (frozenDessertMeals?.Count ?? 0) ? frozenDessertMeals![i].Quantity.ToString() : "";
                            var frozenDessertName = i < (frozenDessertMeals?.Count ?? 0) ? frozenDessertMeals![i].MealName : "";

                            dynamicHtml.Append($@"
                    <tr>    
                        <td style=""width: 30px; text-align: right;"">{mainQty}</td>
                        <td style=""width: 150px; padding-left: 10px;"">{mainName}</td>
                        <td style=""width: 30px; text-align: right; padding-left: 50px;"">{dessertQty}</td>
                        <td style=""width: 150px; padding-left: 10px;"">{dessertName}</td>
                        <td style=""width: 30px; text-align: right; padding-left: 50px;"">{frozenMainQty}</td>
                        <td style=""width: 150px; padding-left: 10px;"">{frozenMainName}</td>
                        <td style=""width: 30px; text-align: right; padding-left: 50px;"">{frozenDessertQty}</td>
                        <td style=""width: 150px; padding-left: 10px;"">{frozenDessertName}</td>
                    </tr>");
                        }

                        dynamicHtml.Append("</table></td></tr>");
                    }
                    dynamicHtml.Append("</table>");
                }

                var pdf = _commonService.PdfGenerator(dynamicHtml.ToString());
                return pdf;
            }
            else
            {
                return [];
            }
        }

        public async Task<ServiceOperationResult<byte[]?>> DriverList(CustomListRequest listRequest, CancellationToken ct)
        {
            var generatedPdf = await GenerateDriverPdf(listRequest, ct);

            if (generatedPdf != null && generatedPdf.Length > 0)
            {
                return ServiceOperationResult.CreateWithSuccess<byte[]?>(generatedPdf, string.Empty);
            }
            else
            {
                return ServiceOperationResult.CreateWithSuccess<byte[]?>(null, ResponseMessagesList.NoRecordFound.GetDescription());
            }
        }



        private async Task<byte[]?> GenerateDriverPdf(CustomListRequest listRequest, CancellationToken ct)
        {
            if (listRequest == null || listRequest.FromDate == null || listRequest.ToDate == null)
                return null;

            var driverListData = await reportRepository.GetDriverListAsync(listRequest, ct);
            if (driverListData == null || !driverListData.Any())
                return null;

            var orderedDriverList = driverListData
                .Where(d => !string.IsNullOrEmpty(d.OrderDate) && !string.IsNullOrEmpty(d.RouteName))
                .OrderBy(d => d.OrderDate)
                .ThenBy(d => d.RouteName)
                .ToList();

            var dateRouteGroups = orderedDriverList
                .GroupBy(d => new { d.OrderDate, d.RouteName })
                .Where(g => g.Any())
                .ToList();

            if (!dateRouteGroups.Any())
                return null;

            var routeSummaryData = await reportRepository.GetRouteMealAsync(orderedDriverList, ct);

            StringBuilder dynamicHtml = new StringBuilder();
            dynamicHtml.Append(@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body { font-family: Arial, sans-serif; font-size: 19px; }
        table { width: 100%; border-spacing: 0; }
        .page-break { page-break-before: always; }
    </style>
</head>
<body>
");

            for (int i = 0; i < dateRouteGroups.Count; i++)
            {
                var group = dateRouteGroups[i];
                string routeName = group.Key.RouteName ?? "Route";
                string kitchenName = group.First().KitchenName ?? "Kitchen";
                string dateDisplay = "";

                if (!string.IsNullOrEmpty(group.Key.OrderDate) &&
                    DateTime.TryParseExact(group.Key.OrderDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var groupDate))
                {
                    dateDisplay = groupDate.ToString("dd MMMM yy, dddd");
                }
                else
                {
                    dateDisplay = "Invalid Date";
                }

                // Add page break between groups, but not before the first group
                if (i > 0)
                {
                    dynamicHtml.Append("<div class=\"page-break\"></div>");
                }

                dynamicHtml.Append($@"
<div>
<table cellpadding=""5"" width=""100%"" style=""border-collapse: collapse; background: #fff; font-size: 19px; text-align: left;"">
    <thead>
        <tr>
            <th colspan=""2"" style=""text-align: left; font-size: 24px;"">{routeName}</th>
            <th colspan=""2"" style=""text-align: center; font-size: 24px;"">{kitchenName}</th>
            <th colspan=""2"" style=""text-align: right; font-size: 24px;"">{dateDisplay}</th>
        </tr>
        <tr style=""border-bottom: 4px solid #333; border-top: 4px solid #333;"">
            <th style=""width: 2%; padding: 5px;"">ID</th>
            <th style=""width: 23%; padding: 5px;"">Address</th>
            <th style=""width: 16%; padding: 5px;"">Name</th>
            <th style=""width: 26%; padding: 5px;"">Delivery Instructions</th>
            <th style=""width: 13%; padding: 5px;"">Meal & Qty</th>
            <th style=""width: 20%; padding: 5px;"">Label</th>
        </tr>
    </thead>
    <tbody>
");

                int rowCount = 0;
                foreach (var driver in group)
                {
                    string deliveryInstruction = string.IsNullOrWhiteSpace(driver.DeliveryInstruction) ? "NA" : driver.DeliveryInstruction;
                    string mealAndQty = (driver.MealQty ?? "").Replace(",", "<br /><br />");
                    string label = (driver.Label ?? "").Replace("@@@@", "<br /> <br />");

                    dynamicHtml.Append($@"
        <tr style=""border-bottom:4px solid #999; page-break-inside: avoid;"">
            <td style=""padding:5px; vertical-align: top;"">{driver.ClientId}</td>
            <td style=""padding:5px; vertical-align: top;"">{driver.Address ?? ""}</td>
            <td style=""padding:5px; vertical-align: top;"">{driver.FullName ?? ""}</td>
            <td style=""padding:5px; vertical-align: top;"">{deliveryInstruction}</td>
            <td style=""padding:5px; vertical-align: top;"">{mealAndQty}</td>
            <td style=""padding:5px; vertical-align: top;"">{label}</td>
        </tr>
");
                    rowCount++;
                }

                dynamicHtml.Append("</tbody></table>");

                if (rowCount == 0)
                    continue;

                var routeSummary = routeSummaryData.FirstOrDefault(r =>
                    r.RouteName == group.Key.RouteName &&
                    r.OrderDate == group.Key.OrderDate);

                if (routeSummary != null)
                {
                    string aggregatedDriverNotes = string.Join("<br />",
                        group.Select(d => string.IsNullOrWhiteSpace(d.DriverNote) ? "NA" : d.DriverNote).Distinct());
                    int mnCount = (int)(routeSummary.MN);
                    int fmnCount = (int)(routeSummary.FMN);
                    int stdCount = (int)(routeSummary.STD);
                    int smCount = (int)(routeSummary.SM);
                    int fsmCount = (int)(routeSummary.FSM);
                    int dsCount = (int)(routeSummary.DS);
                    int fdsCount = (int)(routeSummary.FDS);
                    int sdsCount = (int)(routeSummary.SDS);
                    int sdCount = (int)(routeSummary.SD);
                    int fsdCount = (int)(routeSummary.FSD);
                    string clientCountText = $"No of Clients: {routeSummary.ClientCount}";

                    dynamicHtml.Append($@"
    <table width=""100%"" cellspacing=""0"" cellpadding=""5"" style=""page-break-inside: avoid; margin:10px; background: #fff; border-spacing: 0px; font-size: 19px; text-align: left;"">
        <tr>
            <td style=""width: 35%; font-weight: 700; vertical-align: top;"">
                <table width=""100%"" cellpadding=""5"" cellspacing=""0"" style=""border-collapse: collapse; font-size: 19px; background: #fff;"">
                    <tr>
                        <td style=""border:5px solid #333; padding: 5px; font-weight: 700;"">{aggregatedDriverNotes}</td>
                    </tr>
                    <tr>
                        <td style=""font-weight: 700; padding-top: 5px;"">{ResponseMessagesList.DriverLabel.GetDescription()}</td>
                    </tr>
                </table>
            </td>
            <td style=""width: 25%; font-weight: 700; vertical-align: top;"">
                <table cellpadding=""5"" cellspacing=""0"" width=""100%"" style=""border-collapse: collapse; background: #fff; font-size: 19px; text-align: left;"">
                    <tr>
                        <td style=""padding:0px; border: 0; vertical-align: top;"">
                            <table cellpadding=""0"" width=""100%"" style=""border-collapse: collapse; background: #fff; font-size: 19px; text-align: left;"">
                                <tr style=""border:5px solid #333;"">
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{EnumHelper.GetDescription(MealType.MN)}</td>
                                    <td style=""border:0; padding:5px; width: 70%; font-size: 19px;"">Mains</td>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{mnCount}</td>
                                </tr>
                                <tr style=""border:5px solid #333;"">
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{EnumHelper.GetDescription(MealType.FMN)}</td>
                                    <td style=""border:0; padding:5px; width: 70%; font-size: 19px;"">Frozen Mains</td>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{fmnCount}</td>
                                </tr>
                                <tr>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{EnumHelper.GetDescription(MealType.STD)}</td>
                                    <td style=""border:0; padding:5px; width: 70%; font-size: 19px;"">Standard Meal</td>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{stdCount}</td>
                                </tr>
                                <tr>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{EnumHelper.GetDescription(MealType.SM)}</td>
                                    <td style=""border:0; padding:5px; width: 70%; font-size: 19px;"">Special Meal</td>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{smCount}</td>
                                </tr>
                                <tr>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{EnumHelper.GetDescription(MealType.FSM)}</td>
                                    <td style=""border:0; padding:5px; width: 70%; font-size: 19px;"">Frozen Special Meal</td>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{fsmCount}</td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
            <td style=""width: 25%; font-weight: 700; vertical-align: top;"">
                <table cellpadding=""5"" width=""100%"" style=""border-collapse: collapse; background: #fff; font-size: 19px; text-align: left;"">
                    <tr>
                        <td style=""padding:0px; border: 0; vertical-align: top;"">
                            <table cellpadding=""5"" width=""100%"" style=""border-collapse: collapse; background: #fff; font-size: 19px; text-align: left;"">
                                <tr style=""border:5px solid #333;"">
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{EnumHelper.GetDescription(MealType.DS)}</td>
                                    <td style=""border:0; padding:5px; width: 70%; font-size: 19px;"">Desserts</td>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{dsCount}</td>
                                </tr>
                                <tr style=""border:5px solid #333;"">
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{EnumHelper.GetDescription(MealType.FDS)}</td>
                                    <td style=""border:0; padding:5px; width: 70%; font-size: 19px;"">Frozen Desserts</td>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{fdsCount}</td>
                                </tr>
                                <tr>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{EnumHelper.GetDescription(MealType.SDS)}</td>
                                    <td style=""border:0; padding:5px; width: 70%; font-size: 19px;"">Standard Dessert</td>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{sdsCount}</td>
                                </tr>
                                <tr>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{EnumHelper.GetDescription(MealType.SD)}</td>
                                    <td style=""border:0; padding:5px; width: 70%; font-size: 19px;"">Special Dessert</td>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{sdCount}</td>
                                </tr>
                                <tr>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{EnumHelper.GetDescription(MealType.FSD)}</td>
                                    <td style=""border:0; padding:5px; width: 70%; font-size: 19px;"">Frozen Special Dessert</td>
                                    <td style=""border:0; padding:5px; width: 15%; font-size: 19px;"">{fsdCount}</td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
            <td style=""width:15%; font-weight: 700; vertical-align: top;"">
                <table cellpadding=""5"" width=""100%"" style=""border-collapse: collapse; background: #fff; font-size: 19px; text-align: left;"">
                    <tr>
                        <td style=""border:0; padding:0px; font-size: 19px;"">{clientCountText}</td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</div>
");
                }
            }

            dynamicHtml.Append(@"
</body>
</html>
");

            var pdf = _commonService.PdfGeneratorDriver(dynamicHtml.ToString(), true);
            return pdf != null && pdf.Length > 0 ? pdf : null;
        }


        public async Task<ServiceOperationResult<byte[]?>> LabelList(CustomListRequest listRequest, CancellationToken ct)
        {
            var generatedPdf = await GenerateLabelPdf(listRequest, ct, new RequestIdDto());

            if (generatedPdf != null && generatedPdf.Length > 0)
            {
                // Return success with data
                return ServiceOperationResult.CreateWithSuccess<byte[]?>(generatedPdf, string.Empty);
            }
            else
            {
                // Return success with empty payload and informational message
                return ServiceOperationResult.CreateWithSuccess<byte[]?>(null, ResponseMessagesList.NoRecordFound.GetDescription());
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
        new LabelTemplate { X = 21.36f, Y = 157.44f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 207.60f, Y = 157.44f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 396.08f, Y = 157.44f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 21.36f, Y = 289.20f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 207.60f, Y = 289.20f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 396.08f, Y = 289.20f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 21.36f, Y = 420.96f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 207.60f, Y = 420.96f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 396.08f, Y = 420.96f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 21.36f, Y = 552.72f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 207.60f, Y = 552.72f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 396.08f, Y = 552.72f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 21.36f, Y = 684.48f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 207.60f, Y = 684.48f, Width = 180f, Height = 131.76f },
        new LabelTemplate { X = 396.08f, Y = 684.48f, Width = 180f, Height = 131.76f }
    };
        }
        public async Task<byte[]> GenerateLabelPdf(CustomListRequest listRequest, CancellationToken ct, RequestIdDto id)
        {
            var driverListData = await reportRepository.GetLabelListAsync(listRequest, ct, id);

            if (driverListData == null || driverListData.Count == 0)
            {
                return null;
            }

            using var ms = new MemoryStream();
            var doc = new Document(PageSize.A4, 0, 0, 0, 0);
            var writer = PdfWriter.GetInstance(doc, ms);
            doc.Open();

            PdfContentByte cb = writer.DirectContent;

            var regularFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, iTextSharp.text.Font.NORMAL);
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, iTextSharp.text.Font.BOLD);

            var labelTemplates = GetLabelTemplates();
            int labelsPerPage = labelTemplates.Count;

            string currentCategory = null;
            int labelIndex = 0;

            for (int i = 0; i < driverListData.Count; i++)
            {
                var item = driverListData[i];
                string itemCategory = item.MealName;

                if (i > 0 && itemCategory != currentCategory)
                {
                    doc.NewPage();
                    currentCategory = itemCategory;
                    labelIndex = 0;
                }
                else if (i == 0)
                {
                    currentCategory = itemCategory;
                    labelIndex = 0;
                }

                var pos = labelTemplates[labelIndex];
                float WALKERx = pos.X;
                float labelWidth = pos.Width;
                float labelHeight = pos.Height;

                float labelTopY = doc.PageSize.Height - pos.Y;

                float contentHeight = 40f;
                float y = labelTopY - (labelHeight * 0.1f);

                string dateText = item.OrderDate;
                float textWidth = boldFont.BaseFont.GetWidthPoint(dateText, 10f);
                float textHeight = boldFont.BaseFont.GetAscentPoint(dateText, 10f) - boldFont.BaseFont.GetDescentPoint(dateText, 10f);
                float paddingX = 0.5f * 2.83465f;
                float paddingY = 0.3f * 2.83465f;
                float dateBorderWidth = textWidth + paddingX * 2;
                float dateBorderHeight = textHeight + paddingY * 2;
                float dateX = WALKERx + labelWidth - dateBorderWidth - 2.83465f - 1f;
                float dateY = y - dateBorderHeight - 2.83465f * 1.5f;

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
                DrawLine(item.RouteName, bold: false);
                DrawLine(item.FullName, bold: false);
                DrawLine($"{item.MealName}");
                DrawLine(item.Label, bold: false);

                labelIndex++;

                if (labelIndex >= labelsPerPage && (i + 1) < driverListData.Count)
                {
                    doc.NewPage();
                    labelIndex = 0;
                }
            }

            doc.Close();
            return ms.ToArray();
        }
    
    }
}

