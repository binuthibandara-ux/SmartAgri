using System;
using System.Collections.Generic;
using System.Text;

namespace Business
{
    public class LoginResponse
    {
     public bool Success { get; set; }
     public string Message { get; set; }

     public int UserID { get; set; }

     public int FarmerID { get; set; }

     public string FirstName { get; set; } = string.Empty;

     public string Username { get; set; } = string.Empty;

     public string Email { get; set; } = string.Empty;

     public string Role { get; set; } = string.Empty;

    }
}
