using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DataAccess;

namespace Managers
{
    public class NotificationManager
    {
        private readonly DB_Operation db = new DB_Operation();

        // Get notifications for a particular user
        public DataTable GetNotifications(int userID)
        {
            string sql = @"
                SELECT
                    NotificationID,
                    UserID,
                    Title,
                    Message,
                    NotificationType,
                    IsRead,
                    CreatedAt
                FROM Notifications
                WHERE UserID = @UserID
                ORDER BY CreatedAt DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@UserID", userID)
            };

            return db.GetTable(sql, parameters);
        }

        // Get notification summary

        public DataTable GetNotificationSummary(int userID)
        {
            string sql = @"
        SELECT
            (
                SELECT COUNT(*)
                FROM Notifications
                WHERE UserID = @UserID
            ) AS TotalNotifications,

            (
                SELECT COUNT(*)
                FROM Notifications
                WHERE UserID = @UserID
                  AND IsRead = 0
            ) AS UnreadNotifications,

            (
                SELECT COUNT(*)
                FROM Notifications
                WHERE SenderUserID = @UserID
                  AND NotificationType = 'Announcement'
            ) AS AnnouncementsSent";

            SqlParameter[] parameters =
            {
        new SqlParameter("@UserID", userID)
    };

            return db.GetTable(sql, parameters);
        }


        // Send announcement to all active farmers

        public int SendAnnouncement(
    string title,
    string message,
    int adminID,
    string recipientType,
    int recipientID)
        {
            string sql = @"
        INSERT INTO Notifications
        (
            UserID,
            SenderUserID,
            ParentNotificationID,
            Title,
            Message,
            NotificationType,
            IsRead,
            CreatedAt
        )
        SELECT
            U.UserID,
            @AdminID,
            NULL,
            @Title,
            @Message,
            'Announcement',
            0,
            GETDATE()
        FROM Users U
        WHERE U.IsActive = 1
          AND
          (
              (@RecipientType = 'ALL_FARMERS'
               AND U.Role = 'Farmer')

              OR

              (@RecipientType = 'ALL_OFFICERS'
               AND U.Role = 'AgriculturalOfficer')

              OR

              (@RecipientType = 'INDIVIDUAL'
               AND U.UserID = @RecipientID
               AND U.Role IN ('Farmer', 'AgriculturalOfficer'))
          )
          AND EXISTS
          (
              SELECT 1
              FROM Users A
              WHERE A.UserID = @AdminID
                AND A.Role = 'Admin'
                AND A.IsActive = 1
          )";

            SqlParameter[] parameters =
            {
        new SqlParameter("@AdminID", adminID),
        new SqlParameter("@Title", title),
        new SqlParameter("@Message", message),
        new SqlParameter("@RecipientType", recipientType),
        new SqlParameter("@RecipientID", recipientID)
    };

            return db.exeQuery(sql, parameters);
        }

        // Mark one notification as read
        public bool MarkAsRead(int notificationID, int userID)
        {
            string sql = @"
                UPDATE Notifications
                SET IsRead = 1
                WHERE NotificationID = @NotificationID
                  AND UserID = @UserID
                  AND IsRead = 0";

            SqlParameter[] parameters =
            {
                new SqlParameter("@NotificationID", notificationID),
                new SqlParameter("@UserID", userID)
            };

            return db.exeQuery(sql, parameters) > 0;
        }

        // Mark all notifications as read
        public int MarkAllAsRead(int userID)
        {
            string sql = @"
                UPDATE Notifications
                SET IsRead = 1
                WHERE UserID = @UserID
                  AND IsRead = 0";

            SqlParameter[] parameters =
            {
                new SqlParameter("@UserID", userID)
            };

            return db.exeQuery(sql, parameters);
        }



        // Get active Admin and Officer accounts
        public DataTable GetMessageRecipients()
        {
            string sql = @"
        SELECT UserID, Username, Role
        FROM Users
        WHERE Role IN ('Admin', 'AgriculturalOfficer')
          AND IsActive = 1
        ORDER BY Role, Username";

            return db.GetTable(sql, null);
        }



        // Farmer sends a report to the Agricultural Officer(s)
        // assigned to the farmer's district.
        public bool SendFarmerReport(
            int farmerID,
            string title,
            string message)
        {
            string sql = @"
        INSERT INTO Notifications
        (
            UserID,
            SenderUserID,
            ParentNotificationID,
            Title,
            Message,
            NotificationType,
            IsRead,
            CreatedAt
        )
        SELECT
            OfficerUser.UserID,
            @FarmerID,
            NULL,
            @Title,
            @Message,
            'Report',
            0,
            GETDATE()
        FROM Farmers F
        INNER JOIN Users FarmerUser
            ON FarmerUser.UserID = F.UserID
        INNER JOIN Officers O
            ON LOWER(LTRIM(RTRIM(F.District))) =
               LOWER(LTRIM(RTRIM(O.District)))
        INNER JOIN Users OfficerUser
            ON OfficerUser.UserID = O.UserID
        WHERE F.UserID = @FarmerID
          AND FarmerUser.Role = 'Farmer'
          AND FarmerUser.IsActive = 1
          AND OfficerUser.Role = 'AgriculturalOfficer'
          AND OfficerUser.IsActive = 1
          AND F.District IS NOT NULL
          AND O.District IS NOT NULL";

            SqlParameter[] parameters =
            {
        new SqlParameter("@FarmerID", farmerID),
        new SqlParameter("@Title", title),
        new SqlParameter("@Message", message)
    };

            return db.exeQuery(sql, parameters) > 0;
        }



