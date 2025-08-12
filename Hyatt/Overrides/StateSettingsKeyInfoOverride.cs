namespace Hyatt
{
    public partial class StateSettingsKeyInfo
    {
        static StateSettingsKeyInfo()
        {
            TYPEINFO.ContinuousIntegrationSettings.Enabled = true;
            TYPEINFO.ParentObjectType = StateSettingsKeyInfo.OBJECT_TYPE;
            TYPEINFO.ParentIDColumn = nameof(StateSettingKeyID);
        }
    }
}
