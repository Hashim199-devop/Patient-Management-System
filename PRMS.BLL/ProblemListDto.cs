using PRMS.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Script.Serialization;

namespace PRMS.BLL
{
    public class ProblemListDto
    {
        PRMSEntities1 db;
        public ProblemListDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public int PatientID { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public ProblemListDto GetProblem(int id)
        {
            var ProblemList = new ProblemListDto();
            var ObjInDb = db.ProblemLists.FirstOrDefault(x => x.ID == id);
            if (ProblemList != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(ObjInDb);
                ProblemList = new JavaScriptSerializer().Deserialize<ProblemListDto>(jsonString);
                return ProblemList;
            }
            return null;
        }

        public List<ProblemListDto> GetProblem()
        {
            var ProblemList = new List<ProblemListDto>();
            var obj = db.ProblemLists.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(obj);
            ProblemList = new JavaScriptSerializer().Deserialize<List<ProblemListDto>>(jsonString);
            return ProblemList;
        }

        public bool CreateProblem(ProblemListDto problemList)
        {
            var newProblem = new ProblemList
            {
                PatientID = problemList.PatientID,
                Description = problemList.Description,
                Status = problemList.Status,
            };
            db.ProblemLists.Add(newProblem);
            var savedChanges = db.SaveChanges();
            return savedChanges > 0;
        }

        public bool UpdateProblem(ProblemListDto problemList)
        {
            ProblemList ObjInDb = db.ProblemLists.FirstOrDefault(x => x.ID == problemList.ID);
            if(ObjInDb != null)
            {
                ObjInDb.Description = problemList.Description;
                ObjInDb.Status = problemList.Status;
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }

        public bool DeleteProblem(int id)
        {
            var ObjInDb = db.ProblemLists.FirstOrDefault(x =>x.ID == id);
            if (ObjInDb != null)
            {
                db.ProblemLists.Remove(ObjInDb);
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }
    }


}
