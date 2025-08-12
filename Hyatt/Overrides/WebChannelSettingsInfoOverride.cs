using CMS.ContentEngine;

namespace Hyatt
{
    public partial class WebChannelSettingsInfo
    {
        static WebChannelSettingsInfo()
        {
            TYPEINFO.ContinuousIntegrationSettings.Enabled = true;
            TYPEINFO.ParentObjectType = ChannelInfo.OBJECT_TYPE;
            TYPEINFO.ParentIDColumn = nameof(WebChannelSettingsChannelID);
        }
    }
}
