using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000087 RID: 135
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class LongType
	{
		// Token: 0x06000407 RID: 1031 RVA: 0x0001A958 File Offset: 0x00019958
		private LongType()
		{
		}

		/// <summary>
		///               Returns a Long value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The Long value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Long value.
		///           </param>
		// Token: 0x06000408 RID: 1032 RVA: 0x0001A960 File Offset: 0x00019960
		public static long FromString(string Value)
		{
			if (Value == null)
			{
				return 0L;
			}
			long result;
			try
			{
				long num;
				if (Utils.IsHexOrOctValue(Value, ref num))
				{
					result = num;
				}
				else
				{
					result = Convert.ToInt64(DecimalType.Parse(Value, null));
				}
			}
			catch (FormatException innerException)
			{
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
				{
					Strings.Left(Value, 32),
					"Long"
				}), innerException);
			}
			return result;
		}

		/// <summary>
		///               Returns a Long value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Long value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Long value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000409 RID: 1033 RVA: 0x0001A9D0 File Offset: 0x000199D0
		public static long FromObject(object Value)
		{
			if (Value == null)
			{
				return 0L;
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
					return (-((convertible.ToBoolean(null) > false) ? 1L : 0L)) ? 1L : 0L;
				case TypeCode.Byte:
					if (Value is byte)
					{
						return (long)((ulong)((byte)Value));
					}
					return (long)((ulong)convertible.ToByte(null));
				case TypeCode.Int16:
					if (Value is short)
					{
						return (long)((short)Value);
					}
					return (long)convertible.ToInt16(null);
				case TypeCode.Int32:
					if (Value is int)
					{
						return (long)((int)Value);
					}
					return (long)convertible.ToInt32(null);
				case TypeCode.Int64:
					if (Value is long)
					{
						return (long)Value;
					}
					return convertible.ToInt64(null);
				case TypeCode.Single:
					checked
					{
						if (Value is float)
						{
							return (long)Math.Round((double)((float)Value));
						}
						return (long)Math.Round((double)convertible.ToSingle(null));
					}
				case TypeCode.Double:
					checked
					{
						if (Value is double)
						{
							return (long)Math.Round((double)Value);
						}
						return (long)Math.Round(convertible.ToDouble(null));
					}
				case TypeCode.Decimal:
					return LongType.DecimalToLong(convertible);
				case TypeCode.String:
					return LongType.FromString(convertible.ToString(null));
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Long"
			}));
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0001AB5C File Offset: 0x00019B5C
		private static long DecimalToLong(IConvertible ValueInterface)
		{
			return Convert.ToInt64(ValueInterface.ToDecimal(null));
		}
	}
}
