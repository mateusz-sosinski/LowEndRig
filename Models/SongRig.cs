using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace LowEndRig.Models
{
    public class SongRig
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Tuning { get; set; } = "Standard E";
        public int Bpm {  get; set; }
        public double AmpGain {  get; set; }
        public double AmpBass {  get; set; }
        public double AmpMid { get; set; }
        public double AmpTreble {  get; set; }
        public bool IsDropTuning {  get; set; }
        public DateTime LastPracticed { get; set; }
        public string? ImagePath {  get; set; } 
    }
}
