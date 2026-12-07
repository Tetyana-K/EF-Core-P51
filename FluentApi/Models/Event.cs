using System;
using System.Collections.Generic;
using System.Text;

namespace FluentApi.Models
{
    enum EventType { Online, Offline}
    internal class Event
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string Description { get; set; } = String.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsCanceled { get; set; }
        public EventType EventType { get; set; }
    }
}
