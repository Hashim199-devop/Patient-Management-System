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
    public class InstructionDto
    {
        PRMSEntities1 db;
        public InstructionDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public int PatientID { get; set; }
        public string Type { get; set; }
        public string Descrption { get; set; }
        public Nullable<System.DateTime> Create_Date { get; set; }
        public Nullable<System.DateTime> Update_Date { get; set; }

        public InstructionDto GetInstruction(int id)
        {
            var instruction = new InstructionDto();
            var objInDb = db.Instruction.FirstOrDefault(x => x.ID == id);
            if (objInDb != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(objInDb);
                instruction = new JavaScriptSerializer().Deserialize<InstructionDto>(jsonString);
                return instruction;
            }
            return null;
        }

        public List<InstructionDto> GetAllInstructions()
        {
            var instructions = new List<InstructionDto>();
            var objs = db.Instruction.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(objs);
            instructions = new JavaScriptSerializer().Deserialize<List<InstructionDto>>(jsonString);
            return instructions;
        }

        public bool CreateInstruction(InstructionDto instruction)
        {
            var newInstruction = new Instruction
            {
                PatientID = instruction.PatientID,
                Type = instruction.Type,
                Descrption = instruction.Descrption,
                Create_Date = instruction.Create_Date,
                Update_Date = instruction.Update_Date
            };
            db.Instruction.Add(newInstruction);
            var savedChanges = db.SaveChanges();
            return savedChanges > 0;
        }

        public bool UpdateInstruction(InstructionDto instruction)
        {
            Instruction objInDb = db.Instruction.FirstOrDefault(x => x.ID == instruction.ID);
            if (objInDb != null)
            {
                objInDb.Type = instruction.Type;
                objInDb.Descrption = instruction.Descrption;
                objInDb.Update_Date = instruction.Update_Date;
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            };
            return false;
        }

        public bool DeleteInstruction(int id)
        {
            var objInDb = db.Instruction.FirstOrDefault(x => x.ID == id);
            if (objInDb != null)
            {
                db.Instruction.Remove(objInDb);
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }
    }
}