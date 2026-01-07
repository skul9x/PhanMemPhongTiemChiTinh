using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000071 RID: 113
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class DoubleType
	{
		// Token: 0x06000392 RID: 914 RVA: 0x00015AAC File Offset: 0x00014AAC
		private DoubleType()
		{
		}

		/// <summary>
		///               Returns a Double value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The Double value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Double value.
		///           </param>
		// Token: 0x06000393 RID: 915 RVA: 0x00015AB4 File Offset: 0x00014AB4
		public static double FromString(string Value)
		{
			return DoubleType.FromString(Value, null);
		}

		/// <summary>
		///               Returns a Double value that corresponds to the specified string and number format information. 
		///           </summary>
		/// <returns>
		///               The Double value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Double value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		// Token: 0x06000394 RID: 916 RVA: 0x00015AC8 File Offset: 0x00014AC8
		public static double FromString(string Value, NumberFormatInfo NumberFormat)
		{
			if (Value == null)
			{
				return 0.0;
			}
			double result;
			try
			{
				long num;
				if (Utils.IsHexOrOctValue(Value, ref num))
				{
					result = (double)num;
				}
				else
				{
					result = DoubleType.Parse(Value, NumberFormat);
				}
			}
			catch (FormatException innerException)
			{
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
				{
					Strings.Left(Value, 32),
					"Double"
				}), innerException);
			}
			return result;
		}

		/// <summary>
		///               Returns a Double value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Double value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Double value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000395 RID: 917 RVA: 0x00015B3C File Offset: 0x00014B3C
		public static double FromObject(object Value)
		{
			return DoubleType.FromObject(Value, null);
		}

		/// <summary>
		///               Returns a Double value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Double value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Double value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000396 RID: 918 RVA: 0x00015B50 File Offset: 0x00014B50
		public static double FromObject(object Value, NumberFormatInfo NumberFormat)
		{
			if (Value == null)
			{
				return 0.0;
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
					return -(convertible.ToBoolean(null) > false);
				case TypeCode.Byte:
					if (Value is byte)
					{
						return (double)((byte)Value);
					}
					return (double)convertible.ToByte(null);
				case TypeCode.Int16:
					if (Value is short)
					{
						return (double)((short)Value);
					}
					return (double)convertible.ToInt16(null);
				case TypeCode.Int32:
					if (Value is int)
					{
						return (double)((int)Value);
					}
					return (double)convertible.ToInt32(null);
				case TypeCode.Int64:
					if (Value is long)
					{
						return (double)((long)Value);
					}
					return (double)convertible.ToInt64(null);
				case TypeCode.Single:
					if (Value is float)
					{
						return (double)((float)Value);
					}
					return (double)convertible.ToSingle(null);
				case TypeCode.Double:
					if (Value is double)
					{
						return (double)Value;
					}
					return convertible.ToDouble(null);
				case TypeCode.Decimal:
					return DoubleType.DecimalToDouble(convertible);
				case TypeCode.String:
					return DoubleType.FromString(convertible.ToString(null), NumberFormat);
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Double"
			}));
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00015CD0 File Offset: 0x00014CD0
		private static double DecimalToDouble(IConvertible ValueInterface)
		{
			return Convert.ToDouble(ValueInterface.ToDecimal(null));
		}

		/// <summary>
		///               Returns a Double value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The Double value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Double value.
		///           </param>
		// Token: 0x06000398 RID: 920 RVA: 0x00015CEC File Offset: 0x00014CEC
		public static double Parse(string Value)
		{
			return DoubleType.Parse(Value, null);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00015D00 File Offset: 0x00014D00
		internal static bool TryParse(string Value, ref double Result)
		{
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			NumberFormatInfo numberFormat = cultureInfo.NumberFormat;
			NumberFormatInfo normalizedNumberFormat = DecimalType.GetNormalizedNumberFormat(numberFormat);
			Value = Utils.ToHalfwidthNumbers(Value, cultureInfo);
			if (numberFormat == normalizedNumberFormat)
			{
				return double.TryParse(Value, NumberStyles.Any, normalizedNumberFormat, out Result);
			}
			bool result;
			try
			{
				Result = double.Parse(Value, NumberStyles.Any, normalizedNumberFormat);
				result = true;
			}
			catch (FormatException ex)
			{
				try
				{
					result = double.TryParse(Value, NumberStyles.Any, numberFormat, out Result);
				}
				catch (ArgumentException ex2)
				{
					result = false;
				}
			}
			catch (StackOverflowException ex3)
			{
				throw ex3;
			}
			catch (OutOfMemoryException ex4)
			{
				throw ex4;
			}
			catch (ThreadAbortException ex5)
			{
				throw ex5;
			}
			catch (Exception ex6)
			{
				result = false;
			}
			return result;
		}

		/// <summary>
		///               Returns a Double value that corresponds to the specified string and number format information. 
		///           </summary>
		/// <returns>
		///               The Double value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Double value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		// Token: 0x0600039A RID: 922 RVA: 0x00015DC8 File Offset: 0x00014DC8
		public static double Parse(string Value, NumberFormatInfo NumberFormat)
		{
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			if (NumberFormat == null)
			{
				NumberFormat = cultureInfo.NumberFormat;
			}
			NumberFormatInfo normalizedNumberFormat = DecimalType.GetNormalizedNumberFormat(NumberFormat);
			Value = Utils.ToHalfwidthNumbers(Value, cultureInfo);
			double result;
			try
			{
				result = double.Parse(Value, NumberStyles.Any, normalizedNumberFormat);
			}
			catch (FormatException obj) when (NumberFormat != normalizedNumberFormat)
			{
				result = double.Parse(Value, NumberStyles.Any, NumberFormat);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}
	}
}
