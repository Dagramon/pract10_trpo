using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace pract7_trpo.Classes
{
    public class Appointment
    {
        public string dateString { get; set; }
        public int doctor_id { get; set; }
        public string diagnosis { get; set; }
        public string recomendations { get; set; }

        [JsonIgnore]

        private DateTime date = DateTime.Now;
        public DateTime Date
        {
            get { return date; }
            set { date = value; dateString = date.ToString(); }
        }
    }
}
