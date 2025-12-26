-- =====================================================
-- Simplified Dating Website Database Script for Chattrix
-- Only 5 tables: locations, messages, userphotos, userprofiles, users
-- =====================================================

-- Drop database if exists and create new one
DROP DATABASE IF EXISTS chattrix;
CREATE DATABASE chattrix;
USE chattrix;

-- =====================================================
-- Core User Tables
-- =====================================================

-- Users table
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
    LocationId INT,
    INDEX idx_email (Email),
    INDEX idx_username (Username),
    INDEX idx_gender_interested (Gender, InterestedIn),
    INDEX idx_location (LocationId),
    INDEX idx_active (IsActive, LastActive)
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

-- Messages table
CREATE TABLE Messages (
    MessageId INT PRIMARY KEY AUTO_INCREMENT,
    SenderId INT NOT NULL,
    ReceiverId INT NOT NULL,
    MessageType ENUM('Text', 'Image', 'Gif', 'Sticker', 'Voice') DEFAULT 'Text',
    Content TEXT,
    MediaUrl VARCHAR(500),
    IsRead BOOLEAN DEFAULT FALSE,
    ReadAt DATETIME NULL,
    SentAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (SenderId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (ReceiverId) REFERENCES Users(UserId) ON DELETE CASCADE,
    INDEX idx_sender (SenderId),
    INDEX idx_receiver (ReceiverId),
    INDEX idx_sent_at (SentAt),
    INDEX idx_read (IsRead)
);

-- Add LocationId foreign key to Users table
ALTER TABLE Users ADD FOREIGN KEY (LocationId) REFERENCES Locations(LocationId);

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

-- Insert sample messages
INSERT INTO Messages (SenderId, ReceiverId, MessageType, Content, IsRead, SentAt) VALUES
(1, 2, 'Text', 'Hi Jane! I loved your profile. Would you like to grab coffee sometime?', FALSE, NOW()),
(2, 1, 'Text', 'Hi John! That sounds great! I\'d love to meet up.', FALSE, NOW()),
(3, 4, 'Text', 'Hey Sarah! Your profile caught my eye. Are you free this weekend?', FALSE, NOW());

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
-- Final Notes
-- =====================================================

/*
This simplified database design includes only 5 core tables:

1. **Users** - Main user accounts with dating-specific fields
2. **Locations** - Geographic data for location-based matching
3. **UserProfiles** - Extended user profile information
4. **UserPhotos** - Multiple photo support with verification
5. **Messages** - Direct messaging between users

Key Features:
- Location-based matching with distance calculation
- Comprehensive user profiles with preferences
- Multiple photo support
- Direct messaging system
- Optimized queries for performance

To use this database:
1. Run the script in MySQL
2. Update your connection string in appsettings.json
3. Use the simplified Entity Framework entities
4. Test with the included sample data
*/
