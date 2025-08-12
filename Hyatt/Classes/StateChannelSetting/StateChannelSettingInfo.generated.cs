using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

using CMS;
using CMS.DataEngine;
using CMS.Helpers;
using Hyatt;

[assembly: RegisterObjectType(typeof(StateChannelSettingInfo), StateChannelSettingInfo.OBJECT_TYPE)]

namespace Hyatt
{
    /// <summary>
    /// Data container class for <see cref="StateChannelSettingInfo"/>.
    /// </summary>
    public partial class StateChannelSettingInfo : AbstractInfo<StateChannelSettingInfo, IInfoProvider<StateChannelSettingInfo>>, IInfoWithId, IInfoWithGuid
    {
        /// <summary>
        /// Object type.
        /// </summary>
        public const string OBJECT_TYPE = "hyatt.statechannelsetting";


        /// <summary>
        /// Type information.
        /// </summary>
#warning "You will need to configure the type info."
        public static readonly ObjectTypeInfo TYPEINFO = new ObjectTypeInfo(typeof(IInfoProvider<StateChannelSettingInfo>), OBJECT_TYPE, "Hyatt.StateChannelSetting", "StateSetiingID", null, "StateSettingGUID", null, "StateChannelSettingDisplayName", null, null, null)
        {
            TouchCacheDependencies = true,
            DependsOn = new List<ObjectDependency>()
            {
                new ObjectDependency("StateChannelSettingId", "cms.channel", ObjectDependencyEnum.Required),
            },
        };


        /// <summary>
        /// State setiing ID.
        /// </summary>
        [DatabaseField]
        public virtual int StateSetiingID
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(StateSetiingID)), 0);
            set => SetValue(nameof(StateSetiingID), value);
        }


        /// <summary>
        /// State channel setting display name.
        /// </summary>
        [DatabaseField]
        public virtual string StateChannelSettingDisplayName
        {
            get => ValidationHelper.GetString(GetValue(nameof(StateChannelSettingDisplayName)), String.Empty);
            set => SetValue(nameof(StateChannelSettingDisplayName), value);
        }


        /// <summary>
        /// State channel setting id.
        /// </summary>
        [DatabaseField]
        public virtual int StateChannelSettingId
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(StateChannelSettingId)), 0);
            set => SetValue(nameof(StateChannelSettingId), value);
        }


        /// <summary>
        /// State setting GUID.
        /// </summary>
        [DatabaseField]
        public virtual Guid StateSettingGUID
        {
            get => ValidationHelper.GetGuid(GetValue(nameof(StateSettingGUID)), Guid.Empty);
            set => SetValue(nameof(StateSettingGUID), value);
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
        /// Creates an empty instance of the <see cref="StateChannelSettingInfo"/> class.
        /// </summary>
        public StateChannelSettingInfo()
            : base(TYPEINFO)
        {
        }


        /// <summary>
        /// Creates a new instances of the <see cref="StateChannelSettingInfo"/> class from the given <see cref="DataRow"/>.
        /// </summary>
        /// <param name="dr">DataRow with the object data.</param>
        public StateChannelSettingInfo(DataRow dr)
            : base(TYPEINFO, dr)
        {
        }
    }
}