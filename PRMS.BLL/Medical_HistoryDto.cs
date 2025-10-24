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
    public class Medical_HistoryDto
    {
        PRMSEntities1 db;
        public Medical_HistoryDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public int PatientID { get; set; }
        public string Medicine { get; set; }
        public string Chronic_Disease { get; set; }
        public string Allergy { get; set; }
        public string Surgery { get; set; }

        public Medical_HistoryDto GetMedical_History(int id)
        {
            var Medical_History = new Medical_HistoryDto();
            var ObjInDb = db.Medical_History.FirstOrDefault(x => x.ID == id);
            if (Medical_History != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(ObjInDb);
                Medical_History = new JavaScriptSerializer().Deserialize<Medical_HistoryDto>(jsonString);
                return Medical_History;
            }
            return null;
        }

        public List<Medical_HistoryDto> GetMedical_History()
        {
            var Medical_History = new List<Medical_HistoryDto>();
            var obj = db.Medical_History.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(obj);
            Medical_History = new JavaScriptSerializer().Deserialize<List<Medical_HistoryDto>>(jsonString);
            return Medical_History;
        }

        public bool CreateMedical_History(Medical_HistoryDto medical_History)
        {
            var newHistory = new Medical_History
            {
                PatientID = medical_History.PatientID,
                Medicine = medical_History.Medicine,
                Chronic_Disease = medical_History.Chronic_Disease,
                Allergy = medical_History.Allergy,
                Surgery = medical_History.Surgery
            };
            db.Medical_History.Add(newHistory);
            var savedChanges = db.SaveChanges();
            return savedChanges > 0;
        }

        public bool UpdateMedical_History(Medical_HistoryDto medical_History)
        {
            Medical_History ObjInDb = db.Medical_History.FirstOrDefault(x => x.ID == medical_History.ID);
            if (ObjInDb != null)
            {
                ObjInDb.Medicine = medical_History.Medicine;
                ObjInDb.Chronic_Disease = medical_History.Chronic_Disease;
                ObjInDb.Allergy = medical_History.Allergy;
                ObjInDb.Surgery = medical_History.Surgery;
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            };
            return false;
        }

        public bool DeleteMedical_History(int id)
        {
            var ObjInDb = db.Medical_History.FirstOrDefault(x => x.ID == id);
            if (ObjInDb != null)
            {
                db.Medical_History.Remove(ObjInDb);
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }
    }
}