using System;
using System.Data;

using CMS;
using CMS.DataEngine;
using CMS.Helpers;
using Hyatt;

[assembly: RegisterObjectType(typeof(SavedQueryInfo), SavedQueryInfo.OBJECT_TYPE)]

namespace Hyatt
{
    /// <summary>
    /// Data container class for <see cref="SavedQueryInfo"/>.
    /// </summary>
    public partial class SavedQueryInfo : AbstractInfo<SavedQueryInfo, IInfoProvider<SavedQueryInfo>>, IInfoWithId, IInfoWithName, IInfoWithGuid
    {
        /// <summary>
        /// Object type.
        /// </summary>
        public const string OBJECT_TYPE = "hyatt.savedquery";


        /// <summary>
        /// Type information.
        /// </summary>
#warning "You will need to configure the type info."
        public static readonly ObjectTypeInfo TYPEINFO = new ObjectTypeInfo(typeof(IInfoProvider<SavedQueryInfo>), OBJECT_TYPE, "Hyatt.SavedQuery", "SavedQueryID", null, "SavedQueryGuid", "SavedQueryName", null, null, null, null)
        {
            TouchCacheDependencies = true,
        };


        /// <summary>
        /// Saved query ID.
        /// </summary>
        [DatabaseField]
        public virtual int SavedQueryID
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(SavedQueryID)), 0);
            set => SetValue(nameof(SavedQueryID), value);
        }


        /// <summary>
        /// Saved query guid.
        /// </summary>
        [DatabaseField]
        public virtual Guid SavedQueryGuid
        {
            get => ValidationHelper.GetGuid(GetValue(nameof(SavedQueryGuid)), Guid.Empty);
            set => SetValue(nameof(SavedQueryGuid), value);
        }


        /// <summary>
        /// Saved query name.
        /// </summary>
        [DatabaseField]
        public virtual string SavedQueryName
        {
            get => ValidationHelper.GetString(GetValue(nameof(SavedQueryName)), String.Empty);
            set => SetValue(nameof(SavedQueryName), value);
        }


        /// <summary>
        /// Saved query text.
        /// </summary>
        [DatabaseField]
        public virtual string SavedQueryText
        {
            get => ValidationHelper.GetString(GetValue(nameof(SavedQueryText)), String.Empty);
            set => SetValue(nameof(SavedQueryText), value);
        }


        /// <summary>
        /// Saved query order.
        /// </summary>
        [DatabaseField]
        public virtual int SavedQueryOrder
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(SavedQueryOrder)), 0);
            set => SetValue(nameof(SavedQueryOrder), value);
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
        /// Creates an empty instance of the <see cref="SavedQueryInfo"/> class.
        /// </summary>
        public SavedQueryInfo()
            : base(TYPEINFO)
        {
        }


        /// <summary>
        /// Creates a new instances of the <see cref="SavedQueryInfo"/> class from the given <see cref="DataRow"/>.
        /// </summary>
        /// <param name="dr">DataRow with the object data.</param>
        public SavedQueryInfo(DataRow dr)
            : base(TYPEINFO, dr)
        {
        }
    }
}