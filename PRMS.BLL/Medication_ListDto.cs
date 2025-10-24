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
    public class Medication_ListDto
    {
        PRMSEntities1 db;
        public Medication_ListDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public int PatientID { get; set; }
        public string Name { get; set; }
        public string Dosage { get; set; }
        public string Dc_name { get; set; }

        public Medication_ListDto GetMedicine(int id)
        {
            var Medication_List = new Medication_ListDto();
            var ObjInDb = db.Medication_List.FirstOrDefault(x => x.ID ==  id);
            if(Medication_List  != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(ObjInDb);
                Medication_List = new JavaScriptSerializer().Deserialize<Medication_ListDto>(jsonString);
                return Medication_List;
            }
            return null;
        }

        public List<Medication_ListDto> GetMedicine()
        {
            var Medication_List = new List<Medication_ListDto>();
            var obj = db.Medication_List.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(obj);
            Medication_List = new JavaScriptSerializer().Deserialize<List<Medication_ListDto>>(jsonString);
            return Medication_List;
        }

        public bool CreateMedicine(Medication_ListDto medication_List)
        {
            var newMedicine = new Medication_List
            {
                PatientID = medication_List.PatientID,
                Name = medication_List.Name,
                Dosage = medication_List.Dosage,
                Dc_name = medication_List.Dc_name,
            };
            db.Medication_List.Add(newMedicine);
            var savedChanges = db.SaveChanges();
            return savedChanges > 0;
        }

        public bool UpdateMedicine(Medication_ListDto medication_List)
        {
            Medication_List ObjInDb = db.Medication_List.FirstOrDefault(x => x.ID ==  medication_List.ID);
            if (ObjInDb != null)
            {
                ObjInDb.Name = medication_List.Name;
                ObjInDb.Dosage = medication_List.Dosage;
                ObjInDb.Dc_name = medication_List.Dc_name;
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            };
            return false;
        }

        public bool DeleteMedicine(int id)
        {
            var ObjInDb = db.Medication_List.FirstOrDefault(x => x.ID == id);
            if (ObjInDb != null)
            {
                db.Medication_List.Remove(ObjInDb);
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }

    }
}
