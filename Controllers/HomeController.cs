using Chat.Web.Data;
using GCC.DAL.Data.Configurations;
using GCC.Utility.Utility;
using GlobalCalendar.MVC.DAL;
using GlobalCalendar.MVC.DTO;
using GlobalCalendar.MVC.Models;
using GlobalCalendar.MVC.SessionManagement;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.Reflection.Emit;

namespace GlobalCalendar.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CommonRepo _repo;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly ApplicationDbContext _context;
        private readonly TBSDAL _tbsDAL;
        public HomeController(ILogger<HomeController> logger, CommonRepo repo, IWebHostEnvironment webHostEnvironment, IBackgroundJobClient backgroundJobClient, ApplicationDbContext _context, TBSDAL tbsDAL)
        {
            _logger = logger;
            _repo = repo;
            _webHostEnvironment = webHostEnvironment;
            this._backgroundJobClient = backgroundJobClient;
            this._context = _context;
            _tbsDAL = tbsDAL;
        }

        [ActionName("Index")]
        public IActionResult Index()
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");

            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (_userInfo.RoleId == "1")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    string DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
                    var lstownerchart = _repo.GetSubmitTaskChart(DomainId);
                    var lstApproverChart = _repo.GetApproveTaskChart(DomainId);
                    ViewData["DomainId"] = DomainId;

                    ViewBag.Chart = lstownerchart;
                    ViewBag.Chart2 = lstApproverChart;
                    return View();
                }
            }
            
           /* return View();*/
        }

        //DashBoard Page for selected DomainId 
        [ActionName("Index1")]
        public IActionResult Index1()
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                if (_userInfo.RoleId == "1")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    string DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
                    var lstownerchart = _repo.GetSubmitTaskChart(DomainId);
                    var lstApproverChart = _repo.GetApproveTaskChart(DomainId);
                    ViewData["DomainId"] = DomainId;

                    ViewBag.Chart = lstownerchart;
                    ViewBag.Chart2 = lstApproverChart;
                    return View();
                }
            }

            /* return View();*/
        }

        public JsonResult GetRes(string Type)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (Type == "M")
            {
                var lst = _repo.GetChartForDomainID(_userInfo.EmpCode);
                var data = new Dictionary<string, int>();
                foreach (var item in lst)
                {

                    data.Add(item.CompanyName, item.Total);
                }
                /* data.Add("SGWPL", 200);
                 data.Add("SGL", 200);*/
                List<TaskSummaryViewModel> lstTaskSummary = new List<TaskSummaryViewModel>();
                var lsttask = _repo.GetCompanyWiseReportForDomainID(Convert.ToInt32(DateTime.Now.Year), 687, 0, _userInfo.EmpCode);
                foreach (var item in lsttask)
                {
                    TaskSummaryViewModel model = new TaskSummaryViewModel();
                    model = item;
                    if (model.Companyname == "1000/SEL")
                    {
                        model.Companyname = "SEL";
                    }
                    else if (model.Companyname == "1700/SGWPL")
                    {
                        model.Companyname = "SGWPL";
                    }
                    else if (model.Companyname == "2200/SGSL")
                    {
                        model.Companyname = "SGSL";
                    }
                    else if (model.Companyname == "2900/SE Forge")
                    {
                        model.Companyname = "SE Forge";
                    }
                    lstTaskSummary.Add(model);
                }
                return Json(new { data = data, lstlstTaskSummary = lstTaskSummary });
            }
            else
            {
                var lst = _repo.GetChartForDomainID(_userInfo.EmpCode);
                var data = new Dictionary<string, int>();
                foreach (var item in lst)
                {

                    data.Add(item.CompanyName, item.Total);
                }
                /* data.Add("SGWPL", 200);
                 data.Add("SGL", 200);*/
                List<TaskSummaryViewModel> lstTaskSummary = new List<TaskSummaryViewModel>();
                var lsttask = _repo.GetCompanyWiseReportForDomainID(Convert.ToInt32(DateTime.Now.Year), 687, 0, _userInfo.EmpCode);
                foreach (var item in lsttask)
                {
                    TaskSummaryViewModel model = new TaskSummaryViewModel();
                    model = item;
                    if (model.Companyname == "1000/SEL")
                    {
                        model.Companyname = "SEL";
                    }
                    else if (model.Companyname == "1700/SGWPL")
                    {
                        model.Companyname = "SGWPL";
                    }
                    else if (model.Companyname == "2200/SGSL")
                    {
                        model.Companyname = "SGSL";
                    }
                    else if (model.Companyname == "2900/SE Forge")
                    {
                        model.Companyname = "SE Forge";
                    }
                    lstTaskSummary.Add(model);
                }
                return Json(new { data = data, lstlstTaskSummary = lstTaskSummary });
            }
        }

        public JsonResult GetSession()
        {
            string DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
            
            return Json(new { data = DomainId });           
        }
        public JsonResult GetResult()
        {
            string DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
          
            var totalnotification = _context.Tbl_BrodcastMesHistrory.Where(x => x.DomainId == DomainId && x.IsRead==false).Count();
            return Json(new { total= totalnotification>0?totalnotification:0 });
        }
        public IActionResult NotificationMessage(int id)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }

            _repo.UpdateViewStatus(id);
            return RedirectToAction("ViewAllNotification", "Home");
        }
       
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult ListOfPage()
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            string empcode = Convert.ToString(HttpContext.Session.GetString("empCode"));
            ViewData["DomainId"] = empcode;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8604 // Possible null reference argument.
            var lstTask = _repo.GetList(empcode);
