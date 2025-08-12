using System;
using System.Data;

using CMS;
using CMS.DataEngine;
using CMS.Helpers;
using Hyatt;

[assembly: RegisterObjectType(typeof(StateSettingInfo), StateSettingInfo.OBJECT_TYPE)]

namespace Hyatt
{
    /// <summary>
    /// Data container class for <see cref="StateSettingInfo"/>.
    /// </summary>
    public partial class StateSettingInfo : AbstractInfo<StateSettingInfo, IInfoProvider<StateSettingInfo>>, IInfoWithId, IInfoWithGuid
    {
        /// <summary>
        /// Object type.
        /// </summary>
        public const string OBJECT_TYPE = "hyatt.statesetting";


        /// <summary>
        /// Type information.
        /// </summary>
#warning "You will need to configure the type info."
        public static readonly ObjectTypeInfo TYPEINFO = new ObjectTypeInfo(typeof(IInfoProvider<StateSettingInfo>), OBJECT_TYPE, "Hyatt.StateSetting", "StateSetiingID", null, "StateSettingGUID", null, "StateSettingDisplayName", null, null, null)
        {
            TouchCacheDependencies = true,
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
        /// State setting display name.
        /// </summary>
        [DatabaseField]
        public virtual string StateSettingDisplayName
        {
            get => ValidationHelper.GetString(GetValue(nameof(StateSettingDisplayName)), String.Empty);
            set => SetValue(nameof(StateSettingDisplayName), value);
        }


        /// <summary>
        /// State setting id.
        /// </summary>
        [DatabaseField]
        public virtual int StateSettingId
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(StateSettingId)), 0);
            set => SetValue(nameof(StateSettingId), value);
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
        /// Creates an empty instance of the <see cref="StateSettingInfo"/> class.
        /// </summary>
        public StateSettingInfo()
            : base(TYPEINFO)
        {
        }


        /// <summary>
        /// Creates a new instances of the <see cref="StateSettingInfo"/> class from the given <see cref="DataRow"/>.
        /// </summary>
        /// <param name="dr">DataRow with the object data.</param>
        public StateSettingInfo(DataRow dr)
            : base(TYPEINFO, dr)
        {
        }
    }
}