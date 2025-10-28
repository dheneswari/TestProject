using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject.Aggregator
{
    class MessagePayLoad
    {
        public object Message { get; set; }
        public string target { get; set; }
    }
    internal class MessageEvent : PubSubEvent<MessagePayLoad>
    {
    }
}
