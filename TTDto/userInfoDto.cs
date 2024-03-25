using System;
using TTDomain;
using TTDomain.Abstraction;

namespace TTDto
{
    public class userInfoDto
    {
        public string nickname { get; set; }
        public string unique_id { get; set; }
        public string signature { get; set; }
        public bool follow_status { get; set; }
        public int follower_count { get; set; }
        public string room_id { get; set; }
        public string followers_detail { get; set; }

        public T ConvertToPerson<T>()
        {
            bool isLive = room_id != null ? !room_id.Equals("0") : false;

            return (T)Activator.CreateInstance(typeof(T), new object[] { nickname, unique_id, - 1, follower_count, -1, isLive });
        }
    }
}