using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

using CMS;
using CMS.DataEngine;
using CMS.Helpers;
using Hyatt;

[assembly: RegisterObjectType(typeof(SecurityQuestionsAnswersInfo), SecurityQuestionsAnswersInfo.OBJECT_TYPE)]

namespace Hyatt
{
    /// <summary>
    /// Data container class for <see cref="SecurityQuestionsAnswersInfo"/>.
    /// </summary>
    public partial class SecurityQuestionsAnswersInfo : AbstractInfo<SecurityQuestionsAnswersInfo, IInfoProvider<SecurityQuestionsAnswersInfo>>, IInfoWithId
    {
        /// <summary>
        /// Object type.
        /// </summary>
        public const string OBJECT_TYPE = "hyatt.securityquestionsanswers";


        /// <summary>
        /// Type information.
        /// </summary>
#warning "You will need to configure the type info."
        public static readonly ObjectTypeInfo TYPEINFO = new ObjectTypeInfo(typeof(IInfoProvider<SecurityQuestionsAnswersInfo>), OBJECT_TYPE, "Hyatt.SecurityQuestionsAnswers", "SecurityQuestionsAnswersID", null, null, null, null, null, null, null)
        {
            TouchCacheDependencies = true,
            DependsOn = new List<ObjectDependency>()
            {
                new ObjectDependency("CustomTableChannelSettingsUId", "hyatt.customtablechannelsettings", ObjectDependencyEnum.Required),
            },
        };


        /// <summary>
        /// Security questions answers ID.
        /// </summary>
        [DatabaseField]
        public virtual int SecurityQuestionsAnswersID
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(SecurityQuestionsAnswersID)), 0);
            set => SetValue(nameof(SecurityQuestionsAnswersID), value);
        }


        /// <summary>
        /// Custom table channel settings U id.
        /// </summary>
        [DatabaseField]
        public virtual int CustomTableChannelSettingsUId
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(CustomTableChannelSettingsUId)), 0);
            set => SetValue(nameof(CustomTableChannelSettingsUId), value);
        }


        /// <summary>
        /// Security question.
        /// </summary>
        [DatabaseField]
        public virtual string SecurityQuestion
        {
            get => ValidationHelper.GetString(GetValue(nameof(SecurityQuestion)), String.Empty);
            set => SetValue(nameof(SecurityQuestion), value);
        }


        /// <summary>
        /// Security answer.
        /// </summary>
        [DatabaseField]
        public virtual string SecurityAnswer
        {
            get => ValidationHelper.GetString(GetValue(nameof(SecurityAnswer)), String.Empty);
            set => SetValue(nameof(SecurityAnswer), value);
        }


        /// <summary>
        /// Deletes the object using appropriate provider.
        /// </summary>
        protected override void DeleteObject()
        {
            Provider.Delete(this);
        }


        /// <summary>
        /// Updates the object using appropriate provider.
        /// </summary>
        protected override void SetObject()
        {
            Provider.Set(this);
        }


        /// <summary>
        /// Creates an empty instance of the <see cref="SecurityQuestionsAnswersInfo"/> class.
        /// </summary>
        public SecurityQuestionsAnswersInfo()
            : base(TYPEINFO)
        {
        }


        /// <summary>
        /// Creates a new instances of the <see cref="SecurityQuestionsAnswersInfo"/> class from the given <see cref="DataRow"/>.
        /// </summary>
        /// <param name="dr">DataRow with the object data.</param>
        public SecurityQuestionsAnswersInfo(DataRow dr)
            : base(TYPEINFO, dr)
        {
        }
    }
}