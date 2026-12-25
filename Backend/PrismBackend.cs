using System;
using System.Collections.Generic;
using PrismPortal.Desktop.Backend.Api;
using PrismPortal.Desktop.Core.States;

namespace PrismPortal.Desktop.Backend;

public static class PrismBackend
{
    public const string ADMIN_UID = SupabaseClient.ADMIN_UID;

    // Auth
    public static void Login(string email, string password, Action<string, string> onSuccess, Action<string, string, string> onNeedsCode, Action<string> onError) =>
        AuthApi.Login(email, password, onSuccess, onNeedsCode, onError);

    public static void Register(string username, string email, string password, Action<string, string, string> onNeedsCode, Action<string> onError) =>
        AuthApi.Register(username, email, password, onNeedsCode, onError);

    public static void VerifyRegisterCode(string userId, string username, string inputCode, Action<string, string> onVerified, Action<string> onError) =>
        AuthApi.VerifyRegisterCode(userId, username, inputCode, onVerified, onError);

    public static void ResetPasswordWithEngineCode(string email, string engineCode, string newPassword, Action<bool, string> onDone) =>
        AuthApi.ResetPasswordWithEngineCode(email, engineCode, newPassword, onDone);

    // Profile & Laws & Access
    public static void FetchUsernameById(string userId, Action<string> onSynced) => ProfileApi.FetchUsernameById(userId, onSynced);
    public static void FetchUserProfile(string username, Action<string, string, string> onLoaded) => ProfileApi.FetchUserProfile(username, onLoaded);
    public static void FetchUserAccess(string userId, Action<UserAccessInfo> onLoaded) => ProfileApi.FetchUserAccess(userId, onLoaded);
    public static void UpdateUserProfile(string oldUsername, string newUsername, string bio, string avatarBase64, Action<bool, string> onDone) =>
        ProfileApi.UpdateUserProfile(oldUsername, newUsername, bio, avatarBase64, onDone);
    public static void CheckLawsAccepted(string userId, Action<bool> onResult) => ProfileApi.CheckLawsAccepted(userId, onResult);
    public static void AcceptPrismLaws(string userId, Action<bool, string> onDone) => ProfileApi.AcceptPrismLaws(userId, onDone);
    public static void FetchFollowCounts(string username, Action<int, int> onLoaded) =>
        SocialApi.FetchFollowCounts(username, onLoaded);
    public static void ToggleFollow(string followerId, string followingId, Action<bool> onResult) =>
        SocialApi.ToggleFollow(followerId, followingId, onResult);

    // Social & DM
    public static void FetchMembers(string viewerId, Action<List<PrismMemberItem>> onLoaded, Action<string> onError) => SocialApi.FetchMembers(viewerId, onLoaded, onError);
    public static void FetchConversation(string userId, string partnerId, Action<List<DirectMessageItem>> onLoaded, Action<string> onError) => SocialApi.FetchConversation(userId, partnerId, onLoaded, onError);
    public static void SendMessage(string senderId, string receiverId, string content, Action<bool, string> onDone) => SocialApi.SendMessage(senderId, receiverId, content, onDone);
    public static void UpdatePresence(string userId, string state, string version = "2.0.2-desktop") => SocialApi.UpdatePresence(userId, state, version);
    public static void FetchLatestUnreadDm(string userId, Action<long, string, string> onNewDm) => SocialApi.FetchLatestUnreadDm(userId, onNewDm);

    // Content & Crash
    public static void FetchAnnouncements(Action<List<AnnouncementItem>> onLoaded, Action<string> onError) => ContentApi.FetchAnnouncements(onLoaded, onError);
    public static void MarkAnnouncementsSeen(List<long> ids, string username) => ContentApi.MarkAnnouncementsSeen(ids, username);
    public static void SubmitCrashReport(string username, string deviceInfo, string report, Action<bool, string> onDone) =>
        ContentApi.SubmitCrashReport(username, deviceInfo, report, onDone);

    // Admin
    public static void VerifyAdminPassword(string adminUid, string password, Action<bool, string> onDone) => AdminApi.VerifyAdminPassword(adminUid, password, onDone);
    public static void AdminFetchCodes(string adminUid, string adminPassword, Action<List<RegisterCodeItem>> onLoaded, Action<string> onError) => AdminApi.AdminFetchCodes(adminUid, adminPassword, onLoaded, onError);
    public static void AdminApproveUser(string adminUid, string adminPassword, long codeId, Action<bool, string> onDone) => AdminApi.AdminApproveUser(adminUid, adminPassword, codeId, onDone);
    public static void AdminPublishAnnouncement(string adminUid, string adminPassword, string tag, string title, string content, string date, Action<bool, string> onDone) =>
        AdminApi.AdminPublishAnnouncement(adminUid, adminPassword, tag, title, content, date, onDone);
    public static void AdminFetchUsers(string adminUid, string adminPassword, Action<List<AdminUserItem>> onLoaded, Action<string> onError) => AdminApi.AdminFetchUsers(adminUid, adminPassword, onLoaded, onError);
    public static void AdminManageUser(string adminUid, string adminPassword, string targetUid, string action, string value, Action<bool, string> onDone) =>
        AdminApi.AdminManageUser(adminUid, adminPassword, targetUid, action, value, onDone);
    public static void AdminFetchCrashReports(string adminUid, string adminPassword, Action<List<CrashReportItem>> onLoaded, Action<string> onError) =>
        AdminApi.AdminFetchCrashReports(adminUid, adminPassword, onLoaded, onError);
    public static void AdminPublishRelease(string adminUid, string adminPassword, string version, string apkUrl, string notes, int deadlineDays, Action<bool, string> onDone) =>
        AdminApi.AdminPublishRelease(adminUid, adminPassword, version, apkUrl, notes, deadlineDays, onDone);
}
