using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200006F RID: 111
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class DateType
	{
		// Token: 0x06000385 RID: 901 RVA: 0x00015524 File Offset: 0x00014524
		private DateType()
		{
		}

		/// <summary>
		///               Returns a Date value that corresponds to the specified string.
		///           </summary>
		/// <returns>
		///               The Date value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Date value.
		///           </param>
		// Token: 0x06000386 RID: 902 RVA: 0x0001552C File Offset: 0x0001452C
		public static DateTime FromString(string Value)
		{
			return DateType.FromString(Value, Utils.GetCultureInfo());
		}

		/// <summary>
		///               Returns a Date value that corresponds to the specified string and culture information. 
		///           </summary>
		/// <returns>
		///               The Date value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Date value.
		///           </param>
		/// <param name="culture">
		///               Required. A <see cref="T:System.Globalization.CultureInfo" /> object that defines how date values are formatted and displayed, depending on the culture.
		///           </param>
		// Token: 0x06000387 RID: 903 RVA: 0x00015544 File Offset: 0x00014544
		public static DateTime FromString(string Value, CultureInfo culture)
		{
			DateTime result;
			if (DateType.TryParse(Value, ref result))
			{
				return result;
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
			{
				Strings.Left(Value, 32),
				"Date"
			}));
		}

		/// <summary>
		///               Returns a Date value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Date value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Date value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000388 RID: 904 RVA: 0x00015588 File Offset: 0x00014588
		public static DateTime FromObject(object Value)
		{
			if (Value == null)
			{
				DateTime result;
				return result;
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.DateTime:
					return convertible.ToDateTime(null);
				case TypeCode.String:
					return DateType.FromString(convertible.ToString(null), Utils.GetCultureInfo());
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Date"
			}));
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00015640 File Offset: 0x00014640
		internal static bool TryParse(string Value, ref DateTime Result)
		{
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			return DateTime.TryParse(Utils.ToHalfwidthNumbers(Value, cultureInfo), cultureInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault, out Result);
		}
	}
}
