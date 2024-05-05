//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace TTDto
//{
//    public class UserSearchDto
//    {
//        public int type { get; set; }

//        public List<userInfoWrapperDto> user_list { get; set; }

//        public int cursor { get; set; }
//        public string input_keyword { get; set; }

//        public int has_more { get; set; }

//        public List<Person> ConvertToPeople()
//        {
//            List<Person> people = new List<Person>();

//            if (user_list != null)
//            {
//                foreach (var user in user_list)
//                {
//                    people.Add(user.user_info.ConvertToPerson<Person>());
//                }
//            }

//            return people;
//        }
//    }
//}
