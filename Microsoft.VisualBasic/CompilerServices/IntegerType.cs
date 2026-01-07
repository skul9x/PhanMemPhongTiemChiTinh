using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200007D RID: 125
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class IntegerType
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x00017600 File Offset: 0x00016600
		private IntegerType()
		{
		}

		/// <summary>
		///               Returns an Integer value that corresponds to the specified string. 
		///           </summary>
		/// <returns>
		///               The Integer value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. String to convert to an Integer value.
		///           </param>
		// Token: 0x060003D3 RID: 979 RVA: 0x00017608 File Offset: 0x00016608
		public static int FromString(string Value)
		{
			if (Value == null)
			{
				return 0;
			}
			checked
			{
				int result;
				try
				{
					long num;
					if (Utils.IsHexOrOctValue(Value, ref num))
					{
						result = (int)num;
					}
					else
					{
						result = (int)Math.Round(DoubleType.Parse(Value));
					}
				}
				catch (FormatException innerException)
				{
					throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
					{
						Strings.Left(Value, 32),
						"Integer"
					}), innerException);
				}
				return result;
			}
		}

		/// <summary>
		///               Returns an Integer value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The Integer value that corresponds to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to an Integer value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060003D4 RID: 980 RVA: 0x00017678 File Offset: 0x00016678
		public static int FromObject(object Value)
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
							return (int)((byte)Value);
						}
						return (int)convertible.ToByte(null);
					case TypeCode.Int16:
						if (Value is short)
						{
							return (int)((short)Value);
						}
						return (int)convertible.ToInt16(null);
					case TypeCode.Int32:
						if (Value is int)
						{
							return (int)Value;
						}
						return convertible.ToInt32(null);
					case TypeCode.Int64:
						if (Value is long)
						{
							return (int)((long)Value);
						}
						return (int)convertible.ToInt64(null);
					case TypeCode.Single:
						if (Value is float)
						{
							return (int)Math.Round((double)((float)Value));
						}
						return (int)Math.Round((double)convertible.ToSingle(null));
					case TypeCode.Double:
						if (Value is double)
						{
							return (int)Math.Round((double)Value);
						}
						return (int)Math.Round(convertible.ToDouble(null));
					case TypeCode.Decimal:
						return IntegerType.DecimalToInteger(convertible);
					case TypeCode.String:
						return IntegerType.FromString(convertible.ToString(null));
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(Value),
					"Integer"
				}));
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00017800 File Offset: 0x00016800
		private static int DecimalToInteger(IConvertible ValueInterface)
		{
			return Convert.ToInt32(ValueInterface.ToDecimal(null));
		}
	}
}
