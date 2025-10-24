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
    public class NotesDto
    {
        PRMSEntities1 db;
        public NotesDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public int PatientID { get; set; }
        public string Type { get; set; }
        public string Descrption { get; set; }
        public Nullable<System.DateTime> Create_Date { get; set; }

        public NotesDto GetNotes(int id)
        {
            var note = new NotesDto();
            var objInDb = db.Notes.FirstOrDefault(x => x.ID == id);
            if (objInDb != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(objInDb);
                note = new JavaScriptSerializer().Deserialize<NotesDto>(jsonString);
                return note;
            }
            return null;
        }

        public List<NotesDto> GetNotes()
        {
            var notes = new List<NotesDto>();
            var objs = db.Notes.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(objs);
            notes = new JavaScriptSerializer().Deserialize<List<NotesDto>>(jsonString);
            return notes;
        }

        public bool CreateNotes(NotesDto note)
        {
            var newNote = new Notes
            {
                PatientID = note.PatientID,
                Type = note.Type,
                Descrption = note.Descrption,
                Create_Date = DateTime.Now
            };
            db.Notes.Add(newNote);
            return db.SaveChanges() > 0;
        }

        public bool UpdateNotes(NotesDto note)
        {
            Notes objInDb = db.Notes.FirstOrDefault(x => x.ID == note.ID);
            if (objInDb != null)
            {
                objInDb.Type = note.Type;
                objInDb.Descrption = note.Descrption;
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool DeleteNotes(int id)
        {
            var objInDb = db.Notes.FirstOrDefault(x => x.ID == id);
            if (objInDb != null)
            {
                db.Notes.Remove(objInDb);
                return db.SaveChanges() > 0;
            }
            return false;
        }
    }
}