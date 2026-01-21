using EvidenceMaster.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace EvidenceMaster.Controllers
{
    public class StaffController : ApiController
    {
        StafDbContext db = new StafDbContext();
        //Get
        public IHttpActionResult GetOrders()
        {
            var result = (from x in db.StaffMembers select x).ToList();
            return Json(result);
        }
        //Post
        public IHttpActionResult PostStaff(StaffRequest request)
        {
            if (request.Staff == null)
            {
                return BadRequest("Staff data is Missing");
            }
            Staff obj = request.Staff;
            byte[] imageFile = request.ImageFile;
            if (imageFile != null && imageFile.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + ".jpg";
                string filePath = Path.Combine("~/Images/", fileName);

                File.WriteAllBytes(HttpContext.Current.Server.MapPath(filePath), imageFile);
                obj.ImageUrl = filePath;
            }
            Staff staff = new Staff
            {
                StaffCode = obj.StaffCode,
                StartDate = obj.StartDate,
                StaffName = obj.StaffName,
                IsPermanent = obj.IsPermanent,
                ImageUrl = obj.ImageUrl,
            };
            db.StaffMembers.Add(staff);
            db.SaveChanges();
            var staffObj = db.StaffMembers.FirstOrDefault(x => x.StaffCode == obj.StaffCode);
            if (staffObj != null && obj.ProjectDetails != null)
            {
                foreach (var item in obj.ProjectDetails)
                {
                    ProjectDetail projectDetail = new ProjectDetail
                    {
                        StaffId = staffObj.StaffId,
                        ProjectId = item.ProjectId,
                    };
                    db.ProjectDetails.Add(projectDetail);
                }
            }
            db.SaveChanges();
            return Ok("Staff Saved Successfully");
        }

        //Update
        public IHttpActionResult PutStaff(int id, StaffRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request cannot be null.");
            }

            if (request.Staff == null)
            {
                return BadRequest("Staff data is missing.");
            }

            // Validate ID
            if (id != request.Staff.StaffId)
            {
                return BadRequest("ID mismatch.");
            }

            Staff staff = db.StaffMembers.FirstOrDefault(x => x.StaffId == id);

            if (staff == null)
            {
                return NotFound();
            }

            Staff obj = request.Staff;

            // Handle Image Upload
            if (request.ImageFile != null && request.ImageFile.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + ".jpg";

                // Use only folder name here (without ~)
                string relativeFolder = "Images";
                string absoluteFolderPath = HttpContext.Current.Server.MapPath("~/" + relativeFolder);

                if (!Directory.Exists(absoluteFolderPath))
                {
                    Directory.CreateDirectory(absoluteFolderPath);
                }

                string absoluteFilePath = Path.Combine(absoluteFolderPath, fileName);

                File.WriteAllBytes(absoluteFilePath, request.ImageFile);

                // Store relative path in DB
                obj.ImageUrl = "/" + relativeFolder + "/" + fileName;
            }

            // Update staff
            staff.StaffCode = obj.StaffCode;
            staff.StartDate = obj.StartDate;
            staff.StaffName = obj.StaffName;
            staff.IsPermanent = obj.IsPermanent;

            if (!string.IsNullOrEmpty(obj.ImageUrl))
            {
                staff.ImageUrl = obj.ImageUrl;
            }

            // Remove existing project details
            var existingProjectDetails = db.ProjectDetails.Where(x => x.StaffId == staff.StaffId).ToList();
            db.ProjectDetails.RemoveRange(existingProjectDetails);

            // Insert new project details
            if (obj.ProjectDetails != null)
            {
                foreach (var item in obj.ProjectDetails)
                {
                    db.ProjectDetails.Add(new ProjectDetail
                    {
                        StaffId = staff.StaffId,
                        ProjectId = item.ProjectId
                    });
                }
            }

            db.SaveChanges();

            return Ok("Successfully updated.");
        }
        //Delete
        public IHttpActionResult DeleteStaff(int id)
        {
            var staff = db.StaffMembers.Find(id);
            var projectDetails = db.ProjectDetails.Where(item => item.StaffId == id).ToList();
            foreach (var item in projectDetails)
            {
                db.ProjectDetails.Remove(item);
            }
            db.StaffMembers.Remove(staff);
            db.SaveChanges();
            return Ok("Successfully deleted.");
        }
    }
}