#pragma warning restore CS8604 // Possible null reference argument.
            ViewBag.Id = empcode;
            return View(lstTask);
        }
        public IActionResult AcceptTasks(int Id)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }

            return RedirectToAction("ListOfPage", "Home");
        }
        public IActionResult SubmitTask(int Id)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
            ViewBag.Path = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            //_webHostEnvironment.WebRootPath;
            var tasks = _repo.GetReason();
            ViewBag.Reason = new SelectList(tasks, "ReasonId", "ReasonName");
            var data = _repo.GetTaskDetailById(Id);
            data.Comment = String.Empty;
            /*return RedirectToAction("ListOfPage", "Home");*/
            return View(data);
        }

        public IActionResult SubmitOverdueClosedTask(int Id)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
            ViewBag.Path = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            //_webHostEnvironment.WebRootPath;
            var tasks = _repo.GetReason();
            ViewBag.Reason = new SelectList(tasks, "ReasonId", "ReasonName");
            var data = _repo.GetTaskDetailById(Id);
            data.Comment = String.Empty;
            /*return RedirectToAction("ListOfPage", "Home");*/
            return View(data);
        }

        public async Task EnqueueEmailJob(string to, string cc, string subject, string template)
        {
            await SMTPService.SendEmailCC(to, cc, subject, template);
        }

        [HttpPost]
