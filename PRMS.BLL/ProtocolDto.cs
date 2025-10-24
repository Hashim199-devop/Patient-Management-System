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
    public class ProtocolDto
    {
        PRMSEntities1 db;
        public ProtocolDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Nullable<System.DateTime> Create_Date { get; set; }
        public Nullable<System.DateTime> Update_Date { get; set; }

        public ProtocolDto GetProtocol(int id)
        {
            var protocol = new ProtocolDto();
            var objInDb = db.Protocol.FirstOrDefault(x => x.ID == id);
            if (objInDb != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(objInDb);
                protocol = new JavaScriptSerializer().Deserialize<ProtocolDto>(jsonString);
                return protocol;
            }
            return null;
        }

        public List<ProtocolDto> GetProtocol()
        {
            var protocols = new List<ProtocolDto>();
            var objs = db.Protocol.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(objs);
            protocols = new JavaScriptSerializer().Deserialize<List<ProtocolDto>>(jsonString);
            return protocols;
        }

        public bool CreateProtocol(ProtocolDto protocol)
        {
            var newProtocol = new Protocol
            {
                Name = protocol.Name,
                Description = protocol.Description,
                Create_Date = protocol.Create_Date,
                Update_Date = protocol.Update_Date
            };
            db.Protocol.Add(newProtocol);
            return db.SaveChanges() > 0;
        }

        public bool UpdateProtocol(ProtocolDto protocol)
        {
            Protocol objInDb = db.Protocol.FirstOrDefault(x => x.ID == protocol.ID);
            if (objInDb != null)
            {
                objInDb.Name = protocol.Name;
                objInDb.Description = protocol.Description;
                objInDb.Update_Date = DateTime.Now; // Auto-set update date
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool DeleteProtocol(int id)
        {
            var objInDb = db.Protocol.FirstOrDefault(x => x.ID == id);
            if (objInDb != null)
            {
                db.Protocol.Remove(objInDb);
                return db.SaveChanges() > 0;
            }
            return false;
        }
    }
}