
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DataAccess;

namespace Managers
{
    public class OfficerRecommendationManager
    {
        private readonly DB_Operation db = new DB_Operation();

        // 1. Get recommendations belonging to farmers assigned to this officer
        public DataTable GetRecommendations(int officerUserID)
        {
            string sql = @"
                SELECT
                    RH.RecommendationID AS RecommendationID,
                    RH.UserID,
                    RH.FieldID,
                    RH.RecommendedCrop AS CropName,
                    RH.Confidence AS ConfidenceScore,
                    RH.RecommendationDate AS CreatedAt,

                    RH.Nitrogen,
                    RH.Phosphorus,
                    RH.Potassium,
                    RH.SoilPH,
                    RH.Temperature,
                    RH.Humidity,
                    RH.Rainfall,

                    FL.FieldName,
                    FA.FarmName,
                    FA.District,

                    F.FarmerID,
                    F.FirstName,
                    F.LastName,

                    ISNULL(R.ReviewStatus, 'Pending') AS ReviewStatus,
                    R.Assessment,
                    R.OfficerComments,
                    R.AdditionalGuidance,
                    R.FollowUpRequired,
                    R.ReviewedAt

                FROM dbo.CropRecommendationHistory RH

                INNER JOIN dbo.Fields FL
                    ON RH.FieldID = FL.FieldID

                INNER JOIN dbo.Farms FA
                    ON FL.FarmID = FA.FarmID

                INNER JOIN dbo.Farmers F
                    ON FA.FarmerID = F.FarmerID
                   AND RH.UserID = F.UserID

                INNER JOIN dbo.OfficerFarmerAssignments A
                    ON F.FarmerID = A.FarmerID

                LEFT JOIN dbo.OfficerRecommendationReviews R
                    ON RH.RecommendationID = R.RecommendationID

                WHERE A.OfficerUserID = @OfficerUserID
                  AND A.IsActive = 1

                ORDER BY RH.RecommendationDate DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@OfficerUserID", officerUserID)
            };

            return db.GetTable(sql, parameters);
        }


        // 2. Get details of a selected recommendation
        public DataTable GetRecommendationDetails(
            int recommendationID,
            int officerUserID)
        {
            string sql = @"
                SELECT
                    RH.RecommendationID AS RecommendationID,
                    RH.UserID,
                    RH.FieldID,

                    RH.Confidence AS ConfidenceScore,
                    RH.RecommendationDate AS CreatedAt,
                    RH.RecommendedCrop AS CropName,

                    RH.Nitrogen,
                    RH.Phosphorus,
                    RH.Potassium,
                    RH.SoilPH,
                    RH.Temperature,
                    RH.Humidity,
                    RH.Rainfall,

                    FL.FieldName,
                    FL.SoilType,
                    FL.Area,

                    FA.FarmName,
                    FA.District,

                    F.FarmerID,
                    F.FirstName,
                    F.LastName,
                    F.Phone,

                    C.ScientificName,
                    C.GrowingPeriodDays,

                    ISNULL(R.ReviewStatus, 'Pending') AS ReviewStatus,
                    R.Assessment,
                    R.OfficerComments,
                    R.AdditionalGuidance,
                    R.FollowUpRequired,
                    R.ReviewedAt

                FROM dbo.CropRecommendationHistory RH

                INNER JOIN dbo.Fields FL
                    ON RH.FieldID = FL.FieldID

                INNER JOIN dbo.Farms FA
                    ON FL.FarmID = FA.FarmID

                INNER JOIN dbo.Farmers F
                    ON FA.FarmerID = F.FarmerID
                   AND RH.UserID = F.UserID

                INNER JOIN dbo.OfficerFarmerAssignments A
                    ON F.FarmerID = A.FarmerID

                LEFT JOIN dbo.Crops C
                    ON LOWER(LTRIM(RTRIM(C.CropName))) =
                       LOWER(LTRIM(RTRIM(RH.RecommendedCrop)))

                LEFT JOIN dbo.OfficerRecommendationReviews R
                    ON RH.RecommendationID = R.RecommendationID

                WHERE RH.RecommendationID = @RecommendationID
                  AND A.OfficerUserID = @OfficerUserID
                  AND A.IsActive = 1";

            SqlParameter[] parameters =
            {
                new SqlParameter("@RecommendationID", recommendationID),
                new SqlParameter("@OfficerUserID", officerUserID)
            };

            return db.GetTable(sql, parameters);
        }


