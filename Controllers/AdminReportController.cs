using GCC.Utility.Utility;
using GlobalCalendar.MVC.DAL;
using GlobalCalendar.MVC.DTO;
using GlobalCalendar.MVC.Models;
using GlobalCalendar.MVC.SessionManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OfficeOpenXml;
using System.Data;
using System.DirectoryServices.ActiveDirectory;

namespace GlobalCalendar.MVC.Controllers
{
    public class AdminReportController : Controller
    {
        private readonly CommonRepo _repo;
        public AdminReportController(CommonRepo repo)
        {
            _repo = repo;
        }


        public IActionResult GetPreviousPageDataForApprover()
        {
           
            var data = new { message = "This is a message from the server" };
            return Json(data);
        }

        public IActionResult GetPreviousPageDataForTaskOwner()
        {

            var data = new { message = "This is a message from the server" };
            return Json(data);
        }

        public IActionResult CompanyWise()
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            ViewData["DomainId"] = _userInfo.EmpCode;
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
            List<Month> months = new List<Month>
        {
            new Month(1, "January"),
            new Month(2, "February"),
            new Month(3, "March"),
            new Month(4, "April"),
            new Month(5, "May"),
            new Month(6, "June"),
            new Month(7, "July"),
            new Month(8, "August"),
            new Month(9, "September"),
            new Month(10, "October"),
            new Month(11, "November"),
            new Month(12, "December")
        };
            ViewBag.Months = new SelectList(months, "Id", "Name");
            var lstyear = _repo.GetListOfYear();
            var currentYear = DateTime.Now.Year;
            ViewBag.YearMaster = new SelectList(lstyear, "YEAR", "YEAR", currentYear);
            var lstdata = _repo.GetAllCompanyList();
            CompanyMaster obj = new CompanyMaster();
            obj.CompanyId = 687;
            obj.CompanyName = "All";
            lstdata.Add(obj);
            ViewBag.Company = new SelectList(lstdata, "CompanyId", "CompanyName");
            return View();
        }

        public IActionResult CreateReport(TempDto objdata)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
          