#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        public async Task<IActionResult> SubmitTask(TaskDetail obj, string btn)
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            try
            {
                if (btn == "Save")
                {
                    TaskDetail taskDetail = new TaskDetail();
                    taskDetail.Id = obj.Id;
                    taskDetail.TaskDocId = obj.TaskDocId;
                    taskDetail.Comment = obj.Comment;
                    taskDetail.OverdueTask = obj.OverdueTask;
                    taskDetail.UploadFile = "";
#pragma warning disable CS8601 // Possible null reference assignment.
                    taskDetail.DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
#pragma warning restore CS8601 // Possible null reference assignment.
                    _repo.SaveTaskDetail(taskDetail);
#pragma warning disable CS8601 // Possible null reference assignment.
                    TempPut objnew = new TempPut()
                    {
                        Id = obj.Id,
                        Date = DateTime.Now,
                        DomainId = Convert.ToString(HttpContext.Session.GetString("empCode")),
                        IsAccept = true
                    };
#pragma warning restore CS8601 // Possible null reference assignment.
                    _repo.UpdateStatus(objnew);
                    TempData["SuccessMessage"] = "Data Saved successfully!";
                    return RedirectToAction("ListOfPage", "Home");
                }
                else if (btn == "submit")
                {
                    EmailTemplateSender template = new EmailTemplateSender();
                    TaskDetail taskDetail = new TaskDetail();
                    taskDetail.Id = obj.Id;
                    taskDetail.TaskDocId = obj.TaskDocId;
                    taskDetail.Comment = obj.Comment;
                    taskDetail.OverdueTask = obj.OverdueTask;
#pragma warning disable CS8601 // Possible null reference assignment.
                    taskDetail.DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
#pragma warning restore CS8601 // Possible null reference assignment.
                    taskDetail.UploadFile = "";
                    var lstdata = _repo.SaveTaskDetail(taskDetail);
#pragma warning disable CS8601 // Possible null reference assignment.
                    TempPut objnew = new TempPut()
                    {
                        Id = obj.Id,
                        Date = DateTime.Now,
                        DomainId = Convert.ToString(HttpContext.Session.GetString("empCode")),
                        IsAccept = true
                    };
#pragma warning restore CS8601 // Possible null reference assignment.
                    _repo.UpdateSubmit(objnew);
                    if (lstdata != null)
                    {
                        string UserEmail1 = string.Empty, UserEmail2 = string.Empty, AdminEmail1 = string.Empty, AdminEmail2 = string.Empty;
                        string[] nameArray = lstdata.UserName.Split(new string[] { "," }, StringSplitOptions.None);
                        string UserName = nameArray[0];
                        string[] AnameArray = lstdata.AdminUserName.Split(new string[] { "," }, StringSplitOptions.None);
                        string Approver = AnameArray[0];
                        string[] nameEmail = lstdata.EmailId.Split(new string[] { "," }, StringSplitOptions.None);
                        string[] AnameEmail = lstdata.AdminEmailId.Split(new string[] { "," }, StringSplitOptions.None);
                        UserEmail1 = nameEmail[0];
                        //UserEmail2 = nameEmail[1];
                        AdminEmail1 = AnameEmail[0];
                        AdminEmail2 = AnameEmail[1];
                        template.Template1 = lstdata.Template1;
                        template.Template2 = lstdata.Template2;
                        template.Template1 = template.Template1.Replace("{User}", nameArray[0]);
                        template.Template2 = template.Template2.Replace("{User}", AnameArray[0]);
                        template.Template1 += "<tr>";
                        template.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.CompanyName}</td>";
                        template.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.MonthYear}</td>";
                        template.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.TaskId}</td>";
                        template.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.TaskName}</td>";
                        template.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.SubmittedBy}</td>";
                        template.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.Duedateforsubmission}</td>";
                        template.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.Duedateforapproval}</td>";
                        template.Template1 += "</tr></table>";
                        template.Template1 += "<br/><table style=\"border-collapse: collapse; width: 100%;\">\r\n";
                        template.Template1 += "  <tr style=\"background-color: gray; font-weight: bold;\">\r\n";
                        template.Template1 += "    <td style=\"border: 0.5px solid black; padding: 8px; text-align: center;\">Link</td>\r\n";
                        template.Template1 += "    <td style=\"border: 0.5px solid black; padding: 8px; text-align: center;\">\r\n";
                        template.Template1 += "      <a href=\"https://ses.suzlon.com/GlobalCalendar/Login\">https://ses.suzlon.com/GlobalCalendar/Login</a>\r\n";
                        template.Template1 += "    </td>\r\n";
                        template.Template1 += "  </tr>\r\n";
                        template.Template1 += "</table>\r\n";
                        template.Template1 += "<br/>\r\n<p>\r\n<strong>Regards,<br/>\r\nGlobal Close Controller\r\n</strong>\r\n</p>";
                        template.Template1 += "<br/><span style=\"color: #777; display: block; text-align: center;\">Please do not reply to this email. Replies to this message are routed to an unmonitored mailbox.</span>";


                        template.Template2 += "<tr>";
                        template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.CompanyName}</td>";
                        template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.MonthYear}</td>";
                        template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.TaskId}</td>";
                        template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.TaskName}</td>";
                        template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.SubmittedBy}</td>";
                        template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.Duedateforsubmission}</td>";
                        template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.Duedateforapproval}</td>";
                        template.Template2 += "</tr></table>";
                        template.Template2 += "<br/><table style=\"border-collapse: collapse; width: 100%;\">\r\n";
                        template.Template2 += "  <tr style=\"background-color: gray; font-weight: bold;\">\r\n";
                        template.Template2 += "    <td style=\"border: 0.5px solid black; padding: 8px; text-align: center;\">Link</td>\r\n";
                        template.Template2 += "    <td style=\"border: 0.5px solid black; padding: 8px; text-align: center;\">\r\n";
                        template.Template2 += "      <a href=\"https://ses.suzlon.com/GlobalCalendar/Login\">https://ses.suzlon.com/GlobalCalendar/Login</a>\r\n";
                        template.Template2 += "    </td>\r\n";
                        template.Template2 += "  </tr>\r\n";
                        template.Template2 += "</table>\r\n";
                        template.Template2 += "<br/>\r\n<p>\r\n<strong>Regards,<br/>\r\nGlobal Close Controller\r\n</strong>\r\n</p>";
                        template.Template2 += "<br/><span style=\"color: #777; display: block; text-align: center;\">Please do not reply to this email. Replies to this message are routed to an unmonitored mailbox.</span>";
                        if (AppSettings.IsmailSendToActualUserEnabled)
                        {
                            _backgroundJobClient.Enqueue(() => EnqueueEmailJob("Sushant.Mindnerves@suzlon.com", "sushant.Biswas@suzlon.com", "Notification for tasks submitted for approval", template.Template1));
                            _backgroundJobClient.Enqueue(() => EnqueueEmailJob("Sushant.Mindnerves@suzlon.com", "sushant.Biswas@suzlon.com", "Notification for new tasks assigned for approval", template.Template2));
                        }
                        else
                        {
                            _backgroundJobClient.Enqueue(() => EnqueueEmailJob(UserEmail1, UserEmail2, "Notification for new tasks assigned for submission", template.Template1));
                            _backgroundJobClient.Enqueue(() => EnqueueEmailJob(AdminEmail1, AdminEmail2, "Notification for new tasks assigned for submission", template.Template2));
                        }
                    }
                    TempData["SuccessMessage"] = "Data Submitted successfully!";
                    return RedirectToAction("ListOfPage", "Home");
                }
                else
                {
                    return RedirectToAction("ListOfPage", "Home");
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public async Task<IActionResult> SubmitOverdueClosedTasks(TaskDetail obj, string CloseOverdueTaskbtn)
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            try
            {
             
                 if (CloseOverdueTaskbtn == "submit" || CloseOverdueTaskbtn == "Approve")
                {
                    GlobalCalendar.MVC.DTO.TempOverdueClosedTask objnew = new GlobalCalendar.MVC.DTO.TempOverdueClosedTask()
                    {
                        Id = obj.Id,
                        Date = DateTime.Now,
                        DomainId = Convert.ToString(HttpContext.Session.GetString("empCode")),
                        OverdueComment=obj.Comment,
                        OverdueCommentReason=obj.OverdueTask,
                        ButtonType= CloseOverdueTaskbtn,
                    };

                    _repo.UpdateSubmitOverdueClosedTasks(objnew);
                    TempData["SuccessMessage"] = "OverdueTask Submitted successfully!";
                    return RedirectToAction("CloseOverdueTask", "Admin");
                }
                else
                {
                    return RedirectToAction("CloseOverdueTask", "Admin");
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public IActionResult ApproveTaskList()
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            string empcode = Convert.ToString(HttpContext.Session.GetString("empCode"));
            ViewData["DomainId"] = empcode;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8604 // Possible null reference argument.
            var lstdet = _repo.GetApproveList(empcode);
#pragma warning restore CS8604 // Possible null reference argument.
            return View(lstdet);
        }

        public IActionResult ApproveView(int Id)
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            ViewData["DomainId"] = _userInfo.DomainID;
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var tasks = _repo.GetReason();
            ViewBag.Reason = new SelectList(tasks, "ReasonId", "ReasonName");
            var data = _repo.GETTaskDetailApprover(Id);
            data.Comment = string.Empty;
            /*return RedirectToAction("ListOfPage", "Home");*/
            return View(data);
        }

        [HttpPost]
#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        public async Task<IActionResult> ApproveSubmitTask(TaskDetail obj, int TaskId)
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            try
            {
                TaskDetail taskDetail = new TaskDetail();
                taskDetail.Id = TaskId;
                taskDetail.TaskDocId = obj.TaskDocId;
                taskDetail.Comment = obj.Comment;
                taskDetail.OverdueTask = obj.OverdueTask;
                taskDetail.UploadFile = "";
#pragma warning disable CS8601 // Possible null reference assignment.
                taskDetail.DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
#pragma warning restore CS8601 // Possible null reference assignment.
                _repo.SaveTaskDetail(taskDetail);
#pragma warning disable CS8601 // Possible null reference assignment.
                TempPut objnew = new TempPut()
                {
                    Id = TaskId,
                    Date = DateTime.Now,
                    DomainId = Convert.ToString(HttpContext.Session.GetString("empCode")),
                    IsAccept = true
                };
#pragma warning restore CS8601 // Possible null reference assignment.
                _repo.UpdateApprove(objnew);
                TempData["SuccessMessage"] = "Data Approved successfully!";
                return RedirectToAction("ApproveTaskList", "Home");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IActionResult GetApprovedTaskList()
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            string DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
            ViewData["DomainId"] = DomainId;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            List<GlobalCalendar.MVC.DTO.ListApproveTask> lstTask = new List<DTO.ListApproveTask>();
            if (!string.IsNullOrEmpty(DomainId))
            {
                var task= _repo.GetApprovedList(DomainId);
                if (task.Count > 0)
                {
                    lstTask = task;
                }
            }
            return View(lstTask);
        }

        public IActionResult GetTaskHistory()
        {
            UserInfo _userInfo = HttpContext.Session.GetObject<UserInfo>("__UserInfo");
            if (_userInfo == null)
            {
                return RedirectToAction("Index", "Login");
            }
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            string empcode = Convert.ToString(HttpContext.Session.GetString("empCode"));
            ViewData["DomainId"] = empcode;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8604 // Possible null reference argument.
            var lstTask = _repo.GetHistoryList(empcode);
#pragma warning restore CS8604 // Possible null reference argument.
            ViewBag.Id = empcode;
            return View(lstTask);
        }

        public IActionResult ApprovedTaskList()
        {
            string DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
            ViewData["DomainId"] = DomainId;
            List<GlobalCalendar.MVC.DTO.ListApproveTask> lstTask = new List<DTO.ListApproveTask>();
            if (!string.IsNullOrEmpty(DomainId))
            {
                var task = _repo.GetApprovedList(DomainId);
                if (task.Count > 0)
                {
                    lstTask = task;
                }
            }
            if (lstTask.Count > 0) {
              
                return Json(new {data=lstTask });
            }
            else
            {
                return Json(new { data=""});
            }
           
        }
     
        [HttpPost]
        public async Task<IActionResult> QueryOwner(string Comment, int dtId, int TaskDocId)
        {
            try
            {
                EmailTemplateSender _Temp1 = new EmailTemplateSender();
                TaskDetail objTask = new TaskDetail();
                objTask.Id = dtId;
                objTask.Comment = Comment;
                objTask.TaskDocId = TaskDocId;
                objTask.DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
                var lstdata1 = _repo.RejectApprover(objTask);
                //string Comment2 = "";
                //Comment2 = "Task Name : " + EmailDetails.TaskName + "<br/>" + "Feedback : " + objTask.Comment;
                //_backgroundJobClient.Enqueue(() => EnqueueEmailJob("Snehal.Mindnerves@suzlon.com", "Baishali.Biswas@suzlon.com", "REJECT APPROVER DURING REASON", Comment2));

                if (lstdata1 != null)
                {
                    string UserEmail1 = string.Empty, UserEmail2 = string.Empty, AdminEmail1 = string.Empty, AdminEmail2 = string.Empty;
                    string[] nameArray = lstdata1.UserName.Split(new string[] { "," }, StringSplitOptions.None);
                    string UserName = nameArray[0];
                    string[] AnameArray = lstdata1.AdminUserName.Split(new string[] { "," }, StringSplitOptions.None);
                    string Approver = AnameArray[0];
                    string[] nameEmail = lstdata1.EmailId.Split(new string[] { "," }, StringSplitOptions.None);
                    string[] AnameEmail = lstdata1.AdminEmailId.Split(new string[] { "," }, StringSplitOptions.None);
                    UserEmail1 = nameEmail[0];
                    UserEmail2 = nameEmail[1];
                    AdminEmail1 = AnameEmail[0];
                    AdminEmail2 = AnameEmail[1];
                    _Temp1.Template1 = lstdata1.Template1;
                    //_Temp1.Template2 = lstdata1.Template2;
                    _Temp1.Template1 = _Temp1.Template1.Replace("{User}", nameArray[0]);
                    //_Temp1.Template2 = _Temp1.Template2.Replace("{User}", AnameArray[0]);
                    _Temp1.Template1 += "<tr>";
                    _Temp1.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata1.CompanyName}</td>";
                    _Temp1.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata1.MonthYear}</td>";
                    _Temp1.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata1.TaskId}</td>";
                    _Temp1.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata1.TaskName}</td>";
                    _Temp1.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata1.Duedateforsubmission}</td>";
                    _Temp1.Template1 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata1.Duedateforapproval}</td>";
                    _Temp1.Template1 += "</tr></table>";
                    _Temp1.Template1 += "<br/><table style=\"border-collapse: collapse; width: 100%;\">\r\n";
                    _Temp1.Template1 += "  <tr style=\"background-color: gray; font-weight: bold;\">\r\n";
                    _Temp1.Template1 += "    <td style=\"border: 0.5px solid black; padding: 8px; text-align: center;\">Link</td>\r\n";
                    _Temp1.Template1 += "    <td style=\"border: 0.5px solid black; padding: 8px; text-align: center;\">\r\n";
                    _Temp1.Template1 += "      <a href=\"https://ses.suzlon.com/GlobalCalendar/Login\">https://ses.suzlon.com/GlobalCalendar/Login</a>\r\n";
                    _Temp1.Template1 += "    </td>\r\n";
                    _Temp1.Template1 += "  </tr>\r\n"; 
                    _Temp1.Template1 += "</table>\r\n";
                    _Temp1.Template1 += "<br/>\r\n<p>\r\n<strong>Regards,<br/>\r\nGlobal Close Controller\r\n</strong>\r\n</p>";
                    _Temp1.Template1 += "<br/><span style=\"color: #777; display: block; text-align: center;\">Please do not reply to this email. Replies to this message are routed to an unmonitored mailbox.</span>";


                    //template.Template2 += "<tr>";
                    //template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.CompanyName}</td>";
                    //template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.MonthYear}</td>";
                    //template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.TaskId}</td>";
                    //template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.TaskName}</td>";
                    //template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.Duedateforsubmission}</td>";
                    //template.Template2 += $"<td style=\"border: 1px solid black; padding: 8px; text-align: left;\">{lstdata.Duedateforapproval}</td>";
                    //template.Template2 += "</tr></table>";
                    //template.Template2 += "<br/><table style=\"border-collapse: collapse; width: 100%;\">\r\n";
                    //template.Template2 += "  <tr style=\"background-color: gray; font-weight: bold;\">\r\n";
                    //template.Template2 += "    <td style=\"border: 0.5px solid black; padding: 8px; text-align: center;\">Link</td>\r\n";
                    //template.Template2 += "    <td style=\"border: 0.5px solid black; padding: 8px; text-align: center;\">\r\n";
                    //template.Template2 += "      <a href=\"https://ses.suzlon.com/GlobalCalendar/\">https://ses.suzlon.com/GlobalCalendar/</a>\r\n";
                    //template.Template2 += "    </td>\r\n";
                    //template.Template2 += "  </tr>\r\n";
                    //template.Template2 += "</table>\r\n";
                    //template.Template2 += "<br/>\r\n<p>\r\n<strong>Regards,<br/>\r\nGlobal Close Controller\r\n</strong>\r\n</p>";
                    //template.Template2 += "<br/><span style=\"color: #777; display: block; text-align: center;\">Please do not reply to this email. Replies to this message are routed to an unmonitored mailbox.</span>";

                    if (AppSettings.IsmailSendToActualUserEnabled)
                    {
                        _backgroundJobClient.Enqueue(() => EnqueueEmailJob("Snehal.mindnerves@suzlon.com", "sushant.mindnerves@suzlon.com", "Notification for tasks Query To Owner", _Temp1.Template1));
                    }
                    else
                    {
                        _backgroundJobClient.Enqueue(() => EnqueueEmailJob(UserEmail1, AdminEmail1, "Notification for tasks QTI", _Temp1.Template1));
                    }

                }
                TempData["SuccessMessage"] = "Data Sent QueryToOwner successfully!";
                return Json(new { data = "Sucess" });
            }
            catch (Exception ex)
            {
                return Json(new { data = $"{ex.Message}" });
            }
        }

