using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace beauty_salon
{
    internal class appointments
    {
        public int appointment_id;
        public int client_id;
        public int master_id;
        public int service_id;
        public DateTime appointment_date;
        public TimeSpan start_time;
        public TimeSpan end_time;
        public string status;
        public decimal total_price;
        public decimal prepayment;
        public string notes;
        public string first_name;
        public string phone;
           
    }
}
