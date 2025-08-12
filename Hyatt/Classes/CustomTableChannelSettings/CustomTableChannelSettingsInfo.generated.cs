using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

using CMS;
using CMS.DataEngine;
using CMS.Helpers;
using Hyatt;

[assembly: RegisterObjectType(typeof(CustomTableChannelSettingsInfo), CustomTableChannelSettingsInfo.OBJECT_TYPE)]

namespace Hyatt
{
    /// <summary>
    /// Data container class for <see cref="CustomTableChannelSettingsInfo"/>.
    /// </summary>
    public partial class CustomTableChannelSettingsInfo : AbstractInfo<CustomTableChannelSettingsInfo, IInfoProvider<CustomTableChannelSettingsInfo>>, IInfoWithId, IInfoWithGuid
    {
        /// <summary>
        /// Object type.
        /// </summary>
        public const string OBJECT_TYPE = "hyatt.customtablechannelsettings";


        /// <summary>
        /// Type information.
        /// </summary>
#warning "You will need to configure the type info."
        public static readonly ObjectTypeInfo TYPEINFO = new ObjectTypeInfo(typeof(IInfoProvider<CustomTableChannelSettingsInfo>), OBJECT_TYPE, "Hyatt.CustomTableChannelSettings", "CustomTableChannelSettingsID", null, "CustomTableChannelSettingsGUID", null, "CustomTableChannelSettingsDisplayName", null, null, null)
        {
            TouchCacheDependencies = true,
            DependsOn = new List<ObjectDependency>()
            {
                new ObjectDependency("CustomTableChannelSettingsUId", "cms.channel", ObjectDependencyEnum.Required),
            },
        };


        /// <summary>
        /// Custom table channel settings ID.
        /// </summary>
        [DatabaseField]
        public virtual int CustomTableChannelSettingsID
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(CustomTableChannelSettingsID)), 0);
            set => SetValue(nameof(CustomTableChannelSettingsID), value);
        }


        /// <summary>
        /// Custom table channel settings display name.
        /// </summary>
        [DatabaseField]
        public virtual string CustomTableChannelSettingsDisplayName
        {
            get => ValidationHelper.GetString(GetValue(nameof(CustomTableChannelSettingsDisplayName)), String.Empty);
            set => SetValue(nameof(CustomTableChannelSettingsDisplayName), value);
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
        /// Custom table channel settings GUID.
        /// </summary>
        [DatabaseField]
        public virtual Guid CustomTableChannelSettingsGUID
        {
            get => ValidationHelper.GetGuid(GetValue(nameof(CustomTableChannelSettingsGUID)), Guid.Empty);
            set => SetValue(nameof(CustomTableChannelSettingsGUID), value);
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
        /// Creates an empty instance of the <see cref="CustomTableChannelSettingsInfo"/> class.
        /// </summary>
        public CustomTableChannelSettingsInfo()
            : base(TYPEINFO)
        {
        }


        /// <summary>
        /// Creates a new instances of the <see cref="CustomTableChannelSettingsInfo"/> class from the given <see cref="DataRow"/>.
        /// </summary>
        /// <param name="dr">DataRow with the object data.</param>
        public CustomTableChannelSettingsInfo(DataRow dr)
            : base(TYPEINFO, dr)
        {
        }
    }
}