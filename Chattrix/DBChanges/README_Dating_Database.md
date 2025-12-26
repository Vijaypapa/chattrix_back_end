# Dating Website Database Design for Chattrix

## Overview
This database design transforms your existing Chattrix project into a full-featured dating website similar to Tinder and Badoo. The database includes all essential features for modern dating platforms while maintaining compatibility with your existing .NET architecture.

## 🗄️ Database Features

### Core User Management
- **Users Table**: Extended user accounts with dating-specific fields
- **UserProfiles**: Comprehensive profile information (bio, preferences, lifestyle)
- **Locations**: Geographic data for location-based matching
- **UserPhotos**: Multiple photo support with verification

### Matching System
- **Swipes**: Like/Dislike/SuperLike functionality
- **Matches**: Automatic match creation when both users like each other
- **Location-based matching** with distance calculation
- **Compatibility algorithms** based on preferences

### Communication
- **Messages**: Direct messaging between matched users (text, image, GIF, sticker, voice)
- **Real-time messaging** capabilities
- **Message read status** tracking

### Premium Features
- **PremiumSubscriptions**: Multiple subscription tiers (Basic, Premium, Gold, Platinum)
- **PremiumFeatureUsage**: Track usage of premium features like:
  - Rewind (undo last swipe)
  - SuperLike (priority matching)
  - Boost (increased visibility)
  - See Who Liked You
  - Passport (change location)
  - Priority matching

### Safety & Verification
- **UserVerification**: Multiple verification methods (photo, phone, government ID)
- **UserReports**: Comprehensive reporting system for inappropriate behavior
- **Content moderation** and safety features
- **Profile verification** badges

### Analytics & Tracking
- **UserActivityLog**: Track user behavior and engagement
- **Performance metrics** for business intelligence
- **User retention** analysis
- **Feature usage** statistics

## 🚀 Getting Started

### 1. Database Setup
```sql
-- Run the complete script in MySQL
mysql -u your_username -p < dating_website_database.sql
```

### 2. Update Connection String
Update your `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=chattrix;Uid=your_username;Pwd=your_password;"
  }
}
```

