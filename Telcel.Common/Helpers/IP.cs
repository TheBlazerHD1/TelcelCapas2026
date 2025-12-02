using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Telcel.Common.Helpers
{
    public static class IP
    {
        public static string GetIP()
        {
            string localIP = "";
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    localIP = ip.ToString();
                    break;
                }
            }
            return localIP;
        }
    }
}
