using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PomodoroTimer.Models
{
    public class WorkResult
    {
        public int Id { get; set; }
        public int TotalTime { get; set; }
        public DateOnly Date { get; set; } 
        public void AddTime(int timeToAdd)
        {
            TotalTime += timeToAdd;
        }

    }
}
