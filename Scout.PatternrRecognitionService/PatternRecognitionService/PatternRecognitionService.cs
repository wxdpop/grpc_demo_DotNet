using Scout.PatternRecognition.Model.PatternRecognition;
using Scout.Common.Output;
using Scout.PatternrRecognition.Grpc.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Scout.CaseManagement.Model;
using Scout.GrpcService;
using Scout.PatternRecognition.Model.Alert;
using Scout.PatternrRecognitionService.HumanLoopService;
using Scout.PatternRecognition.Model.HumanLook;
using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Logging;

namespace Scout.PatternrRecognitionService.PatternLibraryService
{
    public class PatternRecognitionService : IPatternRecognitionService
    {
        private readonly ICaseManagementGrpcService _caseManagementGrpcService;
        private readonly IAlertService _alertService;
        private readonly IHumanLoopService _humanLoopService;
        private readonly ILogger _logger;
        public PatternRecognitionService(ICaseManagementGrpcService caseManagementGrpcService,
            IAlertService alertService,
            IHumanLoopService humanLoopService
            //  ,ILogger logger
            )
        {
            _caseManagementGrpcService = caseManagementGrpcService;
            _alertService = alertService;
            _humanLoopService = humanLoopService;
            //  _logger = logger;
        }
        /// <summary>
        /// request case management person data 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<IResponseOutput> CaseManagmentPatternRecognitionAsync(PushDataRequestModel input)
        {
            int riskScore = 0;
            try
            {


                //  Recognition successful
                if (input.PersonID == "A10")
                {
                    UpdateCaseManagementRiskScoreInput request = new UpdateCaseManagementRiskScoreInput();
                    request.CaseId = input.CaseId.ToString();
                    request.PatternType = "Service test";
                    request.PatternRiskScore = 390;

                    riskScore = request.PatternRiskScore??0;

                    // update case management risk score
                    await UpdateCaseManagementRiskScoreAsync(request);

                    if (request.PatternRiskScore >= 300)
                    {
                        AlertEntity alertEntity = new AlertEntity()
                        {
                            CaseId = request.CaseId,
                            PatternRiskScore = request.PatternRiskScore,
                            PatternType = request.PatternType,
                            PatternImpact = 0,
                            PatternTimeStamp = DateTime.UtcNow,
                            PersonId = input.PersonID,
                            EventType = "",
                            Priority = 1,
                            ConfidenceScore = 1,
                        };
                        // _alertService 

                        //notice
                        if (request.PatternRiskScore >= 300 && request.PatternRiskScore < 700)
                        {
                            alertEntity.NotificationOrAlert = PatternRecognition.Model.Enum.Notices.Notification;
                        }
                        //alert   request.PatternRiskScore >= 700
                        else
                        {
                            alertEntity.NotificationOrAlert = PatternRecognition.Model.Enum.Notices.Alert;
                        }

                        await _alertService.AddAlertAsync(alertEntity);
                    }

                }

                // Recognition fail  enter human loop   ConfidenceScore < 1
                if (input.PersonID == "A11")
                {
                    string patternType = "service";

                    HumanLookTaskInput humanLook = new HumanLookTaskInput()
                    {
                        CaseId = input.CaseId,
                        NotificationOrAlert = PatternRecognition.Model.Enum.Notices.Notification,
                        PersonId = input.PersonID,
                        PatternRiskScore = 300,
                        PatternType = patternType,
                        PatternTimeStamp = DateTime.UtcNow,
                        ConfidenceScore = "0.2",
                        Priority = 1

                    };

                    await _humanLoopService.AddHumanLoopAsync(humanLook);

                    UpdateCaseManagementRiskScoreInput request = new UpdateCaseManagementRiskScoreInput();
                    request.CaseId = input.CaseId.ToString();
                    request.PatternType = patternType;
                    request.PatternRiskScore = 300;

                    // update case management risk score
                    await UpdateCaseManagementRiskScoreAsync(request);

                    riskScore = request.PatternRiskScore ?? 0;
                }

                if (input.PersonID == "A3")
                {

                }
            }
            catch (Exception ex)
            {
                return ResponseOutput.NotOk(ex.Message);
            }

            //send alert email
            if (riskScore > 700)
            {
               await SendEmail();
            }

            return ResponseOutput.Ok();

        }

        public async Task PattrenRuleAsync(CaseManagementInput input)
        {


        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input">risk score</param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<IResponseOutput> UpdateCaseManagementRiskScoreAsync(UpdateCaseManagementRiskScoreInput input)
        {
            var model = new UpdataRiskScoreRequest();
            model.PatternRiskScore = input.PatternRiskScore ?? 0;
            model.CaseId = input.CaseId;
            model.PatternType = input.PatternType;

            var retsult = await _caseManagementGrpcService.UpdateCaseManagementRiskScoreAsync(model);

            //send alert email
            if (model.PatternRiskScore > 700)
            {
               await SendEmail();
            }

            return ResponseOutput.Ok(retsult);
        }

        /// <summary>
        /// send alert eamil
        /// </summary>
        /// <returns></returns>
        private  async Task<bool> SendEmail()
        {
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            Task.Run(() => {
                SmtpClient client = new SmtpClient("smtp.qq.com");
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = new System.Net.NetworkCredential("shenghuozuofeng@qq.com", "nphkykxtkajtbjdf");

                MailAddress from = new MailAddress("shenghuozuofeng@qq.com", "system ", Encoding.UTF8);

                MailAddress to = new MailAddress("rudai.ning@pacteraedge.com", "", Encoding.UTF8);


                StringBuilder sb = new StringBuilder();
                sb.Append("https://digitaltechedge.sharepoint.com/:i:/r/sites/AcceleratorsSolutionsHome-DFP-AssetProtectionSuite/Shared%20Documents/DFP%20-%20Asset%20Protection%20Suite/Solutions%20Team/BA%20Doc/SCOUT%20MVP%20Process.png?csf=1&web=1");

                MailMessage message = new MailMessage(from, to);
                message.Body = sb.ToString();
                message.BodyEncoding = Encoding.UTF8;
                message.Subject = "pattern recognition  alert ";
                message.SubjectEncoding = Encoding.UTF8;
                message.IsBodyHtml = false;

                try
                {
                    client.Send(message);
                }
                catch (InvalidOperationException iex)
                { }
                catch (Exception ex)
                { }

            });
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed

            return true;
        }

    }
}
