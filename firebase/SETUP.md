# Firebase Setup Instructions

## Step 1 - Create Firebase Project
1. Go to https://console.firebase.google.com
2. Create a new project named "SamTracks"
3. Enable Firestore Database (start in production mode)
4. Enable Firebase Storage
5. Enable Authentication (Email/Password provider)

## Step 2 - Service Account Key
1. In Firebase Console → Project Settings → Service Accounts
2. Click "Generate new private key"
3. Save the downloaded JSON as: `firebase/serviceAccountKey.json`

## Step 3 - Update appsettings.json
Replace the placeholder values in `appsettings.json`:
- `YOUR_FIREBASE_PROJECT_ID` → your actual Firebase project ID
- `YOUR_FIREBASE_WEB_API_KEY` → your Firebase web API key (from Project Settings → General)

## Step 4 - Firestore Collections
The app will auto-create collections on first use. Collections used:
- `products`       → iPhone listings
- `reviews`        → Customer reviews
- `team`           → Team members
- `contact`        → Contact details
- `hero`           → Hero section content
- `trackingPrice`  → Tracking service pricing
- `adminUsers`     → Admin user records

## Step 5 - Create First Admin User
1. Run the app
2. Go to /Admin/Login
3. Use the Firebase Console → Authentication → Add user (email/password)
4. Log in with those credentials

## Step 6 - Storage Rules (Firebase Console → Storage → Rules)
```
rules_version = '2';
service firebase.storage {
  match /b/{bucket}/o {
    match /products/{allPaths=**} {
      allow read: if true;
      allow write: if request.auth != null;
    }
    match /team/{allPaths=**} {
      allow read: if true;
      allow write: if request.auth != null;
    }
    match /hero/{allPaths=**} {
      allow read: if true;
      allow write: if request.auth != null;
    }
  }
}
```

## Step 7 - Firestore Rules (Firebase Console → Firestore → Rules)
```
rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {
    match /{document=**} {
      allow read: if true;
      allow write: if request.auth != null;
    }
  }
}
```
