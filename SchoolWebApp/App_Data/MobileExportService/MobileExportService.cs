using BusinessLogic;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SchoolEntities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Hosting;
using Utility;


namespace MobileExportService.Service
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "MobileReceiptService" in code, svc and config file together.
    public class MobileExportService : IMobileExportService
    {
        #region Data Member(s)

        private ReportDocument crReportDocument;
        private int miSchoolId;
        private int miAcademicYearId;
        private int miStudentId;
        private string msStandardName;
        private int miStdDivId;
        private int miStandardId;
        private int miAssessmentId;
        private bool mbIsLateJoinee;
        List<string> mlstPioneerGradeReportStandards = new List<string> { "Senior KG", "1", "2" };
        List<string> mlstThePioneerSchoolGradeReportStandards = new List<string> { "Nursery", "Junior KG", "Senior KG", "1", "2" };
        List<string> mlstBasicParams = new List<string> { "SchoolName", "AcademicYear", "Organisation Name" };

        #endregion

        #region Constant(s)

        private const int I_PPS_2020_21 = 51;
        private const int I_PPS_2022_23 = 53;
        private const int I_PPS_2023_24 = 54;
        private const int I_PPS_2024_25 = 55;
        private const int I_PPS_2025_26 = 56;

        private const string S_GENERIC_ERROR = "Error generating report.";

        #endregion

        #region Public Method(s)

        /// <summary>
        /// This method is used to return receipt file name.
        /// </summary>
        /// <param name="aiSchoolId"></param>
        /// <param name="asReceiptNo"></param>
        /// <param name="aiAcademicYearId"></param>
        /// <param name="aiAccountHeaderId"></param>
        /// <param name="aiIsRefundFee"></param>
        /// <param name="aiStudentId"></param>
        /// <param name="asSerialNo"></param>
        /// <returns></returns>
        public string GetReceiptFileName(int aiSchoolId, string asReceiptNo, int aiAcademicYearId, int aiAccountHeaderId, string aiIsRefundFee, int aiStudentId, string asSerialNo)
        {
            return DisplayReport(aiSchoolId, asReceiptNo, aiAcademicYearId, aiAccountHeaderId, aiIsRefundFee, aiStudentId, asSerialNo, 0);
        }

        public string GetAdmissionReceiptFileName(int aiSchoolId, int aiAcademicYearId, int aiAdmissionId)
        {
            return DisplayReport(aiSchoolId, "0", aiAcademicYearId, 0, "0", 0, "0", aiAdmissionId);
        }

        /// <summary>
        /// This method is used to return challan file name.
        /// </summary>
        /// <param name="aiSchoolId"></param>
        /// <param name="aiAcademicYearId"></param>
        /// <param name="aiStandardId"></param>
        /// <param name="aiStandardDivID"></param>
        /// <param name="aiStudentId"></param>
        /// <param name="asPayableFor"></param>
        /// <returns></returns>
        public string GetChallanFileName(int aiSchoolId, int aiAcademicYearId, int aiStandardId, int aiStandardDivID, int aiStudentId, string asPayableFor)
        {
            string sFilterStr = "(usp_GetFeeChallanDetailsForAaryan.School_Id}=" + aiSchoolId + "AND usp_GetFeeChallanDetailsForAaryan.Academic_Year_Id}=" + aiAcademicYearId + "AND usp_GetFeeChallanDetailsForAaryan.Standard_Id}=" + aiStandardId + "AND usp_GetFeeChallanDetailsForAaryan.SchoolWise_Standard_Division_Id}=" + aiStandardDivID + "AND usp_GetFeeChallanDetailsForAaryan.Student_Id}=" + aiStudentId + " AND usp_GetFeeChallanDetailsForAaryan.PayableFor}=" + asPayableFor + ") @";

            string sFileName = @"\RITeSchool\OtherDownloads\ChallanDownloads\" + "Challan_" + GetDateFormat() + ".pdf";
            string sDownloadPath = HostingEnvironment.ApplicationPhysicalPath + sFileName;

            ReportDisplay oReportDisplay = new ReportDisplay(Constants.ExportReports.ClasswiseBankChallan_Aaryan, sFilterStr, ExportFormatType.PortableDocFormat, sDownloadPath, false);
            oReportDisplay.IsServiceCall = true;
            oReportDisplay.BasePath = HostingEnvironment.ApplicationPhysicalPath;
            oReportDisplay.SchoolId = aiSchoolId;
            oReportDisplay.AcademicYearId = aiAcademicYearId;
            oReportDisplay.SchoolName = string.Empty;
            oReportDisplay.DisplayReport();

            return sFileName;
        }

        public string GetReportFileNameInFormat(int aiSchoolId, int aiAcademicYearId, int aiLoginUserId, int aiReportId, Constants.ExportReports aoExportReports, List<ParameterPair> aoParameterPairs, int aiExportFormatType)
        {
            if (aoParameterPairs.Count > 0)
            {
                string sRecordSelectionFormula = GetRecordSelectionFormula(aiSchoolId, aiAcademicYearId, aiLoginUserId, aiReportId, aoExportReports, aoParameterPairs);

                if (string.IsNullOrEmpty(sRecordSelectionFormula))
                    return "0:" + "Selection formula should not be blank.";

                ExportFormatType oExportFormatType = ExportFormatType.PortableDocFormat;
                if (aiExportFormatType != 0)
                    oExportFormatType = (ExportFormatType)aiExportFormatType;

                string sExtension = ".pdf";
                if (oExportFormatType == ExportFormatType.RichText)
                    sExtension = ".doc";
                else if (oExportFormatType == ExportFormatType.Excel)
                    sExtension = ".xls";

                string sFileName = @"\RITeSchool\OtherDownloads\AllDownloads\" + aoExportReports.ToString() + "_" + GetDateFormat() + sExtension;
                string sDownloadPath = HostingEnvironment.ApplicationPhysicalPath + sFileName;

                ReportDisplay oReportDisplay = new ReportDisplay(aoExportReports, sRecordSelectionFormula, oExportFormatType, sDownloadPath, false);
                oReportDisplay.IsServiceCall = true;
                oReportDisplay.BasePath = HostingEnvironment.ApplicationPhysicalPath;
                oReportDisplay.SchoolId = aiSchoolId;
                oReportDisplay.AcademicYearId = aiAcademicYearId;
                oReportDisplay.SchoolName = string.Empty;
                oReportDisplay.DisplayReport();

                if (oReportDisplay.IsReportGennerated)
                    return "1:" + sFileName;
                else
                    return "0:" + "Failed to export.";
            }
            else
                return "0:Parameter list is blank.";
        }

        public string GetReportFileName(int aiSchoolId, int aiAcademicYearId, int aiLoginUserId, int aiReportId, Constants.ExportReports aoExportReports, List<ParameterPair> aoParameterPairs)
        {
            if (aoParameterPairs.Count > 0)
            {
                string sRecordSelectionFormula = GetRecordSelectionFormula(aiSchoolId, aiAcademicYearId, aiLoginUserId, aiReportId, aoExportReports, aoParameterPairs);
                ExportFormatType oExportFormatType = GetFileType(aoExportReports, aiSchoolId, aiReportId);

                string sFileName = @"\RITeSchool\OtherDownloads\AllDownloads\" + aoExportReports.ToString() + "_" + GetDateFormat() + ".pdf";
                string sDownloadPath = HostingEnvironment.ApplicationPhysicalPath + sFileName;
                ReportDisplay oReportDisplay = new ReportDisplay(aoExportReports, sRecordSelectionFormula, oExportFormatType, sDownloadPath, false);
                oReportDisplay.IsServiceCall = true;
                oReportDisplay.BasePath = HostingEnvironment.ApplicationPhysicalPath;
                oReportDisplay.SchoolId = aiSchoolId;
                oReportDisplay.AcademicYearId = aiAcademicYearId;
                oReportDisplay.SchoolName = string.Empty;
                oReportDisplay.DisplayReport();

                return "1:" + sFileName;
            }
            else
                return "0:Parameter list is blank.";
        }

        private ExportFormatType GetFileType(Constants.ExportReports aoExportReports, int aiSchoolId, int aiReportId)
        {
            return ExportFormatType.PortableDocFormat;
        }

        private string GetRecordSelectionFormula(int aiSchoolId, int aiAcademicYearId, int aiLoginUserId, int aiReportId, Constants.ExportReports aoExportReports, List<ParameterPair> aoParameterPairs)
        {
            string sRecordSelectionFormula = string.Empty;
            var aoDictParameters = aoParameterPairs != null
            ? aoParameterPairs.ToDictionary(p => p.Name, p => p.Value)
            : new Dictionary<string, string>();

            if (aoExportReports == Constants.ExportReports.LessonPlan)
            {
                int iSubjectId = 0, iStdDivId = 0;

                if (aoDictParameters["StartDate"] == null & aoDictParameters["EndDate"] == null)
                {
                    sRecordSelectionFormula = "(usp_GetLessonPlanDetailsForReport.SchoolId}=" + aiSchoolId + " AND  usp_GetLessonPlanDetailsForReport.AcademicYearId} =" + aiAcademicYearId + " AND usp_GetLessonPlanDetailsForReport.UserId}=" + aoDictParameters["UserId"] + " AND usp_GetLessonPlanDetailsForReport.SubjectId}=" + iSubjectId + " AND usp_GetLessonPlanDetailsForReport.StandardDivisionId}=" + iStdDivId +
                            " AND usp_GetLessonPlanDetailsForReport.StartDate}=null" + "  AND  usp_GetLessonPlanDetailsForReport.EndDate}=null" + ")" + "@ ";
                }
                else if (aoDictParameters["StartDate"] != null && aoDictParameters["EndDate"] == null)
                {
                    sRecordSelectionFormula = "(usp_GetLessonPlanDetailsForReport.SchoolId}=" + aiSchoolId + " AND  usp_GetLessonPlanDetailsForReport.AcademicYearId} =" + aiAcademicYearId + " AND usp_GetLessonPlanDetailsForReport.UserId}=" + aoDictParameters["UserId"] + " AND usp_GetLessonPlanDetailsForReport.SubjectId}=" + iSubjectId + " AND usp_GetLessonPlanDetailsForReport.StandardDivisionId}=" + iStdDivId +
                            " AND usp_GetLessonPlanDetailsForReport.StartDate}=" + aoDictParameters["StartDate"] + "  AND  usp_GetLessonPlanDetailsForReport.EndDate}=null" + ")" + "@ ";
                }
                else if (aoDictParameters["StartDate"] == null && aoDictParameters["EndDate"] != null)
                {
                    sRecordSelectionFormula = "(usp_GetLessonPlanDetailsForReport.SchoolId}=" + aiSchoolId + " AND  usp_GetLessonPlanDetailsForReport.AcademicYearId} =" + aiAcademicYearId + " AND usp_GetLessonPlanDetailsForReport.UserId}=" + aoDictParameters["UserId"] + " AND usp_GetLessonPlanDetailsForReport.SubjectId}=" + iSubjectId + " AND usp_GetLessonPlanDetailsForReport.StandardDivisionId}=" + iStdDivId +
                            " AND usp_GetLessonPlanDetailsForReport.StartDate}=null" + "  AND  usp_GetLessonPlanDetailsForReport.EndDate}=" + aoDictParameters["EndDate"] + ")" + "@ ";
                }
                else
                {
                    sRecordSelectionFormula = "(usp_GetLessonPlanDetailsForReport.SchoolId}=" + aiSchoolId + " AND  usp_GetLessonPlanDetailsForReport.AcademicYearId} =" + aiAcademicYearId + " AND usp_GetLessonPlanDetailsForReport.UserId}=" + aoDictParameters["UserId"] + " AND usp_GetLessonPlanDetailsForReport.SubjectId}=" + iSubjectId + " AND usp_GetLessonPlanDetailsForReport.StandardDivisionId}=" + iStdDivId +
                            " AND usp_GetLessonPlanDetailsForReport.StartDate}=" + aoDictParameters["StartDate"] + "  AND  usp_GetLessonPlanDetailsForReport.EndDate}=" + aoDictParameters["EndDate"] + ")" + "@ ";
                }
            }
            else if (aoExportReports == Constants.ExportReports.CancellationFormDetails)
            {
                sRecordSelectionFormula = "(usp_GetCancellationFormDetails.School_Id}=" + aiSchoolId + "AND usp_GetCancellationFormDetails.Academic_Year_Id}=" + aiAcademicYearId + "AND usp_GetCancellationFormDetails.Standard_Id}=" + aoDictParameters["Standard_Id"] + "AND usp_GetCancellationFormDetails.Division_Id}=" + aoDictParameters["Division_Id"] + "AND usp_GetCancellationFormDetails.Student_Id}=" + aoDictParameters["Student_Id"] + "AND usp_GetCancellationFormDetails.SubmittedBy}=" + aoDictParameters["SubmittedBy"] + aoDictParameters["CancFormId"] + ") @";
            }
            else if (aoExportReports == Constants.ExportReports.FormNo16Report)
            {
                sRecordSelectionFormula = "(usp_GetIncomeTaxDetailsForReort.School_Id}=" + aiSchoolId + " AND  usp_GetIncomeTaxDetailsForReort.Academic_Year_Id} =" + aiAcademicYearId + " AND usp_GetIncomeTaxDetailsForReort.FinancialYearId}=" + aoDictParameters["FinancialYearId"] +
               " AND  usp_GetIncomeTaxDetailsForReort.StaffGroupsId} = null AND  usp_GetIncomeTaxDetailsForReort.HasFullAccess} = 1 AND usp_GetIncomeTaxDetailsForReort.UserId}=" + aoDictParameters["UserId"] + ")" + "@ ";
            }
            else if (aoExportReports == Constants.ExportReports.AppointmentLetter)
            {
                sRecordSelectionFormula = "(usp_GetAppointmentDetailsForReport.School_Id}=" + aiSchoolId + " AND usp_GetAppointmentDetailsForReport.Academic_Year_Id}=" + aiAcademicYearId + " AND usp_GetAppointmentDetailsForReport.AppointmentId}=" + aoDictParameters["AppointmentId"] + ")" + "@ ";
            }
            else if (aoExportReports == Constants.ExportReports.ServiceContract)
            {
                sRecordSelectionFormula = "(usp_GetServiceContractDetails.School_Id}=" + aiSchoolId + " AND usp_GetServiceContractDetails.AppointmentId}=" + aoDictParameters["AppointmentId"] + ")" + "@ ";
            }
            else if (aoExportReports == Constants.ExportReports.SalarySlipReport)
            {
                sRecordSelectionFormula = "(usp_GetSalarySlipDetails.School_Id}=" + aiSchoolId + " AND  usp_GetSalarySlipDetails.Academic_Year_Id} =" + aiAcademicYearId + " AND usp_GetSalarySlipDetails.FromDate}=" + aoDictParameters["FromDate"] + " AND usp_GetSalarySlipDetails.StaffGroupsId} = null AND usp_GetSalarySlipDetails.UserId} = null AND usp_GetSalarySlipDetails.LoginUserId} = " + aoDictParameters["LoginUserId"] + " AND  usp_GetSalarySlipDetails.ToDate} =" + aoDictParameters["ToDate"] + ")" + "@ ";
            }
            else if (aoExportReports == Constants.ExportReports.MaterialwiseStockDetails)
            {
                sRecordSelectionFormula = "(usp_GetMaterialwiseStockDetails.School_Id}=" + aiSchoolId + "AND usp_GetMaterialwiseStockDetails.Academic_Year_Id}=" + aiAcademicYearId + " AND usp_GetMaterialwiseStockDetails.CategoryId}=" + aoDictParameters["CategoryId"] + " AND usp_GetMaterialwiseStockDetails.ItemIds}=" + aoDictParameters["ItemIds"] + ") @";
            }
            else if (aoExportReports == Constants.ExportReports.ItemDetailsReport)
            {
                sRecordSelectionFormula = "(usp_GetItemDetailsforReport.SchoolID}=" + aiSchoolId + "AND usp_GetItemDetailsforReport.ItemCode}=" + aoDictParameters["ItemCode"] + "AND usp_GetItemDetailsforReport.ItemName}=" + aoDictParameters["ItemName"] +
                "AND usp_GetItemDetailsforReport.RackNo }=" + aoDictParameters["RackNo"] + "AND usp_GetItemDetailsforReport.ShelfNo}=" + aoDictParameters["ShelfNo"] + "AND usp_GetItemDetailsforReport.Hall}=" + aoDictParameters["Hall"] +
                "AND usp_GetItemDetailsforReport.IsQtyBelowReorderLevel}=" + aoDictParameters["IsQtyBelowReorderLevel"] +
                "AND usp_GetItemDetailsforReport.CategoryId}=" + aoDictParameters["CategoryId"] + ") @";
            }
            else if (aoExportReports == Constants.ExportReports.GSTInvoiceDetails)
            {
                sRecordSelectionFormula = "(usp_GetGSTInvoiceReport.School_Id}=" + aiSchoolId + "AND usp_GetGSTInvoiceReport.Academic_Year_Id}=" + aiAcademicYearId + " AND usp_GetGSTInvoiceReport.Invoice_Id}=" + aoDictParameters["Invoice_Id"] + ") @";
            }
            else if (aoExportReports == Constants.ExportReports.AdmissionFormReport)
            {
                if (aiSchoolId == Constants.SchoolId.PPSH.ToInt())
                    sRecordSelectionFormula = "(usp_GetAdmmissionFormReport.SchoolId}=" + aiSchoolId + " AND usp_GetAdmmissionFormReport.StudentAdmissionId}=" + aoDictParameters["StudentAdmissionId"] + " AND usp_GetAdmmissionFormReport.IsTeachersCopy}=" + aoDictParameters["IsTeachersCopy"] + " AND usp_GetAdmmissionFormReport.AdmissionForCurrentYear}=" + aoDictParameters["AdmissionForCurrentYear"] + ") @";
                else
                    sRecordSelectionFormula = "(usp_GetAdmmissionFormReport.SchoolId}=" + aiSchoolId + " AND usp_GetAdmmissionFormReport.StudentAdmissionId}=" + aoDictParameters["StudentAdmissionId"] + " AND usp_GetAdmmissionFormReport.AdmissionForCurrentYear}=" + aoDictParameters["AdmissionForCurrentYear"] + ") @";
            }
            else if (aoExportReports == Constants.ExportReports.ConsolidatedStudentAdmissionList)
            {
                sRecordSelectionFormula = "(usp_GetConsolidatedStudentAdmissionList.School_Id}=" + aiSchoolId + " AND  usp_GetConsolidatedStudentAdmissionList.Academic_Year_Id} =" + aiAcademicYearId +
             " AND usp_GetConsolidatedStudentAdmissionList.StandardId}=" + aoDictParameters["StandardId"] +
              " AND  usp_GetAllStudentOfAdmissionsLottery.SchoolName} =" + aoDictParameters["SchoolName"] +
              " AND  usp_GetAllStudentOfAdmissionsLottery.AcademicYear} =" + aoDictParameters["AcademicYear"] +
              " AND  usp_GetAllStudentOfAdmissionsLottery.OrganisationName} =" + aoDictParameters["OrganisationName"] + ")" + "@";
            }
            else if (aoExportReports == Constants.ExportReports.AdmissionLotteryDetails)
            {
                sRecordSelectionFormula = "(usp_GetAllStudentOfAdmissionsLottery.School_Id}=" + aiSchoolId + " AND  usp_GetAllStudentOfAdmissionsLottery.Academic_Year_Id} =" + aiAcademicYearId +
      " AND usp_GetAllStudentOfAdmissionsLottery.Standard_Id}=" + aoDictParameters["Standard_Id"] + " AND  usp_GetAllStudentOfAdmissionsLottery.cSelectedInLottery} =" + aoDictParameters["cSelectedInLottery"]
       + " AND  usp_GetAllStudentOfAdmissionsLottery.IsConfirmed} =" + aoDictParameters["IsConfirmed"] +
       " AND  usp_GetAllStudentOfAdmissionsLottery.SchoolName} =" + aoDictParameters["SchoolName"] +
       " AND  usp_GetAllStudentOfAdmissionsLottery.AcademicYear} =" + aoDictParameters["AcademicYear"] +
       " AND  usp_GetAllStudentOfAdmissionsLottery.OrganisationName} =" + aoDictParameters["OrganisationName"] +
       " AND  usp_GetAllStudentOfAdmissionsLottery.ListName} =" + aoDictParameters["ListName"] + ")" + "@";
            }
            else if (aoExportReports == Constants.ExportReports.ExportVehicleDetails)
            {
                sRecordSelectionFormula = "(usp_ExportVehicleDetails.SchoolId}=" + aiSchoolId + " AND  usp_ExportVehicleDetails.AcademicYearId} =" + aiAcademicYearId + ")" + "@ ";
            }
            else if (aoExportReports == Constants.ExportReports.VehicleDocumentDetails)
            {
                sRecordSelectionFormula = "(usp_GetVehicleDocumentDetailsForReport.Id}=" + aoDictParameters["Id"] + " AND usp_GetVehicleDocumentDetailsForReport.SchoolId}=" + aiSchoolId + " AND usp_GetVehicleDocumentDetailsForReport.AcademicYearId}=" + aiAcademicYearId + " AND usp_GetVehicleDocumentDetailsForReport.Filter}=" + aoDictParameters["Filter"] + " AND usp_GetVehicleDocumentDetailsForReport.ShowAll}=" + aoDictParameters["ShowAll"] + ")@";
            }
            else if (aoExportReports == Constants.ExportReports.VehicleBillingDetails)
            {
                sRecordSelectionFormula = "([Transport].[usp_GetVehicleBillingDetails].School_Id}=" + aiSchoolId + " AND [Transport].[usp_GetVehicleBillingDetails].Academic_Year_Id}=" + aiAcademicYearId + " AND [Transport].[usp_GetVehicleBillingDetails].StartDate}=" + aoDictParameters["StartDate"] + " AND [Transport].[usp_GetVehicleBillingDetails].EndDate}=" + aoDictParameters["EndDate"] + " AND [Transport].[usp_GetVehicleBillingDetails].VehicleId}=" + aoDictParameters["VehicleId"] + ") @";
            }
            else if (aoExportReports == Constants.ExportReports.PODetails)
            {
                sRecordSelectionFormula = "(usp_GetPODetailsForReport.SchoolId}=" + aiSchoolId + "AND usp_GetPODetailsForReport.FinancialYearId}=" + aoDictParameters["FinancialYearId"] + "AND usp_GetPODetailsForReport.PoMasterId}=" + aoDictParameters["PoMasterId"] + ") @";
            }
            else if (aoExportReports == Constants.ExportReports.LeavingCerificatePPSN
                || aoExportReports == Constants.ExportReports.LeavingCertificateSS
                || aoExportReports == Constants.ExportReports.LeavingCertificatePP
                || aoExportReports == Constants.ExportReports.LeavingCertificateSNS
                || aoExportReports == Constants.ExportReports.LeavingCertificateSSN
                || aoExportReports == Constants.ExportReports.LeavingCertificateSSNMarathi
                || aoExportReports == Constants.ExportReports.LeavingCertificateSPS
                || aoExportReports == Constants.ExportReports.LeavingCertificateOWS
                || aoExportReports == Constants.ExportReports.LeavingCertificatePPSH
                || aoExportReports == Constants.ExportReports.LeavingCertificateMVPS
                || aoExportReports == Constants.ExportReports.LeavingCertificateDPIS)
            {
                SchoolWiseAcademicYearMasterBL oSchoolAcademicYearBL = new SchoolWiseAcademicYearMasterBL();
                DataTable oDTSchoolInfo = oSchoolAcademicYearBL.GetSchoolInfo(aiSchoolId, aiAcademicYearId);
                string sAcademicYearName = "Year " + oDTSchoolInfo.Rows[Constants.I_ZERO]["Year"].ToString();
                string sOrgName = oDTSchoolInfo.Rows[Constants.I_ZERO]["School_Orgn_Name"].ToString();
                //string sSchoolName = Session[Constants.S_SESSION_SCHOOL_NAME].ToString();
                string sSchoolName = oDTSchoolInfo.Rows[Constants.I_ZERO]["School_Name"].ToString();


                if (aiSchoolId == Constants.SchoolId.LFS.ToInt())
                    sRecordSelectionFormula = "(usp_LeavingCertificateForLFS.School_Id}=" + aiSchoolId + " AND  usp_LeavingCertificateForLFS.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + " AND  usp_LeavingCertificateForLFS.Academic_Year_Id} =" + aiAcademicYearId + " AND  usp_LeavingCertificate.PrintDate} = " + aoDictParameters["PrintDate"] + ") @";
                else if (aiSchoolId == Constants.SchoolId.SSN.ToInt())
                {

                    sRecordSelectionFormula = "(usp_LeavingCertificate_SSN.School_Id}=" + aiSchoolId + " AND  usp_LeavingCertificate_SSN.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + " AND  usp_LeavingCertificate_SSN.PrintDate} = " + aoDictParameters["PrintDate"] + " AND usp_LeavingCertificate_SSN.DisplayInMarathi } =" + aoDictParameters["DisplayInMarathi"] + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.SPS.ToInt())
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificate_SPS.School_Id}=" + aiSchoolId + " AND  usp_LeavingCertificate_SPS.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + " AND  usp_LeavingCertificate_SPS.PrintDate} = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.OWS.ToInt())
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificate_OWS.School_Id}=" + aiSchoolId + " AND  usp_LeavingCertificate_OWS.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + " AND  usp_LeavingCertificate_OWS.PrintDate} = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if ((aiSchoolId == Constants.SchoolId.CSNP.ToInt() || aiSchoolId == Constants.SchoolId.CSNS.ToInt()))
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificate_SSN.School_Id}=" + aiSchoolId + " AND  usp_LeavingCertificate_SSN.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + " AND  usp_LeavingCertificate_SSN.PrintDate} = " + aoDictParameters["PrintDate"] + " AND usp_LeavingCertificate_SSN.DisplayInMarathi } =" + Constants.S_ZERO + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.SVP.ToInt())
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificate_SVP.School_Id}=" + aiSchoolId + " AND  usp_LeavingCertificate_SVP.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + " AND  usp_LeavingCertificate_SVP.PrintDate} = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.PPSH.ToInt())
                {
                    sRecordSelectionFormula = "(usp_TransferCertificate_PPSH.School_Id}=)" + aiSchoolId + "AND usp_TransferCertificate_PPSH.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + "AND usp_TransferCertificate_PPSH.PrintDate} = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.HSP.ToInt())
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificateHSP.School_Id}=)" + aiSchoolId + "AND usp_LeavingCertificateHSP.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + "AND usp_LeavingCertificateHSP.PrintDate} = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.MVPS.ToInt())
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificateMVPS.School_Id}=)" + aiSchoolId + "AND usp_LeavingCertificateMVPS.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + "AND usp_LeavingCertificateMVPS.PrintDate} = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.ZLSP.ToInt())
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificateDYP.School_Id}=)" + aiSchoolId + "AND usp_LeavingCertificateDYP.Enrolment_Number =" + aoDictParameters["Enrolment_Number"] + "AND usp_LeavingCertificateDYP;.PrintDate = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if (SchoolBase.Settings.IsAaryanSchool)
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificateForAryan.School_Id}=)" + aiSchoolId + "AND usp_LeavingCertificateForAryan.Enrolment_Number =" + aoDictParameters["Enrolment_Number"] + "AND usp_LeavingCertificateForAryan;.PrintDate = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.DYPV.ToInt()) //
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificateForDYPV.School_Id}=)" + aiSchoolId + "AND usp_LeavingCertificateForDYPV.Enrolment_Number =" + aoDictParameters["Enrolment_Number"] + "AND usp_LeavingCertificateForDYPV;.PrintDate = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.NPS.ToInt()) //NPS
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificateNurseryTo9th_NPS.School_Id}=)" + aiSchoolId + "AND usp_LeavingCertificateNurseryTo9th_NPS.Enrolment_Number =" + aoDictParameters["Enrolment_Number"] + "AND usp_LeavingCertificateNurseryTo9th_NPS;.PrintDate = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.VPMCPS.ToInt())
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificate_VPMCPS.School_Id}=" + aiSchoolId + " AND  usp_LeavingCertificate_VPMCPS.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + " AND  usp_LeavingCertificate_VPMCPS.PrintDate} = " + aoDictParameters["PrintDate"] + ") @";
                }
                else if (aiSchoolId == Constants.SchoolId.PIONEER.ToInt())
                {
                    sRecordSelectionFormula = "(usp_LeavingCertificate_Pioneer.School_Id}=" + aiSchoolId + " AND  usp_LeavingCertificate_Pioneer.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + " AND  usp_LeavingCertificate_Pioneer.PrintDate} = " + aoDictParameters["PrintDate"] + ") @";
                }
                else
                    sRecordSelectionFormula = "(usp_LeavingCertificate.School_Id}=" + aiSchoolId + " AND  usp_LeavingCertificate.Enrolment_Number} =" + aoDictParameters["Enrolment_Number"] + " AND  usp_LeavingCertificate.PrintDate} = " + aoDictParameters["PrintDate"] + ") @";
            }
            return sRecordSelectionFormula;

        }

        public string GetLessonPlanFileName(int aiSchoolId, int aiAcademicYearId, int aiUserId, string asStartDate, string asEndDate)
        {
            int iSubjectId = 0, iStdDivId = 0;
            string sRecordSelectionFormula = string.Empty;
            if (asStartDate == null & asEndDate == null)
            {
                sRecordSelectionFormula = "(usp_GetLessonPlanDetailsForReport.SchoolId}=" + aiSchoolId + " AND  usp_GetLessonPlanDetailsForReport.AcademicYearId} =" + aiAcademicYearId + " AND usp_GetLessonPlanDetailsForReport.UserId}=" + aiUserId + " AND usp_GetLessonPlanDetailsForReport.SubjectId}=" + iSubjectId + " AND usp_GetLessonPlanDetailsForReport.StandardDivisionId}=" + iStdDivId +
                        " AND usp_GetLessonPlanDetailsForReport.StartDate}=null" + "  AND  usp_GetLessonPlanDetailsForReport.EndDate}=null" + ")" + "@ ";
            }
            else if (asStartDate != null && asEndDate == null)
            {
                sRecordSelectionFormula = "(usp_GetLessonPlanDetailsForReport.SchoolId}=" + aiSchoolId + " AND  usp_GetLessonPlanDetailsForReport.AcademicYearId} =" + aiAcademicYearId + " AND usp_GetLessonPlanDetailsForReport.UserId}=" + aiUserId + " AND usp_GetLessonPlanDetailsForReport.SubjectId}=" + iSubjectId + " AND usp_GetLessonPlanDetailsForReport.StandardDivisionId}=" + iStdDivId +
                        " AND usp_GetLessonPlanDetailsForReport.StartDate}=" + asStartDate + "  AND  usp_GetLessonPlanDetailsForReport.EndDate}=null" + ")" + "@ ";
            }
            else if (asStartDate == null && asEndDate != null)
            {
                sRecordSelectionFormula = "(usp_GetLessonPlanDetailsForReport.SchoolId}=" + aiSchoolId + " AND  usp_GetLessonPlanDetailsForReport.AcademicYearId} =" + aiAcademicYearId + " AND usp_GetLessonPlanDetailsForReport.UserId}=" + aiUserId + " AND usp_GetLessonPlanDetailsForReport.SubjectId}=" + iSubjectId + " AND usp_GetLessonPlanDetailsForReport.StandardDivisionId}=" + iStdDivId +
                        " AND usp_GetLessonPlanDetailsForReport.StartDate}=null" + "  AND  usp_GetLessonPlanDetailsForReport.EndDate}=" + asEndDate + ")" + "@ ";
            }
            else
            {
                sRecordSelectionFormula = "(usp_GetLessonPlanDetailsForReport.SchoolId}=" + aiSchoolId + " AND  usp_GetLessonPlanDetailsForReport.AcademicYearId} =" + aiAcademicYearId + " AND usp_GetLessonPlanDetailsForReport.UserId}=" + aiUserId + " AND usp_GetLessonPlanDetailsForReport.SubjectId}=" + iSubjectId + " AND usp_GetLessonPlanDetailsForReport.StandardDivisionId}=" + iStdDivId +
                        " AND usp_GetLessonPlanDetailsForReport.StartDate}=" + asStartDate + "  AND  usp_GetLessonPlanDetailsForReport.EndDate}=" + asEndDate + ")" + "@ ";
            }

            string sFileName = @"\RITeSchool\OtherDownloads\LessonPlanDownloads\" + "LessonPlan_" + GetDateFormat() + ".pdf";
            string sDownloadPath = HostingEnvironment.ApplicationPhysicalPath + sFileName;

            ReportDisplay oReportDisplay = new ReportDisplay(Constants.ExportReports.LessonPlan, sRecordSelectionFormula, ExportFormatType.PortableDocFormat, sDownloadPath, false);
            oReportDisplay.IsServiceCall = true;
            oReportDisplay.BasePath = HostingEnvironment.ApplicationPhysicalPath;
            oReportDisplay.SchoolId = aiSchoolId;
            oReportDisplay.AcademicYearId = aiAcademicYearId;
            oReportDisplay.SchoolName = string.Empty;
            oReportDisplay.DisplayReport();

            return "0:" + sFileName;
        }

        public string GetITRFileName(int aiSchoolId, int aiAcademicYearId, int aiStudentId, int aiValueMember, int aiSelectAcademicYearId, int aiCategoryId)
        {
            string sFilterStr = "(usp_ITReconciliation_Statement_Report.School_Id}=" + aiSchoolId + "AND usp_ITReconciliation_Statement_Report.Academic_Year_Id}=" + aiAcademicYearId + "AND usp_ITReconciliation_Statement_Report.StudentId}=" + aiStudentId + "AND usp_ITReconciliation_Statement_Report.Value_Member}=" + aiValueMember + "AND usp_ITReconciliation_Statement_Report.Select_AcademicYearId}=" + aiSelectAcademicYearId + "AND usp_ITReconciliation_Statement_Report.CategoryId}=" + aiCategoryId + ") @";

            string sFileName = @"\RITeSchool\OtherDownloads\IncomeTaxReconciliation\" + "IncomeTaxReconciliation_" + GetDateFormat() + ".pdf";
            string sDownloadPath = HostingEnvironment.ApplicationPhysicalPath + sFileName;

            ReportDisplay oReportDisplay = new ReportDisplay(Constants.ExportReports.IncomeTaxReconciliation, sFilterStr, ExportFormatType.PortableDocFormat, sDownloadPath, false);
            oReportDisplay.IsServiceCall = true;
            oReportDisplay.BasePath = HostingEnvironment.ApplicationPhysicalPath;
            oReportDisplay.SchoolId = aiSchoolId;
            oReportDisplay.AcademicYearId = aiAcademicYearId;
            oReportDisplay.SchoolName = string.Empty;
            oReportDisplay.DisplayReport();

            if (oReportDisplay.IsReportGennerated)
                return sFileName;
            else
                return string.Empty;
        }

        public string GetDateFormat()
        {
            return DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
        }

        /// <summary>
        /// This method is used to return progress report file name.
        /// </summary>
        /// <param name="aiSchoolId"></param>
        /// <param name="aiAcademicYearId"></param>
        /// <param name="aiStandardId"></param>
        /// <param name="aiStandardDivID"></param>
        /// <param name="aiStudentId"></param>
        /// <param name="abIsPrimaryReport"></param>
        /// <returns></returns>
        //public string GetProgressReportFileName(int aiSchoolId, int aiAcademicYearId, int aiStandardId, int aiStandardDivID, int aiStudentId, bool abIsPrimaryReport)
        //{
        //    ReportDisplay oReportDisplay = null;

        //    string sFilterStr = string.Empty;

        //    string sFileName = @"\RITeSchool\OtherDownloads\ProgressReportDownloads\" + "ProgressReport_" + GetDateFormat() + ".pdf";
        //    string sDownloadPath = HostingEnvironment.ApplicationPhysicalPath + sFileName;

        //    if (abIsPrimaryReport)
        //    {
        //        sFilterStr = "(usp_GetTermWiseStudentMarkDetails1_4.School_Id}=" + aiSchoolId + "AND usp_GetTermWiseStudentMarkDetails1_4.Academic_Year_Id}=" + aiAcademicYearId + "AND usp_GetTermWiseStudentMarkDetails1_4.Standard_Id}=" + aiStandardId + "AND usp_GetTermWiseStudentMarkDetails1_4.Division_Id}=" + aiStandardDivID + "AND usp_GetTermWiseStudentMarkDetails1_4.StudentId}=" + aiStudentId + ") @";
        //        oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReport_Aaryan, sFilterStr, ExportFormatType.PortableDocFormat, sDownloadPath, false);
        //    }
        //    else
        //    {
        //        sFilterStr = "(usp_GetTermWiseStudentMarkDetails5_8.School_Id}=" + aiSchoolId + "AND usp_GetTermWiseStudentMarkDetails5_8.Academic_Year_Id}=" + aiAcademicYearId + "AND usp_GetTermWiseStudentMarkDetails5_8.Standard_Id}=" + aiStandardId + "AND usp_GetTermWiseStudentMarkDetails5_8.Division_Id}=" + aiStandardDivID + "AND usp_GetTermWiseStudentMarkDetails5_8.StudentId}=" + aiStudentId + ") @";
        //        oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportAaryan_5to8, sFilterStr, ExportFormatType.PortableDocFormat, sDownloadPath, false);
        //    }

        //    oReportDisplay.IsServiceCall = true;
        //    oReportDisplay.BasePath = HostingEnvironment.ApplicationPhysicalPath;
        //    oReportDisplay.SchoolId = aiSchoolId;
        //    oReportDisplay.AcademicYearId = aiAcademicYearId;
        //    oReportDisplay.SchoolName = string.Empty;
        //    oReportDisplay.DisplayReport();
        //    return sFileName;
        //}

        public string GetTermAndFinalProgressReportFileName(int aiSchoolId, int aiAcademicYearId, int aiStandardId, int aiStandardDivID, int aiStudentId, int aiTermId)
        {
            ReportDisplay oReportDisplay = null;

            string sFilterStr = string.Empty;

            string sFileName = @"\RITeSchool\OtherDownloads\ProgressReportDownloads\" + "MobileProgressReport_" + GetDateFormat() + ".pdf";
            string sDownloadPath = HostingEnvironment.ApplicationPhysicalPath + sFileName;

            DataTable dt = StudentBL.GetYearwiseStudentDetailsForService(aiSchoolId, aiAcademicYearId, aiStudentId);

            this.miSchoolId = aiSchoolId;
            this.miAcademicYearId = aiAcademicYearId;
            this.miStudentId = dt.Rows[0]["YearWise_Student_Id"].ToInt();
            this.miStdDivId = dt.Rows[0]["SchoolWise_Standard_Division_Id"].ToInt();
            this.miStandardId = dt.Rows[0]["Standard_Id"].ToInt();
            this.msStandardName = dt.Rows[0]["Standard_Name"].ToString();
            //this.msAssessmentIds = dt.Rows[0]["AssessmentIds"].ToString();

            string sAssessmentIds = dt.Rows[0]["AssessmentIds"].ToString();

            this.mbIsLateJoinee = dt.Rows[0]["IsLateJoinee"].ToBool();

            bool bIsFinalExamPublished = false;

            if (msStandardName == "Nursery" || msStandardName == "Junior KG" || msStandardName == "Senior KG")
            {
                string[] arrAssessmentId = sAssessmentIds.Split(',');
                string sAssessmentId = string.Empty;
                if (arrAssessmentId.Length > 1)
                {
                    if (aiTermId == 1)
                        miAssessmentId = arrAssessmentId[0].ToInt();
                    else if (aiTermId == 2)
                        miAssessmentId = arrAssessmentId[1].ToInt();

                    XseedProgressReportBL oXseedProgressReportBL = new XseedProgressReportBL();
                    bool bIsResultPublished = oXseedProgressReportBL.IsXseedResultPublished(miSchoolId, miAcademicYearId, miStdDivId, miAssessmentId, miStudentId);
                    if (!bIsResultPublished)
                        return "1:Xseed exam is not yet published.";
                }
            }
            else
            {
                if (aiTermId == 1)
                {
                    string asStandardName;
                    SchoolWiseStanderedDivisionTestMasterBL oSWStdDivTestMasterBL = new SchoolWiseStanderedDivisionTestMasterBL();
                    bool bistermexampublished = oSWStdDivTestMasterBL.IsTermExamPublished(miSchoolId, miAcademicYearId, miStdDivId, out asStandardName);
                    if (!bistermexampublished)
                        return "1:Term exam is not yet published.";
                }
                else if (aiTermId == 2)
                {
                    SchoolWiseStanderedDivisionTestMasterBL oSWStdDivTestMasterBL = new SchoolWiseStanderedDivisionTestMasterBL();
                    bIsFinalExamPublished = oSWStdDivTestMasterBL.IsFinalResultPublished(miSchoolId, miAcademicYearId, miStdDivId);
                    if (!bIsFinalExamPublished)
                        return "1:Final exam is not yet published.";
                }
                else if (aiTermId == 3)
                {
                    SchoolWiseStanderedDivisionTestMasterBL oSWStdDivTestMasterBL = new SchoolWiseStanderedDivisionTestMasterBL();
                    bIsFinalExamPublished = oSWStdDivTestMasterBL.IsPrelimExamPublished(miStdDivId, miSchoolId, miAcademicYearId);
                    if (!bIsFinalExamPublished)
                        return "1:Prelim exam is not yet published.";
                }
            }

            StudentFeeDetailsBL oStudentFeeDetailsBL = new StudentFeeDetailsBL();
            oStudentFeeDetailsBL.School_Id = miSchoolId;
            oStudentFeeDetailsBL.Academic_Year_Id = miAcademicYearId;
            oStudentFeeDetailsBL.Student_Id = miStudentId;

            SchoolBL oSchoolBL = new SchoolBL();
            List<SchoolSettings> lstSettings = oSchoolBL.GetSchoolSettings(aiSchoolId, aiAcademicYearId);
            string sBlockReport = lstSettings.Where(st => st.Name == "BlockProgressReportIfFeesArePending").Select(st => st.Value).FirstOrDefault();

            bool bIsFeePending = false;
            if (miSchoolId != Constants.SchoolId.PPSH.ToInt())
                bIsFeePending = sBlockReport.ToLower() == "true" && oStudentFeeDetailsBL.PendingFeesAvailableForStudent();
            else
                bIsFeePending = oStudentFeeDetailsBL.PendingFeesAvailableForStudent();

            if (bIsFeePending)
                return "1:Progress report is blocked due to pending fee.";

            ProgressReportBL oProgressReportBL = new ProgressReportBL(miSchoolId, miAcademicYearId, 0);
            string sBlockProgressReportReason = oProgressReportBL.GetBlockProgressReportReason(miStudentId);

            if (sBlockProgressReportReason.Trim() != string.Empty)
                return "1:Progress report is blocked.";

            oReportDisplay = GetReport(sDownloadPath, aiTermId, bIsFinalExamPublished);

            oReportDisplay.IsServiceCall = true;
            oReportDisplay.BasePath = HostingEnvironment.ApplicationPhysicalPath;
            oReportDisplay.SchoolId = aiSchoolId;
            oReportDisplay.AcademicYearId = aiAcademicYearId;
            oReportDisplay.SchoolName = string.Empty;
            oReportDisplay.TermId = aiTermId;
            oReportDisplay.DisplayReport();
            return "0:" + sFileName;
        }

        public string GetFileNameForSNSChallan(int aiSchoolId, int aiAcademicYearId, int aiStandardId, int aiStandardDivisionId, int aiSchoolwiseStudentId, int aiFeeTypeId, string asPayableFor, int aiSelectedAcademicYearId)
        {
            string sFilterStr = "(usp_GetBankChallanDetails.School_Id}=" + aiSchoolId + "AND usp_GetBankChallanDetails.Academic_Year_Id}=" + aiAcademicYearId + "AND usp_GetBankChallanDetails.Standard_Id}=" + aiStandardId + "AND usp_GetBankChallanDetails.SchoolWise_Standard_Division_Id}=" + aiStandardDivisionId + "AND usp_GetBankChallanDetails.Student_Id}=" + aiSchoolwiseStudentId + "AND usp_GetBankChallanDetails.Original_Fee_Type_Id}=" + aiFeeTypeId + " AND usp_GetBankChallanDetails.Payable_For}=" + asPayableFor + "AND usp_GetBankChallanDetails.AcademicYearId}=" + aiSelectedAcademicYearId + " AND usp_GetBankChallanDetails.Organisation Name=} AND usp_GetBankChallanDetails.SchoolName=} AND usp_GetBankChallanDetails.AcademicYear=} AND usp_GetBankChallanDetails.IncludeLateFee=1} AND usp_GetBankChallanDetails.ShowOnlyNewStudents}=0) @";

            string sFileName = @"\RITeSchool\OtherDownloads\ChallanDownloads\" + "BankChallan_" + GetDateFormat() + ".pdf";
            string sDownloadPath = HostingEnvironment.ApplicationPhysicalPath + sFileName;

            ReportDisplay oReportDisplay = new ReportDisplay(Constants.ExportReports.ClasswiseBankChallan, sFilterStr, ExportFormatType.PortableDocFormat, sDownloadPath, false);
            oReportDisplay.IsServiceCall = true;
            oReportDisplay.BasePath = HostingEnvironment.ApplicationPhysicalPath;
            oReportDisplay.SchoolId = aiSchoolId;
            oReportDisplay.AcademicYearId = aiAcademicYearId;
            oReportDisplay.SchoolName = string.Empty;
            oReportDisplay.DisplayReport();

            return sFileName;
        }

        public string GetCautionMoneyReceiptFileName(int aiSchoolId, int aiAcademicYearId, int aiSchoolwiseStudentId)
        {
            string sFilterStr = "(usp_GetCautionMoneyReciept.SchoolId}=" + aiSchoolId + "AND usp_GetPODetailsForReport.StudentId}=" + aiSchoolwiseStudentId + "AND usp_GetPODetailsForReport.IsReturnMode}=" + 0 + ")@";

            string sFileName = @"\RITeSchool\OtherDownloads\ReceiptDownloads\" + "CautionMoneyReceipt_" + GetDateFormat() + ".pdf";
            string sDownloadPath = HostingEnvironment.ApplicationPhysicalPath + sFileName;

            ReportDisplay oReportDisplay = new ReportDisplay(Constants.ExportReports.CautionMoneyReceipt, sFilterStr, ExportFormatType.PortableDocFormat, sDownloadPath, false);
            oReportDisplay.IsServiceCall = true;
            oReportDisplay.BasePath = HostingEnvironment.ApplicationPhysicalPath;
            oReportDisplay.SchoolId = aiSchoolId;
            oReportDisplay.AcademicYearId = aiAcademicYearId;
            oReportDisplay.SchoolName = string.Empty;
            oReportDisplay.DisplayReport();

            return sFileName;
        }

        public string GetInternalFeeReceiptFileName(int aiSchoolId, int aiAcademicYearId, int aiSchoolwiseStudentId, string asReceiptNo, int aiInternalFeeDetailsId, bool abIsNextYearPayment, int aiSerialNumber)
        {
            string sFilterString = "(usp_GetInternalFeeReceiptDetails.SchoolId}=" + aiSchoolId + " AND usp_GetInternalFeeReceiptDetails.AcademicYearId}=" + aiAcademicYearId + " AND usp_GetInternalFeeReceiptDetails.CurrAcadYerId}=" + aiAcademicYearId +
                            " AND usp_GetInternalFeeReceiptDetails.ReceiptNo}=" + asReceiptNo + " AND usp_GetInternalFeeReceiptDetails.InternalFeeDetailsId}=" + aiInternalFeeDetailsId + " AND usp_GetInternalFeeReceiptDetails.Schoolwise_Student_Id}=" + aiSchoolwiseStudentId +
                            " AND usp_GetInternalFeeReceiptDetails.DuplicateInternalFeeDetailsId}=" + 0 + " AND usp_GetInternalFeeReceiptDetails.IsNextYearPayment}=" + abIsNextYearPayment + " AND usp_GetInternalFeeReceiptDetails.SerialNumber}=" + aiSerialNumber + ")@";

            string sFileName = @"\RITeSchool\OtherDownloads\ReceiptDownloads\" + "InternalFeeReceipt_" + GetDateFormat() + ".pdf";
            string sDownloadPath = HostingEnvironment.ApplicationPhysicalPath + sFileName;

            ReportDisplay oReportDisplay = new ReportDisplay(Constants.ExportReports.InternalFeeReceipt, sFilterString, ExportFormatType.PortableDocFormat, sDownloadPath, false);
            oReportDisplay.IsServiceCall = true;
            oReportDisplay.BasePath = HostingEnvironment.ApplicationPhysicalPath;
            oReportDisplay.SchoolId = aiSchoolId;
            oReportDisplay.AcademicYearId = aiAcademicYearId;
            oReportDisplay.SchoolName = string.Empty;
            oReportDisplay.DisplayReport();

            return sFileName;
        }

        #endregion

        #region -- PRIVATE METHOD(s) --

        private ReportDisplay GetReport(string sDownloadPath, int aiTermId, bool abIsFinalExamPublished)
        {
            ReportDisplay oReportDisplay = null;
            if (miSchoolId == Constants.SchoolId.PPSH.ToInt())
            {
                bool IsFinalExamPublished = true;

                if (aiTermId == 1)
                    IsFinalExamPublished = false;
                else
                    IsFinalExamPublished = abIsFinalExamPublished;

                if (msStandardName == "1" || msStandardName == "2" || msStandardName == "3" || msStandardName == "4" || msStandardName == "5")
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportPPSH_1stTO5th, GetFinalProgressReportFilterStringForPPSH(aiTermId, abIsFinalExamPublished), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else if (miAcademicYearId >= 15 && (msStandardName == "6" || msStandardName == "7" || msStandardName == "8"))
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportPPSH6to8Std, GetFinalProgressReportFilterStringForPPSH(aiTermId, abIsFinalExamPublished), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else if (msStandardName == "6" || msStandardName == "7" || msStandardName == "8")
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportPPSH, GetFinalProgressReportFilterStringForPPSH(aiTermId, abIsFinalExamPublished), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else if (msStandardName == "9" && IsFinalExamPublished && this.miAcademicYearId >= 11)
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportPPSH_9th, GetFinalProgressReportFilterStringForPPSH(aiTermId, abIsFinalExamPublished), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else if (msStandardName == "9" && IsFinalExamPublished)
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentFinalProgressReport9thStd_PPSH_AY10, GetFinalProgressReportFilterStringForPPSH(aiTermId, abIsFinalExamPublished), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else if (msStandardName == "9" && !IsFinalExamPublished)
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportPPSH_9th, GetFinalProgressReportFilterStringForPPSH(aiTermId, abIsFinalExamPublished), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else if (msStandardName == "Nursery" || msStandardName == "Junior KG" || msStandardName == "Senior KG")
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportPPSH_Xseed, GetXseedFilterString(aiTermId), ExportFormatType.PortableDocFormat, sDownloadPath, false);
            }
            else if (miSchoolId == Constants.SchoolId.PKIS.ToInt())
                oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportPKIS, GetFinalProgressReportFilterString(false, false), ExportFormatType.PortableDocFormat, sDownloadPath, false);
            else if (miSchoolId == Constants.SchoolId.SVP.ToInt())
                oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportSVP, GetFinalProgressReportFilterString(false, false), ExportFormatType.PortableDocFormat, sDownloadPath, false);
            else if (miSchoolId == Constants.SchoolId.PPSN.ToInt())
                oReportDisplay = new ReportDisplay(Constants.ExportReports.HPCReportForPPSN, GetFinalProgressReportFilterString(false, false), ExportFormatType.PortableDocFormat, sDownloadPath, false);
            else if (miSchoolId == Constants.SchoolId.PPS.ToInt())
            {
                if (msStandardName == "Nursery" || msStandardName == "Junior KG" || msStandardName == "Senior KG")
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.XseedProgressReport_PPS, GetXseedFilterString(aiTermId), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else
                {
                    if (aiTermId == 1)
                        oReportDisplay = DisplayPPSReport(false, sDownloadPath);
                    else if (aiTermId == 3)
                    {
                        if (miAcademicYearId <= 52)
                        {
                            string sFilterStr = "(usp_GetPreliminaryExaminationProgressReport.School_Id}=" + miSchoolId + "AND usp_GetPreliminaryExaminationProgressReport.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetPreliminaryExaminationProgressReport.Standard_Id}=" + miStandardId + " AND usp_GetPreliminaryExaminationProgressReport.Division_Id}=" + miStdDivId + "AND usp_GetPreliminaryExaminationProgressReport.StudentId}=" + miStudentId + "AND usp_GetPreliminaryExaminationProgressReport.IsFromReportScreen}=0 AND usp_GetPreliminaryExaminationProgressReport.Note}=" + string.Empty + ") @";
                            oReportDisplay = new ReportDisplay(Constants.ExportReports.PrelimReport, sFilterStr, ExportFormatType.PortableDocFormat, sDownloadPath, false);
                        }
                        else
                        {
                            string sFilterStr = "(usp_GetPrelimProgressReportForPP.School_Id}=" + miSchoolId + "AND usp_GetPrelimProgressReportForPP.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetPrelimProgressReportForPP.Standard_Id}=" + miStandardId + " AND usp_GetPrelimProgressReportForPP.Division_Id}=" + miStdDivId + "AND usp_GetPrelimProgressReportForPP.StudentId}=" + miStudentId + "AND usp_GetPrelimProgressReportForPP.IsFromReportScreen}=0 AND usp_GetPrelimProgressReportForPP.Note}=" + string.Empty + ") @";
                            oReportDisplay = new ReportDisplay(Constants.ExportReports.PrelimReportPP, sFilterStr, ExportFormatType.PortableDocFormat, sDownloadPath, false);
                        }
                        oReportDisplay.TermId = 2;
                    }
                    else
                    {
                        if (this.mbIsLateJoinee)
                            oReportDisplay = DisplayPPSReport(false, sDownloadPath);
                        else
                            oReportDisplay = DisplayPPSReport(true, sDownloadPath);
                    }
                }
            }
            else if (miSchoolId == Constants.SchoolId.NPS.ToInt())
                oReportDisplay = new ReportDisplay(Constants.ExportReports.FinalProgressReportNPS, GetFinalProgressReportFilterString(false, false), ExportFormatType.PortableDocFormat, sDownloadPath, false);
            else if (miSchoolId == Constants.SchoolId.PIONEER.ToInt())
            {
                if (mlstPioneerGradeReportStandards.Contains(msStandardName))
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportPioneer_NurseryTO2nd, GetPioneerProgressReportFilterString(aiTermId), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else if (msStandardName == "Nursery" || msStandardName == "Junior KG")
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.HPCProgressCardForNurseryORJRKg, GetPioneerProgressReportFilterString(aiTermId), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else
                {
                    if (aiTermId == 1)
                        oReportDisplay = new ReportDisplay(Constants.ExportReports.HalfYearlyReportFor3To9Pioneer, GetPioneerProgressReportFilterString(aiTermId), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                    else
                        oReportDisplay = new ReportDisplay(Constants.ExportReports.FinalProgressCardForPioneer3To9, GetPioneerProgressReportFilterString(aiTermId), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                }
            }
            else if (miSchoolId == Constants.SchoolId.ThePioneerSchool.ToInt())
            {
                if (mlstThePioneerSchoolGradeReportStandards.Contains(msStandardName))
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportTPS_NurseryTo2nd, GetThePioneerSchoolProgressReportFilterString(aiTermId), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else
                {
                    if (aiTermId == 1)
                        oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportTPS_3TO8, GetThePioneerSchoolProgressReportFilterString(aiTermId), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                }
            }
            else if (miSchoolId == Constants.SchoolId.TheScholarsAcademy.ToInt())
            {
                if (mlstThePioneerSchoolGradeReportStandards.Contains(msStandardName))
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportTSA_NurseryTo2nd, GetTheScholarsAcademyProgressReportFilterString(aiTermId), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else
                {
                    if (aiTermId == 1)
                        oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportTSA_3TO8, GetTheScholarsAcademyProgressReportFilterString(aiTermId), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                }
            }
            return oReportDisplay;
        }

        private string GetXseedFilterString(int aiTermId)
        {
            string sFilterString = string.Empty;

            if (miSchoolId == Constants.SchoolId.PPSH.ToInt())
                sFilterString = "(usp_GetXseedProgressReport_PPSH.School_Id}=" + miSchoolId + "AND usp_GetXseedProgressReport_PPSH.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetXseedProgressReport_PPSH.YearwiseStudentId}=" + miStudentId + "AND usp_GetXseedProgressReport_PPSH.Standard_Id}=" + miStandardId + "AND usp_GetXseedProgressReport_PPSH.AssessmentId}=" + miAssessmentId + "AND usp_GetXseedProgressReport_PPSH.SchoolWise_Standard_Division_Id}=" + miStdDivId + ") @";
            else if (miSchoolId == Constants.SchoolId.PPS.ToInt())
                sFilterString = "(Xseed.usp_GetXseedProgressReport.School_Id}=" + miSchoolId + "AND Xseed.usp_GetXseedProgressReport.Academic_Year_Id}=" + miAcademicYearId + "AND Xseed.usp_GetXseedProgressReport.YearwiseStudentId}=" + miStudentId + "AND Xseed.usp_GetXseedProgressReport.Standard_Id}=" + miStandardId + "AND Xseed.usp_GetXseedProgressReport.SchoolWise_Standard_Division_Id}=" + miStdDivId + "AND Xseed.usp_GetXseedProgressReport.AssessmentId}=" + miAssessmentId + "AND Xseed.usp_GetXseedProgressReport.IsFromReportScreen}=0" + ") @";

            return sFilterString;
        }

        private ReportDisplay DisplayPPSReport(bool IsFinalExamPublished, string sDownloadPath)
        {
            ReportDisplay oReportDisplay;

            bool bIsGradingstandard = StandardMasterBL.IsGradingStandard(miSchoolId, miAcademicYearId, miStandardId);

            if (!bIsGradingstandard)
            {
                if (this.miAcademicYearId <= 52)
                    oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportPPS, GetFinalProgressReportFilterString(false, IsFinalExamPublished), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                else
                {
                    if (IsFinalExamPublished)
                        oReportDisplay = new ReportDisplay(Constants.ExportReports.FinalReportPP, GetFinalProgressReportFilterString(false, IsFinalExamPublished), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                    else
                        oReportDisplay = new ReportDisplay(Constants.ExportReports.PPSTermwiseReport, GetFinalProgressReportFilterString(false, IsFinalExamPublished), ExportFormatType.PortableDocFormat, sDownloadPath, false);
                }
            }
            else
                oReportDisplay = new ReportDisplay(Constants.ExportReports.StudentwiseProgressReportPPS_Grading, GetFinalProgressReportFilterString(true, IsFinalExamPublished), ExportFormatType.PortableDocFormat, sDownloadPath, false);

            if (IsFinalExamPublished)
            {
                oReportDisplay.TermId = Constants.I_TWO;

                if (bIsGradingstandard)
                {
                    if (this.miAcademicYearId >= I_PPS_2025_26)
                    {
                        if (msStandardName == "5")
                        {
                            oReportDisplay.FileName = "StudentFinalProgressReportGradingFor5th_2026.rpt";
                        }
                        else if (msStandardName == "1" || msStandardName == "2" || msStandardName == "3" || msStandardName == "4")
                        {
                            oReportDisplay.FileName = "StudentFinalProgressReportGrading2026.rpt";
                        }
                    }
                    else if (this.miAcademicYearId >= I_PPS_2022_23)
                    {
                        if (this.miAcademicYearId >= I_PPS_2023_24 && this.msStandardName == "5")
                            oReportDisplay.FileName = "StudentFinalProgressReportGradingFor5th_2024.rpt";
                        else
                            oReportDisplay.FileName = "StudentFinalProgressReportGrading2023.rpt";
                    }
                    else
                        oReportDisplay.FileName = "StudentFinalProgressReportGrading51.rpt";
                }
                else
                {
                    if (this.miAcademicYearId >= I_PPS_2025_26)
                    {
                        if (msStandardName == "6" || msStandardName == "7" || msStandardName == "8" || msStandardName == "9" || msStandardName == "10")
                        {
                            oReportDisplay.FileName = "FinalProgressReportPP2026.rpt";
                        }
                    }
                    else if (this.miAcademicYearId >= I_PPS_2022_23)
                        oReportDisplay.FileName = "FinalProgressReportPP.rpt";
                    else
                    {
                        if (this.miAcademicYearId == 51 || this.miAcademicYearId == 52)
                        {
                            if (msStandardName == "6" || msStandardName == "7" || msStandardName == "8")
                                oReportDisplay.FileName = "StudentFinalProgressReportMarking51_6to8.rpt";
                            else
                                oReportDisplay.FileName = "StudentFinalProgressReportMarking51.rpt";
                        }
                        else if (this.miAcademicYearId >= I_PPS_2022_23)
                        {
                            if (!bIsGradingstandard)
                                oReportDisplay.FileName = "TermwiseProgressReportPP.rpt";
                            else
                            {
                                oReportDisplay.FileName = "StudentwiseProgressReportPP53.rpt";

                                if (this.mbIsLateJoinee)
                                {
                                    oReportDisplay.TermId = 2;
                                    oReportDisplay.AllowSecondTermFromTermReport = true;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                oReportDisplay.TermId = Constants.I_ONE;

                if (this.miAcademicYearId == 51 || this.miAcademicYearId == 52)
                {
                    if (!bIsGradingstandard)
                        oReportDisplay.FileName = "StudentTerm1ProgressReport51.rpt";
                    else
                        oReportDisplay.FileName = "StudentwiseProgressReport51.rpt";
                }
                else if (this.miAcademicYearId >= I_PPS_2022_23)
                {
                    if (!bIsGradingstandard)
                        oReportDisplay.FileName = "TermwiseProgressReportPP.rpt";
                    else
                    {
                        oReportDisplay.FileName = "StudentwiseProgressReportPP53.rpt";

                        if (this.mbIsLateJoinee)
                        {
                            oReportDisplay.TermId = 2;
                            oReportDisplay.AllowSecondTermFromTermReport = true;
                        }
                    }
                }
            }


            return oReportDisplay;
        }

        private string GetFinalProgressReportFilterStringForPPSH(int aiTermId, bool abIsFinalExamPublished)
        {
            string sFilterStr = string.Empty;

            if (aiTermId == 2 && abIsFinalExamPublished == false)
                aiTermId = 0;

            if (miAcademicYearId >= 15 && (msStandardName == "6" || msStandardName == "7" || msStandardName == "8"))
                sFilterStr = "(usp_GetDetailsForHolisticReportFor6To8PPSHStd.School_Id}=" + miSchoolId + "AND usp_GetDetailsForHolisticReportFor6To8PPSHStd.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetDetailsForHolisticReportFor6To8PPSHStd.Standard_Id}=" + miStandardId + "AND usp_GetDetailsForHolisticReportFor6To8PPSHStd.Division_Id}=" + miStdDivId + "AND usp_GetDetailsForHolisticReportFor6To8PPSHStd.Student_Id}=" + miStudentId + "AND usp_GetDetailsForHolisticReportFor6To8PPSHStd.Term_Id}=1" + "AND usp_GetDetailsForHolisticReportFor6To8PPSHStd.IsFromReportScreen}=0) @";
            else if (msStandardName == "6" || msStandardName == "7" || msStandardName == "8")
                sFilterStr = "(usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.School_Id}=" + miSchoolId + "AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.StudentId}=" + miStudentId + "AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.Standard_Id}=" + miStandardId + "AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.Term_Id}=1AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.IsFromStudnetLogin}=1AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.Division_Id}=" + miStdDivId + ") @";
            else if (msStandardName == "9")
                sFilterStr = "(usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.School_Id}=" + miSchoolId + "AND usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.StudentId}=" + miStudentId + "AND usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.IsFromStudentLogin}=1AND usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.Standard_Id}=" + miStandardId + "AND usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.Division_Id}=" + miStdDivId + ") @";
            else if (msStandardName == "1" || msStandardName == "2" || msStandardName == "3" || msStandardName == "4" || msStandardName == "5")
                sFilterStr = "(usp_GetStudentObservationDetailsForReport_PPSH.School_Id}=" + miSchoolId + "AND usp_GetStudentObservationDetailsForReport_PPSH.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetStudentObservationDetailsForReport_PPSH.StudentId}=" + miStudentId + "AND usp_GetStudentObservationDetailsForReport_PPSH.Standard_Id}=" + miStandardId + "AND usp_GetStudentObservationDetailsForReport_PPSH.Term_Id}=" + aiTermId + "AND usp_GetStudentObservationDetailsForReport_PPSH.IsFromStudentLogin}=1AND usp_GetStudentObservationDetailsForReport_PPSH.Division_Id}=" + miStdDivId + ") @";

            return sFilterStr;
        }


        private string GetFinalProgressReportFilterString(bool bIsGradeingReport, bool bIsFinalExamPublished)
        {
            string sFilterStr = string.Empty;

            if (miSchoolId == Constants.SchoolId.PPSH.ToInt())
            {
                SchoolWiseStanderedDivisionTestMasterBL oSWStdDivTestMasterBL = new SchoolWiseStanderedDivisionTestMasterBL();
                bool bIsFinalPublished = oSWStdDivTestMasterBL.IsFinalResultPublished(miSchoolId, miAcademicYearId, miStdDivId);
                int iTermId = bIsFinalPublished ? 2 : 1;

                if (msStandardName == "6" || msStandardName == "7" || msStandardName == "8")
                    sFilterStr = "(usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.School_Id}=" + miSchoolId + "AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.StudentId}=" + miStudentId + "AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.Standard_Id}=" + miStandardId + "AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.Term_Id}=1AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.IsFromStudnetLogin}=1AND usp_GetStudentwiseProgressReportDetailsFor6to8_PPSH.Division_Id}=" + miStdDivId + ") @";
                else if (msStandardName == "9")
                    sFilterStr = "(usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.School_Id}=" + miSchoolId + "AND usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.StudentId}=" + miStudentId + "AND usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.IsFromStudentLogin}=1AND usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.Standard_Id}=" + miStandardId + "AND usp_GetStudentwiseProgressReportDetailsFor9th_PPSH.Division_Id}=" + miStdDivId + ") @";
                else if (msStandardName == "1" || msStandardName == "2" || msStandardName == "3" || msStandardName == "4" || msStandardName == "5")
                    sFilterStr = "(usp_GetStudentObservationDetailsForReport_PPSH.School_Id}=" + miSchoolId + "AND usp_GetStudentObservationDetailsForReport_PPSH.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetStudentObservationDetailsForReport_PPSH.StudentId}=" + miStudentId + "AND usp_GetStudentObservationDetailsForReport_PPSH.Standard_Id}=" + miStandardId + "AND usp_GetStudentObservationDetailsForReport_PPSH.Term_Id}=" + iTermId + "AND usp_GetStudentObservationDetailsForReport_PPSH.IsFromStudentLogin}=1AND usp_GetStudentObservationDetailsForReport_PPSH.Division_Id}=" + miStdDivId + ") @";

            }
            else if (miSchoolId == Constants.SchoolId.PPS.ToInt())
            {
                if (!bIsGradeingReport)
                {
                    if (bIsFinalExamPublished)
                    {
                        if (this.miAcademicYearId >= I_PPS_2022_23)
                            sFilterStr = "(usp_GetFinalProgressReportDetailsForPP.School_Id}=" + miSchoolId + "AND usp_GetFinalProgressReportDetailsForPP.Academic_Year_Id}=" + this.miAcademicYearId + "AND usp_GetFinalProgressReportDetailsForPP.Standard_Id}=" + miStandardId + " AND usp_GetFinalProgressReportDetailsForPP.Division_Id}=" + miStdDivId + "AND usp_GetFinalProgressReportDetailsForPP.StudentId}=" + miStudentId + "AND usp_GetFinalProgressReportDetailsForPP.Note}=" + string.Empty + ") @";
                        else
                            sFilterStr = "(usp_GetFinalProgressReport.School_Id}=" + miSchoolId + "AND usp_GetFinalProgressReport.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetFinalProgressReport.Standard_Id}=" + miStandardId + " AND usp_GetFinalProgressReport.Division_Id}=" + miStdDivId + "AND usp_GetFinalProgressReport.StudentId}=" + miStudentId + "AND usp_GetFinalProgressReport.Note}=" + string.Empty + ") @";
                    }
                    else
                    {
                        if (this.miAcademicYearId <= 52)
                            sFilterStr = "(usp_GetMarkingSystemProgressReport.School_Id}=" + miSchoolId + "AND usp_GetMarkingSystemProgressReport.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetMarkingSystemProgressReport.Standard_Id}=" + miStandardId + " AND usp_GetMarkingSystemProgressReport.Division_Id}=" + miStdDivId + "AND usp_GetMarkingSystemProgressReport.StudentId}=" + miStudentId + "AND usp_GetMarkingSystemProgressReport.Term_Id}=" + Constants.I_ONE + "AND usp_GetMarkingSystemProgressReport.Note}=" + string.Empty + "AND usp_GetMarkingSystemProgressReport.IsFromReportScreen}=0" + ") @";
                        else
                            sFilterStr = "(usp_GetTerm1ProgressReportDetailsForPP.School_Id}=" + miSchoolId + "AND usp_GetTerm1ProgressReportDetailsForPP.Academic_Year_Id}=" + this.miAcademicYearId + "AND usp_GetTerm1ProgressReportDetailsForPP.Standard_Id}=" + miStandardId + " AND usp_GetTerm1ProgressReportDetailsForPP.Division_Id}=" + miStdDivId + "AND usp_GetTerm1ProgressReportDetailsForPP.StudentId}=" + miStudentId + "AND usp_GetTerm1ProgressReportDetailsForPP.Term_Id}=" + Constants.I_ONE + "AND usp_GetTerm1ProgressReportDetailsForPP.Note}=" + string.Empty + "AND usp_GetTerm1ProgressReportDetailsForPP.IsFromReportScreen}=0" + ") @";
                    }
                }
                else
                {
                    if (bIsFinalExamPublished)
                        sFilterStr = "(usp_GetFinalProgressReport.School_Id}=" + miSchoolId + "AND usp_GetFinalProgressReport.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetFinalProgressReport.Standard_Id}=" + miStandardId + " AND usp_GetFinalProgressReport.Division_Id}=" + miStdDivId + "AND usp_GetFinalProgressReport.StudentId}=" + miStudentId + "AND usp_GetFinalProgressReport.Note}=" + string.Empty + ") @";
                    else
                        sFilterStr = "(usp_GetGradingSystemProgressReport.School_Id}=" + miSchoolId + "AND usp_GetGradingSystemProgressReport.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetGradingSystemProgressReport.Standard_Id}=" + miStandardId + " AND usp_GetGradingSystemProgressReport.Division_Id}=" + miStdDivId + "AND usp_GetGradingSystemProgressReport.StudentId}=" + miStudentId + "AND usp_GetGradingSystemProgressReport.Term_Id}=" + Constants.I_ONE + "AND usp_GetGradingSystemProgressReport.Note}=" + string.Empty + "AND usp_GetGradingSystemProgressReport.IsFromReportScreen}=0" + ") @";
                }

            }
            else if (miSchoolId == Constants.SchoolId.NPS.ToInt())
                sFilterStr = "(usp_StudentwiseProgressReportForNPS.School_Id}=" + miSchoolId + "AND usp_StudentwiseProgressReportForNPS.Academic_Year_Id}=" + miAcademicYearId + "AND usp_StudentwiseProgressReportForNPS.StudentId}=" + miStudentId + "AND usp_StudentwiseProgressReportForNPS.Standard_Id}=" + miStandardId + " AND usp_StudentwiseProgressReportForNPS.Division_Id}=" + miStdDivId + "AND usp_StudentwiseProgressReportForNPS.Term_Id}=" + Constants.I_TWO + "AND usp_StudentwiseProgressReportForNPS.Note}=" + string.Empty + ") @";
            else if (miSchoolId == Constants.SchoolId.PPSN.ToInt())
                sFilterStr = "(usp_GetDetailsForHolisticReportPPSN.School_Id}=" + miSchoolId + "AND usp_GetDetailsForHolisticReportPPSN.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetDetailsForHolisticReportPPSN.Standard_Id}=" + miStandardId + " AND usp_GetDetailsForHolisticReportPPSN.Division_Id}=" + miStdDivId + "AND usp_GetDetailsForHolisticReportPPSN.Student_Id}=" + miStudentId + "AND usp_GetDetailsForHolisticReportPPSN.Term_Id}=" + Constants.I_TWO + "AND usp_GetGradingSystemProgressReport.IsFromReportScreen}=0" + ") @";
            return sFilterStr;

        }

        /// <summary>
        /// This method is used to return fitler string for Pioneer report.
        /// </summary>
        /// <param name="aiTermId"></param>
        /// <returns></returns>
        private string GetPioneerProgressReportFilterString(int aiTermId)
        {
            DataTable oDatatable1 = StudentBL.GetYearwiseStudentDetails(miSchoolId, miAcademicYearId, miStudentId);
            string sFilterStr = string.Empty;
            if (oDatatable1 != null && oDatatable1.Rows.Count > 0)
            {
                int iStdId = Convert.ToInt32(oDatatable1.Rows[0]["Standard_Id"]);

                if (msStandardName == "Nursery" || msStandardName == "Junior KG")
                    sFilterStr = "(usp_GetProgressReportForPrePrimaryPioneer.School_Id}=" + miSchoolId + "AND usp_GetProgressReportForPrePrimaryPioneer.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetProgressReportForPrePrimaryPioneer.Standard_Id}=" + miStandardId + "AND usp_GetProgressReportForPrePrimaryPioneer.Division_Id}=" + miStdDivId + "AND usp_GetProgressReportForPrePrimaryPioneer.Student_Id}=" + miStudentId + "AND usp_GetProgressReportForPrePrimaryPioneer.Term_Id}=" + Constants.I_ONE + "AND usp_GetProgressReportForPrePrimaryPioneer.IsFromReportScreen}=0" + ") @";
                else if (!mlstPioneerGradeReportStandards.Contains(msStandardName))
                {
                    if (aiTermId == 1)
                        sFilterStr = "(usp_GetDetailsForHalfYearlyReport_Pioneer.School_Id}=" + miSchoolId + "AND usp_GetDetailsForHalfYearlyReport_Pioneer.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetDetailsForHalfYearlyReport_Pioneer.StudentId}=" + miStudentId + "AND usp_GetDetailsForHalfYearlyReport_Pioneer.Standard_Id}=" + miStandardId + "AND usp_GetDetailsForHalfYearlyReport_Pioneer.Division_Id}=" + miStdDivId + "AND usp_GetDetailsForHalfYearlyReport_Pioneer.Term_Id}=" + Constants.I_ONE + " AND usp_GetDetailsForHalfYearlyReport_Pioneer.IsFromReportScreen}=0" + ") @";
                    else
                        sFilterStr = "(USP_StudentFinalProgressReportCBSEForPioneer.School_Id}=" + miSchoolId + "AND USP_StudentFinalProgressReportCBSEForPioneer.Academic_Year_Id}=" + miAcademicYearId + "AND USP_StudentFinalProgressReportCBSEForPioneer.StudentId}=" + miStudentId + "AND USP_StudentFinalProgressReportCBSEForPioneer.Standard_Id}=" + miStandardId + "AND USP_StudentFinalProgressReportCBSEForPioneer.Division_Id}=" + miStdDivId + "AND USP_StudentFinalProgressReportCBSEForPioneer.Term_Id}=" + aiTermId + " AND usp_GetDetailsForHalfYearlyReport_Pioneer.Note}=AND usp_GetDetailsForHalfYearlyReport_Pioneer.IsFromReportScreen}=0" + ") @";
                }
                else
                    sFilterStr = "(usp_GetProgressReportDetailsForPrePrimaryPioneer.School_Id}=" + miSchoolId + "AND usp_GetProgressReportDetailsForPrePrimaryPioneer.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetProgressReportDetailsForPrePrimaryPioneer.Standard_Id}=" + miStandardId + " AND usp_GetProgressReportDetailsForPrePrimaryPioneer.Division_Id}=" + miStdDivId + "AND usp_GetProgressReportDetailsForPrePrimaryPioneer.StudentId}=" + miStudentId + "AND usp_GetProgressReportDetailsForPrePrimaryPioneer.TestId}=" + 0 + "AND usp_GetProgressReportDetailsForPrePrimaryPioneer.IsFromReportScreen}=0" + ") @";
            }
            return sFilterStr;
        }

        private string GetThePioneerSchoolProgressReportFilterString(int aiTermId)
        {
            DataTable oDatatable1 = StudentBL.GetYearwiseStudentDetails(miSchoolId, miAcademicYearId, miStudentId);
            string sFilterStr = string.Empty;
            if (oDatatable1 != null && oDatatable1.Rows.Count > 0)
            {
                //int iStdId = Convert.ToInt32(oDatatable1.Rows[0]["Standard_Id"]);

                if (!mlstThePioneerSchoolGradeReportStandards.Contains(msStandardName))
                {
                    if (aiTermId == 1)
                        sFilterStr = "(usp_GetDetailsForHalfYearlyReport_TPS.School_Id}=" + miSchoolId + "AND usp_GetDetailsForHalfYearlyReport_TPS.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetDetailsForHalfYearlyReport_TPS.StudentId}=" + miStudentId + "AND usp_GetDetailsForHalfYearlyReport_TPS.Standard_Id}=" + miStandardId + "AND usp_GetDetailsForHalfYearlyReport_TPS.Division_Id}=" + miStdDivId + "AND usp_GetDetailsForHalfYearlyReport_TPS.Term_Id}=" + Constants.I_ONE + " AND usp_GetDetailsForHalfYearlyReport_TPS.IsFromReportScreen}=0" + ") @";
                }
                else
                    sFilterStr = "(usp_GetProgressReportDetailsForPrePrimaryTPS.School_Id}=" + miSchoolId + "AND usp_GetProgressReportDetailsForPrePrimaryTPS.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetProgressReportDetailsForPrePrimaryTPS.Standard_Id}=" + miStandardId + " AND usp_GetProgressReportDetailsForPrePrimaryTPS.Division_Id}=" + miStdDivId + "AND usp_GetProgressReportDetailsForPrePrimaryTPS.StudentId}=" + miStudentId + "AND usp_GetProgressReportDetailsForPrePrimaryTPS.TestId}=" + 0 + "AND usp_GetProgressReportDetailsForPrePrimaryTPS.IsFromReportScreen}=0" + ") @";
            }
            return sFilterStr;
        }

        private string GetTheScholarsAcademyProgressReportFilterString(int aiTermId)
        {
            DataTable oDatatable1 = StudentBL.GetYearwiseStudentDetails(miSchoolId, miAcademicYearId, miStudentId);
            string sFilterStr = string.Empty;
            if (oDatatable1 != null && oDatatable1.Rows.Count > 0)
            {
                //int iStdId = Convert.ToInt32(oDatatable1.Rows[0]["Standard_Id"]);

                if (!mlstThePioneerSchoolGradeReportStandards.Contains(msStandardName))
                {
                    if (aiTermId == 1)
                        sFilterStr = "(usp_GetDetailsForHalfYearlyReport_TheScholarsAcademy.School_Id}=" + miSchoolId + "AND usp_GetDetailsForHalfYearlyReport_TheScholarsAcademy.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetDetailsForHalfYearlyReport_TheScholarsAcademy.StudentId}=" + miStudentId + "AND usp_GetDetailsForHalfYearlyReport_TheScholarsAcademy.Standard_Id}=" + miStandardId + "AND usp_GetDetailsForHalfYearlyReport_TheScholarsAcademy.Division_Id}=" + miStdDivId + "AND usp_GetDetailsForHalfYearlyReport_TheScholarsAcademy.Term_Id}=" + Constants.I_ONE + " AND usp_GetDetailsForHalfYearlyReport_TheScholarsAcademy.IsFromReportScreen}=0" + ") @";
                }
                else
                    sFilterStr = "(usp_GetProgressReportDetailsForPrePrimaryTSA.School_Id}=" + miSchoolId + "AND usp_GetProgressReportDetailsForPrePrimaryTSA.Academic_Year_Id}=" + miAcademicYearId + "AND usp_GetProgressReportDetailsForPrePrimaryTSA.Standard_Id}=" + miStandardId + " AND usp_GetProgressReportDetailsForPrePrimaryTSA.Division_Id}=" + miStdDivId + "AND usp_GetProgressReportDetailsForPrePrimaryTSA.StudentId}=" + miStudentId + "AND usp_GetProgressReportDetailsForPrePrimaryTSA.TestId}=" + 0 + "AND usp_GetProgressReportDetailsForPrePrimaryTSA.IsFromReportScreen}=0" + ") @";
            }
            return sFilterStr;
        }

        /// <summary>
        /// This method is used to display report
        /// </summary>
        /// <param name="msFilter"></param>
        private string DisplayReport(int aiSchoolId, string asReceiptNo, int aiAcademicYearId, int aiAccountHeaderId, string asIsRefundFee, int aiStudentId, string asSerialNo, int aiAdmissionId)
        {
            string sFilterString = GetFilterString(aiSchoolId, asReceiptNo, aiAcademicYearId, aiAccountHeaderId, asIsRefundFee);

            crReportDocument = new ReportDocument();
            var crConnectionInfo = new ConnectionInfo();
            var crtableLogoninfos = new TableLogOnInfos();
            var crtableLogoninfo = new TableLogOnInfo();

            crConnectionInfo.ServerName = ConfigurationManager.AppSettings["ReportingDataSource"];
            crConnectionInfo.DatabaseName = ConfigurationManager.AppSettings["ReportDataBaseName"];
            crConnectionInfo.UserID = ConfigurationManager.AppSettings["ReportingUserId"];
            crConnectionInfo.Password = ConfigurationManager.AppSettings["ReportingPassword"];

            string sReportName = "FeeReciept.rpt";

            if (aiSchoolId == Constants.SchoolId.SS.ToInt())
                sReportName = "FeeRecieptSS.rpt";
            else if (aiSchoolId == Constants.SchoolId.PPS.ToInt())
                sReportName = "FeeRecieptForPP.rpt";
            else if (aiSchoolId == Constants.SchoolId.SNS.ToInt() && asIsRefundFee == Constants.S_ZERO)
                sReportName = "FeeRecieptForSNS.rpt";
            else if (aiSchoolId == Constants.SchoolId.SNS.ToInt() && asIsRefundFee == Constants.S_ONE)
                sReportName = "RefundFeeRecieptForSNS.rpt";
            else if (aiSchoolId == Constants.SchoolId.BMFS.ToInt())
            {
                bool bIsPreprimaryStudent = false;

                StudentFeeDetailsBL oStudentFeeDetailsBL = new StudentFeeDetailsBL();
                DataTable dt = oStudentFeeDetailsBL.CheckStudentsStandardDetails(asReceiptNo.ToInt(), aiSchoolId, aiAcademicYearId);
                if (dt.Rows.Count > Constants.I_ZERO)
                {
                    if (dt.Rows[0]["Is_PrePrimary"].ToString() == "Y")
                        bIsPreprimaryStudent = true;
                }

                if (bIsPreprimaryStudent)
                    sReportName = "FeeRecieptBMFS_PrePrimary.rpt";
                else
                    sReportName = "FeeRecieptBMFS.rpt";
            }

            string sBasePath = HostingEnvironment.ApplicationPhysicalPath;

            string sReportPath = sBasePath + @"\RITeSchool\Report\Fee\" + sReportName;
            string sFileName = @"\RITeSchool\OtherDownloads\ReceiptDownloads\" + "Receipt_" + GetDateFormat() + ".pdf";
            string sDownloadPath = sBasePath + sFileName;

            crReportDocument.Load(sReportPath);
            SetFeeRecieptDatascource(sFilterString, aiSchoolId, aiStudentId, asSerialNo, aiAdmissionId);

            crReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, sDownloadPath);

            crtableLogoninfo = null;
            crtableLogoninfos = null;
            crConnectionInfo = null;

            return sFileName;
        }

        /// <summary>
        /// This methd is used to get filter string.
        /// </summary>
        /// <returns></returns>
        private string GetFilterString(int aiSchoolId, string asReceiptNo, int aiAcademicYearId, int aiAccountHeaderId, string aiIsRefundFee)
        {
            if (aiSchoolId != Constants.SchoolId.SNS.ToInt())
            {
                string sReceiptNumber = Constants.S_EXPORT_PENDING_FEE + ".ReceiptNumber}";
                string sAcademicYearID = Constants.S_EXPORT_PENDING_FEE + ".AcademicYearID}";
                return String.Format("({0}={1} AND {2}={3}",
                                      sReceiptNumber,
                                      asReceiptNo,
                                      sAcademicYearID,
                                      aiAcademicYearId);
            }
            else
            {
                string sReceiptNumber = Constants.S_EXPORT_PENDING_FEE + ".ReceiptNumber}";
                string sAcademicYearID = Constants.S_EXPORT_PENDING_FEE + ".AcademicYearID}";
                string sAccountHeaderId = Constants.S_EXPORT_PENDING_FEE + ".AccountHeaderId}";
                string sIsRefundReport = Constants.S_EXPORT_PENDING_FEE + ".IsRefundReport}";
                return String.Format("({0}={1} AND {2}={3} AND {4}={5} AND {6}={7}",
                                      sReceiptNumber,
                                      asReceiptNo,
                                      sAcademicYearID,
                                      aiAcademicYearId,
                                      sAccountHeaderId,
                                      aiAccountHeaderId,
                                      sIsRefundReport,
                                      aiIsRefundFee);
            }
        }

        /// <summary>
        /// This method is used to set data source to report.
        /// </summary>
        /// <param name="asReportSelectionString"></param>
        private void SetFeeRecieptDatascource(string asReportSelectionString, int aiSchoolId, int aiStudentId, string aiSerialNo, int aiAdmissionId)
        {
            var dsFeeRecieptReportDetails = new DataSet();
            asReportSelectionString = FormatFilterString(asReportSelectionString);
            String[] sFilters = asReportSelectionString.Split('@');
            string sParameterValue;
            string sParameterField;
            string sReceiptNumber = Constants.S_ZERO;
            int sRecieptNo = 0;
            int iAcademicYearId = 0;
            int iAccountHeaderId = 0;
            int iIsRefundFee = 0;
            foreach (string filter in sFilters.Where(str => !str.IsNullOrEmpty()))
            {
                sParameterValue = filter.Substring(filter.LastIndexOf("=") + 1);
                sParameterField = filter.Substring(filter.LastIndexOf(".") + 1, filter.LastIndexOf("=") - filter.LastIndexOf(".") - 1).Trim();

                if (aiSchoolId == Constants.SchoolId.SNS.ToInt())
                {
                    switch (sParameterField)
                    {
                        case "ReceiptNumber":
                            sReceiptNumber = sParameterValue;
                            break;
                        case "AcademicYearID":
                            iAcademicYearId = sParameterValue.ToInt();
                            break;
                        case "AccountHeaderId":
                            iAccountHeaderId = sParameterValue.ToInt();
                            break;
                        case "IsRefundReport":
                            iIsRefundFee = sParameterValue.ToInt();
                            break;
                    }
                }
                else
                {
                    switch (sParameterField)
                    {
                        case "ReceiptNumber":
                            sRecieptNo = sParameterValue.ToInt();
                            break;
                        case "AcademicYearID":
                            iAcademicYearId = sParameterValue.ToInt();
                            break;
                        case "AccountHeaderId":
                            iAccountHeaderId = sParameterValue.ToInt();
                            break;
                    }
                }
            }

            if (aiAdmissionId == 0 && aiSerialNo == Constants.S_ZERO)
            {
                if (aiSchoolId == Constants.SchoolId.SNS.ToInt())
                {
                    bool bIsRefundFee = false;

                    if (iIsRefundFee == Constants.I_ONE)
                        bIsRefundFee = true;

                    dsFeeRecieptReportDetails = StudentFeeDetailsBL.GetReceiptDetailsForSNS(sReceiptNumber, iAcademicYearId, iAccountHeaderId, aiStudentId, bIsRefundFee);
                }
                else
                    dsFeeRecieptReportDetails = StudentFeeDetailsBL.GetReceiptDetails(sRecieptNo, iAcademicYearId);
            }
            else if (aiAdmissionId != 0)
                dsFeeRecieptReportDetails = StudentFeeDetailsBL.GetAdmissionReceiptDetails(aiAdmissionId, iAcademicYearId);
            else if (aiSerialNo != Constants.S_ZERO)
                dsFeeRecieptReportDetails = StudentFeeDetailsBL.GetReceiptDetails(aiSerialNo.ToInt());

            dsFeeRecieptReportDetails.Tables[0].TableName = "StudentDetails";
            dsFeeRecieptReportDetails.Tables[1].TableName = "PaymentmodeDetails";
            if (dsFeeRecieptReportDetails.Tables.Count == 3)
                dsFeeRecieptReportDetails.Tables[2].TableName = "FeeDetails";
            crReportDocument.SetDataSource(dsFeeRecieptReportDetails);
        }

        /// <summary>
        /// This method is used to convert string into particular format.
        /// </summary>
        /// <param name="asFilterString"> </param>
        /// <returns>string</returns>
        private string FormatFilterString(string asFilterString)
        {
            asFilterString = asFilterString.Replace("AND", "@");
            asFilterString = asFilterString.Replace("OR", "@");
            asFilterString = asFilterString.Replace("(", String.Empty);
            asFilterString = asFilterString.Replace(")", String.Empty);
            asFilterString = asFilterString.Replace("{", String.Empty);
            asFilterString = asFilterString.Replace("}", String.Empty);

            return asFilterString;
        }

        /// <summary>
        /// Determines the report category.
        /// DataSet: reports listed in <see cref="DatasetBasedReports"/> (BL method provides data).
        /// Standard: default for any other report (fully generic, no code change needed for new reports).
        /// </summary>
        private static ReportCategory GetReportCategory(int aiReportId)
        {
            return Enum.IsDefined(typeof(DatasetBasedReports), aiReportId) ? ReportCategory.DataSet : ReportCategory.Standard;
        }

        /// <summary>
        /// Returns the appropriate DataSet for DataSet-based reports.
        /// </summary>
        private DataSet GetReportDataSet(int aiReportId, int aiSchoolId, int aiAcademicYearId, List<ParameterPair> aoParameterPairs)
        {
            int iStandardId = GetParameterIntValue(aoParameterPairs, "Standard_Id");
            int iDivisionId = GetParameterIntValue(aoParameterPairs, "Division_Id");
            int iStudentId = GetParameterIntValue(aoParameterPairs, ContainsParameter(aoParameterPairs, "StudentId") ? "StudentId" : "Student_Id");
            int iTermId = GetParameterIntValue(aoParameterPairs, "Term_Id");
            int iTestId = GetParameterIntValue(aoParameterPairs, "TestId");
            int iIsFromReportScreen = GetParameterIntValue(aoParameterPairs, "IsFromReportScreen");

            // Note is passed as it is (not trimmed).
            ParameterPair oNotePair = aoParameterPairs.FirstOrDefault(pp => pp.Name == "Note");
            string sNote = oNotePair == null || oNotePair.Value == null ? string.Empty : oNotePair.Value;

            DatasetBasedReports oReport = (DatasetBasedReports)aiReportId;

            switch (oReport)
            {
                case DatasetBasedReports.ExamResult:
                    return ReportsBL.GetGradingProgressReportDataSet(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote, iTermId, iIsFromReportScreen);

                case DatasetBasedReports.StudentFinalResult:
                    return ReportsBL.GetProgressReportDataSet(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote, true);

                case DatasetBasedReports.StudentFinalResultPPSN:
                    return ReportsBL.GetProgressReportDataSetForPPSN(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote);

                case DatasetBasedReports.StudentFinalResultMCPS:
                    return ReportsBL.GetProgressReportDataSetForMCPS(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote);

                case DatasetBasedReports.StudentTerm1Result:
                    iTermId = 1;
                    return ReportsBL.GetMarkingSystemProgressReportDataSet(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote, iTermId, iIsFromReportScreen);

                case DatasetBasedReports.StudentTermwiseResult:
                    return ReportsBL.GetTermwiseProgressReportDataSet(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote, iTermId, true);

                case DatasetBasedReports.StudentTerm2Result:
                    iTermId = 2;
                    return ReportsBL.GetMarkingSystemProgressReportDataSet(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote, iTermId, iIsFromReportScreen);

                case DatasetBasedReports.ExamResultFBS:
                    return ReportsBL.GetGradingProgressReportDataSetForFBS(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote, iTermId);

                case DatasetBasedReports.StudentPreliminaryResult:
                    return ReportsBL.GetPreliminaryExaminationProgressReportDataSet(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote, true);

                case DatasetBasedReports.ExamResultPPSN:
                    return ReportsBL.GetGradingProgressReportDataSetForPPSN(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote, iTermId);

                case DatasetBasedReports.PrelimReportPP:
                    return ReportsBL.GetPrelimProgressReportDataSetForPP(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote, 2, true);

                case DatasetBasedReports.StudentTerm1ProgressReport:
                    iTermId = 1;
                    return ReportsBL.GetTerm1ProgressReportDataSet(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, sNote, iTermId, iIsFromReportScreen);

                case DatasetBasedReports.HolisticFinalProgressCard:
                    return ReportsBL.GetDetailsForHolisticReport(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, iTestId);

                case DatasetBasedReports.PrePrimaryStudentTerm1:
                    return ReportsBL.GetDetailsForPrePrimaryTerm1Report(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, iTermId);

                case DatasetBasedReports.HolisticReportFor1To3PPSH:
                    return ReportsBL.GetDetailsForHolisticReportForPPSH(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, iTermId, true);

                case DatasetBasedReports.HolisticProgressReport6to7SNS:
                    if (aiSchoolId == Constants.SchoolId.SNS.ToInt())
                        return ReportsBL.GetDetailsForHolisticReportFor6to8SNS(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId);
                    else if (aiSchoolId == Constants.SchoolId.PPSN.ToInt())
                        return ReportsBL.GetDetailsForHolisticReportForPPSN(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, iTermId, true);
                    return null;

                case DatasetBasedReports.HolisticReportFor6To8PPSH:
                    return ReportsBL.GetDetailsForHolisticReportFor6To8PPSHStd(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, iTermId, true);

                case DatasetBasedReports.HolisticReportForPrePrimaryPioneer:
                    return ReportsBL.GetDetailsForHolisticReportForPrePrimaryPioneerStd(aiSchoolId, aiAcademicYearId, iStandardId, iDivisionId, iStudentId, iTermId, true);

                default:
                    return null;
            }
        }

        /// <summary>
        /// Main generic report generation method.
        /// Handles 2 categories: Standard Crystal Report and Crystal Report with DataSet.
        /// </summary>
        public ReportResult GenerateReport(int aiSchoolId, int aiAcademicYearId, int aiLoginUserId, int aiReportId, List<ParameterPair> aoParameterPairs, int aiExportFormatType)
        {
            try
            {
                if (aoParameterPairs == null || aoParameterPairs.Count == 0)
                    return Fail("Parameter list is blank.");

                AddDefaultParameters(aiSchoolId, aiAcademicYearId, aoParameterPairs, aiReportId, aiLoginUserId, aiExportFormatType);

                ExportFormatType oExportFormatType = ResolveExportFormat(aiReportId, aiExportFormatType);

                string sReportFilePath = ReportsBL.GetReportFilePath(aiSchoolId, aiAcademicYearId, aiReportId, aiLoginUserId);
                if (string.IsNullOrEmpty(sReportFilePath))
                    return Fail("Report file path not found in database.");

                string sError;
                byte[] reportBytes = GetReportCategory(aiReportId) == ReportCategory.DataSet
                    ? ExportDataSetReport(sReportFilePath, aoParameterPairs, oExportFormatType, aiSchoolId, aiAcademicYearId, aiReportId, out sError)
                    : ExportStandardReport(sReportFilePath, aoParameterPairs, oExportFormatType, aiSchoolId, aiAcademicYearId, aiReportId, aiLoginUserId, out sError);

                if (!string.IsNullOrEmpty(sError))
                    return Fail(sError);

                if (reportBytes == null || reportBytes.Length == 0)
                    return Fail("Failed to generate report.");

                return new ReportResult
                {
                    Success = true,
                    FileContent = Convert.ToBase64String(reportBytes),
                    FileName = Guid.NewGuid() + GetFileExtension(oExportFormatType),
                    ContentType = GetContentType(oExportFormatType),
                    ErrorMessage = string.Empty
                };
            }
            catch (InvalidReportParameterException ex)
            {
                // The message of this exception is written by this service, so it is safe to return.
                return Fail(ex.Message);
            }
            catch (Exception)
            {
                return Fail(S_GENERIC_ERROR);
            }
        }

        private static ReportResult Fail(string asErrorMessage)
        {
            return new ReportResult { Success = false, ErrorMessage = asErrorMessage };
        }

        private static ExportFormatType ResolveExportFormat(int aiReportId, int aiExportFormatType)
        {
            if (aiReportId == (int)BasicRPTBasedReports.AnnualConsolidated || aiExportFormatType == 0)
                return ExportFormatType.PortableDocFormat;

            if (!Enum.IsDefined(typeof(ExportFormatType), aiExportFormatType))
                throw new InvalidReportParameterException("Invalid export format.");

            return (ExportFormatType)aiExportFormatType;
        }

        private static string GetFileExtension(ExportFormatType aoExportFormatType)
        {
            switch (aoExportFormatType)
            {
                case ExportFormatType.Excel: return ".xls";
                case ExportFormatType.RichText: return ".doc";
                default: return ".pdf";
            }
        }

        private static string GetContentType(ExportFormatType aoExportFormatType)
        {
            switch (aoExportFormatType)
            {
                case ExportFormatType.Excel: return "application/vnd.ms-excel";
                case ExportFormatType.RichText: return "application/msword";
                default: return "application/pdf";
            }
        }

        private static ReportDisplay CreateReportDisplay(int aiSchoolId, int aiAcademicYearId)
        {
            return new ReportDisplay
            {
                IsServiceCall = true,
                BasePath = HostingEnvironment.ApplicationPhysicalPath,
                SchoolId = aiSchoolId,
                AcademicYearId = aiAcademicYearId
            };
        }

        /// <summary>
        /// Category 1: Standard Crystal Report (parameter / record selection formula based).
        /// </summary>
        private byte[] ExportStandardReport(string asReportFilePath, List<ParameterPair> aoParameterPairs, ExportFormatType aoExportFormatType, int aiSchoolId, int aiAcademicYearId, int aiReportId, int aiLoginUserId, out string asError)
        {
            asError = string.Empty;
           RemoveZeroValueParameters(aoParameterPairs, aiReportId);
           ReportDisplay oReportDisplay = CreateReportDisplay(aiSchoolId, aiAcademicYearId);
            oReportDisplay.RecordSelectionFormula = GetSelectionFormula(aoParameterPairs, aiSchoolId, aiAcademicYearId, aiReportId, aiLoginUserId);

            string sReportFilePath = HandleMultipleReportFileCondition(asReportFilePath, aoParameterPairs, aoExportFormatType, aiSchoolId, aiAcademicYearId, aiReportId);

            if (!CheckIsRecordExists(aoParameterPairs, aiSchoolId, aiAcademicYearId, aiReportId, aiLoginUserId, oReportDisplay.RecordSelectionFormula))
            {
                asError = "No record Found";
                return null;
            }

            return oReportDisplay.ExportReportToStream(sReportFilePath, aoParameterPairs, aoExportFormatType);
        }

        /// <summary>
        /// Category 2: Crystal Report with DataSet (BL method provides the data).
        /// </summary>
        private byte[] ExportDataSetReport(string asReportFilePath, List<ParameterPair> aoParameterPairs, ExportFormatType aoExportFormatType, int aiSchoolId, int aiAcademicYearId, int aiReportId, out string asError)
        {
            asError = string.Empty;

            DataSet oDataSet = GetReportDataSet(aiReportId, aiSchoolId, aiAcademicYearId, aoParameterPairs);
            if (oDataSet == null)
            {
                asError = "Failed to retrieve report data.";
                return null;
            }

            string sReportFilePath = HandleMultipleReportFileCondition(asReportFilePath, aoParameterPairs, aoExportFormatType, aiSchoolId, aiAcademicYearId, aiReportId);

            return CreateReportDisplay(aiSchoolId, aiAcademicYearId).ExportDataSetReportToStream(sReportFilePath, oDataSet, aoExportFormatType);
        }

        // Reports for which web page (SchoolReportUI.aspx.cs btnDisplayReport_Click) skips IsReportEmpty.
        private static readonly HashSet<BasicRPTBasedReports> ReportsSkippingRecordExistCheck = new HashSet<BasicRPTBasedReports>
        {
            BasicRPTBasedReports.StudentFinalResultSS,
            BasicRPTBasedReports.BonafideCertificate,
            BasicRPTBasedReports.DatewiseFeeCollection,
            BasicRPTBasedReports.BonafideCertificatePPSH,
            BasicRPTBasedReports.BankChallanReport,
            BasicRPTBasedReports.MarkEntryFormReport,
            BasicRPTBasedReports.StudentExamResultMVPS9,
            BasicRPTBasedReports.UserLoginDetails,
            BasicRPTBasedReports.PrelimResultSheet,
            BasicRPTBasedReports.StudentFinalResultPPSHOld,
            BasicRPTBasedReports.FinalProgressCard9thStandard,
            BasicRPTBasedReports.FinalProgressCard1112thStandard,
            BasicRPTBasedReports.AnnualConsolidated,
            BasicRPTBasedReports.StudentDocumentSubmitStatusDetails,
            BasicRPTBasedReports.MonthlyFeeCollectionDetails,
            BasicRPTBasedReports.StudentFeeReport,
            BasicRPTBasedReports.StudentNewAdmissionDetailsExport,
            BasicRPTBasedReports.LeavingCertificate10thNPS,
            BasicRPTBasedReports.StudentObservationReport,
            BasicRPTBasedReports.StudentFinalResultForPPSN,
            BasicRPTBasedReports.TransportNotifications,
            BasicRPTBasedReports.InauguralCertificate,
            BasicRPTBasedReports.PendingFeeStatementForAllAcademicsPPSN,
            BasicRPTBasedReports.EmploymentConfirmationLetter,
            BasicRPTBasedReports.EmploymentConfirmationLetterInDetails,
            BasicRPTBasedReports.ParentOccupationDetails,
            BasicRPTBasedReports.StudentFinalProgressReportMNS,
            BasicRPTBasedReports.StudentBonafideCertificateVPMCPS,
            BasicRPTBasedReports.StudentFeeConsolidatedDetails,
            BasicRPTBasedReports.FeeReconciliationReportPPSH,
            BasicRPTBasedReports.ExportFeeDetailsSNS,
            BasicRPTBasedReports.TermProgressCardPrimary,
            BasicRPTBasedReports.ExportStudentMonthlyStatus,
            BasicRPTBasedReports.ExportStudentsReceiptsDetails,
            BasicRPTBasedReports.CAReconsolidationDetails,
            BasicRPTBasedReports.HalfYearlyReport,
            BasicRPTBasedReports.FuelandMaintenanceExpenses,
            BasicRPTBasedReports.StudentExamResultPPSN,
            BasicRPTBasedReports.MusterReport,
            BasicRPTBasedReports.BonafideCertificateSS,
            BasicRPTBasedReports.BonafideCertificateJOS,
            BasicRPTBasedReports.BonafideCertificateTBS,
            BasicRPTBasedReports.DynamicPendingFeeReport,
            BasicRPTBasedReports.UserPayrollDetails,
            BasicRPTBasedReports.UserPayrollSalaryDetails,
            BasicRPTBasedReports.StudentFeeDetails,
            BasicRPTBasedReports.TestConsolidatedReport,
            BasicRPTBasedReports.TestTypeExamResult,
            BasicRPTBasedReports.StudentYearwisePendingFeeCountDetails,
            BasicRPTBasedReports.LeaveApprovalDetails
        };

        private static readonly HashSet<DatasetBasedReports> DatasetReportsSkippingRecordExistCheck = new HashSet<DatasetBasedReports>
        {
            DatasetBasedReports.ExamResult,
            DatasetBasedReports.StudentFinalResult,
            DatasetBasedReports.StudentFinalResultPPSN,
            DatasetBasedReports.StudentFinalResultMCPS,
            DatasetBasedReports.StudentTermwiseResult,
            DatasetBasedReports.StudentTerm2Result,
            DatasetBasedReports.ExamResultFBS,
            DatasetBasedReports.ExamResultPPSN,
            DatasetBasedReports.PrelimReportPP,
            DatasetBasedReports.StudentTerm1ProgressReport,
            DatasetBasedReports.HolisticFinalProgressCard,
            DatasetBasedReports.HolisticReportFor1To3PPSH,
            DatasetBasedReports.HolisticProgressReport6to7SNS,
            DatasetBasedReports.HolisticReportFor6To8PPSH,
            DatasetBasedReports.HolisticReportForPrePrimaryPioneer
        };

        private bool CheckIsRecordExists(List<ParameterPair> aoParameterPairs, int aiSchoolId, int aiAcademicYearId, int aiReportId, int aiLoginUserId, string asRecordSelectionFormula)
        {
            if (ReportsSkippingRecordExistCheck.Contains((BasicRPTBasedReports)aiReportId)
                || DatasetReportsSkippingRecordExistCheck.Contains((DatasetBasedReports)aiReportId))
                return true;

            List<ParameterPair> oFilteredParameterPairs = aoParameterPairs.Where(pp => !mlstBasicParams.Contains(pp.Name)).ToList();
                        
            if (aiReportId == BasicRPTBasedReports.IncomeTaxReconciliationStatement.ToInt())
                oFilteredParameterPairs.RemoveAll(pp=>pp.Name == "TotalAmount");

			oFilteredParameterPairs = oFilteredParameterPairs.Select(pp => new ParameterPair { Name = pp.Name.Replace("@", string.Empty), Value = pp.Value }).ToList();

            if (aiReportId == BasicRPTBasedReports.DatewisePostDatedCheque.ToInt())
                asRecordSelectionFormula = asRecordSelectionFormula.Replace("#", "'");

            return ReportsBL.CheckIsRecordExists(oFilteredParameterPairs, aiSchoolId, aiAcademicYearId, aiReportId, aiLoginUserId, asRecordSelectionFormula);
        }

        private static readonly HashSet<BasicRPTBasedReports> ViewBasedReports = new HashSet<BasicRPTBasedReports>
        {
            BasicRPTBasedReports.ClasswiseExamConfiguration,
            BasicRPTBasedReports.ClasswiseSubjects,
            BasicRPTBasedReports.StandardwiseSubjects,
            BasicRPTBasedReports.ClasswiseStudentsList,
            BasicRPTBasedReports.CLassTeacherList,
            BasicRPTBasedReports.ClasswiseSubjectTeacher,
            BasicRPTBasedReports.StandardwiseDetailFeeCollection,
            BasicRPTBasedReports.DatewisePostDatedCheque,
            BasicRPTBasedReports.ClasswisePostDatedChequeDetails
        };

        // Letters, digits, space and - . : / , only. Keeps client values from adding formula text.
        private static readonly Regex SafeValueRegex = new Regex(@"^[\w\s\-\.:/,]*$", RegexOptions.Compiled);
        private static readonly Regex SafeNameRegex = new Regex(@"^\w+$", RegexOptions.Compiled);

        /// <summary>
        /// Builds the record selection formula for the view based reports. Other reports use no formula.
        /// The parameters are also changed here: only the basic parameters (and the empty Filter / Year) remain.
        /// </summary>
        private string GetSelectionFormula(List<ParameterPair> aoParameterPairs, int aiSchoolId, int aiAcademicYearId, int aiReportId, int aiLoginUserId)
        {
            BasicRPTBasedReports oReport = (BasicRPTBasedReports)aiReportId;
            if (!ViewBasedReports.Contains(oReport))
                return string.Empty;

            RemoveZeroValueParameters(aoParameterPairs, aiReportId);

            string sViewName = ReportsBL.GetUsedVwOrUSPName(aiSchoolId, aiAcademicYearId, aiReportId, aiLoginUserId);
            string sRecordSelectionFormula = BuildViewFormula(aoParameterPairs, sViewName, oReport);

            AdjustViewReportParameters(aoParameterPairs, oReport);
            return sRecordSelectionFormula;
        }

        private void RemoveZeroValueParameters(List<ParameterPair> aoParameterPairs, int aiReportId)
        {
            BasicRPTBasedReports aeReport = (BasicRPTBasedReports)aiReportId;

            if (aeReport == BasicRPTBasedReports.StandardwiseConcessionReport || aeReport == BasicRPTBasedReports.ClasswiseSubjectTeacher || aeReport == BasicRPTBasedReports.StandardwiseDetailFeeCollection || aeReport == BasicRPTBasedReports.ClasswisePostDatedChequeDetails || aeReport == BasicRPTBasedReports.StandardwiseFeeCollection || aeReport == BasicRPTBasedReports.StudentPayableDetails)
                aoParameterPairs.RemoveAll(oPair => oPair.Value != null && oPair.Value.Trim() == "0");
        }

        private string BuildViewFormula(List<ParameterPair> aoParameterPairs, string asViewName, BasicRPTBasedReports aoReport)
        {
            IEnumerable<string> lstSubFormulas = aoParameterPairs
                .Where(pp => !mlstBasicParams.Contains(pp.Name))
                .Select(pp => BuildSubFormula(asViewName, pp, aoReport));

            return string.Join(" AND ", lstSubFormulas.ToArray());
        }

        private static string BuildSubFormula(string asViewName, ParameterPair aoParameterPair, BasicRPTBasedReports aoReport)
        {
            if (aoParameterPair.Name == null || !SafeNameRegex.IsMatch(aoParameterPair.Name))
                throw new InvalidReportParameterException("Invalid parameter name.");

            string sValue = aoParameterPair.Value ?? string.Empty;
            if (!SafeValueRegex.IsMatch(sValue))
                throw new InvalidReportParameterException("Invalid parameter value.");

            string sField;

            if (aoReport == BasicRPTBasedReports.DatewisePostDatedCheque)
            {
                if (aoParameterPair.Name.ToUpper() == "CHEQUE_DATE")
                    sField = "{" + asViewName + "." + aoParameterPair.Name + "}>=";
                else if (aoParameterPair.Name.ToUpper() == "END_DATE")
                    sField = "{" + asViewName + "." + aoParameterPair.Name + "}<=";
                else
                    sField = "{" + asViewName + "." + aoParameterPair.Name + "}=";

                if ((aoParameterPair.Name.ToUpper() == "CHEQUE_DATE" || aoParameterPair.Name.ToUpper() == "END_DATE") && !sValue.Contains("'"))
                    sValue = "#" + sValue + "#";
            }
            else
                sField = "{" + asViewName + "." + aoParameterPair.Name + "}=";

            // Comma separated values are matched with OR.
            if (sValue.IndexOf(',') > 0)
                return "(" + string.Join(" OR ", sValue.Split(',').Select(val => sField + val).ToArray()) + ")";

            return sField + sValue;
        }

        private void AdjustViewReportParameters(List<ParameterPair> aoParameterPairs, BasicRPTBasedReports aeReport)
        {
            aoParameterPairs.RemoveAll(pp => !mlstBasicParams.Contains(pp.Name));

            if (aeReport != BasicRPTBasedReports.ClasswiseExamConfiguration && aeReport != BasicRPTBasedReports.CLassTeacherList && aeReport != BasicRPTBasedReports.ClasswiseSubjectTeacher && aeReport != BasicRPTBasedReports.StandardwiseDetailFeeCollection && aeReport != BasicRPTBasedReports.DatewisePostDatedCheque && aeReport != BasicRPTBasedReports.ClasswisePostDatedChequeDetails)
            {
                SetParameter(aoParameterPairs, "Filter", string.Empty);
                SetParameter(aoParameterPairs, "Year", string.Empty);
            }
        }

        private string HandleMultipleReportFileCondition(string asReportFilePath, List<ParameterPair> aoParameterPairs, ExportFormatType aoExportFormatType, int aiSchoolId, int aiAcademicYearId, int aiReportId)
        {
            BasicRPTBasedReports aeReport = (BasicRPTBasedReports)aiReportId;
            string sReportFilePath = asReportFilePath;

            if (aeReport == BasicRPTBasedReports.SalarySheet)
            {
                ParameterPair oPageSize = aoParameterPairs.FirstOrDefault(pp => pp.Name == "PageSize");
                if (oPageSize != null)
                {
                    string sPageSize = oPageSize.Value ?? string.Empty;
                    if (!Regex.IsMatch(sPageSize, @"^[\w\-]*$"))
                        throw new InvalidReportParameterException("Invalid page size.");

                    sReportFilePath = ReplaceReportFileName(sReportFilePath, Path.GetFileNameWithoutExtension(sReportFilePath) + sPageSize + ".rpt");
                }
            }
            else
            {
                // StandardName / TermName are not report parameters. The client sends the text selected on the
                // report screen so that the RPT file can be decided, and they are removed before the report is loaded.
                string sStandardName = GetParameterValue(aoParameterPairs, "StandardName");
                string sTermName = GetParameterValue(aoParameterPairs, "TermName");
                sReportFilePath = GetSwitchedReportFilePath(sReportFilePath, aoParameterPairs, aoExportFormatType, aiSchoolId, aiAcademicYearId, aeReport, sStandardName, sTermName);
            }

            aoParameterPairs.RemoveAll(pp => pp.Name == "StandardName" || pp.Name == "TermName");
            return sReportFilePath;
        }

        /// <summary>
        /// Replaces the file name of the report path (the folder is kept).
        /// </summary>
        private static string ReplaceReportFileName(string asReportFilePath, string asNewFileName)
        {
            return Path.Combine(Path.GetDirectoryName(asReportFilePath), asNewFileName);
        }

        // Reports which only use another RPT file when the report is exported to Excel.
        private static readonly Dictionary<BasicRPTBasedReports, string> ExcelReportFileNames = new Dictionary<BasicRPTBasedReports, string>
        {
            { BasicRPTBasedReports.AdditionalFeeTypePaymentDetails, "StudentPayableFeeTypeDetailsInExcel.rpt" },
            { BasicRPTBasedReports.NetbankingReport, "NetBankingCollection_Excel.rpt" },
            { BasicRPTBasedReports.StandardwiseConcessionReport, "Standardwise Fee Concession_Excel.rpt" },
            { BasicRPTBasedReports.StaffAttendance, "StaffAttendanceReportInExcel.rpt" },
            { BasicRPTBasedReports.FeeReconciliationReport, "FeeReconciliationReportInExcel.rpt" },
            { BasicRPTBasedReports.TransportReadingAllocation, "TransportReadingAllocationDetailsInExcel.rpt" },
            { BasicRPTBasedReports.UserRolewiseTravellerDetails, "UserRolewiseTransportDetailsInExcel.rpt" },
            { BasicRPTBasedReports.StopwiseTransportDetails, "StopwiseTransportDetailsInExcel.rpt" }
        };

        private static readonly List<string> PrimaryStandardNames = new List<string> { "1", "2", "3", "4", "5" };

        /// <summary>
        /// RPT file changes done by DisplayReport of SchoolReportUI.aspx.cs.
        /// DDLFormatType is mapped to the export format type, selected dropdown text to StandardName / TermName parameters.
        /// </summary>
        private string GetSwitchedReportFilePath(string asReportFilePath, List<ParameterPair> aoParameterPairs, ExportFormatType aoExportFormatType, int aiSchoolId, int aiAcademicYearId, BasicRPTBasedReports aeReport, string asStandardName, string asTermName)
        {
            bool bIsExcel = aoExportFormatType == ExportFormatType.Excel;
            string sPath = asReportFilePath;
            bool bIsStd9Or10 = asStandardName == "9" || asStandardName == "10";
            bool bIsStd11Or12 = asStandardName.Contains("11 ") || asStandardName.Contains("12 ");

            string sExcelFileName;
            if (bIsExcel && ExcelReportFileNames.TryGetValue(aeReport, out sExcelFileName))
                return ReplaceReportFileName(sPath, sExcelFileName);

            switch (aeReport)
            {
                case BasicRPTBasedReports.StudentIdentityCards:
                    if (aiSchoolId == Constants.SchoolId.MNS.ToInt() && GetParameterValue(aoParameterPairs, "IdCardFor") == Constants.S_TWO)
                        sPath = ReplaceReportFileName(sPath, "ParentIdentityCardMNS.rpt");
                    else if (aiSchoolId == Constants.SchoolId.PIONEER.ToInt() && aiAcademicYearId >= 2)
                        sPath = ReplaceReportFileName(sPath, "StudentIdentityCardPioneer.rpt");
                    break;

                case BasicRPTBasedReports.StudentExamResultPPSN:
                    if (aiSchoolId == Constants.SchoolId.SS.ToInt())
                    {
                        if (GetParameterValue(aoParameterPairs, "Term_Id") == Constants.S_TWO)
                            sPath = ReplaceReportFileName(sPath, "StudentWiseFinalProgressReportCBSEForSS.rpt");
                    }
                    else if (aiSchoolId == Constants.SchoolId.HSP.ToInt())
                    {
                        string sReportName = ReportsBL.GetReportName(aiSchoolId, aiAcademicYearId, GetParameterIntValue(aoParameterPairs, "Standard_Id"), aeReport.ToInt(), GetParameterIntValue(aoParameterPairs, "Term_Id"));
                        if (!string.IsNullOrEmpty(sReportName))
                            sPath = ReplaceReportFileName(sPath, sReportName);
                    }
                    else if (aiSchoolId == Constants.SchoolId.SVNP.ToInt() && bIsStd9Or10)
                        sPath = ReplaceReportFileName(sPath, "StudentwiseProgressReportSVNP9.rpt");
                    break;

                case BasicRPTBasedReports.EmployeeDetails:
                    if (bIsExcel)
                        sPath = ReplaceReportFileName(sPath, aiSchoolId == Constants.SchoolId.PPSN.ToInt() ? "SchoolEmployeeDetailsInExcel - PPSN.rpt" : "SchoolEmployeeDetailsInExcel.rpt");
                    break;

                case BasicRPTBasedReports.InternalFee:
                    if (bIsExcel)
                        sPath = ReplaceReportFileName(sPath, aiSchoolId == Constants.SchoolId.PPSN.ToInt() ? "StudentInternalFeePaidInExcel_PPSN.rpt" : "StudentInternalFeePaidInExcel.rpt");
                    break;

                case BasicRPTBasedReports.CCEReport:
                    if (aiSchoolId == Constants.SchoolId.PPS.ToInt())
                    {
                        if (aiAcademicYearId >= I_PPS_2022_23 && aiAcademicYearId <= I_PPS_2023_24)
                            sPath = ReplaceReportFileName(sPath, "CCEReportPP_53.rpt");
                        else if (aiAcademicYearId >= I_PPS_2024_25)
                            sPath = ReplaceReportFileName(sPath, "CCEReportPP_55.rpt");
                    }
                    break;

                case BasicRPTBasedReports.ClasswiseStudentsList:
                    if (bIsExcel)
                    {
                        if (aiSchoolId == Constants.SchoolId.PPS.ToInt())
                            sPath = ReplaceReportFileName(sPath, "Classwise Students List -PPS- Excel.rpt");
                        else if (aiSchoolId != Constants.SchoolId.SNS.ToInt() && aiSchoolId != Constants.SchoolId.MVPS.ToInt())
                            sPath = ReplaceReportFileName(sPath, "Classwise Students List - Excel.rpt");
                        else
                            sPath = ReplaceReportFileName(sPath, "Classwise Students List - Excel - SNS.rpt");
                    }
                    break;

                case BasicRPTBasedReports.ResultSheet:
                    if (aiSchoolId == Constants.SchoolId.SVP.ToInt())
                    {
                        int iSubjectCount = new SubjectwiseStandardExamScheduleBL().GetSubjectCount(aiSchoolId, aiAcademicYearId, GetParameterIntValue(aoParameterPairs, "Standard_Id"), GetParameterIntValue(aoParameterPairs, "Division_Id"), GetParameterIntValue(aoParameterPairs, "Test_Id"));
                        string sNewPath = sPath.Replace(".rpt", string.Empty) + (iSubjectCount > 0 ? iSubjectCount.ToString() : string.Empty) + (bIsStd9Or10 ? "_1.rpt" : ".rpt");
                        if (File.Exists(HostingEnvironment.ApplicationPhysicalPath + sNewPath))
                            sPath = sNewPath;
                    }
                    break;

                case BasicRPTBasedReports.TestwiseSubjectMarks:
                    if (aiSchoolId == Constants.SchoolId.SVNP.ToInt() && bIsStd9Or10)
                        sPath = ReplaceReportFileName(sPath, "TestwiseSubjectMarksSVNP9.rpt");
                    break;

                case BasicRPTBasedReports.AnnualConsolidatedUnitTestSVNP:
                    // TermName carries the text selected in the 3rd parameter of the report screen.
                    if (aiSchoolId == Constants.SchoolId.SVNP.ToInt() && asTermName == "Unit Test")
                        sPath = ReplaceReportFileName(sPath, "AnnualConsolidationReportSVNP_UnitTest.rpt");
                    break;

                case BasicRPTBasedReports.StudentFinalResultForPPSN:
                    if (aiAcademicYearId >= 10)
                        sPath = ReplaceReportFileName(sPath, "StudentWiseFinalProgressReportCBSEForPPSN2023.rpt");
                    break;

                case BasicRPTBasedReports.StudentObservationReport:
                    // The web page changes the file in 4 sequential blocks (SNS only); the final result is applied here.
                    if (aiSchoolId == Constants.SchoolId.SNS.ToInt())
                    {
                        if (aiAcademicYearId >= 10)
                            sPath = ReplaceReportFileName(sPath, "StudentwiseTermProgressReportSNS_1rdTO5th2024.rpt");
                        else if (aiAcademicYearId >= 8)
                            sPath = ReplaceReportFileName(sPath, "StudentwiseProgressReportSNS_3rdTO5th2024.rpt");
                        else if (asStandardName == "5")
                            sPath = ReplaceReportFileName(sPath, "StudentwiseProgressReportSNS_5th2023.rpt");
                        else
                            sPath = ReplaceReportFileName(sPath, "StudentwiseProgressReportSNS_3rdTO5th2023.rpt");
                    }
                    break;

                case BasicRPTBasedReports.StudentFinalProgressReportMNS:
                    if (aiAcademicYearId >= 8 && aiSchoolId == Constants.SchoolId.MNS.ToInt() && asTermName == "Term-II")
                    {
                        if (asStandardName == "Play Group" || asStandardName == "Nursery" || asStandardName == "Junior KG" || asStandardName == "Senior KG")
                            sPath = ReplaceReportFileName(sPath, "StudentwiseProgressReportMNS_PP2024.rpt");
                        else
                            sPath = ReplaceReportFileName(sPath, "StudentwiseProgressReportMNS2024.rpt");
                    }
                    break;

                case BasicRPTBasedReports.StudentFinalResultPPSHOld:
                    if (aiSchoolId == Constants.SchoolId.DPIS.ToInt())
                    {
                        if (aiAcademicYearId >= 6)
                            sPath = ReplaceReportFileName(sPath, "StudentWiseFinalProgressReportForDPIS2025.rpt");
                        else if (aiAcademicYearId >= 5)
                            sPath = ReplaceReportFileName(sPath, "StudentWiseFinalProgressReportForDPIS2024.rpt");
                    }
                    else if (aiSchoolId == Constants.SchoolId.MVPS.ToInt() && aiAcademicYearId >= 8 && (asStandardName == "5" || asStandardName == "8"))
                        sPath = ReplaceReportFileName(sPath, "StudentWiseProgressReportMVPS_Final5and8.rpt");
                    break;

                case BasicRPTBasedReports.ExamResultSNS:
                    if (aiSchoolId == Constants.SchoolId.SNS.ToInt())
                    {
                        if (bIsStd11Or12)
                            sPath = ReplaceReportFileName(sPath, "Exam Result SNS.rpt");
                        else if (asStandardName.Contains("9") || asStandardName.Contains("10"))
                            sPath = ReplaceReportFileName(sPath, "ExamResult9thStd.rpt");
                    }
                    break;

                case BasicRPTBasedReports.ClasswiseExamPerformance:
                    if (aoExportFormatType == ExportFormatType.PortableDocFormat)
                        sPath = ReplaceReportFileName(sPath, "ClasswiseTestPerformanceGraph.rpt");
                    break;

                case BasicRPTBasedReports.AnnualConsolidatedSNS:
                    if (bIsStd11Or12)
                        sPath = ReplaceReportFileName(sPath, "AnnualConsolidationReportSNS11To12.rpt");
                    break;

                case BasicRPTBasedReports.ExamwiseMarkDetails:
                    if (!PrimaryStandardNames.Contains(asStandardName))
                        sPath = ReplaceReportFileName(sPath, "ExamwiseMarkDetails_6To12.rpt");
                    break;
            }

            // Same report id as DatasetBasedReports.ExamResult.
            if (aeReport.ToInt() == (int)DatasetBasedReports.ExamResult)
                sPath = GetSwitchedExamResultFilePath(sPath, aiAcademicYearId);

            return sPath;
        }

        private static string GetSwitchedExamResultFilePath(string asReportFilePath, int aiAcademicYearId)
        {
            string sReportName = Path.GetFileName(asReportFilePath).Trim();

            if (aiAcademicYearId >= I_PPS_2020_21 && aiAcademicYearId < I_PPS_2022_23)
            {
                if (sReportName == "StudentwiseProgressReport.rpt")
                    return ReplaceReportFileName(asReportFilePath, "StudentwiseProgressReport51.rpt");
                if (sReportName == "StudentTerm1ProgressReport.rpt")
                    return ReplaceReportFileName(asReportFilePath, "StudentTerm1ProgressReport51.rpt");
            }
            else if (aiAcademicYearId >= I_PPS_2022_23 && sReportName == "StudentwiseProgressReport.rpt")
                return ReplaceReportFileName(asReportFilePath, "StudentwiseProgressReportPP53.rpt");

            return asReportFilePath;
        }

        private static readonly HashSet<BasicRPTBasedReports> ReportsWithoutSchoolInfo = new HashSet<BasicRPTBasedReports>
        {
            BasicRPTBasedReports.StandardwiseSubjects,
            BasicRPTBasedReports.LeavingCertificate,
            BasicRPTBasedReports.StudentPhoto,
            BasicRPTBasedReports.StaffLeaveBalance,
            BasicRPTBasedReports.NetSalaryDetails,
            BasicRPTBasedReports.FormNo16,
            BasicRPTBasedReports.BankLetter,
            BasicRPTBasedReports.NewAdmissionandLeftStudentCount,
            BasicRPTBasedReports.DatewiseStudentAttendanceCountDetails,
            BasicRPTBasedReports.ClasswiseWorkingHours,
            BasicRPTBasedReports.CategorywiseMaterialStockdetails,
            BasicRPTBasedReports.CharacterCertificate,
            BasicRPTBasedReports.EmployeeInformation,
            BasicRPTBasedReports.UserScreenAccess,
            BasicRPTBasedReports.StudentAddressDetails,
            BasicRPTBasedReports.NominalRollCallDetails,
            BasicRPTBasedReports.StudentTransferDetails,
            BasicRPTBasedReports.GratuityDetails,
            BasicRPTBasedReports.PayScaleStatement,
            BasicRPTBasedReports.CategorywiseItemBarcode,
            BasicRPTBasedReports.EmployeeAllDetails,
            BasicRPTBasedReports.GSTInvoiceDetails,
            BasicRPTBasedReports.CautionMoneyPaymentDetails,
            BasicRPTBasedReports.MaterialIssueDetailsbyUser,
            BasicRPTBasedReports.AdmissionCancellationForm,
            BasicRPTBasedReports.UserAttendanceinBus,
            BasicRPTBasedReports.AnnualIncrementLetter,
            BasicRPTBasedReports.FuelandMaintenanceExpenses,
            BasicRPTBasedReports.StudentIdentityCardNew,
            BasicRPTBasedReports.UsersIdentityCardsNew,
            BasicRPTBasedReports.SalarySheet,
            BasicRPTBasedReports.ClassWiseAttendanceAverage,
            BasicRPTBasedReports.ExportAdmissionDetails,
            BasicRPTBasedReports.ExportStudentList,
            BasicRPTBasedReports.StudentStreamDetails,
            BasicRPTBasedReports.StudentDocumentSubmitStatusDetails,
            BasicRPTBasedReports.EmploymentConfirmationLetter,
            BasicRPTBasedReports.EmploymentConfirmationLetterInDetails,
            BasicRPTBasedReports.PrePrimaryProgressReport,
            BasicRPTBasedReports.FinalProgressCard9thStandard,
            BasicRPTBasedReports.FinalProgressCard1112thStandard,
            BasicRPTBasedReports.HalfYearlyReport,
            BasicRPTBasedReports.FinalProgressCardFor6to8Standard,
            BasicRPTBasedReports.TermProgressCardPrimary,
            BasicRPTBasedReports.FinalProgressCardFor9thStandard,
            BasicRPTBasedReports.DatewiseStaffBirthDayList,
            BasicRPTBasedReports.ExternalStudentsFeeCollection,
            BasicRPTBasedReports.InternalFeeReceiptDetails,
            BasicRPTBasedReports.NextYearPaidFees,
            BasicRPTBasedReports.StudentExcessFeeDetails,
            // Reports for which SchoolReportUI.aspx.cs (AddReportParameters) does not pass SchoolName / AcademicYear / Organisation Name
            BasicRPTBasedReports.StaffLeaveDetailsExport,
            BasicRPTBasedReports.StudentFeeLedger,
            BasicRPTBasedReports.StudentFinalResultForPPSN,
            BasicRPTBasedReports.StudentFinalResultFor11,
            BasicRPTBasedReports.StudentExamResultPPSN,
            BasicRPTBasedReports.UserRolewiseIdentityCards,
            BasicRPTBasedReports.EmployeeDetails,
            BasicRPTBasedReports.ITReconciliation,
            BasicRPTBasedReports.EarningsDeductions,
            BasicRPTBasedReports.CautionMoneyDetails,
            BasicRPTBasedReports.SalaryLedger,
            BasicRPTBasedReports.FormNo27A,
            BasicRPTBasedReports.PerformanceEvaluation,
            BasicRPTBasedReports.SurveyAnalysis,
            BasicRPTBasedReports.PrePrimaryReport,
            BasicRPTBasedReports.StudentFeeReport,
            BasicRPTBasedReports.FinalReportPKJC,
            BasicRPTBasedReports.FinalReportJOS,
            BasicRPTBasedReports.FeeReceiptDetails,
            BasicRPTBasedReports.AssemblyReport,
            BasicRPTBasedReports.DatewiseFeeCollection,
            BasicRPTBasedReports.AreawisePendingFeeDetails,
            BasicRPTBasedReports.StudentPendingFeeDetails,
            BasicRPTBasedReports.StaffAttendance,
            BasicRPTBasedReports.PrePrimaryReportJOS,
            BasicRPTBasedReports.StudentGeneralRegisterReport,
            BasicRPTBasedReports.TermToppers,
            BasicRPTBasedReports.StudentFinalResultSS,
            BasicRPTBasedReports.BonafideCertificatePPSH,
            BasicRPTBasedReports.StandardwiseTestDetails,
            BasicRPTBasedReports.StudentFinalResultPPSHOld,
            BasicRPTBasedReports.StaffKidFee,
            BasicRPTBasedReports.TransferCertificate,
            BasicRPTBasedReports.ClassCatalog,
            BasicRPTBasedReports.TeacherUdiseDetails,
            BasicRPTBasedReports.UdiseDetails,
            BasicRPTBasedReports.MarkEntryStatus,
            BasicRPTBasedReports.MarkEntryFormReport,
            BasicRPTBasedReports.TestwiseSubjectMarks,
            BasicRPTBasedReports.StudentHealthDetails,
            BasicRPTBasedReports.StudentExamResultMVPS9,
            BasicRPTBasedReports.StopwiseStudentPendingFee,
            BasicRPTBasedReports.StudentFinalProgressReportPEMS,
            BasicRPTBasedReports.ExamConfigDetails,
            BasicRPTBasedReports.UserLoginDetails,
            BasicRPTBasedReports.StudentRefundFeeDetails,
            BasicRPTBasedReports.StudentCountLearningOutcome,
            BasicRPTBasedReports.StudentProgressReportCBSE,
            BasicRPTBasedReports.HousewiseStudentDetails,
            BasicRPTBasedReports.MonthlyFeeCollectionDetails,
            BasicRPTBasedReports.ExportFeeDetails,
            BasicRPTBasedReports.CoscholasticSubjectMarkDetails,
            BasicRPTBasedReports.ExamResultSTSS10Std,
            BasicRPTBasedReports.PeriodicTestMarkDetails,
            BasicRPTBasedReports.StudentsFeeDetailsReport,
            BasicRPTBasedReports.ExamwiseReportCard,
            BasicRPTBasedReports.LastAcademicYearFeeDetails,
            BasicRPTBasedReports.StudentSAOneReport1stTo4th,
            BasicRPTBasedReports.StudentSAOneReport5thTo8th,
            BasicRPTBasedReports.StudentObservationReport,
            BasicRPTBasedReports.StudentNewAdmissionDetailsExport,
            BasicRPTBasedReports.StudentAllAcademicsPendingFee,
            BasicRPTBasedReports.LeavingCertificate10thNPS,
            BasicRPTBasedReports.StudentTerm1ProgressReportPPSN,
            BasicRPTBasedReports.TransportNotifications,
            BasicRPTBasedReports.CautionMoneyAdjustmentAmount,
            BasicRPTBasedReports.InauguralCertificate,
            BasicRPTBasedReports.PendingFeeStatementForAllAcademicsPPSN,
            BasicRPTBasedReports.ParentOccupationDetails,
            BasicRPTBasedReports.StudentFinalProgressReportMNS,
            BasicRPTBasedReports.StudentBonafideCertificateVPMCPS,
            BasicRPTBasedReports.StudentFeeConsolidatedDetails,
            BasicRPTBasedReports.FeeReconciliationReportPPSH,
            BasicRPTBasedReports.ExportFeeDetailsSNS,
            BasicRPTBasedReports.ExamwiseMarkDetails,
            BasicRPTBasedReports.ExportStudentMonthlyStatus,
            BasicRPTBasedReports.ExportStudentsReceiptsDetails,
            BasicRPTBasedReports.CAReconsolidationDetails,
            BasicRPTBasedReports.StudentPendingFeeReminder,
            BasicRPTBasedReports.ProvidentFundOfSalaryDifference
        };

        private void AddDefaultParameters(int aiSchoolId, int aiAcademicYearId, List<ParameterPair> aoParameterPairs, int aiReportId, int aiLoginUserId, int aiExportFormatType)
        {
            BasicRPTBasedReports aeReport = (BasicRPTBasedReports)aiReportId;

            if (!ReportsWithoutSchoolInfo.Contains(aeReport))
                AddSchoolInfoParameters(aiSchoolId, aiAcademicYearId, aoParameterPairs);

            ApplyReportSpecificParameters(aoParameterPairs, aeReport, aiLoginUserId, aiExportFormatType, aiSchoolId, aiAcademicYearId);
            AddFullAccessParameter(aoParameterPairs, aeReport, aiLoginUserId);
            RemoveIgnoredDefaultParameters(aoParameterPairs, aeReport, aiSchoolId);
            AdjustParameterNamesAndValues(aoParameterPairs, aeReport);
        }

        /// <summary>
        /// Renames parameters / changes parameter values the same way SchoolReportUI.aspx.cs
        /// (ApplyParametersToCrystalReport) does before they are applied to the report.
        /// </summary>
        private static void AdjustParameterNamesAndValues(List<ParameterPair> aoParameterPairs, BasicRPTBasedReports aeReport)
        {
            switch (aeReport)
            {
                case BasicRPTBasedReports.StaffAttendance:
                case BasicRPTBasedReports.StaffLeaveDetailsExport:
                    aoParameterPairs.ForEach(pp => pp.Name = "@" + pp.Name);
                    break;

                case BasicRPTBasedReports.StaffKidFee:
                case BasicRPTBasedReports.StudentTerm1ProgressReportPPSN:
                    aoParameterPairs.Where(pp => pp.Value != null && pp.Value.Trim() == "null").ToList().ForEach(pp => pp.Value = "0");
                    break;

                case BasicRPTBasedReports.PendingFeeDetails:
                    aoParameterPairs.Where(pp => pp.Name == "Amount" && string.IsNullOrEmpty(pp.Value)).ToList().ForEach(pp => pp.Value = "0");
                    break;

                case BasicRPTBasedReports.StudentAnnualAttendance:
                    aoParameterPairs.Where(pp => string.IsNullOrWhiteSpace(pp.Value)).ToList().ForEach(pp => pp.Value = "101");
                    break;

                case BasicRPTBasedReports.CAReconsolidationDetails:
                    aoParameterPairs.Where(pp => string.IsNullOrEmpty(pp.Value)).ToList().ForEach(pp => pp.Value = "null");
                    break;
            }
        }

        private static string GetParameterValue(List<ParameterPair> aoParameterPairs, string asName)
        {
            ParameterPair oPair = aoParameterPairs.FirstOrDefault(pp => pp.Name == asName);
            return oPair == null || oPair.Value == null ? string.Empty : oPair.Value.Trim();
        }

        private static int GetParameterIntValue(List<ParameterPair> aoParameterPairs, string asName)
        {
            int iValue;
            return int.TryParse(GetParameterValue(aoParameterPairs, asName), out iValue) ? iValue : 0;
        }

        private static bool ContainsParameter(List<ParameterPair> aoParameterPairs, string asName)
        {
            return aoParameterPairs.Any(pp => pp.Name == asName);
        }

        /// <summary>
        /// HasFullAccess is 1 when the login user has full access to the FormNo16 report, otherwise 0.
        /// </summary>
        private static void AddFullAccessParameter(List<ParameterPair> aoParameterPairs, BasicRPTBasedReports aeReport, int aiLoginUserId)
        {
            if (aeReport != BasicRPTBasedReports.FormNo16)
                return;

            DataSet oDsScreenId = new SchoolWiseSupervisorMasterBL().GetScreenAccessDetails(aiLoginUserId, aiLoginUserId, false);

            bool bHasFullAccess = oDsScreenId.Tables[2].AsEnumerable()
                .Any(row => row.Field<int>("Report_id") == aeReport.ToInt() && row.Field<bool>("HasFullAccess"));

            SetParameter(aoParameterPairs, "HasFullAccess", bHasFullAccess ? "1" : "0");
        }

        private static void AddSchoolInfoParameters(int aiSchoolId, int aiAcademicYearId, List<ParameterPair> aoParameterPairs)
        {
            DataTable oDTSchoolInfo = new SchoolWiseAcademicYearMasterBL().GetSchoolInfo(aiSchoolId, aiAcademicYearId);
            if (oDTSchoolInfo == null || oDTSchoolInfo.Rows.Count == 0)
                throw new InvalidReportParameterException("School information not found.");

            DataRow oSchoolInfo = oDTSchoolInfo.Rows[Constants.I_ZERO];

            SetParameter(aoParameterPairs, "SchoolName", oSchoolInfo["School_Name"].ToString());
            SetParameter(aoParameterPairs, "Organisation Name", oSchoolInfo["School_Orgn_Name"].ToString());
            SetParameter(aoParameterPairs, "AcademicYear", "Year " + oSchoolInfo["Year"].ToString());
        }

        private void ApplyReportSpecificParameters(List<ParameterPair> aoParameterPairs, BasicRPTBasedReports aeReport, int aiLoginUserId, int aiExportFormatType, int aiSchoolId, int aiAcademicYearId)
        {
            switch (aeReport)
            {
                case BasicRPTBasedReports.SalarySlip:
                case BasicRPTBasedReports.AnnualIncrementLetter:
                    SetParameter(aoParameterPairs, "LoginUserId", aiLoginUserId.ToString());
                    break;

                case BasicRPTBasedReports.Providentfund:
                    SetParameter(aoParameterPairs, "OriginalEarningDeductionId", "15");
                    break;

                case BasicRPTBasedReports.ProfessionalTax:
                    SetParameter(aoParameterPairs, "OriginalEarningDeductionId", "16");
                    break;

                case BasicRPTBasedReports.StaffLeaveBalance:
                    SetParameter(aoParameterPairs, "MonthId", "0");
                    SetParameter(aoParameterPairs, "DisplayHeader", "1");
                    break;

                case BasicRPTBasedReports.NetSalaryDetails:
                    SetParameter(aoParameterPairs, "Format", aiExportFormatType == ExportFormatType.Excel.ToInt() ? "2" : "1");
                    break;

                case BasicRPTBasedReports.FormNo16:
                    // HasFullAccess is added by AddFullAccessParameter.
                    SetParameter(aoParameterPairs, "IsFormNo16", "1");
                    break;

                case BasicRPTBasedReports.EnrollmentwiseAuthorityCard:
                    SetEnrollmentwiseCardParameters(aoParameterPairs, "null");
                    break;

                case BasicRPTBasedReports.EnrollmentwiseIdentityCard:
                    SetEnrollmentwiseCardParameters(aoParameterPairs, "0");
                    break;

                case BasicRPTBasedReports.ExportAdmissionDetails:
                case BasicRPTBasedReports.PrelimResultSheet:
                    SetParameter(aoParameterPairs, "Division_Id", "0");
                    break;

                case BasicRPTBasedReports.ExportStudentList:
                    SetParameter(aoParameterPairs, "iSchoolId", aiSchoolId.ToString());
                    SetParameter(aoParameterPairs, "iAcademicYrId", aiAcademicYearId.ToString());
                    break;

                case BasicRPTBasedReports.LCIssueRegister:
                    SetParameter(aoParameterPairs, "ReportId", "166");
                    SetParameter(aoParameterPairs, "AcademicYearId", "null");
                    break;

                case BasicRPTBasedReports.LogyearLCIssueRegister:
                    SetParameter(aoParameterPairs, "ReportId", "167");
                    SetParameter(aoParameterPairs, "Academic_Year_Id", aiAcademicYearId.ToString());
                    break;

                case BasicRPTBasedReports.BonafideIssueRegister:
                    SetParameter(aoParameterPairs, "Bonafide_Number", string.Empty);
                    break;

                case BasicRPTBasedReports.BonafideCertificate:
                    SetParameter(aoParameterPairs, "StudentFMLName", string.Empty);
                    break;

                case BasicRPTBasedReports.ParentIdentityCards:
                    SetParameter(aoParameterPairs, "Enrolment_Number", string.Empty);
                    break;

                case BasicRPTBasedReports.StudentIdentityCardNew:
                    SetParameter(aoParameterPairs, "Enrolment_Number", string.Empty);
                    SetParameter(aoParameterPairs, "UserIdList", string.Empty);
                    break;

                case BasicRPTBasedReports.StudentPhoto:
                    SetParameter(aoParameterPairs, "ShowOnlyReport", "0");
                    break;

                case BasicRPTBasedReports.EmploymentConfirmationLetter:
                case BasicRPTBasedReports.EmploymentConfirmationLetterInDetails:
                    SetParameter(aoParameterPairs, "ReportId", aeReport.ToInt().ToString());
                    break;

                case BasicRPTBasedReports.PrePrimaryProgressReport:
                    if (aiSchoolId == Constants.SchoolId.PPS.ToInt())
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                    break;

                case BasicRPTBasedReports.FinalProgressCard9thStandard:
                    SetParameter(aoParameterPairs, "Term_Id", "null");
                    SetParameter(aoParameterPairs, "Note", "null");
                    break;

                case BasicRPTBasedReports.HalfYearlyReport:
                    SetParameter(aoParameterPairs, "Term_Id", "1");
                    SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                    break;

                case BasicRPTBasedReports.FinalProgressCardFor6to8Standard:
                    SetParameter(aoParameterPairs, "IsFromStudnetLogin", "0");
                    break;

                case BasicRPTBasedReports.TermProgressCardPrimary:
                    SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                    break;

                case BasicRPTBasedReports.FinalProgressCardFor9thStandard:
                    SetParameter(aoParameterPairs, "IsFromStudentLogin", "0");
                    break;

                case BasicRPTBasedReports.DailyFeeCollection:
                    PrefixNonBasicParameterNames(aoParameterPairs);
                    SetParameter(aoParameterPairs, "@Academic_Year_Id", aiAcademicYearId.ToString());
                    break;

                case BasicRPTBasedReports.MonthlyFeeCollection:
                    PrefixNonBasicParameterNames(aoParameterPairs);
                    break;

                case BasicRPTBasedReports.PendingInternalFeesDetails:
                    SetParameter(aoParameterPairs, "FromDate", "null");
                    SetParameter(aoParameterPairs, "Type", "2");
                    break;

                case BasicRPTBasedReports.InternalFeeReceiptDetails:
                    SetParameter(aoParameterPairs, "ReceiptNumber", "0");
                    break;

                case BasicRPTBasedReports.StudentExcessFeeDetails:
                    SetParameter(aoParameterPairs, "academic_Year_Id", aiAcademicYearId.ToString());
                    break;

                case BasicRPTBasedReports.StaffLeaveDetailsExport:
                    PrefixNonBasicParameterNames(aoParameterPairs);
                    SetParameter(aoParameterPairs, "@Academic_Year_Id", aiAcademicYearId.ToString());
                    break;

                case BasicRPTBasedReports.UserLoginDetails:
                    SetParameter(aoParameterPairs, "Academic_Year_Id", aiAcademicYearId.ToString());
                    break;

                // ---- Parameters added by SchoolReportUI.aspx.cs (UpdateReportFilter / AddReportParameters) ----
                case BasicRPTBasedReports.TaskDetails:
                    SetParameter(aoParameterPairs, "OwnerUserId", aiLoginUserId.ToString());
                    break;

                case BasicRPTBasedReports.InternalFee:
                    SetParameter(aoParameterPairs, "Type", "1");
                    break;

                case BasicRPTBasedReports.CCEReport:
                case BasicRPTBasedReports.CCEReportGrade:
                    SetParameter(aoParameterPairs, "Subject_Id", "0");
                    break;

                case BasicRPTBasedReports.StandardwiseTestDetails:
                    SetParameter(aoParameterPairs, "IsAccessedFromScreen", "0");
                    break;

                case BasicRPTBasedReports.ExportStudentMonthlyStatus:
                    SetParameter(aoParameterPairs, "StudentId", "0");
                    break;

                case BasicRPTBasedReports.ExportStudentsReceiptsDetails:
                    SetParameter(aoParameterPairs, "ReceiptNo", "0");
                    break;

                case BasicRPTBasedReports.CAReconsolidationDetails:
                    SetParameter(aoParameterPairs, "FromDate", "null");
                    break;

                case BasicRPTBasedReports.MissingAttendanceReport:
                    SetParameter(aoParameterPairs, "UserId", "null");
                    break;

                case BasicRPTBasedReports.ProvidentFundOfSalaryDifference:
                    SetParameter(aoParameterPairs, "IsSubReport", "N");
                    SetParameter(aoParameterPairs, "ShowOnlyAmount", "0");
                    SetParameter(aoParameterPairs, "Academic_Year_Id", aiAcademicYearId.ToString());
                    break;

                case BasicRPTBasedReports.AnnualConsolidatedSNS:
                case BasicRPTBasedReports.AnnualConsolidatedSubTypeSNS:
                    SetParameter(aoParameterPairs, "Showgrade", "N");
                    break;

                case BasicRPTBasedReports.FinalReportJOS:
                    SetParameter(aoParameterPairs, "Term_Id", "null");
                    break;

                case BasicRPTBasedReports.FinalReportJPS:
                case BasicRPTBasedReports.FinalReportGSS:
                    SetParameter(aoParameterPairs, "Term_Id", "null");
                    SetParameter(aoParameterPairs, "Note", "null");
                    SetParameter(aoParameterPairs, "IsFinalResult", "1");
                    break;

                case BasicRPTBasedReports.BankChallanReport:
                    SetParameter(aoParameterPairs, "Academic_Year_Id", aiAcademicYearId.ToString());
                    break;

                case BasicRPTBasedReports.StudentGeneralRegisterReport:
                    SetParameter(aoParameterPairs, "From", string.Empty);
                    SetParameter(aoParameterPairs, "To", string.Empty);
                    break;

                case BasicRPTBasedReports.DailyLecturesPerTeacher:
                case BasicRPTBasedReports.FreeTeacherslistforaweek:
                    SetMptAndAssemblyParameters(aoParameterPairs);
                    break;

                case BasicRPTBasedReports.SchoolTimetable:
                    SetMptAndAssemblyParameters(aoParameterPairs);
                    SetParameter(aoParameterPairs, "StayBackName", string.Empty);
                    break;

                case BasicRPTBasedReports.TeacherwiseAssignedClassSubject:
                    SetParameter(aoParameterPairs, "Year", string.Empty);
                    break;

                case BasicRPTBasedReports.TestwiseSubjectToppers:
                    SetParameter(aoParameterPairs, "IsTestToppersRequired", "0");
                    break;

                case BasicRPTBasedReports.IncomeTaxReconciliationStatement:
                    SetParameter(aoParameterPairs, "TotalAmount", "0");
                    break;
                    
                case BasicRPTBasedReports.SubjectToppers:
                    SetParameter(aoParameterPairs, "IsTestToppersRequired", "1");
                 break;

                case BasicRPTBasedReports.StudentFinalResultSS:
                case BasicRPTBasedReports.StudentFinalProgressReportPEMS:
                case BasicRPTBasedReports.StudentFinalResultPPSHOld:
                case BasicRPTBasedReports.StudentExamResultPPSN:
                case BasicRPTBasedReports.StudentFinalResultForPPSN:
                case BasicRPTBasedReports.StudentFinalResultFor11:
                case BasicRPTBasedReports.ExamResultSS:
                case BasicRPTBasedReports.ExamResultSTSS9Std:
                case BasicRPTBasedReports.ExamResultSTSS10Std:
                case BasicRPTBasedReports.FeeReceiptDetails:
                case BasicRPTBasedReports.DatewiseFeeCollection:
                case BasicRPTBasedReports.StaffAttendance:
                case BasicRPTBasedReports.ResultSheet:
                case BasicRPTBasedReports.UserRolewiseBookIssuedUsers:
                case BasicRPTBasedReports.StudentObservationReport:
                case BasicRPTBasedReports.StudentTerm1ProgressReportPPSN:
                case BasicRPTBasedReports.AnnualConsolidatedUnitTestSVNP:
                    ApplySchoolwiseReportParameters(aoParameterPairs, aeReport, aiSchoolId, aiAcademicYearId);
                    break;
            }

            // Same report id as DatasetBasedReports.ExamResult.
            if (aeReport.ToInt() == (int)DatasetBasedReports.ExamResult)
                SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
        }

        private static void SetEnrollmentwiseCardParameters(List<ParameterPair> aoParameterPairs, string asIdValue)
        {
            SetParameter(aoParameterPairs, "Student_Id", asIdValue);
            SetParameter(aoParameterPairs, "Standard_Id", asIdValue);
            SetParameter(aoParameterPairs, "Division_Id", asIdValue);
            SetParameter(aoParameterPairs, "StudentsWithoutPhoto", "1");
        }

        private static void SetMptAndAssemblyParameters(List<ParameterPair> aoParameterPairs)
        {
            SetParameter(aoParameterPairs, "MPTName", string.Empty);
            SetParameter(aoParameterPairs, "MPTDay", string.Empty);
            SetParameter(aoParameterPairs, "MPTLectureNo", "0");
            SetParameter(aoParameterPairs, "AssemblyName", string.Empty);
            SetParameter(aoParameterPairs, "AssemblyDay", string.Empty);
            SetParameter(aoParameterPairs, "AssemblyLectureNo", "0");
        }

        /// <summary>
        /// Adds "@" in front of every parameter name except the basic (school info) parameters.
        /// </summary>
        private void PrefixNonBasicParameterNames(List<ParameterPair> aoParameterPairs)
        {
            aoParameterPairs.Where(pp => !mlstBasicParams.Contains(pp.Name)).ToList().ForEach(pp => pp.Name = "@" + pp.Name);
        }

        /// <summary>
        /// Parameters which depend on school / academic year. The order of the conditions is kept same as the
        /// if-else chain of UpdateReportFilter in SchoolReportUI.aspx.cs (first match wins).
        /// </summary>
        private static void ApplySchoolwiseReportParameters(List<ParameterPair> aoParameterPairs, BasicRPTBasedReports aeReport, int aiSchoolId, int aiAcademicYearId)
        {
            switch (aeReport)
            {
                case BasicRPTBasedReports.StudentFinalResultSS:
                    if (aiSchoolId == Constants.SchoolId.STSS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                        SetParameter(aoParameterPairs, "IsFinalResult", "1");
                    }
                    else if (aiSchoolId == Constants.SchoolId.PEMS.ToInt())
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                    else if (aiAcademicYearId < 7 && aiSchoolId != Constants.SchoolId.PKIS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        SetParameter(aoParameterPairs, "IsFinalResult", "1");
                    }
                    else if (aiAcademicYearId >= 7)
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                    else if (aiSchoolId == Constants.SchoolId.PKIS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "2");
                        SetParameter(aoParameterPairs, "IsFinalResult", "1");
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                    }
                    break;

                case BasicRPTBasedReports.StudentFinalProgressReportPEMS:
                    if (aiSchoolId == Constants.SchoolId.PEMS.ToInt())
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                    else if (aiSchoolId == Constants.SchoolId.BMFS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        SetParameter(aoParameterPairs, "Note", "null");
                    }
                    break;

                case BasicRPTBasedReports.StudentFinalResultPPSHOld:
                    // SVNP is matched by the first condition in the web page also (its own condition is never reached).
                    if (aiSchoolId != Constants.SchoolId.SVP.ToInt() && aiSchoolId != Constants.SchoolId.MVPS.ToInt()
                        && aiSchoolId != Constants.SchoolId.BMFS.ToInt() && aiSchoolId != Constants.SchoolId.PIONEER.ToInt()
                        && aiSchoolId != Constants.SchoolId.PPSH.ToInt() && aiSchoolId != Constants.SchoolId.DPIS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        SetParameter(aoParameterPairs, "Note", "null");
                        SetParameter(aoParameterPairs, "IsFinalResult", "1");
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "0");
                    }
                    else if (aiSchoolId == Constants.SchoolId.SVP.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                        SetParameter(aoParameterPairs, "Note", "null");
                    }
                    else if (aiSchoolId == Constants.SchoolId.MVPS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        SetParameter(aoParameterPairs, "Note", "null");
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "0");
                    }
                    else if (aiSchoolId == Constants.SchoolId.PIONEER.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        if (aiAcademicYearId > 2)
                            SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                        SetParameter(aoParameterPairs, "Note", "null");
                    }
                    else if (aiSchoolId == Constants.SchoolId.DPIS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        SetParameter(aoParameterPairs, "Note", "null");
                    }
                    break;

                case BasicRPTBasedReports.StudentExamResultPPSN:
                    if (aiSchoolId == Constants.SchoolId.SVP.ToInt())
                    {
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                        SetParameter(aoParameterPairs, "Note", "null");
                    }
                    else if (aiSchoolId == Constants.SchoolId.PPSN.ToInt())
                        SetParameter(aoParameterPairs, "Note", "null");
                    else if (aiSchoolId == Constants.SchoolId.PKIS.ToInt())
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "0");
                    else if (aiSchoolId == Constants.SchoolId.MVPS.ToInt())
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                    break;

                case BasicRPTBasedReports.StudentFinalResultForPPSN:
                    if (aiSchoolId == Constants.SchoolId.PPSN.ToInt() || aiSchoolId == Constants.SchoolId.NPS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        SetParameter(aoParameterPairs, "Note", "null");
                    }
                    break;

                case BasicRPTBasedReports.StudentFinalResultFor11:
                    SetParameter(aoParameterPairs, "Term_Id", "null");
                    SetParameter(aoParameterPairs, "IsTopperReport", "0");
                    SetParameter(aoParameterPairs, "Note", string.Empty);
                    break;

                case BasicRPTBasedReports.ExamResultSS:
                    SetParameter(aoParameterPairs, "IsFinalResult", "0");
                    if (aiSchoolId == Constants.SchoolId.STSS.ToInt() || aiSchoolId == Constants.SchoolId.PPSH.ToInt())
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                    break;

                case BasicRPTBasedReports.ExamResultSTSS9Std:
                    if (aiSchoolId == Constants.SchoolId.STSS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "IsFinalResult", "0");
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                    }
                    break;

                case BasicRPTBasedReports.ExamResultSTSS10Std:
                    if (aiSchoolId == Constants.SchoolId.STSS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "IsFinalResult", "0");
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        SetParameter(aoParameterPairs, "Note", string.Empty);
                        SetParameter(aoParameterPairs, "IsFromReportScreen", "1");
                    }
                    else if (aiSchoolId == Constants.SchoolId.PPSN.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "null");
                        SetParameter(aoParameterPairs, "Note", string.Empty);
                    }
                    break;

                case BasicRPTBasedReports.FeeReceiptDetails:
                    if (aiSchoolId == Constants.SchoolId.GSS.ToInt())
                        SetParameter(aoParameterPairs, "FeeTypeId", "0");
                    else if (aiSchoolId == Constants.SchoolId.SNS.ToInt())
                        SetParameter(aoParameterPairs, "ToDate", "1-Jan-1900");
                    break;

                case BasicRPTBasedReports.DatewiseFeeCollection:
                    if (aiSchoolId == Constants.SchoolId.VPMCPS.ToInt())
                        SetParameter(aoParameterPairs, "IncludeConcession", "0");
                    break;

                case BasicRPTBasedReports.StaffAttendance:
                    if (aiSchoolId != Constants.SchoolId.SNS.ToInt())
                        SetParameter(aoParameterPairs, "IncludeCHB", "0");
                    break;

                case BasicRPTBasedReports.ResultSheet:
                    if (aiSchoolId == Constants.SchoolId.SPS.ToInt() || aiSchoolId == Constants.SchoolId.SVP.ToInt())
                        SetParameter(aoParameterPairs, "IsBlankReport", "0");
                    break;

                case BasicRPTBasedReports.UserRolewiseBookIssuedUsers:
                    if (aiSchoolId != Constants.SchoolId.SNS.ToInt())
                        SetParameter(aoParameterPairs, "AccessionNoPrefix", "1");
                    break;

                case BasicRPTBasedReports.StudentObservationReport:
                    if (aiSchoolId == Constants.SchoolId.PPSH.ToInt())
                        SetParameter(aoParameterPairs, "IsFromStudentLogin", "0");
                    else if (aiAcademicYearId < 10)
                        SetParameter(aoParameterPairs, "IsOpenFromReportScreen", "1");
                    break;

                case BasicRPTBasedReports.StudentTerm1ProgressReportPPSN:
                    if (aiSchoolId == Constants.SchoolId.PPSN.ToInt() || aiSchoolId == Constants.SchoolId.SNS.ToInt())
                    {
                        SetParameter(aoParameterPairs, "Term_Id", "1");
                        SetParameter(aoParameterPairs, "Note", "null");
                    }
                    break;

                case BasicRPTBasedReports.AnnualConsolidatedUnitTestSVNP:
                    if (aiSchoolId == Constants.SchoolId.SVNP.ToInt())
                        SetParameter(aoParameterPairs, "Showgrade", "N");
                    break;
            }
        }

        private static void RemoveIgnoredDefaultParameters(List<ParameterPair> aoParameterPairs, BasicRPTBasedReports aeReport, int aiSchoolId)
        {
            const string S_SCHOOL_ID = "School_Id";
            const string S_ACADEMIC_YEAR_ID = "Academic_Year_Id";

            switch (aeReport)
            {
                // Reports without School_Id / Academic_Year_Id filter
                case BasicRPTBasedReports.CategorywiseStockDetails:
                case BasicRPTBasedReports.ExportStudentList:
                case BasicRPTBasedReports.StaffBirthday:
                    RemoveParameters(aoParameterPairs, S_SCHOOL_ID, S_ACADEMIC_YEAR_ID);
                    break;

                // Reports filtered on School_Id only (SchoolReportUI.aspx.cs - GetSchoolAcdYearFilter)
                case BasicRPTBasedReports.BonafideIssueRegister:
                case BasicRPTBasedReports.CautionMoneyPaymentDetails:
                case BasicRPTBasedReports.TransferCertificate:
                case BasicRPTBasedReports.TeacherUdiseDetails:
                case BasicRPTBasedReports.UdiseDetails:
                    RemoveParameters(aoParameterPairs, S_ACADEMIC_YEAR_ID);
                    break;

                case BasicRPTBasedReports.LeavingCertificate10thNPS:
                    if (aiSchoolId != Constants.SchoolId.LFS.ToInt())
                        RemoveParameters(aoParameterPairs, S_ACADEMIC_YEAR_ID);
                    break;

                case BasicRPTBasedReports.ClasswiseStudentBankStatement:
                    RemoveParameters(aoParameterPairs, "Standard_Id");
                    break;

                case BasicRPTBasedReports.TestwiseSubjectToppers:
                     aoParameterPairs.RemoveAll(pp => pp.Name == "Type");
                 	 aoParameterPairs.RemoveAll(pp => pp.Name == "TestTopper");
                    break;
                case BasicRPTBasedReports.IncomeTaxReconciliationStatement:
                    RemoveParameters(aoParameterPairs, "Standard_Id");
                    RemoveParameters(aoParameterPairs, "StdDivId");
                    break;
                case BasicRPTBasedReports.SubjectToppers:
                    aoParameterPairs.RemoveAll(pp => pp.Name == "Type");
                 aoParameterPairs.RemoveAll(pp => pp.Name == "TestTopper");
                 break;
                case BasicRPTBasedReports.PerformanceEvaluation:
                aoParameterPairs.RemoveAll(pp => pp.Name == S_ACADEMIC_YEAR_ID);
                 break;
            }
        }

        private static void RemoveParameters(List<ParameterPair> aoParameterPairs, params string[] asNames)
        {
            aoParameterPairs.RemoveAll(pp => asNames.Contains(pp.Name));
        }

        /// <summary>
        /// Adds the parameter, or replaces its value when the parameter is already present.
        /// </summary>
        private static void SetParameter(List<ParameterPair> aoParameterPairs, string asName, string asValue)
        {
            ParameterPair oExistingPair = aoParameterPairs.FirstOrDefault(pp => pp.Name == asName);
            if (oExistingPair != null)
                oExistingPair.Value = asValue;
            else
                aoParameterPairs.Add(new ParameterPair { Name = asName, Value = asValue });
        }

        public enum BasicRPTBasedReports
        {
            SalarySlip = 74,
            Providentfund = 75,
            ProfessionalTax = 76,
            CategorywiseStockDetails = 155,
            BonafideIssueRegister = 168,
            StandardwiseSubjects = 4,
            LeavingCertificate = 32,
            StudentPhoto = 96,
            StaffLeaveBalance = 106,
            NetSalaryDetails = 124,
            FormNo16 = 126,
            BankLetter = 131,
            NewAdmissionandLeftStudentCount = 140,
            DatewiseStudentAttendanceCountDetails = 142,
            ClasswiseWorkingHours = 184,
            CategorywiseMaterialStockdetails = 188,
            CharacterCertificate = 195,
            EmployeeInformation = 202,
            UserScreenAccess = 208,
            StudentAddressDetails = 213,
            NominalRollCallDetails = 215,
            StudentTransferDetails = 231,
            GratuityDetails = 234,
            PayScaleStatement = 241,
            CategorywiseItemBarcode = 256,
            EmployeeAllDetails = 261,
            GSTInvoiceDetails = 271,
            CautionMoneyPaymentDetails = 275,
            MaterialIssueDetailsbyUser = 278,
            AdmissionCancellationForm = 283,
            UserAttendanceinBus = 284,
            AnnualIncrementLetter = 286,
            FuelandMaintenanceExpenses = 326,
            StudentIdentityCardNew = 328,
            UsersIdentityCardsNew = 329,
            SalarySheet = 116,
            ClassWiseAttendanceAverage = 272,
            EnrollmentwiseAuthorityCard = 152,
            EnrollmentwiseIdentityCard = 148,
            ExportAdmissionDetails = 260,
            ExportStudentList = 149,
            LCIssueRegister = 166,
            BonafideCertificate = 83,
            ParentIdentityCards = 218,
            LogyearLCIssueRegister = 167,
            StudentStreamDetails = 270,
            StudentDocumentSubmitStatusDetails = 244,
            ClasswiseExamConfiguration = 12,
            ClasswiseSubjects = 3,
            EmploymentConfirmationLetter = 291,
            EmploymentConfirmationLetterInDetails = 292,
            PrePrimaryProgressReport = 103,
            ClassTimeTable = 30,
            AnnualConsolidated = 63,
            FinalProgressCard9thStandard = 205,
            FinalProgressCard1112thStandard = 310,
            HalfYearlyReport = 324,
            FinalProgressCardFor6to8Standard = 194,
            TermProgressCardPrimary = 315,
            FinalProgressCardFor9thStandard = 158,
            DatewisePostDatedCheque = 62,
            StudentExcessFeeDetails = 197,
            DatewiseStaffBirthDayList = 249,
            ClasswiseStudentBankStatement = 54,
            DailyFeeCollection = 22,
            MonthlyFeeCollection = 21,
            PendingInternalFeesDetails = 151,
            ExternalStudentsFeeCollection = 236,
            InternalFeeReceiptDetails = 196,
            NextYearPaidFees = 209,

            // Report ids below are taken from SchoolReportUI.aspx.cs (UpdateReportFilter, AddReportParameters,
            // GetSchoolAcdYearFilter, DisplayReport) and need additional parameter / RPT file handling.
            StaffLeaveDetailsExport = 269,
            StudentFeeLedger = 89,
            StudentFinalResultForPPSN = 172,
            StudentFinalResultFor11 = 207,
            StudentExamResultPPSN = 171,
            UserRolewiseIdentityCards = 97,
            EmployeeDetails = 86,
            ITReconciliation = 55,
            EarningsDeductions = 92,
            CautionMoneyDetails = 127,
            SalaryLedger = 84,
            FormNo27A = 130,
            PerformanceEvaluation = 145,
            SurveyAnalysis = 147,
            PrePrimaryReport = 153,
            StudentFeeReport = 157,
            FinalReportPKJC = 163,
            FinalReportJOS = 159,
            FeeReceiptDetails = 178,
            AssemblyReport = 185,
            DatewiseFeeCollection = 179,
            AreawisePendingFeeDetails = 180,
            StudentPendingFeeDetails = 181,
            StaffAttendance = 182,
            PrePrimaryReportJOS = 192,
            StudentGeneralRegisterReport = 199,
            TermToppers = 200,
            StudentFinalResultSS = 115,
            BonafideCertificatePPSH = 125,
            StandardwiseTestDetails = 204,
            StudentFinalResultPPSHOld = 191,
            StaffKidFee = 214,
            TransferCertificate = 216,
            ClassCatalog = 217,
            TeacherUdiseDetails = 219,
            UdiseDetails = 220,
            MarkEntryStatus = 221,
            MarkEntryFormReport = 222,
            TestwiseSubjectMarks = 223,
            StudentHealthDetails = 225,
            StudentExamResultMVPS9 = 226,
            StopwiseStudentPendingFee = 228,
            StudentFinalProgressReportPEMS = 229,
            ExamConfigDetails = 230,
            UserLoginDetails = 232,
            StudentRefundFeeDetails = 239,
            StudentCountLearningOutcome = 240,
            StudentProgressReportCBSE = 242,
            HousewiseStudentDetails = 243,
            MonthlyFeeCollectionDetails = 245,
            ExportFeeDetails = 247,
            CoscholasticSubjectMarkDetails = 248,
            ExamResultSTSS10Std = 206,
            PeriodicTestMarkDetails = 250,
            StudentsFeeDetailsReport = 252,
            BankChallanReport = 170,
            ExamwiseReportCard = 251,
            LastAcademicYearFeeDetails = 253,
            StudentSAOneReport1stTo4th = 254,
            StudentSAOneReport5thTo8th = 255,
            StudentObservationReport = 257,
            StudentNewAdmissionDetailsExport = 258,
            StudentAllAcademicsPendingFee = 259,
            LeavingCertificate10thNPS = 265,
            StudentTerm1ProgressReportPPSN = 280,
            TransportNotifications = 285,
            CautionMoneyAdjustmentAmount = 287,
            InauguralCertificate = 288,
            PendingFeeStatementForAllAcademicsPPSN = 290,
            ParentOccupationDetails = 293,
            StudentFinalProgressReportMNS = 296,
            StudentBonafideCertificateVPMCPS = 297,
            StudentFeeConsolidatedDetails = 302,
            FeeReconciliationReportPPSH = 308,
            ExportFeeDetailsSNS = 311,
            ExamwiseMarkDetails = 313,
            ExportStudentMonthlyStatus = 316,
            ExportStudentsReceiptsDetails = 314,
            CAReconsolidationDetails = 318,
            StudentPendingFeeReminder = 320,
            ProvidentFundOfSalaryDifference = 139,
            TaskDetails = 102,
            InternalFee = 80,
            CCEReport = 135,
            CCEReportGrade = 238,
            PrelimResultSheet = 233,
            MissingAttendanceReport = 67,
            FinalReportJPS = 160,
            FinalReportGSS = 162,
            ExamResultSS = 111,
            ExamResultSTSS9Std = 203,
            UserRolewiseBookIssuedUsers = 109,
            ResultSheet = 136,
            AnnualConsolidatedUnitTestSVNP = 227,
            AnnualConsolidatedSNS = 189,
            AnnualConsolidatedSubTypeSNS = 306,
            StudentIdentityCards = 85,
            AdditionalFeeTypePaymentDetails = 133,
            NetbankingReport = 72,
            StandardwiseConcessionReport = 46,
            FeeReconciliationReport = 276,
            TransportReadingAllocation = 176,
            UserRolewiseTravellerDetails = 107,
            StopwiseTransportDetails = 105,
            ClasswiseExamPerformance = 305,
            StudentAnnualAttendance = 43,
            ExamResultSNS = 15,
            StaffBirthday = 141,
            PendingFeeDetails = 70,

            // Reports skipped from IsReportEmpty in SchoolReportUI.aspx.cs btnDisplayReport_Click
            // (ids not present in BasicRPTBasedReports / DatasetBasedReports earlier).
            MusterReport = 8,
            BonafideCertificateSS = 117,
            BonafideCertificateJOS = 193,
            BonafideCertificateTBS = 264,
            DynamicPendingFeeReport = 267,
            UserPayrollDetails = 294,
            UserPayrollSalaryDetails = 298,
            StudentFeeDetails = 300,
            TestConsolidatedReport = 303,
            TestTypeExamResult = 304,
            StudentYearwisePendingFeeCountDetails = 325,
            LeaveApprovalDetails = 332,
            FirstThreeToppers = 40,
            ClasswiseStudentsList = 1,
            DailyLecturesPerTeacher = 37,
            SchoolTimetable = 44,
            FreeTeacherslistforaweek = 48,
            TeacherwiseAssignedClassSubject = 10,
            TestwiseSubjectToppers = 323,
            CLassTeacherList = 34,
            ClasswiseSubjectTeacher=9,
            IncomeTaxReconciliationStatement=55,
            StandardwiseDetailFeeCollection=28,
            ClasswisePostDatedChequeDetails = 61,
            SubjectToppers=65,
            StandardwiseFeeCollection=19,
			StudentPayableDetails=59
        }

        private enum ReportCategory
        {
            /// <summary>Standard Crystal Report (parameter / record selection formula based).</summary>
            Standard,
            /// <summary>Crystal Report with DataSet (BL method provides data).</summary>
            DataSet
        }

        /// <summary>
        /// Thrown for invalid client input. The message is written by this service and is safe to return to the client.
        /// </summary>
        private class InvalidReportParameterException : Exception
        {
            public InvalidReportParameterException(string asMessage) : base(asMessage) { }
        }

        // Report ids below match the string report id constants used by
        // SchoolReportUI.aspx.cs (SetProgressReportDataSource) so the mobile
        // service resolves the same DataSet-based progress reports as the web app.
        public enum DatasetBasedReports
        {
            ExamResult = 82,                        // S_EXAM_RESULT
            StudentFinalResult = 88,                // S_STUD_FINAL_RESULT
            StudentFinalResultPPSN = 137,           // S_STUD_FINAL_RESULT_PPSN
            StudentFinalResultMCPS = 138,           // S_STUD_FINAL_RESULT_MCPS
            StudentTerm1Result = 99,                // S_STUD_TERM1_RESULT
            StudentTermwiseResult = 273,            // S_STUD_TERMWISE_RESULT
            StudentTerm2Result = 90,                // S_STUD_TERM2_RESULT
            ExamResultFBS = 120,                    // S_EXAM_RESULT_FBS
            StudentPreliminaryResult = 122,         // S_STUD_PRELIMINARY_RESULT
            ExamResultPPSN = 132,                   // S_EXAM_RESULT_PPSN
            PrelimReportPP = 281,                   // S_PRELIM_REPORT_PP
            StudentTerm1ProgressReport = 277,       // S_STUDENT_TERM1_PROGRESS_REPORT
            HolisticFinalProgressCard = 312,        // S_HOLISTIC_FINAL_PROGRESS_CARD
            PrePrimaryStudentTerm1 = 321,           // S_PREPRIMARY_STUDENT_TERM1
            HolisticReportFor1To3PPSH = 322,        // S_HOLISTIC_REPORT_FOR1TO3_PPSH
            HolisticProgressReport6to7SNS = 327,    // S_Holistic_Progress_Report_6to7_SNS
            HolisticReportFor6To8PPSH = 331,        // S_HOLISTIC_REPORT_FOR6TO8_PPSH
            HolisticReportForPrePrimaryPioneer = 333, // S_HOLISTIC_REPORT_FORPrePrimaryPioneer
        }

        #endregion -- PRIVATE METHOD(s) --
    }
}