//        public async Task<IActionResult> QueryOwner_Old(string Comment, int dtId, int TaskDocId)
//#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
//        {
//            try
//            {
//                TaskDetail objTask = new TaskDetail();
//                objTask.Id = dtId;
//                objTask.Comment = Comment;
//                objTask.TaskDocId = TaskDocId;
//#pragma warning disable CS8601 // Possible null reference assignment.
//                objTask.DomainId = Convert.ToString(HttpContext.Session.GetString("empCode"));
//#pragma warning restore CS8601 // Possible null reference assignment.
//                var EmailDetails = _repo.RejectApprover(objTask);
//                string Comment2 = "";
//                Comment2 = "Task Name : " + EmailDetails.TaskName + "<br/>" + "Feedback : " + objTask.Comment;
//                if (AppSettings.IsmailSendToActualUserEnabled)
//                {
//                    _backgroundJobClient.Enqueue(() => EnqueueEmailJob("Snehal.Mindnerves@suzlon.com", "Baishali.Biswas@suzlon.com", "REJECT APPROVER DURING REASON", Comment2));
//                }
//                else
//                {
//                    _backgroundJobClient.Enqueue(() => EnqueueEmailJob("Snehal.Mindnerves@suzlon.com", "Baishali.Biswas@suzlon.com", "REJECT APPROVER DURING REASON", Comment2));
//                }