            if (_userInfo.EmpCode == "36804")
            {
                if (objdata.rept == 1)
                {
                    var lst = _repo.GetCompanyWiseReportForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                    return Json(new { reptname = "CompanyWiseRept", data = lst });
                }
                else if (objdata.rept == 2)
                {
                    var lstdata = _repo.GetOwnerWiseReportForDominID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                    return Json(new { reptname = "OwnerWiseRept", data = lstdata });
                }
                else if (objdata.rept == 3)
                {
                    var lstdata = _repo.GetApproveListForDominID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                    return Json(new { reptname = "ApproverWiseRept", data = lstdata });
                }
                else
                {
                    return Json(new { reptname = "", data = "" });
                }
            }else
            {
                if (objdata.rept == 1)
                {
                    var lst = _repo.GetCompanyWiseReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);
                    return Json(new { reptname = "CompanyWiseRept", data = lst });
                }
                else if (objdata.rept == 2)
                {
                    var lstdata = _repo.GetOwnerWiseReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);
                    return Json(new { reptname = "OwnerWiseRept", data = lstdata });
                }
                else if (objdata.rept == 3)
                {
                    var lstdata = _repo.GetApproveList(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);
                    return Json(new { reptname = "ApproverWiseRept", data = lstdata });
                }
                else
                {
                    return Json(new { reptname = "", data = "" });
                }
            }


        }

        public IActionResult ExportToExcel(TempDto objdata)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo.EmpCode == "36804")
            {
                DataTable dataTable;
                switch (objdata.rept)
                {
                    case 1:
                        var lst = _repo.GetCompanyWiseReportForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                        dataTable = CommonMethod.ConvertToDataTable(lst);

#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Companyname"].ColumnName = "Company code/Company name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTask"].ColumnName = "Total tasks";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskCompleted"].ColumnName = "Total task complete";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingNotdue"].ColumnName = "Total tasks pending not due";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingOverdue"].ColumnName = "Total tasks pending overdue";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    case 2:
                        var lstdata = _repo.GetOwnerWiseReportForDominID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                        dataTable = CommonMethod.ConvertToDataTable(lstdata);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["EmployeeName"].ColumnName = "Task owner name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["CompanyName"].ColumnName = "Company code/Company name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTask"].ColumnName = "Total tasks";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["IsApprove"].ColumnName = "Total task complete";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingNotDue"].ColumnName = "Total tasks pending not due";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingOverDue"].ColumnName = "Total tasks pending overdue";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    case 3:
                        var lstdatas = _repo.GetApproveListForDominID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                        dataTable = CommonMethod.ConvertToDataTable(lstdatas);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["EmployeeName"].ColumnName = "Task approver name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["CompanyName"].ColumnName = "Company code/Company name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTask"].ColumnName = "Total tasks";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["IsApprove"].ColumnName = "Total task complete";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingNotDue"].ColumnName = "Total tasks pending not due";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingOverDue"].ColumnName = "Total tasks pending overdue";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    default:
                        return BadRequest("Invalid report type.");
                }

                var stream = CommonMethod.ExportToExcel(dataTable);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportedData.xlsx");

            }
            else
            {
                DataTable dataTable;
                switch (objdata.rept)
                {
                    case 1:
                        var lst = _repo.GetCompanyWiseReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);
                        dataTable = CommonMethod.ConvertToDataTable(lst);

#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Companyname"].ColumnName = "Company code/Company name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTask"].ColumnName = "Total tasks";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskCompleted"].ColumnName = "Total task complete";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingNotdue"].ColumnName = "Total tasks pending not due";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingOverdue"].ColumnName = "Total tasks pending overdue";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    case 2:
                        var lstdata = _repo.GetOwnerWiseReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);
                        dataTable = CommonMethod.ConvertToDataTable(lstdata);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["EmployeeName"].ColumnName = "Task owner name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["CompanyName"].ColumnName = "Company code/Company name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTask"].ColumnName = "Total tasks";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["IsApprove"].ColumnName = "Total task complete";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingNotDue"].ColumnName = "Total tasks pending not due";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingOverDue"].ColumnName = "Total tasks pending overdue";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    case 3:
                        var lstdatas = _repo.GetApproveList(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);
                        dataTable = CommonMethod.ConvertToDataTable(lstdatas);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["EmployeeName"].ColumnName = "Task approver name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["CompanyName"].ColumnName = "Company code/Company name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTask"].ColumnName = "Total tasks";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["IsApprove"].ColumnName = "Total task complete";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingNotDue"].ColumnName = "Total tasks pending not due";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingOverDue"].ColumnName = "Total tasks pending overdue";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    default:
                        return BadRequest("Invalid report type.");
                }

                var stream = CommonMethod.ExportToExcel(dataTable);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportedData.xlsx");
            }

        }

        //Get dropdown data for  summary report   
        public IActionResult CompanyWiseDetailsReport(string company, string taskType,int ReportType)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            ViewData["DomainId"] = _userInfo.EmpCode;
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }

            if (company == null && taskType==null)
            {
                ViewBag.DashboardKey = false;
            }
            else
            {
                ViewBag.DashboardKey = true;
            }

            List<Month> months = new List<Month>
        {
            new Month(0, "ALL"),
            new Month(1, "January"),
            new Month(2, "February"),
            new Month(3, "March"),
            new Month(4, "April"),
            new Month(5, "May"),
            new Month(6, "June"),
            new Month(7, "July"),
            new Month(8, "August"),
            new Month(9, "September"),
            new Month(10, "October"),
            new Month(11, "November"),
            new Month(12, "December")
        };
            //Dropdown Data For Months
            var currentMonth = DateTime.Now.Month;
            ViewBag.Months = new SelectList(months, "Id", "Name",0);
            var lstyear = _repo.GetListOfYear();
            //Dropdown Data For YEAR
            var currentYear = DateTime.Now.Year;
            ViewBag.YearMaster = new SelectList(lstyear, "YEAR", "YEAR", currentYear);
            //Dropdown Data For TaskTypes
           
            var lstTaskType = _repo.GetListOfTaskType();
            if(_userInfo.RoleId == "2")
            {
                // Remove all items with Id = 4 from the list if RoleId is "2"
                lstTaskType.RemoveAll(c => c.Id == 4);
            }
            var selectedTaskTypeId = lstTaskType
             .Where(c => c.TaskType == taskType)
             .Select(c => c.Id)
             .FirstOrDefault();
            ViewBag.TaskType = new SelectList(lstTaskType, "Id", "TaskType", selectedTaskTypeId);
            //Dropdown Data For ReportTypes
            var lstReportTypes = _repo.GetListOfReportType();
            int ReportTypes = ReportType == 0 ? 1 : ReportType;

            ViewBag.ReportType = new SelectList(lstReportTypes, "ID", "ReportType", ReportTypes);
            //Dropdown Data For Company
            var lstdata = _repo.GetAllCompanyList();
       
            CompanyMaster obj = new CompanyMaster();
            obj.CompanyId = 687;
            obj.CompanyName = "All";
            lstdata.Add(obj);
            // Find the company in lstdata based on the name passed in the parameter
            var selectedCompanyId = lstdata
                .Where(c => c.CompanyName.Split('-').Last().Trim().Equals(company, StringComparison.OrdinalIgnoreCase))
                .Select(c => c.CompanyId)
                .FirstOrDefault();
            //ViewBag.Company = new SelectList(lstdata, "CompanyId", "CompanyName", selectedCompanyId);
            ViewBag.Company = new SelectList(lstdata, "CompanyId", "CompanyName", selectedCompanyId);
            return View();
        }

        //Get The Report in Details with Task Description For Admin and LoginUserID
        public IActionResult GetCompanyWiseDetailsReport(TempDto objdata)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");

            if (_userInfo.RoleId=="2")
            {
                if (objdata.rept == 4)
                {
                    var lst = _repo.GetCompanyWiseReportForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                    return Json(new { reptname = "CompanyWiseRept", data = lst });
                }
                else if (objdata.rept == 1)
                {
                    var lstdata = _repo.GetOwnerWiseReportDetailsRepportForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode, objdata.TaskType);
                    return Json(new { reptname = "OwnerWiseRept", data = lstdata });
                }
                else if (objdata.rept == 2)
                {
                    var lstdata = _repo.GetApproveDetailsListForDominID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode, objdata.TaskType);
                    return Json(new { reptname = "ApproverWiseRept", data = lstdata });
                }
                else
                {
                    return Json(new { reptname = "", data = "" });
                }
            }
            else
            {
                if (objdata.rept == 4)
                {
                    var lst = _repo.GetCompanyWiseDetailsReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, objdata.TaskType);
                    return Json(new { reptname = "CompanyWiseRept", data = lst });
                }
                else if (objdata.rept == 1)
                {
                    var lstdata = _repo.GetOwnerWiseDetailsReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month,objdata.TaskType);
                    return Json(new { reptname = "OwnerWiseRept", data = lstdata });
                }
                else if (objdata.rept == 2)
                {
                    var lstdata = _repo.GetApproveWiseDetailsReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, objdata.TaskType);
                    return Json(new { reptname = "ApproverWiseRept", data = lstdata });
                }
                else
                {
                    return Json(new { reptname = "", data = "" });
                }
            }


        }

        //Generate ExcelReport for the for ownerTaskWiseDetails and ApprovarTaskWiseDetails Report For admin and loginUserid
        public IActionResult ExportGetCompanyWiseDetailsReportToExcel(TempDto objdata)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo.RoleId == "2")
            {
                DataTable dataTable;
                switch (objdata.rept)
                {
                    case 4:
                        var lst = _repo.GetCompanyWiseReportForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                        dataTable = CommonMethod.ConvertToDataTable(lst);

#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Companyname"].ColumnName = "Company code/Company name";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTask"].ColumnName = "Total tasks";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskCompleted"].ColumnName = "Total task complete";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingNotdue"].ColumnName = "Total tasks pending not due";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingOverdue"].ColumnName = "Total tasks pending overdue";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    case 1:
                        var lstdata = _repo.GetOwnerWiseReportDetailsRepportForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode, objdata.TaskType);
                        dataTable = CommonMethod.ConvertToDataTable(lstdata);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["EmployeeName"].ColumnName = "Task owner name";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Company"].ColumnName = "Company code/name";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskDescription"].ColumnName = "Task Description";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskStatus"].ColumnName = "Task Status";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskNumber"].ColumnName = "Task Number";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskName"].ColumnName = "Task Name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Primaryapprover"].ColumnName = "Primary Approver";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Secondaryapprover"].ColumnName = "Secondary Approver";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Duedateforapproval"].ColumnName = "DueDate ForApproval";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Duedateforsubmission"].ColumnName = "DuDate ForSubmission";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["SubmitTaskDate"].ColumnName = "Submit TaskDate";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["ApproveDate"].ColumnName = "Approve Date";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskAllocateDate"].ColumnName = "Task AllocateDate";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["CreatedOn"].ColumnName = "Created On";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    case 2:
                        var lstdatas = _repo.GetApproveDetailsListForDominID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode, objdata.TaskType);
                        dataTable = CommonMethod.ConvertToDataTable(lstdatas);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["EmployeeName"].ColumnName = "Task approver name";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Company"].ColumnName = "Company code/name";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskDescription"].ColumnName = "Task Description";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskStatus"].ColumnName = "Task Status";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskNumber"].ColumnName = "Task Number";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskName"].ColumnName = "Task Name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["PrimaryOwner"].ColumnName = "Primry Owner";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["SecondaryOwner"].ColumnName = "Secondary Owner";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Duedateforapproval"].ColumnName = "Duedate Forapproval";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Duedateforsubmission"].ColumnName = "Duedate Forsubmission";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["SubmitTaskDate"].ColumnName = "Submit TaskDate";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["ApproveDate"].ColumnName = "Approve Date";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskAllocateDate"].ColumnName = "Task AllocateDate";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["CreatedOn"].ColumnName = "Created On";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    default:
                        return BadRequest("Invalid report type.");
                }

                var stream = CommonMethod.ExportToExcel(dataTable);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportedData.xlsx");

            }
            else
            {
                DataTable dataTable;
                switch (objdata.rept)
                {
                    case 4:
                        var lst = _repo.GetCompanyWiseReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);
                        dataTable = CommonMethod.ConvertToDataTable(lst);

#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Companyname"].ColumnName = "Company code/Company name";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTask"].ColumnName = "Total tasks";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskCompleted"].ColumnName = "Total task complete";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingNotdue"].ColumnName = "Total tasks pending not due";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TotalTaskPendingOverdue"].ColumnName = "Total tasks pending overdue";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    case 1:
                        var lstdata = _repo.GetOwnerWiseDetailsReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month,objdata.TaskType);
                        // Specify columns to exclude if TaskType is not 4
                        List<string>? excludeColumns = objdata.TaskType != 4
                            ? new List<string> { "OverdueReason", "OverdueComment", "SubmittedBy", "SubmittedDate" }
                            : null;
                        dataTable = CommonMethod.ConvertToDataTable(lstdata, excludeColumns);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["EmployeeName"].ColumnName = "Task owner name";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Company"].ColumnName = "Company code/Company name";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskDescription"].ColumnName = "Task Description";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskStatus"].ColumnName = "Task Status";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskNumber"].ColumnName = "Task Number";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskName"].ColumnName = "Task Name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Primaryapprover"].ColumnName = "Primary Approver";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Secondaryapprover"].ColumnName = "Secondary Approver";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Duedateforapproval"].ColumnName = "DueDate ForApproval";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Duedateforsubmission"].ColumnName = "DuDate ForSubmission";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["SubmitTaskDate"].ColumnName = "Submit TaskDate";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["ApproveDate"].ColumnName = "Approve Date";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskAllocateDate"].ColumnName = "Task AllocateDate";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["CreatedOn"].ColumnName = "Created On";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    case 2:
                        var lstdatas = _repo.GetApproveWiseDetailsReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, objdata.TaskType);
                        dataTable = CommonMethod.ConvertToDataTable(lstdatas);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["EmployeeName"].ColumnName = "Task approver name";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Company"].ColumnName = "Company code/Company name";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskDescription"].ColumnName = "Task Description";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskStatus"].ColumnName = "Task Status";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskNumber"].ColumnName = "Task Number";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskName"].ColumnName = "Task Name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["PrimaryOwner"].ColumnName = "Primary Owner";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["SecondaryOwner"].ColumnName = "Secondary Owner";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Duedateforapproval"].ColumnName = "Duedate Forapproval";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["Duedateforsubmission"].ColumnName = "Duedate Forsubmission";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["SubmitTaskDate"].ColumnName = "Submit TaskDate";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["ApproveDate"].ColumnName = "Approve Date";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["TaskAllocateDate"].ColumnName = "Task AllocateDate";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        dataTable.Columns["CreatedOn"].ColumnName = "Created On";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        break;
                    default:
                        return BadRequest("Invalid report type.");
                }

                var stream = CommonMethod.ExportToExcel(dataTable);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportedData.xlsx");
            }

        }

        public IActionResult ErrorReport()
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            ViewData["DomainId"] = _userInfo.EmpCode;
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
            List<Month> months = new List<Month>
        {
            new Month(1, "January"),
            new Month(2, "February"),
            new Month(3, "March"),
            new Month(4, "April"),
            new Month(5, "May"),
            new Month(6, "June"),
            new Month(7, "July"),
            new Month(8, "August"),
            new Month(9, "September"),
            new Month(10, "October"),
            new Month(11, "November"),
            new Month(12, "December")
        };
            ViewBag.Months = new SelectList(months, "Id", "Name");
            var lstyear = _repo.GetListOfYear();
            var currentYear = DateTime.Now.Year;
            ViewBag.YearMaster = new SelectList(lstyear, "YEAR", "YEAR", currentYear);
            var lstdata = _repo.GetAllCompanyList();
            CompanyMaster obj = new CompanyMaster();
            obj.CompanyId = 687;
            obj.CompanyName = "All";
            lstdata.Add(obj);
            ViewBag.Company = new SelectList(lstdata, "CompanyId", "CompanyName");
            return View();
        }

        public IActionResult CreateErrorReport(TempDto objdata)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo.EmpCode == "36804")
            {
                var lstdata = _repo.GetErrorReportForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);

                return Json(new { data = lstdata });
            }
            else
            {
                var lstdata = _repo.GetErrorReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);

                return Json(new { data = lstdata });
            }


        }

        public IActionResult ExportErrorReport(TempDto objdata)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo.EmpCode == "36804")
            {
                DataTable dataTable;
                var lst = _repo.GetErrorReportForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                dataTable = CommonMethod.ConvertToDataTable(lst);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dataTable.Columns["Company"].ColumnName = "Company code Company name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dataTable.Columns["TaskNo"].ColumnName = "Task number";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dataTable.Columns["TaskName"].ColumnName = "Task name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dataTable.Columns["EmpName"].ColumnName = "Task owner";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dataTable.Columns["Comment"].ColumnName = "Comments for rejection";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                var stream = CommonMethod.ExportToExcel(dataTable);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportedData.xlsx");
            }
            else
            {
                DataTable dataTable;
                var lst = _repo.GetErrorReport(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);
                dataTable = CommonMethod.ConvertToDataTable(lst);
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dataTable.Columns["Company"].ColumnName = "Company code Company name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dataTable.Columns["TaskNo"].ColumnName = "Task number";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dataTable.Columns["TaskName"].ColumnName = "Task name";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dataTable.Columns["EmpName"].ColumnName = "Task owner";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                dataTable.Columns["Comment"].ColumnName = "Comments for rejection";
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                var stream = CommonMethod.ExportToExcel(dataTable);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportedData.xlsx");
            }
        
        }

        public IActionResult ExceptionReport()
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            ViewData["DomainId"] = _userInfo.EmpCode;
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
            List<Month> months = new List<Month>
        {
            new Month(1, "January"),
            new Month(2, "February"),
            new Month(3, "March"),
            new Month(4, "April"),
            new Month(5, "May"),
            new Month(6, "June"),
            new Month(7, "July"),
            new Month(8, "August"),
            new Month(9, "September"),
            new Month(10, "October"),
            new Month(11, "November"),
            new Month(12, "December")
        };
            ViewBag.Months = new SelectList(months, "Id", "Name");
            var lstyear = _repo.GetListOfYear();
            var currentYear = DateTime.Now.Year;
            ViewBag.YearMaster = new SelectList(lstyear, "YEAR", "YEAR", currentYear);
            var lstdata = _repo.GetAllCompanyList();
            CompanyMaster obj = new CompanyMaster();
            obj.CompanyId = 687;
            obj.CompanyName = "All";
            lstdata.Add(obj);
            ViewBag.Company = new SelectList(lstdata, "CompanyId", "CompanyName");
            return View();
        }

        public IActionResult CreateExceptionReport(TempDto objData)
        {

            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo.EmpCode == "36804")
            {
                var lstdata = _repo.GetExceptionListForDomainID(Convert.ToInt32(objData.Year), Convert.ToInt32(objData.company), objData.Month, _userInfo.EmpCode);
                return Json(new { data = lstdata });
            }
            else
            {
                var lstdata = _repo.GetExceptionList(Convert.ToInt32(objData.Year), Convert.ToInt32(objData.company), objData.Month);
                return Json(new { data = lstdata });
            }
        }

        public IActionResult ExportExceptionReport(TempDto objdata)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo.EmpCode == "36804")
            {
                DataTable dataTable;
                var lstdata = _repo.GetExceptionListForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                dataTable = CommonMethod.ConvertToDataTable(lstdata);
                dataTable.Columns["Company"].ColumnName = "Company code/ Company name";
                dataTable.Columns["OwnerName"].ColumnName = "Task owner";
                dataTable.Columns["ApproverName"].ColumnName = "Task approver";
                dataTable.Columns["SubmissionDueDate"].ColumnName = "Submit Delay Of Day";
                dataTable.Columns["SubmissionApprovalDate"].ColumnName = "Approve Delay Of Day";
                dataTable.Columns["ReasonName"].ColumnName = "Reason for delay";
                var stream = CommonMethod.ExportToExcel(dataTable);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportedData.xlsx");
            }
            else
            {
                DataTable dataTable;
                var lstdata = _repo.GetExceptionList(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);
                dataTable = CommonMethod.ConvertToDataTable(lstdata);
                dataTable.Columns["Company"].ColumnName = "Company code/ Company name";
                dataTable.Columns["OwnerName"].ColumnName = "Task owner";
                dataTable.Columns["ApproverName"].ColumnName = "Task approver";
                dataTable.Columns["SubmissionDueDate"].ColumnName = "Submit Delay Of Day";
                dataTable.Columns["SubmissionApprovalDate"].ColumnName = "Approve Delay Of Day";
                dataTable.Columns["ReasonName"].ColumnName = "Reason for delay";
                var stream = CommonMethod.ExportToExcel(dataTable);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportedData.xlsx");

            }


        }

        public IActionResult ResourceReport()
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            ViewData["DomainId"] = _userInfo.EmpCode;
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
            List<Month> months = new List<Month>
        {
            new Month(1, "January"),
            new Month(2, "February"),
            new Month(3, "March"),
            new Month(4, "April"),
            new Month(5, "May"),
            new Month(6, "June"),
            new Month(7, "July"),
            new Month(8, "August"),
            new Month(9, "September"),
            new Month(10, "October"),
            new Month(11, "November"),
            new Month(12, "December")
        };
            ViewBag.Months = new SelectList(months, "Id", "Name");
            var lstyear = _repo.GetListOfYear();
            var currentYear = DateTime.Now.Year;
            ViewBag.YearMaster = new SelectList(lstyear, "YEAR", "YEAR", currentYear);
            var lstdata = _repo.GetAllCompanyList();
            CompanyMaster obj = new CompanyMaster();
            obj.CompanyId = 687;
            obj.CompanyName = "All";
            lstdata.Add(obj);
            ViewBag.Company = new SelectList(lstdata, "CompanyId", "CompanyName");
            return View();
        }

        public IActionResult CreateResourceReport(TempDto objdata)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if(_userInfo.EmpCode == "36804")
            {
                var lstdata = _repo.GetTaskResourceReptsForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);

                return Json(new { data = lstdata });

            }
            else
            {
                var lstdata = _repo.GetTaskResourceRepts(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);

                return Json(new { data = lstdata });
            }
        }

        public IActionResult ExportResourceReport(TempDto objdata)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");

            if (_userInfo.EmpCode == "36804")
            {
                DataTable dataTable;
                var lstdata = _repo.GetTaskResourceReptsForDomainID(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month, _userInfo.EmpCode);
                dataTable = CommonMethod.ConvertToDataTable(lstdata);
                dataTable.Columns["EmpName"].ColumnName = "Task owner name";
                dataTable.Columns["Company"].ColumnName = "Company code/ Company name";
                dataTable.Columns["Period"].ColumnName = "Period";
                dataTable.Columns["TotalTask"].ColumnName = "Total tasks assigned";
                dataTable.Columns["Percentage"].ColumnName = "Percentage of total tasks";
                var stream = CommonMethod.ExportToExcel(dataTable);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportedData.xlsx");

            }
            else
            {
                DataTable dataTable;
                var lstdata = _repo.GetTaskResourceRepts(Convert.ToInt32(objdata.Year), Convert.ToInt32(objdata.company), objdata.Month);
                dataTable = CommonMethod.ConvertToDataTable(lstdata);
                dataTable.Columns["EmpName"].ColumnName = "Task owner name";
                dataTable.Columns["Company"].ColumnName = "Company code/ Company name";
                dataTable.Columns["Period"].ColumnName = "Period";
                dataTable.Columns["TotalTask"].ColumnName = "Total tasks assigned";
                dataTable.Columns["Percentage"].ColumnName = "Percentage of total tasks";
                var stream = CommonMethod.ExportToExcel(dataTable);
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ExportedData.xlsx");
            }

        
        }

        public IActionResult OwnerReportDetail(string employee, long year, string company, int Month)
        {

            string input = company;

            // Find the position of the '/' character
            int splitIndex = input.IndexOf('/');

            // Extract the numerical part before the '/'
            string numericalPart = input.Substring(0, splitIndex);

            // Parse the numerical part into an integer variable
            int number;
            number = Convert.ToInt32(numericalPart);
            var lstdata = _repo.GetOwnerWiseReport(Convert.ToInt32(year), number, Month);
            OwnerTaskSummary objdata = new OwnerTaskSummary();
            if (lstdata != null)
            {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                objdata = lstdata.FirstOrDefault(x => x.EmployeeName == employee);
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            }
            OwnerWiseDetail owner = new OwnerWiseDetail();
#pragma warning disable CS8601 // Possible null reference assignment.
            owner.Owner = objdata;
#pragma warning restore CS8601 // Possible null reference assignment.
            owner.lstownerwiselst = _repo.GetOwnerWiseReport(Convert.ToInt32(year), number, Month, employee);
            return View(owner); // Assuming you have a corresponding view for this action
        }

        public IActionResult ApproverReportDetail(string employee, long year, string company, int Month)
        {
            string input = company;

            // Find the position of the '/' character
            int splitIndex = input.IndexOf('/');

            // Extract the numerical part before the '/'
            string numericalPart = input.Substring(0, splitIndex);

            // Parse the numerical part into an integer variable
            int number;
            number = Convert.ToInt32(numericalPart);
            var lstdata = _repo.GetApproveList(Convert.ToInt32(year), number, Month);
            ApproverTaskSummary objdata = new ApproverTaskSummary();
            if (lstdata != null)
            {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
                objdata = lstdata.FirstOrDefault(x => x.EmployeeName == employee);
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            }
            OwnerWiseDetail owner = new OwnerWiseDetail();
#pragma warning disable CS8601 // Possible null reference assignment.
            owner.Approver = objdata;
#pragma warning restore CS8601 // Possible null reference assignment.
            owner.lstownerwiselst = _repo.GetApproveWiseReport(Convert.ToInt32(year), number, Month, employee);
            return View(owner); // Assuming you have a corresponding view for this action
        }


        public IActionResult ExportOverdueTasksDetailsReportToExcel()
        {
            try
            {
                // Fetching overdue task list
                var overdueTaskList = _repo.GetOverdueTaskList();

                // Converting the list to DataTable
                DataTable dataTable = CommonMethod.ConvertToDataTable(overdueTaskList);

                // Renaming columns to meaningful names for the Excel file
                dataTable.Columns["Id"].ColumnName = "TasK Number";
                dataTable.Columns["Company"].ColumnName = "Company Code/Name";
                dataTable.Columns["TaskDescription"].ColumnName = "Task Description";
                //dataTable.Columns["TaskStatus"].ColumnName = "Task Status";
                dataTable.Columns["TaskName"].ColumnName = "Task Name";
                //dataTable.Columns["AcceptOwnerDomainId"].ColumnName = "Primary Owner";
                dataTable.Columns["IsAcceptTask"].ColumnName = "Task Accepted";
                dataTable.Columns["IsSubmitTask"].ColumnName = "Task Submitted";
                dataTable.Columns["SubmitTaskDate"].ColumnName = "Submit Task Date";
                dataTable.Columns["IsApprove"].ColumnName = "Task Approved";
                dataTable.Columns["ClosingDate"].ColumnName = "Task Closing Date";
                dataTable.Columns["IsOverdue"].ColumnName = "Is Overdue";
                dataTable.Columns["MonthTask"].ColumnName = "Month of Task";

                // Fill empty or null values with "NA"
                foreach (DataRow row in dataTable.Rows)
                {
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        if (row[column] == DBNull.Value || string.IsNullOrWhiteSpace(row[column]?.ToString()))
                        {
                            row[column] = "NA";
                        }
                    }
                }

                // Adding extra empty columns for user input
                dataTable.Columns.Add("Comment", typeof(string));
                dataTable.Columns.Add("ReasonofOverdueTask", typeof(string));

                // Exporting the DataTable to Excel
                var stream = CommonMethod.ExportToExcel(dataTable);

                // Returning the Excel file as a response
                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "OverdueTasksDetailsReport.xlsx"
                );
            }
            catch (Exception ex)
            {
                // Logging the exception (if logging is available)
                // _logger.LogError(ex, "Error exporting overdue tasks report");

                return StatusCode(500, "An error occurred while generating the report.");
            }
        }


        [HttpPost]
        public IActionResult UploadOverdueClosedTaskExcel(IFormFile file)
        {
            try
            {
                UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
                if (file == null || file.Length == 0)
                {
                    return Json(new { success = false, message = "Please select a file." });
                }

                using (var stream = new MemoryStream())
                {
                    file.CopyTo(stream);
                    stream.Position = 0;

                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];

                        if (worksheet == null)
                        {
                            return Json(new { success = false, message = "No worksheet found in the Excel file." });
                        }

                        // Get the total rows and columns
                        var rowCount = worksheet.Dimension.Rows;
                        var colCount = worksheet.Dimension.Columns;

                        // Create a DataTable to hold the Excel data
                        DataTable dataTable = new DataTable();

                        // Add columns dynamically based on the first row (headers)
                        for (int col = 1; col <= colCount; col++)
                        {
                            string columnName = worksheet.Cells[1, col].Text.Trim();
                            if (string.IsNullOrEmpty(columnName))
                            {
                                columnName = $"Column{col}"; // Default column name if header is empty
                            }
                            dataTable.Columns.Add(columnName);
                        }

                        // Add rows dynamically
                        for (int row = 2; row <= rowCount; row++) // Start from the second row to skip headers
                        {
                            DataRow dataRow = dataTable.NewRow();
                            for (int col = 1; col <= colCount; col++)
                            {
                                dataRow[col - 1] = worksheet.Cells[row, col].Text.Trim();
                            }
                            dataTable.Rows.Add(dataRow);
                        }

                        // Process the DataTable as needed
                        var res = _repo.UpdateSubmitOverdueClosedTasksByExcel(dataTable, _userInfo.EmpCode);

                        //if (res.ErrorMessage == "Data Inserted Successfully" && string.IsNullOrEmpty(res.ErrorProcedure))
                        //{
                        //    string filename = DocumentHelper.UploadExcelAsync(file);
                        //    if (filename != null)
                        //    {
                        //        string dfilename = filename;
                        //        string fname = file.FileName;
                        //        _repo.UploadHistoryExcel(dfilename, fname);
                        //    }
                        //    TempData["SuccessMessage"] = "File uploaded successfully!";
                        //    return Json(new { success = true, message = "File uploaded successfully" });
                        //}
                        //else
                        //{
                        //    return Json(new { success = false, message = res.ErrorMessage + " , " + res.ErrorProcedure });
                        //}
                        TempData["SuccessMessage"] = "File uploaded successfully!";
                        return Json(new { success = true, message = "File uploaded successfully" });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error uploading file: {ex.Message}" });
            }
        }


    }

}
