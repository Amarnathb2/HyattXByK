using CMS.ContentEngine;

namespace Hyatt
{

    public partial class StateChannelSettingInfo
    {
        static StateChannelSettingInfo()
        {
            TYPEINFO.ContinuousIntegrationSettings.Enabled = true;
            TYPEINFO.ParentObjectType = ChannelInfo.OBJECT_TYPE;
            TYPEINFO.ParentIDColumn = nameof(StateChannelSettingId);
        }
    }
}
