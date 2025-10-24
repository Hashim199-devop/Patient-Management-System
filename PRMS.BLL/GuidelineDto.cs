using PRMS.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Script.Serialization;

namespace PRMS.BLL
{
    public class GuidelineDto
    {
        PRMSEntities1 db;
        public GuidelineDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public int ProtocolID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> Create_Date { get; set; }
        public Nullable<System.DateTime> Update_Date { get; set; }

        public GuidelineDto GetGuideline(int id)
        {
            var guideline = new GuidelineDto();
            var objInDb = db.Guideline.FirstOrDefault(x => x.ID == id);
            if (objInDb != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(objInDb);
                guideline = new JavaScriptSerializer().Deserialize<GuidelineDto>(jsonString);
                return guideline;
            }
            return null;
        }

        public List<GuidelineDto> GetGuidelines()
        {
            var guidelines = new List<GuidelineDto>();
            var objs = db.Guideline.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(objs);
            guidelines = new JavaScriptSerializer().Deserialize<List<GuidelineDto>>(jsonString);
            return guidelines;
        }

        public bool CreateGuideline(GuidelineDto guideline)
        {
            var newGuideline = new Guideline
            {
                ProtocolID = guideline.ProtocolID,
                Name = guideline.Name,
                Description = guideline.Description,
                Create_Date = DateTime.Now,
                Update_Date = null
            };
            db.Guideline.Add(newGuideline);
            return db.SaveChanges() > 0;
        }

        public bool UpdateGuideline(GuidelineDto guideline)
        {
            Guideline objInDb = db.Guideline.FirstOrDefault(x => x.ID == guideline.ID);
            if (objInDb != null)
            {
                objInDb.ProtocolID = guideline.ProtocolID;
                objInDb.Name = guideline.Name;
                objInDb.Description = guideline.Description;
                objInDb.Update_Date = DateTime.Now;
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool DeleteGuideline(int id)
        {
            var objInDb = db.Guideline.FirstOrDefault(x => x.ID == id);
            if (objInDb != null)
            {
                db.Guideline.Remove(objInDb);
                return db.SaveChanges() > 0;
            }
            return false;
        }
    }
}