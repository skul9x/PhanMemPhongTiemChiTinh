using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000063 RID: 99
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class BooleanType
	{
		// Token: 0x0600030D RID: 781 RVA: 0x0000FAD8 File Offset: 0x0000EAD8
		private BooleanType()
		{
		}

		/// <summary>
		///               Returns a Boolean value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The Boolean value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Boolean value.
		///           </param>
		// Token: 0x0600030E RID: 782 RVA: 0x0000FAE0 File Offset: 0x0000EAE0
		public static bool FromString(string Value)
		{
			if (Value == null)
			{
				Value = "";
			}
			bool result;
			try
			{
				CultureInfo cultureInfo = Utils.GetCultureInfo();
				long num;
				if (string.Compare(Value, bool.FalseString, true, cultureInfo) == 0)
				{
					result = false;
				}
				else if (string.Compare(Value, bool.TrueString, true, cultureInfo) == 0)
				{
					result = true;
				}
				else if (Utils.IsHexOrOctValue(Value, ref num))
				{
					result = (num != 0L);
				}
				else
				{
					result = (DoubleType.Parse(Value) != 0.0);
				}
			}
			catch (FormatException innerException)
			{
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
				{
					Strings.Left(Value, 32),
					"Boolean"
				}), innerException);
			}
			return result;
		}

		/// <summary>
		///               Returns a Boolean value that corresponds to the specified object.
		///           </summary>
		/// <returns>
		///               The Boolean value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Boolean value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600030F RID: 783 RVA: 0x0000FB90 File Offset: 0x0000EB90
		public static bool FromObject(object Value)
		{
			if (Value == null)
			{
				return false;
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
					if (Value is bool)
					{
						return (bool)Value;
					}
					return convertible.ToBoolean(null);
				case TypeCode.Byte:
					if (Value is byte)
					{
						return (byte)Value > 0;
					}
					return convertible.ToByte(null) > 0;
				case TypeCode.Int16:
					if (Value is short)
					{
						return (short)Value != 0;
					}
					return convertible.ToInt16(null) != 0;
				case TypeCode.Int32:
					if (Value is int)
					{
						return (int)Value != 0;
					}
					return convertible.ToInt32(null) != 0;
				case TypeCode.Int64:
					if (Value is long)
					{
						return (long)Value != 0L;
					}
					return convertible.ToInt64(null) != 0L;
				case TypeCode.Single:
					if (Value is float)
					{
						return (float)Value != 0f;
					}
					return convertible.ToSingle(null) != 0f;
				case TypeCode.Double:
					if (Value is double)
					{
						return (double)Value != 0.0;
					}
					return convertible.ToDouble(null) != 0.0;
				case TypeCode.Decimal:
					return BooleanType.DecimalToBoolean(convertible);
				case TypeCode.String:
				{
					string text = Value as string;
					if (text != null)
					{
						return BooleanType.FromString(text);
					}
					return BooleanType.FromString(convertible.ToString(null));
				}
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Boolean"
			}));
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000FD64 File Offset: 0x0000ED64
		private static bool DecimalToBoolean(IConvertible ValueInterface)
		{
			return Convert.ToBoolean(ValueInterface.ToDecimal(null));
		}
	}
}
