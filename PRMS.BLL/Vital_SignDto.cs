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
    public class Vital_SignDto
    {
        PRMSEntities1 db;
        public Vital_SignDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public int PatientID { get; set; }
        public string BP { get; set; }
        public string Heart_Rate { get; set; }
        public string Temp { get; set; }

        public Vital_SignDto GetVital_Sign(int id)
        {
            var vitalSign = new Vital_SignDto();
            var ObjInDb = db.Vital_Sign.FirstOrDefault(x => x.ID == id);
            if (ObjInDb != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(ObjInDb);
                vitalSign = new JavaScriptSerializer().Deserialize<Vital_SignDto>(jsonString);
                return vitalSign;
            }
            return null;
        }

        public List<Vital_SignDto> GetVital_Sign()
        {
            var vitalSigns = new List<Vital_SignDto>();
            var obj = db.Vital_Sign.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(obj);
            vitalSigns = new JavaScriptSerializer().Deserialize<List<Vital_SignDto>>(jsonString);
            return vitalSigns;
        }

        public bool CreateVital_Sign(Vital_SignDto vital_Sign)
        {
            var newVitalSign = new Vital_Sign
            {
                PatientID = vital_Sign.PatientID,
                BP = vital_Sign.BP,
                Heart_Rate = vital_Sign.Heart_Rate,
                Temp = vital_Sign.Temp
            };
            db.Vital_Sign.Add(newVitalSign);
            var savedChanges = db.SaveChanges();
            return savedChanges > 0;
        }

        public bool UpdateVital_Sign(Vital_SignDto vital_Sign)
        {
            Vital_Sign ObjInDb = db.Vital_Sign.FirstOrDefault(x => x.ID == vital_Sign.ID);
            if (ObjInDb != null)
            {
                ObjInDb.BP = vital_Sign.BP;
                ObjInDb.Heart_Rate = vital_Sign.Heart_Rate;
                ObjInDb.Temp = vital_Sign.Temp;
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            };
            return false;
        }

        public bool DeleteVital_Sign(int id)
        {
            var ObjInDb = db.Vital_Sign.FirstOrDefault(x => x.ID == id);
            if (ObjInDb != null)
            {
                db.Vital_Sign.Remove(ObjInDb);
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }
    }
}