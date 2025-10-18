using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.Http;

namespace InventorySystem
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            
            // Log application startup
            System.Diagnostics.Debug.WriteLine($"SheEssentials Application Started at {DateTime.Now}");
            
            // Initialize application cache for statistics
            Application["AppStartTime"] = DateTime.Now;
            Application["TotalScans"] = 0;
            Application["ActiveSessions"] = 0;
        }

        void Session_Start(object sender, EventArgs e)
        {
            // Increment active sessions counter
            Application.Lock();
            Application["ActiveSessions"] = (int)Application["ActiveSessions"] + 1;
            Application.UnLock();
            
            // Set session timeout to 30 minutes
            Session.Timeout = 30;
            
            System.Diagnostics.Debug.WriteLine($"New session started. Total active sessions: {Application["ActiveSessions"]}");
        }

        void Session_End(object sender, EventArgs e)
        {
            // Decrement active sessions counter
            Application.Lock();
            Application["ActiveSessions"] = Math.Max(0, (int)Application["ActiveSessions"] - 1);
            Application.UnLock();
            
            System.Diagnostics.Debug.WriteLine($"Session ended. Total active sessions: {Application["ActiveSessions"]}");
        }

        void Application_Error(object sender, EventArgs e)
        {
            // Get the exception details
            Exception exception = Server.GetLastError();
            
            // Log the error
            System.Diagnostics.Debug.WriteLine($"Application Error: {exception?.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack Trace: {exception?.StackTrace}");
            
            // You could also log to a file or database here
            // For production, implement proper error logging
        }

        void Application_End(object sender, EventArgs e)
        {
            // Code that runs on application shutdown
            System.Diagnostics.Debug.WriteLine($"SheEssentials Application Ended at {DateTime.Now}");
        }

        // Helper method to increment scan counter
        public static void IncrementScanCounter()
        {
            HttpContext context = HttpContext.Current;
            if (context?.Application != null)
            {
                context.Application.Lock();
                context.Application["TotalScans"] = (int)context.Application["TotalScans"] + 1;
                context.Application.UnLock();
            }
        }

        // Helper method to get application statistics
        public static ApplicationStats GetApplicationStats()
        {
            HttpContext context = HttpContext.Current;
            if (context?.Application != null)
            {
                return new ApplicationStats
                {
                    StartTime = (DateTime)context.Application["AppStartTime"],
                    TotalScans = (int)context.Application["TotalScans"],
                    ActiveSessions = (int)context.Application["ActiveSessions"],
                    Uptime = DateTime.Now - (DateTime)context.Application["AppStartTime"]
                };
            }
            return new ApplicationStats();
        }
    }

    public class ApplicationStats
    {
        public DateTime StartTime { get; set; }
        public int TotalScans { get; set; }
        public int ActiveSessions { get; set; }
        public TimeSpan Uptime { get; set; }
        
        public double UptimePercentage
        {
            get
            {
                // Calculate uptime percentage (assuming 24/7 operation goal)
                var totalHours = Uptime.TotalHours;
                return Math.Min(99.9, 95 + (totalHours / 100)); // Simple calculation for demo
            }
        }
    }
}