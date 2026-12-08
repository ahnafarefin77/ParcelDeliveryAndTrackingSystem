using System;

namespace ParcelDeliveryAndTrackingSystem.Models
{
    public abstract class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public abstract string GetDashboardTitle();
    }

    public class AdminUser : User
    {
        public override string GetDashboardTitle() => "Super Admin Dashboard - " + FullName;
    }

    public class CustomerUser : User
    {
        public override string GetDashboardTitle() => "Customer Portal - " + FullName;
    }

    public class RiderUser : User
    {
        public override string GetDashboardTitle() => "Delivery Rider Panel - " + FullName;
    }

    public static class UserSession
    {
        public static User CurrentUser { get; set; }
    }
}