        // Get reports received by the logged-in Agricultural Officer
        public DataTable GetFarmerReports(int receiverID)
        {
            string sql = @"
        SELECT
            n.NotificationID,
            n.SenderUserID,
            n.UserID,
            n.Title,
            n.Message,
            n.NotificationType,
            n.IsRead,
            n.CreatedAt,
            u.Username AS SenderUsername,
            u.Email AS SenderEmail
        FROM Notifications n
        INNER JOIN Users u
            ON n.SenderUserID = u.UserID
        WHERE n.UserID = @UserID
          AND n.NotificationType = 'Report'
        ORDER BY n.CreatedAt DESC";

            SqlParameter[] parameters =
            {
        new SqlParameter("@UserID", receiverID)
    };

            return db.GetTable(sql, parameters);
        }

        // Farmer views reports they have sent
        public DataTable GetSentReports(int farmerID)
        {
            string sql = @"
        SELECT
            n.NotificationID,
            n.UserID AS ReceiverID,
            n.Title,
            n.Message,
            n.IsRead,
            n.CreatedAt,
            u.Username AS ReceiverUsername,
            u.Role AS ReceiverRole
        FROM Notifications n
        INNER JOIN Users u
            ON n.UserID = u.UserID
        WHERE n.SenderUserID = @FarmerID
          AND n.NotificationType = 'Report'
        ORDER BY n.CreatedAt DESC";

            SqlParameter[] parameters =
            {
        new SqlParameter("@FarmerID", farmerID)
    };

            return db.GetTable(sql, parameters);
        }


        // Farmer receives replies and announcements
        public DataTable GetFarmerInbox(int farmerID)
        {
            string sql = @"
        SELECT
            n.NotificationID,
            n.SenderUserID,
            n.ParentNotificationID,
            n.Title,
            n.Message,
            n.NotificationType,
            n.IsRead,
            n.CreatedAt,
            u.Username AS SenderUsername,
            u.Role AS SenderRole
        FROM Notifications n
        LEFT JOIN Users u
            ON n.SenderUserID = u.UserID
        WHERE n.UserID = @FarmerID
          AND n.NotificationType IN ('Reply', 'Announcement')
        ORDER BY n.CreatedAt DESC";

            SqlParameter[] parameters =
            {
        new SqlParameter("@FarmerID", farmerID)
    };

            return db.GetTable(sql, parameters);
        }


        // Admin or Officer replies to a farmer's report
        public bool SendReply(
            int parentNotificationID,
            int senderID,
            string replyMessage)
        {
            string sql = @"
        INSERT INTO Notifications
        (
            UserID,
            SenderUserID,
            ParentNotificationID,
            Title,
            Message,
            NotificationType,
            IsRead,
            CreatedAt
        )
        SELECT
            original.SenderUserID,
            @SenderID,
            original.NotificationID,
            original.Title,
            @ReplyMessage,
            'Reply',
            0,
            GETDATE()
        FROM Notifications original
        INNER JOIN Users sender
            ON sender.UserID = @SenderID
        INNER JOIN Users farmer
            ON farmer.UserID = original.SenderUserID
        WHERE original.NotificationID = @ParentID
          AND original.UserID = @SenderID
          AND original.NotificationType = 'Report'
          AND sender.Role IN ('Admin', 'AgriculturalOfficer')
          AND sender.IsActive = 1
          AND farmer.Role = 'Farmer'
          AND farmer.IsActive = 1";

            SqlParameter[] parameters =
            {
        new SqlParameter("@ParentID", parentNotificationID),
        new SqlParameter("@SenderID", senderID),
        new SqlParameter("@ReplyMessage", replyMessage)
    };

            return db.exeQuery(sql, parameters) > 0;
        }


        // Mark a farmer report or reply as read
        public bool MarkMessageAsRead(int notificationID, int userID)
        {
            string sql = @"
        UPDATE Notifications
        SET IsRead = 1
        WHERE NotificationID = @NotificationID
          AND UserID = @UserID
          AND IsRead = 0";

            SqlParameter[] parameters =
            {
        new SqlParameter("@NotificationID", notificationID),
        new SqlParameter("@UserID", userID)
    };

            return db.exeQuery(sql, parameters) > 0;
        }

        // Get active Farmers and Agricultural Officers
        public DataTable GetAnnouncementRecipients()
        {
            string sql = @"
        SELECT UserID, Username, Role
        FROM Users
        WHERE Role IN ('Farmer', 'AgriculturalOfficer')
          AND IsActive = 1
        ORDER BY Role, Username";

            return db.GetTable(sql, null);
        }

        public DataTable GetDistrictOfficers(int farmerUserID)
        {
            string sql = @"
        SELECT DISTINCT
            O.UserID,
            O.FirstName,
            O.LastName,
            O.District
        FROM Farmers F
        INNER JOIN Officers O
            ON LOWER(LTRIM(RTRIM(F.District))) =
               LOWER(LTRIM(RTRIM(O.District)))
        INNER JOIN Users U
            ON U.UserID = O.UserID
        WHERE F.UserID = @FarmerID
          AND U.Role = 'AgriculturalOfficer'
          AND U.IsActive = 1
          AND F.District IS NOT NULL
          AND O.District IS NOT NULL";

            SqlParameter[] parameters =
            {
        new SqlParameter("@FarmerID", farmerUserID)
    };

            return db.GetTable(sql, parameters);
        }

    }
}