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
    public class UserDto
    {
        PRMSEntities1 db;
        public UserDto()
        {
            db = new PRMSEntities1();
            db.Configuration.ProxyCreationEnabled = false;
        }
        public int ID { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public UserDto GetUser(int id)
        {
            var User = new UserDto();
            var ObjInDb = db.User.FirstOrDefault(x => x.ID == id);
            if (User != null)
            {
                var jsonString = new JavaScriptSerializer().Serialize(ObjInDb);
                User = new JavaScriptSerializer().Deserialize<UserDto>(jsonString);
                return User;
            }
            return null;
        }

        public List<UserDto> GetUser()
        {
            var User = new List<UserDto>();
            var obj = db.User.ToList();
            var jsonString = new JavaScriptSerializer().Serialize(obj);
            User = new JavaScriptSerializer().Deserialize<List<UserDto>>(jsonString);
            return User;
        }
        public bool CreateUser(UserDto user)
        
        {
            var newUser = new User
            {
                Name = user.Name,
                Password = user.Password,
                Role = user.Role,
            };
            db.User.Add(newUser);
            var savedChanges = db.SaveChanges();
            return savedChanges > 0;
        }

        public bool UpdateUser(UserDto user)
        {
            User ObjInDb = db.User.FirstOrDefault(x => x.ID == user.ID);
            if (ObjInDb != null)
            {
                ObjInDb.Name = user.Name;
                ObjInDb.Password = user.Password;
                ObjInDb.Role = user.Role;
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }

        public bool DeleteUser(int id)
        {
            var ObjInDb = db.User.FirstOrDefault(x => x.ID == id);
            if (ObjInDb != null)
            {
                db.User.Remove(ObjInDb);
                var savedChanges = db.SaveChanges();
                return savedChanges > 0;
            }
            return false;
        }
    }
}
