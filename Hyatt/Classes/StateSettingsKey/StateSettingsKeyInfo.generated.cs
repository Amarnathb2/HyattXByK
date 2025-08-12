using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

using CMS;
using CMS.DataEngine;
using CMS.Helpers;
using Hyatt;

[assembly: RegisterObjectType(typeof(StateSettingsKeyInfo), StateSettingsKeyInfo.OBJECT_TYPE)]

namespace Hyatt
{
    /// <summary>
    /// Data container class for <see cref="StateSettingsKeyInfo"/>.
    /// </summary>
    public partial class StateSettingsKeyInfo : AbstractInfo<StateSettingsKeyInfo, IInfoProvider<StateSettingsKeyInfo>>, IInfoWithId, IInfoWithName, IInfoWithGuid
    {
        /// <summary>
        /// Object type.
        /// </summary>
        public const string OBJECT_TYPE = "hyatt.statesettingskey";


        /// <summary>
        /// Type information.
        /// </summary>
#warning "You will need to configure the type info."
        public static readonly ObjectTypeInfo TYPEINFO = new ObjectTypeInfo(typeof(IInfoProvider<StateSettingsKeyInfo>), OBJECT_TYPE, "Hyatt.StateSettingsKey", "StateSettingKeyID", "StateLastModified", "StateGUID", "StateName", "StateDisplayName", null, null, null)
        {
            TouchCacheDependencies = true,
            DependsOn = new List<ObjectDependency>()
            {
                new ObjectDependency("StateSettingStateChannelSettingId", "hyatt.statechannelsetting", ObjectDependencyEnum.Required),
            },
        };


        /// <summary>
        /// State setting key ID.
        /// </summary>
        [DatabaseField]
        public virtual int StateSettingKeyID
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(StateSettingKeyID)), 0);
            set => SetValue(nameof(StateSettingKeyID), value);
        }


        /// <summary>
        /// State display name.
        /// </summary>
        [DatabaseField]
        public virtual string StateDisplayName
        {
            get => ValidationHelper.GetString(GetValue(nameof(StateDisplayName)), String.Empty);
            set => SetValue(nameof(StateDisplayName), value);
        }


        /// <summary>
        /// State name.
        /// </summary>
        [DatabaseField]
        public virtual string StateName
        {
            get => ValidationHelper.GetString(GetValue(nameof(StateName)), String.Empty);
            set => SetValue(nameof(StateName), value);
        }


        /// <summary>
        /// State code.
        /// </summary>
        [DatabaseField]
        public virtual string StateCode
        {
            get => ValidationHelper.GetString(GetValue(nameof(StateCode)), String.Empty);
            set => SetValue(nameof(StateCode), value);
        }


        /// <summary>
        /// Country ID.
        /// </summary>
        [DatabaseField]
        public virtual int CountryID
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(CountryID)), 0);
            set => SetValue(nameof(CountryID), value);
        }


        /// <summary>
        /// State GUID.
        /// </summary>
        [DatabaseField]
        public virtual Guid StateGUID
        {
            get => ValidationHelper.GetGuid(GetValue(nameof(StateGUID)), Guid.Empty);
            set => SetValue(nameof(StateGUID), value);
        }


        /// <summary>
        /// State last modified.
        /// </summary>
        [DatabaseField]
        public virtual string StateLastModified
        {
            get => ValidationHelper.GetString(GetValue(nameof(StateLastModified)), String.Empty);
            set => SetValue(nameof(StateLastModified), value, String.Empty);
        }


        /// <summary>
        /// State setting state channel setting id.
        /// </summary>
        [DatabaseField]
        public virtual int StateSettingStateChannelSettingId
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(StateSettingStateChannelSettingId)), 0);
            set => SetValue(nameof(StateSettingStateChannelSettingId), value);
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
        /// Creates an empty instance of the <see cref="StateSettingsKeyInfo"/> class.
        /// </summary>
        public StateSettingsKeyInfo()
            : base(TYPEINFO)
        {
        }


        /// <summary>
        /// Creates a new instances of the <see cref="StateSettingsKeyInfo"/> class from the given <see cref="DataRow"/>.
        /// </summary>
        /// <param name="dr">DataRow with the object data.</param>
        public StateSettingsKeyInfo(DataRow dr)
            : base(TYPEINFO, dr)
        {
        }
    }
}