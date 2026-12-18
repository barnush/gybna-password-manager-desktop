using System;

namespace gybna_password_manager_desktop
{
    public class ActivityLog
    {
        public long Id { get; set; }
        public long? UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string Event { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public DateTime CreatedAt { get; set; }

        public bool IsWarning
        {
            get { return Event == "login_failed" || Event == "login_locked"; }
        }
    }
}