        // 3. Save officer assessment and notify the farmer
        public bool SaveRecommendationReview(
            int recommendationID,
            int officerUserID,
            string assessment,
            string comments,
            string guidance,
            bool followUpRequired)
        {
            string sql = @"
                SET NOCOUNT ON;

                BEGIN TRY
                    BEGIN TRANSACTION;

                    DECLARE @FarmerUserID INT;

                    SELECT @FarmerUserID = RH.UserID
                    FROM dbo.CropRecommendationHistory RH

                    INNER JOIN dbo.Fields FL
                        ON RH.FieldID = FL.FieldID

                    INNER JOIN dbo.Farms FA
                        ON FL.FarmID = FA.FarmID

                    INNER JOIN dbo.Farmers F
                        ON FA.FarmerID = F.FarmerID
                       AND RH.UserID = F.UserID

                    INNER JOIN dbo.OfficerFarmerAssignments A
                        ON F.FarmerID = A.FarmerID

                    WHERE RH.RecommendationID = @RecommendationID
                      AND A.OfficerUserID = @OfficerUserID
                      AND A.IsActive = 1;

                    IF @FarmerUserID IS NULL
                    BEGIN
                        THROW 50001,
                            'Recommendation not found or officer is not assigned.',
                            1;
                    END;

                    UPDATE dbo.OfficerRecommendationReviews
                    SET
                        OfficerUserID = @OfficerUserID,
                        Assessment = @Assessment,
                        OfficerComments = @Comments,
                        AdditionalGuidance = @Guidance,
                        FollowUpRequired = @FollowUpRequired,
                        ReviewStatus = 'Guidance Provided',
                        ReviewedAt = GETDATE()
                    WHERE RecommendationID = @RecommendationID;

                    IF @@ROWCOUNT = 0
                    BEGIN
                        INSERT INTO dbo.OfficerRecommendationReviews
                        (
                            RecommendationID,
                            OfficerUserID,
                            Assessment,
                            OfficerComments,
                            AdditionalGuidance,
                            FollowUpRequired,
                            ReviewStatus,
                            ReviewedAt
                        )
                        VALUES
                        (
                            @RecommendationID,
                            @OfficerUserID,
                            @Assessment,
                            @Comments,
                            @Guidance,
                            @FollowUpRequired,
                            'Guidance Provided',
                            GETDATE()
                        );
                    END;

                    INSERT INTO dbo.Notifications
                    (
                        UserID,
                        Title,
                        Message,
                        NotificationType,
                        IsRead,
                        CreatedAt,
                        SenderUserID,
                        RecommendationID
                    )
                    VALUES
                    (
                        @FarmerUserID,
                        'Crop Recommendation Reviewed',
                        LEFT(
                            'Your crop recommendation has been reviewed. ' +
                            'Assessment: ' + @Assessment +
                            '. Open your notifications to view the officer comments and guidance.',
                            500
                        ),
                        'Recommendation Review',
                        0,
                        GETDATE(),
                        @OfficerUserID,
                        @RecommendationID
                    );

                    COMMIT TRANSACTION;

                    SELECT 1 AS SaveSuccess;
                END TRY

                BEGIN CATCH
                    IF @@TRANCOUNT > 0
                        ROLLBACK TRANSACTION;

                    THROW;
                END CATCH";

            SqlParameter[] parameters =
            {
                new SqlParameter("@RecommendationID", recommendationID),
                new SqlParameter("@OfficerUserID", officerUserID),
                new SqlParameter("@Assessment", assessment),
                new SqlParameter("@Comments", comments),
                new SqlParameter("@Guidance", guidance),
                new SqlParameter("@FollowUpRequired", followUpRequired)
            };

            object result = db.exeScalar(sql, parameters);

            return result != null &&
                   result != DBNull.Value &&
                   Convert.ToInt32(result) == 1;
        }
    }
}
