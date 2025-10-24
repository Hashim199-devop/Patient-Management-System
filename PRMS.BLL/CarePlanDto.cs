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
    public class CarePlanDto
    {
        PRMSEntities1 db;
        public CarePlanDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public int PatientID { get; set; }
        public int GuidelineID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> Create_Date { get; set; }
        public Nullable<System.DateTime> Update_Date { get; set; }

        public CarePlanDto GetCarePlan(int id)
        {
            var carePlan = new CarePlanDto();
            var objInDb = db.CarePlan.FirstOrDefault(x => x.ID == id);
            if (objInDb != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(objInDb);
                carePlan = new JavaScriptSerializer().Deserialize<CarePlanDto>(jsonString);
                return carePlan;
            }
            return null;
        }

        public List<CarePlanDto> GetCarePlans()
        {
            var carePlans = new List<CarePlanDto>();
            var objs = db.CarePlan.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(objs);
            carePlans = new JavaScriptSerializer().Deserialize<List<CarePlanDto>>(jsonString);
            return carePlans;
        }

        public bool CreateCarePlan(CarePlanDto carePlan)
        {
            var newCarePlan = new CarePlan
            {
                PatientID = carePlan.PatientID,
                GuidelineID = carePlan.GuidelineID,
                Name = carePlan.Name,
                Description = carePlan.Description,
                Create_Date = DateTime.Now,
                Update_Date = null
            };
            db.CarePlan.Add(newCarePlan);
            return db.SaveChanges() > 0;
        }

        public bool UpdateCarePlan(CarePlanDto carePlan)
        {
            CarePlan objInDb = db.CarePlan.FirstOrDefault(x => x.ID == carePlan.ID);
            if (objInDb != null)
            {
                objInDb.PatientID = carePlan.PatientID;
                objInDb.GuidelineID = carePlan.GuidelineID;
                objInDb.Name = carePlan.Name;
                objInDb.Description = carePlan.Description;
                objInDb.Update_Date = DateTime.Now;
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool DeleteCarePlan(int id)
        {
            var objInDb = db.CarePlan.FirstOrDefault(x => x.ID == id);
            if (objInDb != null)
            {
                db.CarePlan.Remove(objInDb);
                return db.SaveChanges() > 0;
            }
            return false;
        }
    }
}