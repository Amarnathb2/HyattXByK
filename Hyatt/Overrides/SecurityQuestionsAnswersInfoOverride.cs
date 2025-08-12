using CMS.ContentEngine;

namespace Hyatt
{
    public partial class SecurityQuestionsAnswersInfo
    {
        static SecurityQuestionsAnswersInfo()
        {
            TYPEINFO.ContinuousIntegrationSettings.Enabled = true;
            TYPEINFO.ParentObjectType = ChannelInfo.OBJECT_TYPE;
            TYPEINFO.ParentIDColumn = nameof(SecurityQuestionsAnswersID);
        }
    }
}
