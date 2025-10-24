using PRMS.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Script.Serialization;

namespace PRMS.BLL
{
    public class Patient_InfDto
    {
        PRMSEntities1 db;
        public Patient_InfDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public string Name { get; set; }
        public Nullable<int> Age { get; set; }
        public string Sex { get; set; }
        public string Contact { get; set; }

        public Patient_InfDto GetPatient(int id)
        {
            var Patient_Inf = new Patient_InfDto();
            var ObjInDb = db.Patient_Inf.FirstOrDefault(x => x.ID == id);
            if(Patient_Inf != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(ObjInDb);
                Patient_Inf = new JavaScriptSerializer().Deserialize<Patient_InfDto>(jsonString);
                return Patient_Inf;
            }
            return null;
        }

        public List<Patient_InfDto> GetPatient()
        {
            var Patient_Inf = new List<Patient_InfDto>();
            var obj = db.Patient_Inf.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(obj);
            Patient_Inf = new JavaScriptSerializer().Deserialize<List<Patient_InfDto>>(jsonString);
            return Patient_Inf;
        }

        public bool CreatePatient(Patient_InfDto patient_Inf)
        {
            var newPatient = new Patient_Inf
            {
                Name = patient_Inf.Name,
                Age = patient_Inf.Age,
                Sex = patient_Inf.Sex,
                Contact = patient_Inf.Contact,
            };
            db.Patient_Inf.Add(newPatient);
            var savedChanges = db.SaveChanges();
            return savedChanges > 0;
        }

        public bool UpdatePatient(Patient_InfDto patient_Inf)
        {
            Patient_Inf ObjInDb = db.Patient_Inf.FirstOrDefault(x => x.ID == patient_Inf.ID);
            if (ObjInDb != null){
                ObjInDb.Name = patient_Inf.Name;
                ObjInDb.Age = patient_Inf.Age;
                ObjInDb.Sex = patient_Inf.Sex;
                ObjInDb.Contact = patient_Inf.Contact;
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;   
        }

        public bool DeletePatient(int id)
        {
            var ObjInDb = db.Patient_Inf.FirstOrDefault(x =>x.ID == id);
            if (ObjInDb != null)
            {
                db.Patient_Inf.Remove(ObjInDb);
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }
    }
}
