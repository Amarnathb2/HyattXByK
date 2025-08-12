using System;
using System.Data;

using CMS;
using CMS.DataEngine;
using CMS.Helpers;
using Hyatt;

[assembly: RegisterObjectType(typeof(CountryInfo), CountryInfo.OBJECT_TYPE)]

namespace Hyatt
{
    /// <summary>
    /// Data container class for <see cref="CountryInfo"/>.
    /// </summary>
    public partial class CountryInfo : AbstractInfo<CountryInfo, IInfoProvider<CountryInfo>>, IInfoWithId, IInfoWithName, IInfoWithGuid
    {
        /// <summary>
        /// Object type.
        /// </summary>
        public const string OBJECT_TYPE = "hyatt.country";


        /// <summary>
        /// Type information.
        /// </summary>
#warning "You will need to configure the type info."
        public static readonly ObjectTypeInfo TYPEINFO = new ObjectTypeInfo(typeof(IInfoProvider<CountryInfo>), OBJECT_TYPE, "Hyatt.Country", "CountryID", "CountryLastModified", "CountryGUID", "CountryName", "CountryDisplayName", null, null, null)
        {
            TouchCacheDependencies = true,
        };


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
        public virtual DateTime CountryLastModified
        {
            get => ValidationHelper.GetDateTime(GetValue(nameof(CountryLastModified)), DateTimeHelper.ZERO_TIME);
            set => SetValue(nameof(CountryLastModified), value);
        }


        /// <summary>
        /// Country two letter code.
        /// </summary>
        [DatabaseField]
        public virtual string CountryTwoLetterCode
        {
            get => ValidationHelper.GetString(GetValue(nameof(CountryTwoLetterCode)), String.Empty);
            set => SetValue(nameof(CountryTwoLetterCode), value, String.Empty);
        }


        /// <summary>
        /// Country three letter code.
        /// </summary>
        [DatabaseField]
        public virtual string CountryThreeLetterCode
        {
            get => ValidationHelper.GetString(GetValue(nameof(CountryThreeLetterCode)), String.Empty);
            set => SetValue(nameof(CountryThreeLetterCode), value, String.Empty);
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
        /// Creates an empty instance of the <see cref="CountryInfo"/> class.
        /// </summary>
        public CountryInfo()
            : base(TYPEINFO)
        {
        }


        /// <summary>
        /// Creates a new instances of the <see cref="CountryInfo"/> class from the given <see cref="DataRow"/>.
        /// </summary>
        /// <param name="dr">DataRow with the object data.</param>
        public CountryInfo(DataRow dr)
            : base(TYPEINFO, dr)
        {
        }
    }
}