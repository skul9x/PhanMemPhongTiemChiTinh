using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000A6 RID: 166
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ShortType
	{
		// Token: 0x0600058B RID: 1419 RVA: 0x0002DEC4 File Offset: 0x0002CEC4
		private ShortType()
		{
		}

		/// <summary>
		///               Returns a Short value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The Short value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to a Short value.
		///           </param>
		// Token: 0x0600058C RID: 1420 RVA: 0x0002DECC File Offset: 0x0002CECC
		public static short FromString(string Value)
		{
			if (Value == null)
			{
				return 0;
			}
			checked
			{
				short result;
				try
				{
					long num;
					if (Utils.IsHexOrOctValue(Value, ref num))
					{
						result = (short)num;
					}
					else
					{
						result = (short)Math.Round(DoubleType.Parse(Value));
					}
				}
				catch (FormatException innerException)
				{
					throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
					{
						Strings.Left(Value, 32),
						"Short"
					}), innerException);
				}
				return result;
			}
		}

		/// <summary>
		///               Returns a Short value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Short value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a Short value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600058D RID: 1421 RVA: 0x0002DF3C File Offset: 0x0002CF3C
		public static short FromObject(object Value)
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
							return (short)((byte)Value);
						}
						return (short)convertible.ToByte(null);
					case TypeCode.Int16:
						if (Value is short)
						{
							return (short)Value;
						}
						return convertible.ToInt16(null);
					case TypeCode.Int32:
						if (Value is int)
						{
							return (short)((int)Value);
						}
						return (short)convertible.ToInt32(null);
					case TypeCode.Int64:
						if (Value is long)
						{
							return (short)((long)Value);
						}
						return (short)convertible.ToInt64(null);
					case TypeCode.Single:
						if (Value is float)
						{
							return (short)Math.Round((double)((float)Value));
						}
						return (short)Math.Round((double)convertible.ToSingle(null));
					case TypeCode.Double:
						if (Value is double)
						{
							return (short)Math.Round((double)Value);
						}
						return (short)Math.Round(convertible.ToDouble(null));
					case TypeCode.Decimal:
						return ShortType.DecimalToShort(convertible);
					case TypeCode.String:
						return ShortType.FromString(convertible.ToString(null));
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(Value),
					"Short"
				}));
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0002E0C4 File Offset: 0x0002D0C4
		private static short DecimalToShort(IConvertible ValueInterface)
		{
			return Convert.ToInt16(ValueInterface.ToDecimal(null));
		}
	}
}