//                /*              await Utility.SMTPService.SendEmail("Baishali.Biswas@suzlon.com,Snehal.Mindnerves@suzlon.com", "REJECT APPROVER DURING REASON", Comment2);*/
//                return Json(new { data = "Sucess" });
//            }
//            catch (Exception ex)
//            {
//                return Json(new { data = $"{ex.Message}" });
//            }
//        }

        public async Task<IActionResult> Upload(int param1, List<IFormFile> files)
        {
            List<FileDownloadView> lstdata = new List<FileDownloadView>();
            foreach (var file in files)
            {
                DTO.UploadFile upload = new DTO.UploadFile();
                upload.TaskId = param1;
                upload.TaskFileName = file.FileName;
                string ExsistsFile = _repo.CheckFileExsists(upload);
                if (!string.IsNullOrEmpty(ExsistsFile))
                {
                    await DocumentHelper.DeleteFileasync(ExsistsFile);
                }
                upload.TaskDocumnet = await DocumentHelper.UploadDocumentAsync(file);
                lstdata = _repo.GetFileList(upload);
            }


            if (lstdata.Count > 0)
            {
                return Json(new { data = lstdata });
            }
            return Json(new { data = "" });
        }

        public IActionResult DeleteDoc(int param1, int param2)
        {
            try
            {
                bool issucess = _repo.DeleteRecord(param1);
                if (issucess)
                {
                    var lst = _repo.GetUploadFileList(param2); //  param2 is  integer
                    if (lst.Count > 0)
                    {
                        return Json(new { data = lst });
                    }
                    else
                    {
                        return Json(new { data = "" });
                    }
                }
                else
                {
                    return Json(new { data = "" });
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public IActionResult GetDocumentDetailByTask(int id)
        {
            var lst = _repo.GetUploadFileList(id);

            if (lst.Count > 0)
            {
                return Json(new { data = lst });
            }
            return Json(new { data = "" });
        }

        public IActionResult GetAllComment(int id)
        {
            var lst = _repo.GetAllComment(id);
            if (lst.Count > 0)
            {
                return Json(new { data = lst });
            }
            return Json(new { data = "" });
        }

        public IActionResult Download(string fileName)
        {
            // Construct the full path to the file
            //string filePath = Path.Combine(@"D:\GlobalCalenderProject\GlobalCalendarUAT\GlobalCalendar.MVC\FileUpload", "uploads", fileName);
            // string filePath = Path.Combine(@"\\SELPUNNETSCH01\Suzlon_Inhouse_File_Server_UAT\GCC\", "uploads", fileName);
            //PROD PATH
            string filePath = Path.Combine(@"\\SELPUNNETSCH01\Suzlon_Inhouse_File_Server\Suzlon_Internal_Apps\GCC\", "uploads", fileName);
            if (System.IO.File.Exists(filePath))
            {
                // Return the file for download
                return PhysicalFile(filePath, "application/octet-stream", fileName);
            }
            else
            {
                // Return a 404 Not Found response
                return NotFound();
            }
        }

    }
}