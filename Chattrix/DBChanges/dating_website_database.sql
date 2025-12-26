-- =====================================================
-- Dating Website Database Script for Chattrix
-- Similar to Tinder and Badoo
-- =====================================================

-- Drop database if exists and create new one
DROP DATABASE IF EXISTS chattrix;
CREATE DATABASE chattrix;
USE chattrix;

-- =====================================================
-- Core User Tables
-- =====================================================

-- Users table (extended from existing)
CREATE TABLE Users (
    UserId INT PRIMARY KEY AUTO_INCREMENT,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender ENUM('Male', 'Female', 'Non-Binary', 'Other') NOT NULL,
    InterestedIn ENUM('Male', 'Female', 'Non-Binary', 'All') NOT NULL,
    PhoneNumber VARCHAR(20),
    IsEmailVerified BOOLEAN DEFAULT FALSE,
    IsPhoneVerified BOOLEAN DEFAULT FALSE,
    IsProfileComplete BOOLEAN DEFAULT FALSE,
    IsActive BOOLEAN DEFAULT TRUE,
    IsPremium BOOLEAN DEFAULT FALSE,
    LastActive DATETIME DEFAULT CURRENT_TIMESTAMP,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    DeletedAt DATETIME NULL,
    INDEX idx_email (Email),
    INDEX idx_username (Username),
    INDEX idx_gender_interested (Gender, InterestedIn),
    INDEX idx_location (LocationId),
    INDEX idx_active (IsActive, LastActive)
);

-- User Profiles table
CREATE TABLE UserProfiles (
    ProfileId INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    Bio TEXT,
    Height DECIMAL(5,2), -- in cm
    Weight DECIMAL(5,2), -- in kg
    BodyType ENUM('Slim', 'Athletic', 'Average', 'Curvy', 'Plus Size', 'Other'),
    HairColor ENUM('Black', 'Brown', 'Blonde', 'Red', 'Gray', 'Other'),
    EyeColor ENUM('Brown', 'Blue', 'Green', 'Hazel', 'Gray', 'Other'),
    Education ENUM('High School', 'Some College', 'Bachelor', 'Master', 'PhD', 'Other'),
    Occupation VARCHAR(100),
    Company VARCHAR(100),
    AnnualIncome ENUM('Under 25K', '25K-50K', '50K-75K', '75K-100K', '100K-150K', '150K+', 'Prefer not to say'),
    Smoking ENUM('Never', 'Occasionally', 'Regularly', 'Quitting', 'Prefer not to say'),
    Drinking ENUM('Never', 'Occasionally', 'Socially', 'Regularly', 'Prefer not to say'),
    Religion ENUM('Christianity', 'Islam', 'Hinduism', 'Buddhism', 'Judaism', 'Atheist', 'Agnostic', 'Other', 'Prefer not to say'),
    PoliticalViews ENUM('Liberal', 'Moderate', 'Conservative', 'Apolitical', 'Other', 'Prefer not to say'),
    HasChildren ENUM('No', 'Yes, living with me', 'Yes, not living with me', 'Prefer not to say'),
    WantChildren ENUM('No', 'Yes', 'Maybe', 'Prefer not to say'),
    Languages JSON, -- Array of languages spoken
    Interests JSON, -- Array of interests/hobbies
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    INDEX idx_userid (UserId)
);

-- Locations table
CREATE TABLE Locations (
    LocationId INT PRIMARY KEY AUTO_INCREMENT,
    City VARCHAR(100) NOT NULL,
    State VARCHAR(100),
    Country VARCHAR(100) NOT NULL,
    Latitude DECIMAL(10, 8),
    Longitude DECIMAL(11, 8),
    TimeZone VARCHAR(50),
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_city_state (City, State),
    INDEX idx_coordinates (Latitude, Longitude)
);

-- Add LocationId to Users table
ALTER TABLE Users ADD COLUMN LocationId INT;
ALTER TABLE Users ADD FOREIGN KEY (LocationId) REFERENCES Locations(LocationId);

