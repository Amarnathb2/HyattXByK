using System;
using System.Data;

using CMS;
using CMS.DataEngine;
using CMS.Helpers;
using Hyatt;

[assembly: RegisterObjectType(typeof(CountryStateSettingsKeyInfo), CountryStateSettingsKeyInfo.OBJECT_TYPE)]

namespace Hyatt
{
    /// <summary>
    /// Data container class for <see cref="CountryStateSettingsKeyInfo"/>.
    /// </summary>
    public partial class CountryStateSettingsKeyInfo : AbstractInfo<CountryStateSettingsKeyInfo, IInfoProvider<CountryStateSettingsKeyInfo>>, IInfoWithId, IInfoWithName, IInfoWithGuid
    {
        /// <summary>
        /// Object type.
        /// </summary>
        public const string OBJECT_TYPE = "hyatt.countrystatesettingskey";


        /// <summary>
        /// Type information.
        /// </summary>
#warning "You will need to configure the type info."
        public static readonly ObjectTypeInfo TYPEINFO = new ObjectTypeInfo(typeof(IInfoProvider<CountryStateSettingsKeyInfo>), OBJECT_TYPE, "Hyatt.CountryStateSettingsKey", "ContryStateSettingsKeyID", "CountryLastModified", "CountryGUID", "CountryName", "CountryDisplayName", null, null, null)
        {
            TouchCacheDependencies = true,
        };


        /// <summary>
        /// Contry state settings key ID.
        /// </summary>
        [DatabaseField]
        public virtual int ContryStateSettingsKeyID
        {
            get => ValidationHelper.GetInteger(GetValue(nameof(ContryStateSettingsKeyID)), 0);
            set => SetValue(nameof(ContryStateSettingsKeyID), value);
        }


        /// <summary>
        /// Country display name.
        /// </summary>
        [DatabaseField]
        public virtual string CountryDisplayName
        {
            get => ValidationHelper.GetString(GetValue(nameof(CountryDisplayName)), String.Empty);
            set => SetValue(nameof(CountryDisplayName), value);
        }


        /// <summary>
        /// Country name.
        /// </summary>
        [DatabaseField]
        public virtual string CountryName
        {
            get => ValidationHelper.GetString(GetValue(nameof(CountryName)), String.Empty);
            set => SetValue(nameof(CountryName), value);
        }


        /// <summary>
        /// Country GUID.
        /// </summary>
        [DatabaseField]
        public virtual Guid CountryGUID
        {
            get => ValidationHelper.GetGuid(GetValue(nameof(CountryGUID)), Guid.Empty);
            set => SetValue(nameof(CountryGUID), value);
        }


        /// <summary>
        /// Country last modified.
        /// </summary>
        [DatabaseField]
        public virtual string CountryLastModified
        {
            get => ValidationHelper.GetString(GetValue(nameof(CountryLastModified)), String.Empty);
            set => SetValue(nameof(CountryLastModified), value, String.Empty);
        }


        /// <summary>
        /// Country two letter code.
        /// </summary>
        [DatabaseField]
        public virtual string CountryTwoLetterCode
        {
            get => ValidationHelper.GetString(GetValue(nameof(CountryTwoLetterCode)), String.Empty);
            set => SetValue(nameof(CountryTwoLetterCode), value);
        }


        /// <summary>
        /// Country three letter code.
        /// </summary>
        [DatabaseField]
        public virtual string CountryThreeLetterCode
        {
            get => ValidationHelper.GetString(GetValue(nameof(CountryThreeLetterCode)), String.Empty);
            set => SetValue(nameof(CountryThreeLetterCode), value);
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
        /// Creates an empty instance of the <see cref="CountryStateSettingsKeyInfo"/> class.
        /// </summary>
        public CountryStateSettingsKeyInfo()
            : base(TYPEINFO)
        {
        }


        /// <summary>
        /// Creates a new instances of the <see cref="CountryStateSettingsKeyInfo"/> class from the given <see cref="DataRow"/>.
        /// </summary>
        /// <param name="dr">DataRow with the object data.</param>
        public CountryStateSettingsKeyInfo(DataRow dr)
            : base(TYPEINFO, dr)
        {
        }
    }
}