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
    public class Family_HistoryDto
    {
        PRMSEntities1 db;
        public Family_HistoryDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public int PatientID { get; set; }
        public string Disease { get; set; }
        public string Relation { get; set; }

        public Family_HistoryDto GetFamily_History(int id)
        {
            var familyHistory = new Family_HistoryDto();
            var ObjInDb = db.Family_History.FirstOrDefault(x => x.ID == id);
            if (ObjInDb != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(ObjInDb);
                familyHistory = new JavaScriptSerializer().Deserialize<Family_HistoryDto>(jsonString);
                return familyHistory;
            }
            return null;
        }

        public List<Family_HistoryDto> GetFamily_History()
        {
            var familyHistories = new List<Family_HistoryDto>();
            var obj = db.Family_History.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(obj);
            familyHistories = new JavaScriptSerializer().Deserialize<List<Family_HistoryDto>>(jsonString);
            return familyHistories;
        }

        public bool CreateFamily_History(Family_HistoryDto family_History)
        {
            var newFamilyHistory = new Family_History
            {
                PatientID = family_History.PatientID,
                Disease = family_History.Disease,
                Relation = family_History.Relation
            };
            db.Family_History.Add(newFamilyHistory);
            var savedChanges = db.SaveChanges();
            return savedChanges > 0;
        }

        public bool UpdateFamily_History(Family_HistoryDto family_History)
        {
            Family_History ObjInDb = db.Family_History.FirstOrDefault(x => x.ID == family_History.ID);
            if (ObjInDb != null)
            {
                ObjInDb.Disease = family_History.Disease;
                ObjInDb.Relation = family_History.Relation;
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            };
            return false;
        }

        public bool DeleteFamily_History(int id)
        {
            var ObjInDb = db.Family_History.FirstOrDefault(x => x.ID == id);
            if (ObjInDb != null)
            {
                db.Family_History.Remove(ObjInDb);
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }
    }
}