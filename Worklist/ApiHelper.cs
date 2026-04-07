namespace Worklist
{
    public static class ApiHelper
    {
        // ================= CONFIG =================

        private static string BaseUrl { get; } = "https://localhost:7160/api";

        // 🔐 Internal token (fixed)
        private static string Token { get; } = "PACSAPI2026TEST";


        // ================= AUTH =================

        public static string GetLoginUrl(string username)
        {
            return $"{BaseUrl}/auth/login?username={Uri.EscapeDataString(username)}&token={Uri.EscapeDataString(Token)}";
        }

        public static string GetLogoutUrl(string userId)
        {
            return $"{BaseUrl}/auth/logout?userId={Uri.EscapeDataString(userId)}";
        }

        // ================= IMPORT =================

        public static string UploadMultipleEndPoint
        {
            get { return $"{BaseUrl}/import/upload-multiple"; }
        }

        public static string GetBatchTotalUrl(string userId, string batchGroupId)
        {
            return $"{BaseUrl}/import/batch-total?userId={Uri.EscapeDataString(userId)}&batchGroupId={Uri.EscapeDataString(batchGroupId)}";
        }

        public static string RemoveBatchUrl(string userId, string batchGroupId)
        {
            return $"{BaseUrl}/import/batch?userId={Uri.EscapeDataString(userId)}&batchGroupId={Uri.EscapeDataString(batchGroupId)}";
        }

        // ================= IMAGES =================

        public static string GetStudiesUrl(string userId)
        {
            return $"{BaseUrl}/image/studies?userId={Uri.EscapeDataString(userId)}";
        }

        public static string GetImagesUrl(string studyUid, string userId)
        {
            return $"{BaseUrl}/image/{Uri.EscapeDataString(studyUid)}?userId={Uri.EscapeDataString(userId)}";
        }

        public static string GetImageFileUrl(string sopUid, string userId)
        {
            return $"{BaseUrl}/image/file?sopUid={Uri.EscapeDataString(sopUid)}&userId={Uri.EscapeDataString(userId)}";
        }

        public static string DeleteAllUrl(string userId)
        {
            return $"{BaseUrl}/image/deleteall?userId={Uri.EscapeDataString(userId)}";
        }
    }

}
