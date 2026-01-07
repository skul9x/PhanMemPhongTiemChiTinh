using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000070 RID: 112
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class DecimalType
	{
		// Token: 0x0600038A RID: 906 RVA: 0x00015664 File Offset: 0x00014664
		private DecimalType()
		{
		}

		/// <summary>
		///               Returns a Decimal value that corresponds to the specified Boolean value. 
		///           </summary>
		/// <returns>
		///               The Decimal value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Boolean value to convert to a Decimal value.
		///           </param>
		// Token: 0x0600038B RID: 907 RVA: 0x0001566C File Offset: 0x0001466C
		public static decimal FromBoolean(bool Value)
		{
			if (Value)
			{
				return -1m;
			}
			return 0m;
		}

		/// <summary>
		///               Returns a Decimal value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The Decimal value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Decimal value.
		///           </param>
		// Token: 0x0600038C RID: 908 RVA: 0x00015688 File Offset: 0x00014688
		public static decimal FromString(string Value)
		{
			return DecimalType.FromString(Value, null);
		}

		/// <summary>
		///               Returns a Decimal value that corresponds to the specified string and number format information. 
		///           </summary>
		/// <returns>
		///               The Decimal value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Decimal value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		// Token: 0x0600038D RID: 909 RVA: 0x0001569C File Offset: 0x0001469C
		public static decimal FromString(string Value, NumberFormatInfo NumberFormat)
		{
			if (Value == null)
			{
				return 0m;
			}
			decimal result;
			try
			{
				long value;
				if (Utils.IsHexOrOctValue(Value, ref value))
				{
					result = new decimal(value);
				}
				else
				{
					result = DecimalType.Parse(Value, NumberFormat);
				}
			}
			catch (OverflowException ex)
			{
				throw ExceptionUtils.VbMakeException(6);
			}
			catch (FormatException ex2)
			{
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
				{
					Strings.Left(Value, 32),
					"Decimal"
				}));
			}
			return result;
		}

		/// <summary>
		///               Returns a Decimal value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Decimal value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Decimal value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600038E RID: 910 RVA: 0x00015724 File Offset: 0x00014724
		public static decimal FromObject(object Value)
		{
			return DecimalType.FromObject(Value, null);
		}

		/// <summary>
		///               Returns a Decimal value that corresponds to the specified object and number format information. 
		///           </summary>
		/// <returns>
		///               The Decimal value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Decimal value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600038F RID: 911 RVA: 0x00015738 File Offset: 0x00014738
		public static decimal FromObject(object Value, NumberFormatInfo NumberFormat)
		{
			if (Value == null)
			{
				return 0m;
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
					return DecimalType.FromBoolean(convertible.ToBoolean(null));
				case TypeCode.Byte:
					return new decimal((int)convertible.ToByte(null));
				case TypeCode.Int16:
					return new decimal((int)convertible.ToInt16(null));
				case TypeCode.Int32:
					return new decimal(convertible.ToInt32(null));
				case TypeCode.Int64:
					return new decimal(convertible.ToInt64(null));
				case TypeCode.Single:
					return new decimal(convertible.ToSingle(null));
				case TypeCode.Double:
					return new decimal(convertible.ToDouble(null));
				case TypeCode.Decimal:
					return convertible.ToDecimal(null);
				case TypeCode.String:
					return DecimalType.FromString(convertible.ToString(null), NumberFormat);
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Decimal"
			}));
		}

		/// <summary>
		///               Returns a Decimal value that corresponds to the specified string and number format information. 
		///           </summary>
		/// <returns>
		///               The Decimal value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Decimal value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		// Token: 0x06000390 RID: 912 RVA: 0x0001584C File Offset: 0x0001484C
		public static decimal Parse(string Value, NumberFormatInfo NumberFormat)
		{
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			if (NumberFormat == null)
			{
				NumberFormat = cultureInfo.NumberFormat;
			}
			NumberFormatInfo normalizedNumberFormat = DecimalType.GetNormalizedNumberFormat(NumberFormat);
			Value = Utils.ToHalfwidthNumbers(Value, cultureInfo);
			decimal result;
			try
			{
				result = decimal.Parse(Value, NumberStyles.Any, normalizedNumberFormat);
			}
			catch (FormatException obj) when (NumberFormat != normalizedNumberFormat)
			{
				result = decimal.Parse(Value, NumberStyles.Any, NumberFormat);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000158D4 File Offset: 0x000148D4
		internal static NumberFormatInfo GetNormalizedNumberFormat(NumberFormatInfo InNumberFormat)
		{
			if (InNumberFormat.CurrencyDecimalSeparator != null && InNumberFormat.NumberDecimalSeparator != null && InNumberFormat.CurrencyGroupSeparator != null && InNumberFormat.NumberGroupSeparator != null && InNumberFormat.CurrencyDecimalSeparator.Length == 1 && InNumberFormat.NumberDecimalSeparator.Length == 1 && InNumberFormat.CurrencyGroupSeparator.Length == 1 && InNumberFormat.NumberGroupSeparator.Length == 1 && InNumberFormat.CurrencyDecimalSeparator[0] == InNumberFormat.NumberDecimalSeparator[0] && InNumberFormat.CurrencyGroupSeparator[0] == InNumberFormat.NumberGroupSeparator[0] && InNumberFormat.CurrencyDecimalDigits == InNumberFormat.NumberDecimalDigits)
			{
				return InNumberFormat;
			}
			checked
			{
				if (InNumberFormat.CurrencyDecimalSeparator != null && InNumberFormat.NumberDecimalSeparator != null && InNumberFormat.CurrencyDecimalSeparator.Length == InNumberFormat.NumberDecimalSeparator.Length && InNumberFormat.CurrencyGroupSeparator != null && InNumberFormat.NumberGroupSeparator != null && InNumberFormat.CurrencyGroupSeparator.Length == InNumberFormat.NumberGroupSeparator.Length)
				{
					int num = 0;
					int num2 = InNumberFormat.CurrencyDecimalSeparator.Length - 1;
					for (int i = num; i <= num2; i++)
					{
						if (InNumberFormat.CurrencyDecimalSeparator[i] != InNumberFormat.NumberDecimalSeparator[i])
						{
							goto IL_18E;
						}
					}
					int num3 = 0;
					int num4 = InNumberFormat.CurrencyGroupSeparator.Length - 1;
					for (int i = num3; i <= num4; i++)
					{
						if (InNumberFormat.CurrencyGroupSeparator[i] != InNumberFormat.NumberGroupSeparator[i])
						{
							goto IL_18E;
						}
					}
					return InNumberFormat;
				}
				IL_18E:
				NumberFormatInfo numberFormatInfo = (NumberFormatInfo)InNumberFormat.Clone();
				NumberFormatInfo numberFormatInfo2 = numberFormatInfo;
				numberFormatInfo2.CurrencyDecimalSeparator = numberFormatInfo2.NumberDecimalSeparator;
				numberFormatInfo2.CurrencyGroupSeparator = numberFormatInfo2.NumberGroupSeparator;
				numberFormatInfo2.CurrencyDecimalDigits = numberFormatInfo2.NumberDecimalDigits;
				return numberFormatInfo;
			}
		}
	}
}
