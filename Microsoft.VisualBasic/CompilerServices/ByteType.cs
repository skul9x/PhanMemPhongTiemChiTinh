using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000064 RID: 100
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ByteType
	{
		// Token: 0x06000311 RID: 785 RVA: 0x0000FD80 File Offset: 0x0000ED80
		private ByteType()
		{
		}

		/// <summary>
		///               Returns a Byte value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The Byte value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Byte value.
		///           </param>
		// Token: 0x06000312 RID: 786 RVA: 0x0000FD88 File Offset: 0x0000ED88
		public static byte FromString(string Value)
		{
			if (Value == null)
			{
				return 0;
			}
			checked
			{
				byte result;
				try
				{
					long num;
					if (Utils.IsHexOrOctValue(Value, ref num))
					{
						result = (byte)num;
					}
					else
					{
						result = (byte)Math.Round(DoubleType.Parse(Value));
					}
				}
				catch (FormatException innerException)
				{
					throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
					{
						Strings.Left(Value, 32),
						"Byte"
					}), innerException);
				}
				return result;
			}
		}

		/// <summary>
		///               Returns a Byte value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Byte value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Byte value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000313 RID: 787 RVA: 0x0000FDF8 File Offset: 0x0000EDF8
		public static byte FromObject(object Value)
		{
			if (Value == null)
			{
				return 0;
			}
			IConvertible convertible = Value as IConvertible;
			checked
			{
				if (convertible != null)
				{
					switch (convertible.GetTypeCode())
					{
					case TypeCode.Boolean:
						return unchecked(-((convertible.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0;
					case TypeCode.Byte:
						if (Value is byte)
						{
							return (byte)Value;
						}
						return convertible.ToByte(null);
					case TypeCode.Int16:
						if (Value is short)
						{
							return (byte)((short)Value);
						}
						return (byte)convertible.ToInt16(null);
					case TypeCode.Int32:
						if (Value is int)
						{
							return (byte)((int)Value);
						}
						return (byte)convertible.ToInt32(null);
					case TypeCode.Int64:
						if (Value is long)
						{
							return (byte)((long)Value);
						}
						return (byte)convertible.ToInt64(null);
					case TypeCode.Single:
						if (Value is float)
						{
							return (byte)Math.Round((double)((float)Value));
						}
						return (byte)Math.Round((double)convertible.ToSingle(null));
					case TypeCode.Double:
						if (Value is double)
						{
							return (byte)Math.Round((double)Value);
						}
						return (byte)Math.Round(convertible.ToDouble(null));
					case TypeCode.Decimal:
						return ByteType.DecimalToByte(convertible);
					case TypeCode.String:
						return ByteType.FromString(convertible.ToString(null));
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(Value),
					"Byte"
				}));
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000FF84 File Offset: 0x0000EF84
		private static byte DecimalToByte(IConvertible ValueInterface)
		{
			return Convert.ToByte(ValueInterface.ToDecimal(null));
		}
	}
}