-- =====================================================
-- Photos and Media
-- =====================================================

-- User Photos table
CREATE TABLE UserPhotos (
    PhotoId INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    PhotoUrl VARCHAR(500) NOT NULL,
    PhotoType ENUM('Profile', 'Gallery', 'Verification') DEFAULT 'Gallery',
    IsPrimary BOOLEAN DEFAULT FALSE,
    IsVerified BOOLEAN DEFAULT FALSE,
    OrderIndex INT DEFAULT 0,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    INDEX idx_userid (UserId),
    INDEX idx_primary (IsPrimary),
    INDEX idx_order (OrderIndex)
);

-- =====================================================
-- Matching and Swiping
-- =====================================================

-- Swipes table
CREATE TABLE Swipes (
    SwipeId INT PRIMARY KEY AUTO_INCREMENT,
    SwiperId INT NOT NULL,
    SwipedUserId INT NOT NULL,
    SwipeType ENUM('Like', 'Dislike', 'SuperLike') NOT NULL,
    SwipedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (SwiperId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (SwipedUserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    UNIQUE KEY unique_swipe (SwiperId, SwipedUserId),
    INDEX idx_swiper (SwiperId),
    INDEX idx_swiped (SwipedUserId),
    INDEX idx_swipe_type (SwipeType),
    INDEX idx_swiped_at (SwipedAt)
);

-- Matches table
CREATE TABLE Matches (
    MatchId INT PRIMARY KEY AUTO_INCREMENT,
    User1Id INT NOT NULL,
    User2Id INT NOT NULL,
    MatchedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    IsActive BOOLEAN DEFAULT TRUE,
    LastInteractionAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (User1Id) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (User2Id) REFERENCES Users(UserId) ON DELETE CASCADE,
    UNIQUE KEY unique_match (User1Id, User2Id),
    INDEX idx_user1 (User1Id),
    INDEX idx_user2 (User2Id),
    INDEX idx_active (IsActive),
    INDEX idx_matched_at (MatchedAt)
);

-- =====================================================
-- Messaging
-- =====================================================

-- Messages table (directly linked to Matches)
CREATE TABLE Messages (
    MessageId INT PRIMARY KEY AUTO_INCREMENT,
    MatchId INT NOT NULL,
    SenderId INT NOT NULL,
    MessageType ENUM('Text', 'Image', 'Gif', 'Sticker', 'Voice') DEFAULT 'Text',
    Content TEXT,
    MediaUrl VARCHAR(500),
    IsRead BOOLEAN DEFAULT FALSE,
    ReadAt DATETIME NULL,
    SentAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (MatchId) REFERENCES Matches(MatchId) ON DELETE CASCADE,
    FOREIGN KEY (SenderId) REFERENCES Users(UserId) ON DELETE CASCADE,
    INDEX idx_matchid (MatchId),
    INDEX idx_sender (SenderId),
    INDEX idx_sent_at (SentAt),
    INDEX idx_read (IsRead)
);

-- =====================================================
-- Premium Features
-- =====================================================

-- Premium Subscriptions table
CREATE TABLE PremiumSubscriptions (
    SubscriptionId INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    PlanType ENUM('Basic', 'Premium', 'Gold', 'Platinum') NOT NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    Amount DECIMAL(10, 2) NOT NULL,
    PaymentStatus ENUM('Pending', 'Completed', 'Failed', 'Refunded') DEFAULT 'Pending',
    AutoRenew BOOLEAN DEFAULT FALSE,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    INDEX idx_userid (UserId),
    INDEX idx_plan_type (PlanType),
    INDEX idx_end_date (EndDate),
    INDEX idx_payment_status (PaymentStatus)
);

-- Premium Features Usage table
CREATE TABLE PremiumFeatureUsage (
    UsageId INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    FeatureType ENUM('Rewind', 'SuperLike', 'Boost', 'SeeWhoLiked', 'Passport', 'Priority') NOT NULL,
    UsedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    INDEX idx_userid (UserId),
    INDEX idx_feature_type (FeatureType),
    INDEX idx_used_at (UsedAt)
);

-- =====================================================
-- Safety and Verification
-- =====================================================

-- User Verification table
CREATE TABLE UserVerification (
    VerificationId INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    VerificationType ENUM('Photo', 'Phone', 'Email', 'GovernmentID', 'SocialMedia') NOT NULL,
    VerificationStatus ENUM('Pending', 'Approved', 'Rejected') DEFAULT 'Pending',
    VerificationData JSON,
    SubmittedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    ReviewedAt DATETIME NULL,
    ReviewedBy INT NULL,
    Notes TEXT,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (ReviewedBy) REFERENCES Users(UserId) ON DELETE SET NULL,
    INDEX idx_userid (UserId),
    INDEX idx_status (VerificationStatus),
    INDEX idx_type (VerificationType)
);

-- Report Users table
CREATE TABLE UserReports (
    ReportId INT PRIMARY KEY AUTO_INCREMENT,
    ReporterId INT NOT NULL,
    ReportedUserId INT NOT NULL,
    ReportReason ENUM('Inappropriate', 'Spam', 'Fake', 'Harassment', 'Other') NOT NULL,
    ReportDescription TEXT,
    ReportStatus ENUM('Pending', 'UnderReview', 'Resolved', 'Dismissed') DEFAULT 'Pending',
    ReportedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    ResolvedAt DATETIME NULL,
    ResolvedBy INT NULL,
    ResolutionNotes TEXT,
    FOREIGN KEY (ReporterId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (ReportedUserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (ResolvedBy) REFERENCES Users(UserId) ON DELETE SET NULL,
    INDEX idx_reporter (ReporterId),
    INDEX idx_reported (ReportedUserId),
    INDEX idx_status (ReportStatus),
    INDEX idx_reported_at (ReportedAt)
);

-- =====================================================
-- Analytics and Tracking
-- =====================================================

-- User Activity Log table
CREATE TABLE UserActivityLog (
    LogId INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    ActivityType ENUM('Login', 'Logout', 'ProfileView', 'Swipe', 'Message', 'Match', 'PremiumUpgrade') NOT NULL,
    ActivityData JSON,
    IpAddress VARCHAR(45),
    UserAgent TEXT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    INDEX idx_userid (UserId),
    INDEX idx_activity_type (ActivityType),
    INDEX idx_created_at (CreatedAt)
);

-- =====================================================
-- Settings and Preferences
-- =====================================================

-- User Settings table
CREATE TABLE UserSettings (
    SettingId INT PRIMARY KEY AUTO_INCREMENT,
    UserId INT NOT NULL,
    SettingKey VARCHAR(100) NOT NULL,
    SettingValue TEXT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    UNIQUE KEY unique_user_setting (UserId, SettingKey),
    INDEX idx_userid (UserId),
    INDEX idx_setting_key (SettingKey)
);

-- =====================================================
-- Sample Data Insertion
-- =====================================================

-- Insert sample locations
INSERT INTO Locations (City, State, Country, Latitude, Longitude, TimeZone) VALUES
('New York', 'NY', 'USA', 40.7128, -74.0060, 'America/New_York'),
('Los Angeles', 'CA', 'USA', 34.0522, -118.2437, 'America/Los_Angeles'),
('London', 'England', 'UK', 51.5074, -0.1278, 'Europe/London'),
('Paris', 'Île-de-France', 'France', 48.8566, 2.3522, 'Europe/Paris'),
('Tokyo', 'Tokyo', 'Japan', 35.6762, 139.6503, 'Asia/Tokyo');

-- Insert sample users
INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName, DateOfBirth, Gender, InterestedIn, LocationId, IsEmailVerified, IsProfileComplete) VALUES
('john_doe', 'john@example.com', '$2a$12$hash', 'John', 'Doe', '1990-05-15', 'Male', 'Female', 1, TRUE, TRUE),
('jane_smith', 'jane@example.com', '$2a$12$hash', 'Jane', 'Smith', '1992-08-20', 'Female', 'Male', 2, TRUE, TRUE),
('mike_wilson', 'mike@example.com', '$2a$12$hash', 'Mike', 'Wilson', '1988-12-10', 'Male', 'Female', 3, TRUE, TRUE),
('sarah_jones', 'sarah@example.com', '$2a$12$hash', 'Sarah', 'Jones', '1995-03-25', 'Female', 'Male', 4, TRUE, TRUE);

-- Insert sample user profiles
INSERT INTO UserProfiles (UserId, Bio, Height, Weight, BodyType, Education, Occupation, Smoking, Drinking, Religion, HasChildren, WantChildren) VALUES
(1, 'Love hiking and coffee. Looking for someone to share adventures with!', 180.0, 75.0, 'Athletic', 'Bachelor', 'Software Engineer', 'Never', 'Socially', 'Atheist', 'No', 'Maybe'),
(2, 'Passionate about art and travel. Seeking genuine connection.', 165.0, 55.0, 'Slim', 'Master', 'Graphic Designer', 'Never', 'Occasionally', 'Agnostic', 'No', 'Yes'),
(3, 'Fitness enthusiast and food lover. Let\'s explore the city together!', 175.0, 80.0, 'Athletic', 'Bachelor', 'Personal Trainer', 'Never', 'Socially', 'Christianity', 'No', 'Yes'),
(4, 'Bookworm and nature lover. Looking for someone who values deep conversations.', 160.0, 52.0, 'Average', 'PhD', 'Research Scientist', 'Never', 'Never', 'Agnostic', 'No', 'Maybe');

-- Insert sample photos
INSERT INTO UserPhotos (UserId, PhotoUrl, PhotoType, IsPrimary, OrderIndex) VALUES
(1, 'https://example.com/photos/john1.jpg', 'Profile', TRUE, 1),
(1, 'https://example.com/photos/john2.jpg', 'Gallery', FALSE, 2),
(2, 'https://example.com/photos/jane1.jpg', 'Profile', TRUE, 1),
(2, 'https://example.com/photos/jane2.jpg', 'Gallery', FALSE, 2),
(3, 'https://example.com/photos/mike1.jpg', 'Profile', TRUE, 1),
(4, 'https://example.com/photos/sarah1.jpg', 'Profile', TRUE, 1);

-- =====================================================
-- Views for Common Queries
-- =====================================================

-- View for active users with basic info
CREATE VIEW ActiveUsers AS
SELECT 
    u.UserId,
    u.Username,
    u.FirstName,
    u.LastName,
    u.Gender,
    u.InterestedIn,
    u.IsPremium,
    u.LastActive,
    up.Bio,
    up.Height,
    up.BodyType,
    up.Education,
    up.Occupation,
    l.City,
    l.State,
    l.Country
FROM Users u
LEFT JOIN UserProfiles up ON u.UserId = up.UserId
LEFT JOIN Locations l ON u.LocationId = l.LocationId
WHERE u.IsActive = TRUE AND u.IsProfileComplete = TRUE;

-- View for potential matches
CREATE VIEW PotentialMatches AS
SELECT 
    u1.UserId as UserId,
    u2.UserId as PotentialMatchId,
    u2.FirstName,
    u2.LastName,
    u2.Gender,
    up2.Bio,
    up2.Height,
    up2.BodyType,
    up2.Education,
    up2.Occupation,
    l2.City,
    l2.State,
    l2.Country,
    ROUND(
        6371 * acos(
            cos(radians(l1.Latitude)) * cos(radians(l2.Latitude)) * 
            cos(radians(l2.Longitude) - radians(l1.Longitude)) + 
            sin(radians(l1.Latitude)) * sin(radians(l2.Latitude))
        ), 2
    ) as DistanceKm
FROM Users u1
JOIN Locations l1 ON u1.LocationId = l1.LocationId
JOIN Users u2 ON u2.LocationId = l2.LocationId
JOIN Locations l2 ON u2.LocationId = l2.LocationId
JOIN UserProfiles up2 ON u2.UserId = up2.UserId
WHERE u1.UserId != u2.UserId
AND u1.Gender = u2.InterestedIn
AND u2.Gender = u1.InterestedIn
AND u1.IsActive = TRUE
AND u2.IsActive = TRUE
AND u1.IsProfileComplete = TRUE
AND u2.IsProfileComplete = TRUE;

-- =====================================================
-- Stored Procedures
-- =====================================================

DELIMITER //

-- Procedure to create a new user with profile
CREATE PROCEDURE CreateUserWithProfile(
    IN p_username VARCHAR(50),
    IN p_email VARCHAR(100),
    IN p_password_hash VARCHAR(255),
    IN p_first_name VARCHAR(50),
    IN p_last_name VARCHAR(50),
    IN p_date_of_birth DATE,
    IN p_gender ENUM('Male', 'Female', 'Non-Binary', 'Other'),
    IN p_interested_in ENUM('Male', 'Female', 'Non-Binary', 'All'),
    IN p_location_id INT,
    IN p_bio TEXT,
    IN p_height DECIMAL(5,2),
    IN p_body_type ENUM('Slim', 'Athletic', 'Average', 'Curvy', 'Plus Size', 'Other')
)
BEGIN
    DECLARE new_user_id INT;
    
    START TRANSACTION;
    
    -- Insert user
    INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName, DateOfBirth, Gender, InterestedIn, LocationId)
    VALUES (p_username, p_email, p_password_hash, p_first_name, p_last_name, p_date_of_birth, p_gender, p_interested_in, p_location_id);
    
    SET new_user_id = LAST_INSERT_ID();
    
    -- Insert profile
    INSERT INTO UserProfiles (UserId, Bio, Height, BodyType)
    VALUES (new_user_id, p_bio, p_height, p_body_type);
    
    COMMIT;
    
    SELECT new_user_id as UserId;
END //

-- Procedure to get user matches
CREATE PROCEDURE GetUserMatches(IN p_user_id INT)
BEGIN
    SELECT 
        m.MatchId,
        m.MatchedAt,
        u.UserId,
        u.Username,
        u.FirstName,
        u.LastName,
        up.Bio,
        up.Height,
        up.BodyType,
        up.Occupation,
        l.City,
        l.State,
        l.Country,
        (SELECT COUNT(*) FROM Messages msg 
         WHERE msg.MatchId = m.MatchId) as MessageCount
    FROM Matches m
    JOIN Users u ON (m.User1Id = p_user_id AND m.User2Id = u.UserId) 
                  OR (m.User2Id = p_user_id AND m.User1Id = u.UserId)
    LEFT JOIN UserProfiles up ON u.UserId = up.UserId
    LEFT JOIN Locations l ON u.LocationId = l.LocationId
    WHERE m.IsActive = TRUE
    ORDER BY m.LastInteractionAt DESC;
END //

-- Procedure to record a swipe
CREATE PROCEDURE RecordSwipe(
    IN p_swiper_id INT,
    IN p_swiped_user_id INT,
    IN p_swipe_type ENUM('Like', 'Dislike', 'SuperLike')
)
BEGIN
    DECLARE swipe_exists INT DEFAULT 0;
    DECLARE is_match BOOLEAN DEFAULT FALSE;
    
    -- Check if swipe already exists
    SELECT COUNT(*) INTO swipe_exists FROM Swipes 
    WHERE SwiperId = p_swiper_id AND SwipedUserId = p_swiped_user_id;
    
    IF swipe_exists = 0 THEN
        -- Record the swipe
        INSERT INTO Swipes (SwiperId, SwipedUserId, SwipeType)
        VALUES (p_swiper_id, p_swiped_user_id, p_swipe_type);
        
        -- Check if it's a match (both users liked each other)
        IF p_swipe_type = 'Like' THEN
            SELECT COUNT(*) INTO is_match FROM Swipes 
            WHERE SwiperId = p_swiped_user_id AND SwipedUserId = p_swiper_id AND SwipeType = 'Like';
            
            IF is_match THEN
                -- Create match
                INSERT INTO Matches (User1Id, User2Id)
                VALUES (LEAST(p_swiper_id, p_swiped_user_id), GREATEST(p_swiper_id, p_swiped_user_id));
            END IF;
        END IF;
    END IF;
END //

DELIMITER ;

-- =====================================================
-- Triggers
-- =====================================================

DELIMITER //

-- Trigger to update user's last active time
CREATE TRIGGER UpdateLastActive
BEFORE UPDATE ON Users
FOR EACH ROW
BEGIN
    IF NEW.LastActive != OLD.LastActive THEN
        SET NEW.UpdatedAt = CURRENT_TIMESTAMP;
    END IF;
END //

-- Trigger to log user activity
CREATE TRIGGER LogUserActivity
AFTER INSERT ON Swipes
FOR EACH ROW
BEGIN
    INSERT INTO UserActivityLog (UserId, ActivityType, ActivityData)
    VALUES (NEW.SwiperId, 'Swipe', JSON_OBJECT('swipe_type', NEW.SwipeType, 'swiped_user_id', NEW.SwipedUserId));
END //

DELIMITER ;

-- =====================================================
-- Indexes for Performance
-- =====================================================

-- Composite indexes for better query performance
CREATE INDEX idx_users_gender_location ON Users(Gender, LocationId, IsActive);
CREATE INDEX idx_swipes_swiper_type ON Swipes(SwiperId, SwipeType, SwipedAt);
CREATE INDEX idx_matches_users_active ON Matches(User1Id, User2Id, IsActive);
CREATE INDEX idx_messages_match_time ON Messages(MatchId, SentAt);
CREATE INDEX idx_photos_user_primary ON UserPhotos(UserId, IsPrimary, OrderIndex);

-- =====================================================
-- Database Comments
-- =====================================================

-- Add comments to tables for documentation
ALTER TABLE Users COMMENT 'Main user accounts for the dating platform';
ALTER TABLE UserProfiles COMMENT 'Extended user profile information';
ALTER TABLE Locations COMMENT 'Geographic locations for user matching';
ALTER TABLE Swipes COMMENT 'User swipe actions (like/dislike/superlike)';
ALTER TABLE Matches COMMENT 'Successful matches between users';
ALTER TABLE Messages COMMENT 'Individual messages between matched users';
ALTER TABLE PremiumSubscriptions COMMENT 'User premium subscription details';
ALTER TABLE UserVerification COMMENT 'User verification and safety features';

-- =====================================================
-- Final Notes
-- =====================================================

/*
This database design includes:

1. **Core User Management**: Users, profiles, locations, photos
2. **Matching System**: Swipes, matches, compatibility
3. **Communication**: Conversations, messages, media sharing
4. **Premium Features**: Subscriptions, feature usage tracking
5. **Safety & Verification**: User verification, reporting system
6. **Analytics**: Activity logging, user behavior tracking
7. **Performance**: Optimized indexes, views, stored procedures

Key Features:
- Location-based matching with distance calculation
- Comprehensive user profiles with preferences
- Real-time messaging system
- Premium subscription management
- Safety and verification systems
- Activity tracking and analytics
- Optimized queries for performance

To use this database:
1. Run the script in MySQL
2. Update your connection string in appsettings.json
3. Modify your existing User entity to match the new structure
4. Update your repositories to use the new tables
*/
