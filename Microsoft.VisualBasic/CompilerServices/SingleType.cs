using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000A7 RID: 167
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class SingleType
	{
		// Token: 0x0600058F RID: 1423 RVA: 0x0002E0E0 File Offset: 0x0002D0E0
		private SingleType()
		{
		}

		/// <summary>
		///               Returns a Single value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The Single value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Single value.
		///           </param>
		// Token: 0x06000590 RID: 1424 RVA: 0x0002E0E8 File Offset: 0x0002D0E8
		public static float FromString(string Value)
		{
			return SingleType.FromString(Value, null);
		}

		/// <summary>
		///               Returns a Single value that corresponds to the specified string and number format information. 
		///           </summary>
		/// <returns>
		///               The Single value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Single value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		// Token: 0x06000591 RID: 1425 RVA: 0x0002E0FC File Offset: 0x0002D0FC
		public static float FromString(string Value, NumberFormatInfo NumberFormat)
		{
			if (Value == null)
			{
				return 0f;
			}
			float result;
			try
			{
				long num;
				if (Utils.IsHexOrOctValue(Value, ref num))
				{
					result = (float)num;
				}
				else
				{
					double num2 = DoubleType.Parse(Value, NumberFormat);
					if ((num2 < -3.4028234663852886E+38 || num2 > 3.4028234663852886E+38) && !double.IsInfinity(num2))
					{
						throw new OverflowException();
					}
					result = (float)num2;
				}
			}
			catch (FormatException innerException)
			{
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
				{
					Strings.Left(Value, 32),
					"Single"
				}), innerException);
			}
			return result;
		}

		/// <summary>
		///               Returns a Single value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Single value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Single value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000592 RID: 1426 RVA: 0x0002E198 File Offset: 0x0002D198
		public static float FromObject(object Value)
		{
			return SingleType.FromObject(Value, null);
		}

		/// <summary>
		///               Returns a Single value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Single value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Single value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000593 RID: 1427 RVA: 0x0002E1AC File Offset: 0x0002D1AC
		public static float FromObject(object Value, NumberFormatInfo NumberFormat)
		{
			if (Value == null)
			{
				return 0f;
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
						return (float)((byte)Value);
					}
					return (float)convertible.ToByte(null);
				case TypeCode.Int16:
					if (Value is short)
					{
						return (float)((short)Value);
					}
					return (float)convertible.ToInt16(null);
				case TypeCode.Int32:
					if (Value is int)
					{
						return (float)((int)Value);
					}
					return (float)convertible.ToInt32(null);
				case TypeCode.Int64:
					if (Value is long)
					{
						return (float)((long)Value);
					}
					return (float)convertible.ToInt64(null);
				case TypeCode.Single:
					if (Value is float)
					{
						return (float)Value;
					}
					return convertible.ToSingle(null);
				case TypeCode.Double:
					if (Value is double)
					{
						return (float)((double)Value);
					}
					return (float)convertible.ToDouble(null);
				case TypeCode.Decimal:
					return SingleType.DecimalToSingle(convertible);
				case TypeCode.String:
					return SingleType.FromString(convertible.ToString(null), NumberFormat);
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Single"
			}));
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0002E328 File Offset: 0x0002D328
		private static float DecimalToSingle(IConvertible ValueInterface)
		{
			return Convert.ToSingle(ValueInterface.ToDecimal(null));
		}
	}
}
