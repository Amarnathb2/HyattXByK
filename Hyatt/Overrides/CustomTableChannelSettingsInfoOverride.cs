using CMS.ContentEngine;

namespace Hyatt
{
    public partial class CustomTableChannelSettingsInfo
    {
        static CustomTableChannelSettingsInfo()
        {
            TYPEINFO.ContinuousIntegrationSettings.Enabled = true;
            TYPEINFO.ParentObjectType = ChannelInfo.OBJECT_TYPE;
            TYPEINFO.ParentIDColumn = nameof(CustomTableChannelSettingsID);
        }
    }
}
