using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.Utility
{
    public static class SD
    {
        //cover type store procedure
        public const string Proc_GetCoverTypes = "SP_GetCoverTypes";
        public const string Proc_GetCoverType = "SP_GetCoverType";
        public const string Proc_DeleteCoverType = "SP_DeleteCoverType";
        public const string Proc_UpdateCoverType = "SP_UpdateCoverType";
        public const string Proc_CreateCoverType = "SP_CreateCoverType";
        //Roles 
        public const string role_Admin = "Admin";
        public const string role_Employee = "Emoployee";
        public const string role_Comapny = "Company";
        public const string role_Individual = "Individual";

        //sessions
        public const string Ss_CartSessionCount = "Cart Count Session";

        public static double GetPriceBasedQuantity(double quantity, double price, double price50, double price100)
        {
            if (quantity < 50)
            {
                return price;
            }
            else if (quantity < 100)
            {
                return price50;
            }
            else
            {
                return price100;
            }
        
        }
        //order Status
        public const string OrderStatusPending = "Pending";
        public const string OrderStatusApproved = "Approved";
        public const string OrderStatusInProgress = "Processing";
        public const string OrderStatusShipped = "Shipped";
        public const string OrderStatusCancelled = "Cancelled";
        public const string OrderStatusRefunded = "Refunded";

        //payment Status
        public const string PaymentStatusPending = "Pending";
        public const string PaymentStatusApproved= "Approved";
        public const string PaymentStatusDelay = "PaymentStatusDelay";
        public const string PaymentStatusRejected = "Rejected";

    }
}
