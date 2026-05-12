namespace InstaUp.Domain.Entities
{
    public static class InstagramPermission
    {
        public const string InstagramBasic = "instagram_basic";
        public const string InstagramManageMessages = "instagram_manage_messages";
        public const string PagesManageMetadata = "pages_manage_metadata";
        public const string PagesShowListing = "pages_show_listing";
        public const string PagesReadEngagement = "pages_read_engagement";
        public const string InstagramContentPublish = "instagram_content_publish";
        
        public static readonly string[] BasicPermissions = 
        {
            InstagramBasic,
            PagesManageMetadata
        };
        
        public static readonly string[] DmPermissions = 
        {
            InstagramBasic,
            InstagramManageMessages,
            PagesManageMetadata
        };
        
        public static readonly string[] FullPermissions = 
        {
            InstagramBasic,
            InstagramManageMessages,
            PagesManageMetadata,
            PagesShowListing,
            PagesReadEngagement,
            InstagramContentPublish
        };
    }
}
