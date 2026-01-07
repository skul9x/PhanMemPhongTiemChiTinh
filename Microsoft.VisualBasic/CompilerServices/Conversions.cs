using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               Provides methods that perform various type conversions.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200006E RID: 110
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class Conversions
	{
		// Token: 0x0600033A RID: 826 RVA: 0x000122B4 File Offset: 0x000112B4
		private Conversions()
		{
		}

		/// <summary>
		///               Converts a string to a <see cref="T:System.Boolean" /> value.
		///           </summary>
		/// <returns>
		///               A Boolean value. Returns False if the string is null; otherwise, True.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600033B RID: 827 RVA: 0x000122BC File Offset: 0x000112BC
		public static bool ToBoolean(string Value)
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
					result = (Conversions.ParseDouble(Value) != 0.0);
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
		///               Converts an object to a <see cref="T:System.Boolean" /> value.
		///           </summary>
		/// <returns>
		///               A Boolean value. Returns False if the object is null; otherwise, True.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600033C RID: 828 RVA: 0x0001236C File Offset: 0x0001136C
		public static bool ToBoolean(object Value)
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
				case TypeCode.SByte:
					if (Value is sbyte)
					{
						return (sbyte)Value != 0;
					}
					return convertible.ToSByte(null) != 0;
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
				case TypeCode.UInt16:
					if (Value is ushort)
					{
						return (ushort)Value > 0;
					}
					return convertible.ToUInt16(null) > 0;
				case TypeCode.Int32:
					if (Value is int)
					{
						return (int)Value != 0;
					}
					return convertible.ToInt32(null) != 0;
				case TypeCode.UInt32:
					if (Value is uint)
					{
						return (uint)Value > 0U;
					}
					return convertible.ToUInt32(null) > 0U;
				case TypeCode.Int64:
					if (Value is long)
					{
						return (long)Value != 0L;
					}
					return convertible.ToInt64(null) != 0L;
				case TypeCode.UInt64:
					if (Value is ulong)
					{
						return (ulong)Value > 0UL;
					}
					return convertible.ToUInt64(null) > 0UL;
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
					if (Value is decimal)
					{
						return convertible.ToBoolean(null);
					}
					return Convert.ToBoolean(convertible.ToDecimal(null));
				case TypeCode.String:
				{
					string text = Value as string;
					if (text != null)
					{
						return Conversions.ToBoolean(text);
					}
					return Conversions.ToBoolean(convertible.ToString(null));
				}
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Boolean"
			}));
		}

		/// <summary>
		///               Converts a string to a <see cref="T:System.Byte" /> value.
		///           </summary>
		/// <returns>
		///               The Byte value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600033D RID: 829 RVA: 0x000125E0 File Offset: 0x000115E0
		public static byte ToByte(string Value)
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
						result = (byte)Math.Round(Conversions.ParseDouble(Value));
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
		///               Converts an object to a <see cref="T:System.Byte" /> value.
		///           </summary>
		/// <returns>
		///               The Byte value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600033E RID: 830 RVA: 0x00012650 File Offset: 0x00011650
		public static byte ToByte(object Value)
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
						unchecked
						{
							if (Value is bool)
							{
								return (-(((bool)Value > false) ? 1 : 0)) ? 1 : 0;
							}
							return (-((convertible.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0;
						}
					case TypeCode.SByte:
						if (Value is sbyte)
						{
							return (byte)((sbyte)Value);
						}
						return (byte)convertible.ToSByte(null);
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
					case TypeCode.UInt16:
						if (Value is ushort)
						{
							return (byte)((ushort)Value);
						}
						return (byte)convertible.ToUInt16(null);
					case TypeCode.Int32:
						if (Value is int)
						{
							return (byte)((int)Value);
						}
						return (byte)convertible.ToInt32(null);
					case TypeCode.UInt32:
						if (Value is uint)
						{
							return (byte)((uint)Value);
						}
						return (byte)convertible.ToUInt32(null);
					case TypeCode.Int64:
						if (Value is long)
						{
							return (byte)((long)Value);
						}
						return (byte)convertible.ToInt64(null);
					case TypeCode.UInt64:
						if (Value is ulong)
						{
							return (byte)((ulong)Value);
						}
						return (byte)convertible.ToUInt64(null);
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
						if (Value is decimal)
						{
							return convertible.ToByte(null);
						}
						return Convert.ToByte(convertible.ToDecimal(null));
					case TypeCode.String:
					{
						string text = Value as string;
						if (text != null)
						{
							return Conversions.ToByte(text);
						}
						return Conversions.ToByte(convertible.ToString(null));
					}
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(Value),
					"Byte"
				}));
			}
		}

		/// <summary>
		///               Converts a string to an <see cref="T:System.SByte" /> value.
		///           </summary>
		/// <returns>
		///               The SByte value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600033F RID: 831 RVA: 0x00012894 File Offset: 0x00011894
		[CLSCompliant(false)]
		public static sbyte ToSByte(string Value)
		{
			if (Value == null)
			{
				return 0;
			}
			checked
			{
				sbyte result;
				try
				{
					long num;
					if (Utils.IsHexOrOctValue(Value, ref num))
					{
						result = (sbyte)num;
					}
					else
					{
						result = (sbyte)Math.Round(Conversions.ParseDouble(Value));
					}
				}
				catch (FormatException innerException)
				{
					throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
					{
						Strings.Left(Value, 32),
						"SByte"
					}), innerException);
				}
				return result;
			}
		}

		/// <summary>
		///               Converts an object to an <see cref="T:System.SByte" /> value.
		///           </summary>
		/// <returns>
		///               The SByte value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000340 RID: 832 RVA: 0x00012904 File Offset: 0x00011904
		[CLSCompliant(false)]
		public static sbyte ToSByte(object Value)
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
						unchecked
						{
							if (Value is bool)
							{
								return (-(((bool)Value > false) ? 1 : 0)) ? 1 : 0;
							}
							return (-((convertible.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0;
						}
					case TypeCode.SByte:
						if (Value is sbyte)
						{
							return (sbyte)Value;
						}
						return convertible.ToSByte(null);
					case TypeCode.Byte:
						if (Value is byte)
						{
							return (sbyte)((byte)Value);
						}
						return (sbyte)convertible.ToByte(null);
					case TypeCode.Int16:
						if (Value is short)
						{
							return (sbyte)((short)Value);
						}
						return (sbyte)convertible.ToInt16(null);
					case TypeCode.UInt16:
						if (Value is ushort)
						{
							return (sbyte)((ushort)Value);
						}
						return (sbyte)convertible.ToUInt16(null);
					case TypeCode.Int32:
						if (Value is int)
						{
							return (sbyte)((int)Value);
						}
						return (sbyte)convertible.ToInt32(null);
					case TypeCode.UInt32:
						if (Value is uint)
						{
							return (sbyte)((uint)Value);
						}
						return (sbyte)convertible.ToUInt32(null);
					case TypeCode.Int64:
						if (Value is long)
						{
							return (sbyte)((long)Value);
						}
						return (sbyte)convertible.ToInt64(null);
					case TypeCode.UInt64:
						if (Value is ulong)
						{
							return (sbyte)((ulong)Value);
						}
						return (sbyte)convertible.ToUInt64(null);
					case TypeCode.Single:
						if (Value is float)
						{
							return (sbyte)Math.Round((double)((float)Value));
						}
						return (sbyte)Math.Round((double)convertible.ToSingle(null));
					case TypeCode.Double:
						if (Value is double)
						{
							return (sbyte)Math.Round((double)Value);
						}
						return (sbyte)Math.Round(convertible.ToDouble(null));
					case TypeCode.Decimal:
						if (Value is decimal)
						{
							return convertible.ToSByte(null);
						}
						return Convert.ToSByte(convertible.ToDecimal(null));
					case TypeCode.String:
					{
						string text = Value as string;
						if (text != null)
						{
							return Conversions.ToSByte(text);
						}
						return Conversions.ToSByte(convertible.ToString(null));
					}
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(Value),
					"SByte"
				}));
			}
		}

		/// <summary>
		///               Converts a string to a Short value.
		///           </summary>
		/// <returns>
		///               The Short value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000341 RID: 833 RVA: 0x00012B48 File Offset: 0x00011B48
		public static short ToShort(string Value)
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
						result = (short)Math.Round(Conversions.ParseDouble(Value));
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
		///               Converts an object to a Short value.
		///           </summary>
		/// <returns>
		///               The Short value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000342 RID: 834 RVA: 0x00012BB8 File Offset: 0x00011BB8
		public static short ToShort(object Value)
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
						unchecked
						{
							if (Value is bool)
							{
								return (-(((bool)Value > false) ? 1 : 0)) ? 1 : 0;
							}
							return (-((convertible.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0;
						}
					case TypeCode.SByte:
						if (Value is sbyte)
						{
							return (short)((sbyte)Value);
						}
						return (short)convertible.ToSByte(null);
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
					case TypeCode.UInt16:
						if (Value is ushort)
						{
							return (short)((ushort)Value);
						}
						return (short)convertible.ToUInt16(null);
					case TypeCode.Int32:
						if (Value is int)
						{
							return (short)((int)Value);
						}
						return (short)convertible.ToInt32(null);
					case TypeCode.UInt32:
						if (Value is uint)
						{
							return (short)((uint)Value);
						}
						return (short)convertible.ToUInt32(null);
					case TypeCode.Int64:
						if (Value is long)
						{
							return (short)((long)Value);
						}
						return (short)convertible.ToInt64(null);
					case TypeCode.UInt64:
						if (Value is ulong)
						{
							return (short)((ulong)Value);
						}
						return (short)convertible.ToUInt64(null);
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
						if (Value is decimal)
						{
							return convertible.ToInt16(null);
						}
						return Convert.ToInt16(convertible.ToDecimal(null));
					case TypeCode.String:
					{
						string text = Value as string;
						if (text != null)
						{
							return Conversions.ToShort(text);
						}
						return Conversions.ToShort(convertible.ToString(null));
					}
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(Value),
					"Short"
				}));
			}
		}

		/// <summary>
		///               Converts a string to a Ushort value.
		///           </summary>
		/// <returns>
		///               The Ushort value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000343 RID: 835 RVA: 0x00012DF8 File Offset: 0x00011DF8
		[CLSCompliant(false)]
		public static ushort ToUShort(string Value)
		{
			if (Value == null)
			{
				return 0;
			}
			checked
			{
				ushort result;
				try
				{
					long num;
					if (Utils.IsHexOrOctValue(Value, ref num))
					{
						result = (ushort)num;
					}
					else
					{
						result = (ushort)Math.Round(Conversions.ParseDouble(Value));
					}
				}
				catch (FormatException innerException)
				{
					throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
					{
						Strings.Left(Value, 32),
						"UShort"
					}), innerException);
				}
				return result;
			}
		}

		/// <summary>
		///               Converts an object to a Ushort value.
		///           </summary>
		/// <returns>
		///               The Ushort value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000344 RID: 836 RVA: 0x00012E68 File Offset: 0x00011E68
		[CLSCompliant(false)]
		public static ushort ToUShort(object Value)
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
						unchecked
						{
							if (Value is bool)
							{
								return (-(((bool)Value > false) ? 1 : 0)) ? 1 : 0;
							}
							return (-((convertible.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0;
						}
					case TypeCode.SByte:
						if (Value is sbyte)
						{
							return (ushort)((sbyte)Value);
						}
						return (ushort)convertible.ToSByte(null);
					case TypeCode.Byte:
						if (Value is byte)
						{
							return (ushort)((byte)Value);
						}
						return (ushort)convertible.ToByte(null);
					case TypeCode.Int16:
						if (Value is short)
						{
							return (ushort)((short)Value);
						}
						return (ushort)convertible.ToInt16(null);
					case TypeCode.UInt16:
						if (Value is ushort)
						{
							return (ushort)Value;
						}
						return convertible.ToUInt16(null);
					case TypeCode.Int32:
						if (Value is int)
						{
							return (ushort)((int)Value);
						}
						return (ushort)convertible.ToInt32(null);
					case TypeCode.UInt32:
						if (Value is uint)
						{
							return (ushort)((uint)Value);
						}
						return (ushort)convertible.ToUInt32(null);
					case TypeCode.Int64:
						if (Value is long)
						{
							return (ushort)((long)Value);
						}
						return (ushort)convertible.ToInt64(null);
					case TypeCode.UInt64:
						if (Value is ulong)
						{
							return (ushort)((ulong)Value);
						}
						return (ushort)convertible.ToUInt64(null);
					case TypeCode.Single:
						if (Value is float)
						{
							return (ushort)Math.Round((double)((float)Value));
						}
						return (ushort)Math.Round((double)convertible.ToSingle(null));
					case TypeCode.Double:
						if (Value is double)
						{
							return (ushort)Math.Round((double)Value);
						}
						return (ushort)Math.Round(convertible.ToDouble(null));
					case TypeCode.Decimal:
						if (Value is decimal)
						{
							return convertible.ToUInt16(null);
						}
						return Convert.ToUInt16(convertible.ToDecimal(null));
					case TypeCode.String:
					{
						string text = Value as string;
						if (text != null)
						{
							return Conversions.ToUShort(text);
						}
						return Conversions.ToUShort(convertible.ToString(null));
					}
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(Value),
					"UShort"
				}));
			}
		}

		/// <summary>
		///               Converts a string to an integer value.
		///           </summary>
		/// <returns>
		///               The int value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000345 RID: 837 RVA: 0x000130A8 File Offset: 0x000120A8
		public static int ToInteger(string Value)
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
						result = (int)Math.Round(Conversions.ParseDouble(Value));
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
		///               Converts an object to an integer value.
		///           </summary>
		/// <returns>
		///               The int value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000346 RID: 838 RVA: 0x00013118 File Offset: 0x00012118
		public static int ToInteger(object Value)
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
						unchecked
						{
							if (Value is bool)
							{
								return (-(((bool)Value > false) ? 1 : 0)) ? 1 : 0;
							}
							return (-((convertible.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0;
						}
					case TypeCode.SByte:
						if (Value is sbyte)
						{
							return (int)((sbyte)Value);
						}
						return (int)convertible.ToSByte(null);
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
					case TypeCode.UInt16:
						if (Value is ushort)
						{
							return (int)((ushort)Value);
						}
						return (int)convertible.ToUInt16(null);
					case TypeCode.Int32:
						if (Value is int)
						{
							return (int)Value;
						}
						return convertible.ToInt32(null);
					case TypeCode.UInt32:
						if (Value is uint)
						{
							return (int)((uint)Value);
						}
						return (int)convertible.ToUInt32(null);
					case TypeCode.Int64:
						if (Value is long)
						{
							return (int)((long)Value);
						}
						return (int)convertible.ToInt64(null);
					case TypeCode.UInt64:
						if (Value is ulong)
						{
							return (int)((ulong)Value);
						}
						return (int)convertible.ToUInt64(null);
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
						if (Value is decimal)
						{
							return convertible.ToInt32(null);
						}
						return Convert.ToInt32(convertible.ToDecimal(null));
					case TypeCode.String:
					{
						string text = Value as string;
						if (text != null)
						{
							return Conversions.ToInteger(text);
						}
						return Conversions.ToInteger(convertible.ToString(null));
					}
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(Value),
					"Integer"
				}));
			}
		}

		/// <summary>
		///               Converts a string to a Uint value.
		///           </summary>
		/// <returns>
		///               The Uint value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000347 RID: 839 RVA: 0x00013350 File Offset: 0x00012350
		[CLSCompliant(false)]
		public static uint ToUInteger(string Value)
		{
			if (Value == null)
			{
				return 0U;
			}
			checked
			{
				uint result;
				try
				{
					long num;
					if (Utils.IsHexOrOctValue(Value, ref num))
					{
						result = (uint)num;
					}
					else
					{
						result = (uint)Math.Round(Conversions.ParseDouble(Value));
					}
				}
				catch (FormatException innerException)
				{
					throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
					{
						Strings.Left(Value, 32),
						"UInteger"
					}), innerException);
				}
				return result;
			}
		}

		/// <summary>
		///               Converts an object to a Uint value.
		///           </summary>
		/// <returns>
		///               The Uint value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000348 RID: 840 RVA: 0x000133C0 File Offset: 0x000123C0
		[CLSCompliant(false)]
		public static uint ToUInteger(object Value)
		{
			if (Value == null)
			{
				return 0U;
			}
			IConvertible convertible = Value as IConvertible;
			checked
			{
				if (convertible != null)
				{
					switch (convertible.GetTypeCode())
					{
					case TypeCode.Boolean:
						unchecked
						{
							if (Value is bool)
							{
								return (-(((bool)Value > false) ? 1U : 0U)) ? 1U : 0U;
							}
							return (-((convertible.ToBoolean(null) > false) ? 1U : 0U)) ? 1U : 0U;
						}
					case TypeCode.SByte:
						if (Value is sbyte)
						{
							return (uint)((sbyte)Value);
						}
						return (uint)convertible.ToSByte(null);
					case TypeCode.Byte:
						if (Value is byte)
						{
							return (uint)((byte)Value);
						}
						return (uint)convertible.ToByte(null);
					case TypeCode.Int16:
						if (Value is short)
						{
							return (uint)((short)Value);
						}
						return (uint)convertible.ToInt16(null);
					case TypeCode.UInt16:
						if (Value is ushort)
						{
							return (uint)((ushort)Value);
						}
						return (uint)convertible.ToUInt16(null);
					case TypeCode.Int32:
						if (Value is int)
						{
							return (uint)((int)Value);
						}
						return (uint)convertible.ToInt32(null);
					case TypeCode.UInt32:
						if (Value is uint)
						{
							return (uint)Value;
						}
						return convertible.ToUInt32(null);
					case TypeCode.Int64:
						if (Value is long)
						{
							return (uint)((long)Value);
						}
						return (uint)convertible.ToInt64(null);
					case TypeCode.UInt64:
						if (Value is ulong)
						{
							return (uint)((ulong)Value);
						}
						return (uint)convertible.ToUInt64(null);
					case TypeCode.Single:
						if (Value is float)
						{
							return (uint)Math.Round((double)((float)Value));
						}
						return (uint)Math.Round((double)convertible.ToSingle(null));
					case TypeCode.Double:
						if (Value is double)
						{
							return (uint)Math.Round((double)Value);
						}
						return (uint)Math.Round(convertible.ToDouble(null));
					case TypeCode.Decimal:
						if (Value is decimal)
						{
							return convertible.ToUInt32(null);
						}
						return Convert.ToUInt32(convertible.ToDecimal(null));
					case TypeCode.String:
					{
						string text = Value as string;
						if (text != null)
						{
							return Conversions.ToUInteger(text);
						}
						return Conversions.ToUInteger(convertible.ToString(null));
					}
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(Value),
					"UInteger"
				}));
			}
		}

		/// <summary>
		///               Converts a string to a Long value.
		///           </summary>
		/// <returns>
		///               The Long value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000349 RID: 841 RVA: 0x000135FC File Offset: 0x000125FC
		public static long ToLong(string Value)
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
					result = Convert.ToInt64(Conversions.ParseDecimal(Value, null));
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
		///               Converts an object to a Long value.
		///           </summary>
		/// <returns>
		///               The Long value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600034A RID: 842 RVA: 0x0001366C File Offset: 0x0001266C
		public static long ToLong(object Value)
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
					if (Value is bool)
					{
						return (-(((bool)Value > false) ? 1L : 0L)) ? 1L : 0L;
					}
					return (-((convertible.ToBoolean(null) > false) ? 1L : 0L)) ? 1L : 0L;
				case TypeCode.SByte:
					if (Value is sbyte)
					{
						return (long)((sbyte)Value);
					}
					return (long)convertible.ToSByte(null);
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
				case TypeCode.UInt16:
					if (Value is ushort)
					{
						return (long)((ulong)((ushort)Value));
					}
					return (long)((ulong)convertible.ToUInt16(null));
				case TypeCode.Int32:
					if (Value is int)
					{
						return (long)((int)Value);
					}
					return (long)convertible.ToInt32(null);
				case TypeCode.UInt32:
					if (Value is uint)
					{
						return (long)((ulong)((uint)Value));
					}
					return (long)((ulong)convertible.ToUInt32(null));
				case TypeCode.Int64:
					if (Value is long)
					{
						return (long)Value;
					}
					return convertible.ToInt64(null);
				case TypeCode.UInt64:
					checked
					{
						if (Value is ulong)
						{
							return (long)((ulong)Value);
						}
						return (long)convertible.ToUInt64(null);
					}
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
					if (Value is decimal)
					{
						return convertible.ToInt64(null);
					}
					return Convert.ToInt64(convertible.ToDecimal(null));
				case TypeCode.String:
				{
					string text = Value as string;
					if (text != null)
					{
						return Conversions.ToLong(text);
					}
					return Conversions.ToLong(convertible.ToString(null));
				}
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Long"
			}));
		}

		/// <summary>
		///               Converts a string to a Ulong value.
		///           </summary>
		/// <returns>
		///               The Ulong value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600034B RID: 843 RVA: 0x000138B0 File Offset: 0x000128B0
		[CLSCompliant(false)]
		public static ulong ToULong(string Value)
		{
			if (Value == null)
			{
				return 0UL;
			}
			ulong result;
			try
			{
				ulong num;
				if (Utils.IsHexOrOctValue(Value, ref num))
				{
					result = num;
				}
				else
				{
					result = Convert.ToUInt64(Conversions.ParseDecimal(Value, null));
				}
			}
			catch (FormatException innerException)
			{
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromStringTo", new string[]
				{
					Strings.Left(Value, 32),
					"ULong"
				}), innerException);
			}
			return result;
		}

		/// <summary>
		///               Converts an object to a Ulong value.
		///           </summary>
		/// <returns>
		///               The Ulong value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600034C RID: 844 RVA: 0x00013920 File Offset: 0x00012920
		[CLSCompliant(false)]
		public static ulong ToULong(object Value)
		{
			if (Value == null)
			{
				return 0UL;
			}
			IConvertible convertible = Value as IConvertible;
			checked
			{
				if (convertible != null)
				{
					switch (convertible.GetTypeCode())
					{
					case TypeCode.Boolean:
						unchecked
						{
							if (Value is bool)
							{
								return (ulong)((-(((bool)Value > false) ? 1L : 0L)) ? 1L : 0L);
							}
							return (ulong)((-((convertible.ToBoolean(null) > false) ? 1L : 0L)) ? 1L : 0L);
						}
					case TypeCode.SByte:
						if (Value is sbyte)
						{
							return (ulong)((sbyte)Value);
						}
						return (ulong)convertible.ToSByte(null);
					case TypeCode.Byte:
						unchecked
						{
							if (Value is byte)
							{
								return (ulong)((byte)Value);
							}
							return (ulong)convertible.ToByte(null);
						}
					case TypeCode.Int16:
						if (Value is short)
						{
							return (ulong)((short)Value);
						}
						return (ulong)convertible.ToInt16(null);
					case TypeCode.UInt16:
						unchecked
						{
							if (Value is ushort)
							{
								return (ulong)((ushort)Value);
							}
							return (ulong)convertible.ToUInt16(null);
						}
					case TypeCode.Int32:
						if (Value is int)
						{
							return (ulong)((int)Value);
						}
						return (ulong)convertible.ToInt32(null);
					case TypeCode.UInt32:
						unchecked
						{
							if (Value is uint)
							{
								return (ulong)((uint)Value);
							}
							return (ulong)convertible.ToUInt32(null);
						}
					case TypeCode.Int64:
						if (Value is long)
						{
							return (ulong)((long)Value);
						}
						return (ulong)convertible.ToInt64(null);
					case TypeCode.UInt64:
						if (Value is ulong)
						{
							return (ulong)Value;
						}
						return convertible.ToUInt64(null);
					case TypeCode.Single:
						if (Value is float)
						{
							return (ulong)Math.Round((double)((float)Value));
						}
						return (ulong)Math.Round((double)convertible.ToSingle(null));
					case TypeCode.Double:
						if (Value is double)
						{
							return (ulong)Math.Round((double)Value);
						}
						return (ulong)Math.Round(convertible.ToDouble(null));
					case TypeCode.Decimal:
						if (Value is decimal)
						{
							return convertible.ToUInt64(null);
						}
						return Convert.ToUInt64(convertible.ToDecimal(null));
					case TypeCode.String:
					{
						string text = Value as string;
						if (text != null)
						{
							return Conversions.ToULong(text);
						}
						return Conversions.ToULong(convertible.ToString(null));
					}
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(Value),
					"ULong"
				}));
			}
		}

		/// <summary>
		///               Converts a <see cref="T:System.Boolean" /> value to a <see cref="T:System.Decimal" /> value.
		///           </summary>
		/// <returns>
		///               The Decimal value of the Boolean value.
		///           </returns>
		/// <param name="Value">
		///               A Boolean value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600034D RID: 845 RVA: 0x00013B64 File Offset: 0x00012B64
		public static decimal ToDecimal(bool Value)
		{
			if (Value)
			{
				return -1m;
			}
			return 0m;
		}

		/// <summary>
		///               Converts a string to a <see cref="T:System.Decimal" /> value.
		///           </summary>
		/// <returns>
		///               The Decimal value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600034E RID: 846 RVA: 0x00013B80 File Offset: 0x00012B80
		public static decimal ToDecimal(string Value)
		{
			return Conversions.ToDecimal(Value, null);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00013B94 File Offset: 0x00012B94
		internal static decimal ToDecimal(string Value, NumberFormatInfo NumberFormat)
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
					result = Conversions.ParseDecimal(Value, NumberFormat);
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
		///               Converts an object to a <see cref="T:System.Decimal" /> value.
		///           </summary>
		/// <returns>
		///               The Decimal value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000350 RID: 848 RVA: 0x00013C1C File Offset: 0x00012C1C
		public static decimal ToDecimal(object Value)
		{
			return Conversions.ToDecimal(Value, null);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00013C30 File Offset: 0x00012C30
		internal static decimal ToDecimal(object Value, NumberFormatInfo NumberFormat)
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
					if (Value is bool)
					{
						return Conversions.ToDecimal((bool)Value);
					}
					return Conversions.ToDecimal(convertible.ToBoolean(null));
				case TypeCode.SByte:
					if (Value is sbyte)
					{
						return new decimal((int)((sbyte)Value));
					}
					return new decimal((int)convertible.ToSByte(null));
				case TypeCode.Byte:
					if (Value is byte)
					{
						return new decimal((int)((byte)Value));
					}
					return new decimal((int)convertible.ToByte(null));
				case TypeCode.Int16:
					if (Value is short)
					{
						return new decimal((int)((short)Value));
					}
					return new decimal((int)convertible.ToInt16(null));
				case TypeCode.UInt16:
					if (Value is ushort)
					{
						return new decimal((int)((ushort)Value));
					}
					return new decimal((int)convertible.ToUInt16(null));
				case TypeCode.Int32:
					if (Value is int)
					{
						return new decimal((int)Value);
					}
					return new decimal(convertible.ToInt32(null));
				case TypeCode.UInt32:
					if (Value is uint)
					{
						return new decimal((uint)Value);
					}
					return new decimal(convertible.ToUInt32(null));
				case TypeCode.Int64:
					if (Value is long)
					{
						return new decimal((long)Value);
					}
					return new decimal(convertible.ToInt64(null));
				case TypeCode.UInt64:
					if (Value is ulong)
					{
						return new decimal((ulong)Value);
					}
					return new decimal(convertible.ToUInt64(null));
				case TypeCode.Single:
					if (Value is float)
					{
						return new decimal((float)Value);
					}
					return new decimal(convertible.ToSingle(null));
				case TypeCode.Double:
					if (Value is double)
					{
						return new decimal((double)Value);
					}
					return new decimal(convertible.ToDouble(null));
				case TypeCode.Decimal:
					return convertible.ToDecimal(null);
				case TypeCode.String:
					return Conversions.ToDecimal(convertible.ToString(null), NumberFormat);
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Decimal"
			}));
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00013E90 File Offset: 0x00012E90
		private static decimal ParseDecimal(string Value, NumberFormatInfo NumberFormat)
		{
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			if (NumberFormat == null)
			{
				NumberFormat = cultureInfo.NumberFormat;
			}
			NumberFormatInfo normalizedNumberFormat = Conversions.GetNormalizedNumberFormat(NumberFormat);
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

		// Token: 0x06000353 RID: 851 RVA: 0x00013F18 File Offset: 0x00012F18
		private static NumberFormatInfo GetNormalizedNumberFormat(NumberFormatInfo InNumberFormat)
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

		/// <summary>
		///               Converts a <see cref="T:System.String" /> to a <see cref="T:System.Single" /> value.
		///           </summary>
		/// <returns>
		///               The Single value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000354 RID: 852 RVA: 0x000140F0 File Offset: 0x000130F0
		public static float ToSingle(string Value)
		{
			return Conversions.ToSingle(Value, null);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00014104 File Offset: 0x00013104
		internal static float ToSingle(string Value, NumberFormatInfo NumberFormat)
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
					double num2 = Conversions.ParseDouble(Value, NumberFormat);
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
		///               Converts an object to a <see cref="T:System.Single" /> value.
		///           </summary>
		/// <returns>
		///               The Single value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000356 RID: 854 RVA: 0x000141A0 File Offset: 0x000131A0
		public static float ToSingle(object Value)
		{
			return Conversions.ToSingle(Value, null);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000141B4 File Offset: 0x000131B4
		internal static float ToSingle(object Value, NumberFormatInfo NumberFormat)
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
					if (Value is bool)
					{
						return -((bool)Value > false);
					}
					return -(convertible.ToBoolean(null) > false);
				case TypeCode.SByte:
					if (Value is sbyte)
					{
						return (float)((sbyte)Value);
					}
					return (float)convertible.ToSByte(null);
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
				case TypeCode.UInt16:
					if (Value is ushort)
					{
						return (float)((ushort)Value);
					}
					return (float)convertible.ToUInt16(null);
				case TypeCode.Int32:
					if (Value is int)
					{
						return (float)((int)Value);
					}
					return (float)convertible.ToInt32(null);
				case TypeCode.UInt32:
					if (Value is uint)
					{
						return (uint)Value;
					}
					return convertible.ToUInt32(null);
				case TypeCode.Int64:
					if (Value is long)
					{
						return (float)((long)Value);
					}
					return (float)convertible.ToInt64(null);
				case TypeCode.UInt64:
					if (Value is ulong)
					{
						return (ulong)Value;
					}
					return convertible.ToUInt64(null);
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
					if (Value is decimal)
					{
						return convertible.ToSingle(null);
					}
					return Convert.ToSingle(convertible.ToDecimal(null));
				case TypeCode.String:
					return Conversions.ToSingle(convertible.ToString(null), NumberFormat);
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Single"
			}));
		}

		/// <summary>
		///               Converts a string to a <see cref="T:System.Double" /> value.
		///           </summary>
		/// <returns>
		///               The Double value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000358 RID: 856 RVA: 0x000143D8 File Offset: 0x000133D8
		public static double ToDouble(string Value)
		{
			return Conversions.ToDouble(Value, null);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x000143EC File Offset: 0x000133EC
		internal static double ToDouble(string Value, NumberFormatInfo NumberFormat)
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
					result = Conversions.ParseDouble(Value, NumberFormat);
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
		///               Converts an object to a <see cref="T:System.Double" /> value.
		///           </summary>
		/// <returns>
		///               The Double value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600035A RID: 858 RVA: 0x00014460 File Offset: 0x00013460
		public static double ToDouble(object Value)
		{
			return Conversions.ToDouble(Value, null);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00014474 File Offset: 0x00013474
		internal static double ToDouble(object Value, NumberFormatInfo NumberFormat)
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
					if (Value is bool)
					{
						return -((bool)Value > false);
					}
					return -(convertible.ToBoolean(null) > false);
				case TypeCode.SByte:
					if (Value is sbyte)
					{
						return (double)((sbyte)Value);
					}
					return (double)convertible.ToSByte(null);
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
				case TypeCode.UInt16:
					if (Value is ushort)
					{
						return (double)((ushort)Value);
					}
					return (double)convertible.ToUInt16(null);
				case TypeCode.Int32:
					if (Value is int)
					{
						return (double)((int)Value);
					}
					return (double)convertible.ToInt32(null);
				case TypeCode.UInt32:
					if (Value is uint)
					{
						return (uint)Value;
					}
					return convertible.ToUInt32(null);
				case TypeCode.Int64:
					if (Value is long)
					{
						return (double)((long)Value);
					}
					return (double)convertible.ToInt64(null);
				case TypeCode.UInt64:
					if (Value is ulong)
					{
						return (ulong)Value;
					}
					return convertible.ToUInt64(null);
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
					if (Value is decimal)
					{
						return convertible.ToDouble(null);
					}
					return Convert.ToDouble(convertible.ToDecimal(null));
				case TypeCode.String:
					return Conversions.ToDouble(convertible.ToString(null), NumberFormat);
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Double"
			}));
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000146A0 File Offset: 0x000136A0
		private static double ParseDouble(string Value)
		{
			return Conversions.ParseDouble(Value, null);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000146B4 File Offset: 0x000136B4
		internal static bool TryParseDouble(string Value, ref double Result)
		{
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			NumberFormatInfo numberFormat = cultureInfo.NumberFormat;
			NumberFormatInfo normalizedNumberFormat = Conversions.GetNormalizedNumberFormat(numberFormat);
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

		// Token: 0x0600035E RID: 862 RVA: 0x0001477C File Offset: 0x0001377C
		private static double ParseDouble(string Value, NumberFormatInfo NumberFormat)
		{
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			if (NumberFormat == null)
			{
				NumberFormat = cultureInfo.NumberFormat;
			}
			NumberFormatInfo normalizedNumberFormat = Conversions.GetNormalizedNumberFormat(NumberFormat);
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

		/// <summary>
		///               Converts a string to a <see cref="T:System.DateTime" /> value.
		///           </summary>
		/// <returns>
		///               The DateTime value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600035F RID: 863 RVA: 0x00014804 File Offset: 0x00013804
		public static DateTime ToDate(string Value)
		{
			DateTime result;
			if (Conversions.TryParseDate(Value, ref result))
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
		///               Converts an object to a <see cref="T:System.DateTime" /> value.
		///           </summary>
		/// <returns>
		///               The DateTime value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000360 RID: 864 RVA: 0x00014848 File Offset: 0x00013848
		public static DateTime ToDate(object Value)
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
					if (Value is DateTime)
					{
						return (DateTime)Value;
					}
					return convertible.ToDateTime(null);
				case TypeCode.String:
				{
					string text = Value as string;
					if (text != null)
					{
						return Conversions.ToDate(text);
					}
					return Conversions.ToDate(convertible.ToString(null));
				}
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Date"
			}));
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00014928 File Offset: 0x00013928
		internal static bool TryParseDate(string Value, ref DateTime Result)
		{
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			return DateTime.TryParse(Utils.ToHalfwidthNumbers(Value, cultureInfo), cultureInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault, out Result);
		}

		/// <summary>
		///               Converts a string to a <see cref="T:System.Char" /> value.
		///           </summary>
		/// <returns>
		///               The Char value of the string.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000362 RID: 866 RVA: 0x0001494C File Offset: 0x0001394C
		public static char ToChar(string Value)
		{
			if (Value == null || Value.Length == 0)
			{
				return '\0';
			}
			return Value[0];
		}

		/// <summary>
		///               Converts an object to a <see cref="T:System.Char" /> value.
		///           </summary>
		/// <returns>
		///               The Char value of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000363 RID: 867 RVA: 0x00014970 File Offset: 0x00013970
		public static char ToChar(object Value)
		{
			if (Value == null)
			{
				return '\0';
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Char:
					if (Value is char)
					{
						return (char)Value;
					}
					return convertible.ToChar(null);
				case TypeCode.String:
				{
					string text = Value as string;
					if (text != null)
					{
						return Conversions.ToChar(text);
					}
					return Conversions.ToChar(convertible.ToString(null));
				}
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Char"
			}));
		}

		/// <summary>
		///               Converts a string to a one-dimensional <see cref="T:System.Char" /> array.
		///           </summary>
		/// <returns>
		///               A one-dimensional Char array.
		///           </returns>
		/// <param name="Value">
		///               The string to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000364 RID: 868 RVA: 0x00014A48 File Offset: 0x00013A48
		public static char[] ToCharArrayRankOne(string Value)
		{
			if (Value == null)
			{
				Value = "";
			}
			return Value.ToCharArray();
		}

		/// <summary>
		///               Converts an object to a one-dimensional <see cref="T:System.Char" /> array.
		///           </summary>
		/// <returns>
		///               A one-dimensional Char array.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000365 RID: 869 RVA: 0x00014A68 File Offset: 0x00013A68
		public static char[] ToCharArrayRankOne(object Value)
		{
			if (Value == null)
			{
				return "".ToCharArray();
			}
			char[] array = Value as char[];
			if (array != null && array.Rank == 1)
			{
				return array;
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null && convertible.GetTypeCode() == TypeCode.String)
			{
				return convertible.ToString(null).ToCharArray();
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"Char()"
			}));
		}

		/// <summary>
		///               Converts a <see cref="T:System.Boolean" /> value to a <see cref="T:System.String" />.
		///           </summary>
		/// <returns>
		///               The String representation of the Boolean value.
		///           </returns>
		/// <param name="Value">
		///               The Boolean value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000366 RID: 870 RVA: 0x00014AE4 File Offset: 0x00013AE4
		public static string ToString(bool Value)
		{
			if (Value)
			{
				return bool.TrueString;
			}
			return bool.FalseString;
		}

		/// <summary>
		///               Converts a <see cref="T:System.Byte" /> value to a <see cref="T:System.String" />.
		///           </summary>
		/// <returns>
		///               The String representation of the Byte value.
		///           </returns>
		/// <param name="Value">
		///               The Byte value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000367 RID: 871 RVA: 0x00014B00 File Offset: 0x00013B00
		public static string ToString(byte Value)
		{
			return Value.ToString(null, null);
		}

		/// <summary>
		///               Converts a <see cref="T:System.Char" /> value to a <see cref="T:System.String" />.
		///           </summary>
		/// <returns>
		///               The String representation of the Char value.
		///           </returns>
		/// <param name="Value">
		///               The Char value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000368 RID: 872 RVA: 0x00014B18 File Offset: 0x00013B18
		public static string ToString(char Value)
		{
			return Value.ToString();
		}

		/// <summary>
		///               Converts a <see cref="T:System.Char" /> array to a string.
		///           </summary>
		/// <returns>
		///               The string representation of the specified array.
		///           </returns>
		/// <param name="Value">
		///               The Char array to convert.
		///           </param>
		// Token: 0x06000369 RID: 873 RVA: 0x00014B2C File Offset: 0x00013B2C
		public static string FromCharArray(char[] Value)
		{
			return new string(Value);
		}

		/// <summary>
		///               Converts a <see cref="T:System.Char" /> value to a string, given a byte count.
		///           </summary>
		/// <returns>
		///               The string representation of the specified value.
		///           </returns>
		/// <param name="Value">
		///               The Char value to convert.
		///           </param>
		/// <param name="Count">
		///               The byte count of the Char value.
		///           </param>
		// Token: 0x0600036A RID: 874 RVA: 0x00014B40 File Offset: 0x00013B40
		public static string FromCharAndCount(char Value, int Count)
		{
			return new string(Value, Count);
		}

		/// <summary>
		///               Converts a subset of a <see cref="T:System.Char" /> array to a string.
		///           </summary>
		/// <returns>
		///               The string representation of the specified array from the start position to the specified length.
		///           </returns>
		/// <param name="Value">
		///               The Char array to convert.
		///           </param>
		/// <param name="StartIndex">
		///               Zero-based index of the start position.
		///           </param>
		/// <param name="Length">
		///               Length of the subset in bytes.
		///           </param>
		// Token: 0x0600036B RID: 875 RVA: 0x00014B54 File Offset: 0x00013B54
		public static string FromCharArraySubset(char[] Value, int StartIndex, int Length)
		{
			return new string(Value, StartIndex, Length);
		}

		/// <summary>
		///               Converts a Short value to a <see cref="T:System.String" /> value.
		///           </summary>
		/// <returns>
		///               The String representation of the Short value.
		///           </returns>
		/// <param name="Value">
		///               The Short value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600036C RID: 876 RVA: 0x00014B6C File Offset: 0x00013B6C
		public static string ToString(short Value)
		{
			return Value.ToString(null, null);
		}

		/// <summary>
		///               Converts an integer value to a <see cref="T:System.String" /> value.
		///           </summary>
		/// <returns>
		///               The String representation of the int value.
		///           </returns>
		/// <param name="Value">
		///               The int value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600036D RID: 877 RVA: 0x00014B84 File Offset: 0x00013B84
		public static string ToString(int Value)
		{
			return Value.ToString(null, null);
		}

		/// <summary>
		///               Converts a uint value to a <see cref="T:System.String" /> value.
		///           </summary>
		/// <returns>
		///               The String representation of the Uint value.
		///           </returns>
		/// <param name="Value">
		///               The Uint value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600036E RID: 878 RVA: 0x00014B9C File Offset: 0x00013B9C
		[CLSCompliant(false)]
		public static string ToString(uint Value)
		{
			return Value.ToString(null, null);
		}

		/// <summary>
		///               Converts a Long value to a <see cref="T:System.String" /> value.
		///           </summary>
		/// <returns>
		///               The String representation of the Long value.
		///           </returns>
		/// <param name="Value">
		///               The Long value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600036F RID: 879 RVA: 0x00014BB4 File Offset: 0x00013BB4
		public static string ToString(long Value)
		{
			return Value.ToString(null, null);
		}

		/// <summary>
		///               Converts a Ulong value to a <see cref="T:System.String" /> value.
		///           </summary>
		/// <returns>
		///               The String representation of the Ulong value.
		///           </returns>
		/// <param name="Value">
		///               The Ulong value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000370 RID: 880 RVA: 0x00014BCC File Offset: 0x00013BCC
		[CLSCompliant(false)]
		public static string ToString(ulong Value)
		{
			return Value.ToString(null, null);
		}

		/// <summary>
		///               Converts a <see cref="T:System.Single" /> value (a single-precision floating point number) to a <see cref="T:System.String" /> value.
		///           </summary>
		/// <returns>
		///               The String representation of the Single value.
		///           </returns>
		/// <param name="Value">
		///               The Single value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000371 RID: 881 RVA: 0x00014BE4 File Offset: 0x00013BE4
		public static string ToString(float Value)
		{
			return Conversions.ToString(Value, null);
		}

		/// <summary>
		///               Converts a <see cref="T:System.Double" /> value to a <see cref="T:System.String" /> value.
		///           </summary>
		/// <returns>
		///               The String representation of the Double value.
		///           </returns>
		/// <param name="Value">
		///               The Double value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000372 RID: 882 RVA: 0x00014BF8 File Offset: 0x00013BF8
		public static string ToString(double Value)
		{
			return Conversions.ToString(Value, null);
		}

		/// <summary>
		///               Converts a <see cref="T:System.Single" /> value to a <see cref="T:System.String" /> value, using the specified number format.
		///           </summary>
		/// <returns>
		///               The String representation of the Single value.
		///           </returns>
		/// <param name="Value">
		///               The Single value to convert.
		///           </param>
		/// <param name="NumberFormat">
		///               The number format to use, according to <see cref="T:System.Globalization.NumberFormatInfo" />.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000373 RID: 883 RVA: 0x00014C0C File Offset: 0x00013C0C
		public static string ToString(float Value, NumberFormatInfo NumberFormat)
		{
			return Value.ToString(null, NumberFormat);
		}

		/// <summary>
		///               Converts a <see cref="T:System.Double" /> value to a <see cref="T:System.String" /> value, using the specified number format.
		///           </summary>
		/// <returns>
		///               The String representation of the Double value.
		///           </returns>
		/// <param name="Value">
		///               The Double value to convert.
		///           </param>
		/// <param name="NumberFormat">
		///               The number format to use, according to <see cref="T:System.Globalization.NumberFormatInfo" />.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000374 RID: 884 RVA: 0x00014C24 File Offset: 0x00013C24
		public static string ToString(double Value, NumberFormatInfo NumberFormat)
		{
			return Value.ToString("G", NumberFormat);
		}

		/// <summary>
		///               Converts a <see cref="T:System.DateTime" /> value to a <see cref="T:System.String" /> value.
		///           </summary>
		/// <returns>
		///               The String representation of the DateTime value.
		///           </returns>
		/// <param name="Value">
		///               The DateTime value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000375 RID: 885 RVA: 0x00014C40 File Offset: 0x00013C40
		public static string ToString(DateTime Value)
		{
			long ticks = Value.TimeOfDay.Ticks;
			if (ticks == Value.Ticks || (Value.Year == 1899 && Value.Month == 12 && Value.Day == 30))
			{
				return Value.ToString("T", null);
			}
			if (ticks == 0L)
			{
				return Value.ToString("d", null);
			}
			return Value.ToString("G", null);
		}

		/// <summary>
		///               Converts a <see cref="T:System.Decimal" /> value to a <see cref="T:System.String" /> value.
		///           </summary>
		/// <returns>
		///               The String representation of the Decimal value.
		///           </returns>
		/// <param name="Value">
		///               The Decimal value to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000376 RID: 886 RVA: 0x00014CBC File Offset: 0x00013CBC
		public static string ToString(decimal Value)
		{
			return Conversions.ToString(Value, null);
		}

		/// <summary>
		///               Converts a <see cref="T:System.Decimal" /> value to a <see cref="T:System.String" /> value, using the specified number format.
		///           </summary>
		/// <returns>
		///               The String representation of the Decimal value.
		///           </returns>
		/// <param name="Value">
		///               The decimal value to convert.
		///           </param>
		/// <param name="NumberFormat">
		///               The number format to use, according to <see cref="T:System.Globalization.NumberFormatInfo" />.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000377 RID: 887 RVA: 0x00014CD0 File Offset: 0x00013CD0
		public static string ToString(decimal Value, NumberFormatInfo NumberFormat)
		{
			return Value.ToString("G", NumberFormat);
		}

		/// <summary>
		///               Converts an object to a <see cref="T:System.String" /> value.
		///           </summary>
		/// <returns>
		///               The String representation of the object.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000378 RID: 888 RVA: 0x00014CEC File Offset: 0x00013CEC
		public static string ToString(object Value)
		{
			if (Value == null)
			{
				return null;
			}
			string text = Value as string;
			if (text != null)
			{
				return text;
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
					return Conversions.ToString(convertible.ToBoolean(null));
				case TypeCode.Char:
					return Conversions.ToString(convertible.ToChar(null));
				case TypeCode.SByte:
					return Conversions.ToString((int)convertible.ToSByte(null));
				case TypeCode.Byte:
					return Conversions.ToString(convertible.ToByte(null));
				case TypeCode.Int16:
					return Conversions.ToString((int)convertible.ToInt16(null));
				case TypeCode.UInt16:
					return Conversions.ToString((uint)convertible.ToUInt16(null));
				case TypeCode.Int32:
					return Conversions.ToString(convertible.ToInt32(null));
				case TypeCode.UInt32:
					return Conversions.ToString(convertible.ToUInt32(null));
				case TypeCode.Int64:
					return Conversions.ToString(convertible.ToInt64(null));
				case TypeCode.UInt64:
					return Conversions.ToString(convertible.ToUInt64(null));
				case TypeCode.Single:
					return Conversions.ToString(convertible.ToSingle(null));
				case TypeCode.Double:
					return Conversions.ToString(convertible.ToDouble(null));
				case TypeCode.Decimal:
					return Conversions.ToString(convertible.ToDecimal(null));
				case TypeCode.DateTime:
					return Conversions.ToString(convertible.ToDateTime(null));
				case TypeCode.String:
					return convertible.ToString(null);
				}
			}
			else
			{
				char[] array = Value as char[];
				if (array != null)
				{
					return new string(array);
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"String"
			}));
		}

		/// <summary>
		///               Converts an object to a generic type <paramref name="T" />.
		///           </summary>
		/// <returns>
		///               A structure or object of generic type <paramref name="T" />.
		///           </returns>
		/// <param name="Value">
		///               The object to convert.
		///           </param>
		/// <typeparam name="T">
		///               The type to convert <paramref name="Value" /> to.
		///           </typeparam>
		// Token: 0x06000379 RID: 889 RVA: 0x00014E6C File Offset: 0x00013E6C
		public static T ToGenericParameter<T>(object Value)
		{
			if (Value == null)
			{
				return default(T);
			}
			Type typeFromHandle = typeof(T);
			switch (Symbols.GetTypeCode(typeFromHandle))
			{
			case TypeCode.Boolean:
				return (T)((object)Conversions.ToBoolean(Value));
			case TypeCode.Char:
				return (T)((object)Conversions.ToChar(Value));
			case TypeCode.SByte:
				return (T)((object)Conversions.ToSByte(Value));
			case TypeCode.Byte:
				return (T)((object)Conversions.ToByte(Value));
			case TypeCode.Int16:
				return (T)((object)Conversions.ToShort(Value));
			case TypeCode.UInt16:
				return (T)((object)Conversions.ToUShort(Value));
			case TypeCode.Int32:
				return (T)((object)Conversions.ToInteger(Value));
			case TypeCode.UInt32:
				return (T)((object)Conversions.ToUInteger(Value));
			case TypeCode.Int64:
				return (T)((object)Conversions.ToLong(Value));
			case TypeCode.UInt64:
				return (T)((object)Conversions.ToULong(Value));
			case TypeCode.Single:
				return (T)((object)Conversions.ToSingle(Value));
			case TypeCode.Double:
				return (T)((object)Conversions.ToDouble(Value));
			case TypeCode.Decimal:
				return (T)((object)Conversions.ToDecimal(Value));
			case TypeCode.DateTime:
				return (T)((object)Conversions.ToDate(Value));
			case TypeCode.String:
				return (T)((object)Conversions.ToString(Value));
			}
			return (T)((object)Value);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00014FE8 File Offset: 0x00013FE8
		private static object CastSByteEnum(sbyte Expression, Type TargetType)
		{
			if (Symbols.IsEnum(TargetType))
			{
				return Enum.ToObject(TargetType, Expression);
			}
			return Expression;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0001500C File Offset: 0x0001400C
		private static object CastByteEnum(byte Expression, Type TargetType)
		{
			if (Symbols.IsEnum(TargetType))
			{
				return Enum.ToObject(TargetType, Expression);
			}
			return Expression;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00015030 File Offset: 0x00014030
		private static object CastInt16Enum(short Expression, Type TargetType)
		{
			if (Symbols.IsEnum(TargetType))
			{
				return Enum.ToObject(TargetType, Expression);
			}
			return Expression;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00015054 File Offset: 0x00014054
		private static object CastUInt16Enum(ushort Expression, Type TargetType)
		{
			if (Symbols.IsEnum(TargetType))
			{
				return Enum.ToObject(TargetType, Expression);
			}
			return Expression;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00015078 File Offset: 0x00014078
		private static object CastInt32Enum(int Expression, Type TargetType)
		{
			if (Symbols.IsEnum(TargetType))
			{
				return Enum.ToObject(TargetType, Expression);
			}
			return Expression;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0001509C File Offset: 0x0001409C
		private static object CastUInt32Enum(uint Expression, Type TargetType)
		{
			if (Symbols.IsEnum(TargetType))
			{
				return Enum.ToObject(TargetType, Expression);
			}
			return Expression;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x000150C0 File Offset: 0x000140C0
		private static object CastInt64Enum(long Expression, Type TargetType)
		{
			if (Symbols.IsEnum(TargetType))
			{
				return Enum.ToObject(TargetType, Expression);
			}
			return Expression;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x000150E4 File Offset: 0x000140E4
		private static object CastUInt64Enum(ulong Expression, Type TargetType)
		{
			if (Symbols.IsEnum(TargetType))
			{
				return Enum.ToObject(TargetType, Expression);
			}
			return Expression;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00015108 File Offset: 0x00014108
		internal static object ForceValueCopy(object Expression, Type TargetType)
		{
			IConvertible convertible = Expression as IConvertible;
			if (convertible == null)
			{
				return Expression;
			}
			switch (convertible.GetTypeCode())
			{
			case TypeCode.Boolean:
				return convertible.ToBoolean(null);
			case TypeCode.Char:
				return convertible.ToChar(null);
			case TypeCode.SByte:
				return Conversions.CastSByteEnum(convertible.ToSByte(null), TargetType);
			case TypeCode.Byte:
				return Conversions.CastByteEnum(convertible.ToByte(null), TargetType);
			case TypeCode.Int16:
				return Conversions.CastInt16Enum(convertible.ToInt16(null), TargetType);
			case TypeCode.UInt16:
				return Conversions.CastUInt16Enum(convertible.ToUInt16(null), TargetType);
			case TypeCode.Int32:
				return Conversions.CastInt32Enum(convertible.ToInt32(null), TargetType);
			case TypeCode.UInt32:
				return Conversions.CastUInt32Enum(convertible.ToUInt32(null), TargetType);
			case TypeCode.Int64:
				return Conversions.CastInt64Enum(convertible.ToInt64(null), TargetType);
			case TypeCode.UInt64:
				return Conversions.CastUInt64Enum(convertible.ToUInt64(null), TargetType);
			case TypeCode.Single:
				return convertible.ToSingle(null);
			case TypeCode.Double:
				return convertible.ToDouble(null);
			case TypeCode.Decimal:
				return convertible.ToDecimal(null);
			case TypeCode.DateTime:
				return convertible.ToDateTime(null);
			}
			return Expression;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0001523C File Offset: 0x0001423C
		private static object ChangeIntrinsicType(object Expression, Type TargetType)
		{
			switch (Symbols.GetTypeCode(TargetType))
			{
			case TypeCode.Boolean:
				return Conversions.ToBoolean(Expression);
			case TypeCode.Char:
				return Conversions.ToChar(Expression);
			case TypeCode.SByte:
				return Conversions.CastSByteEnum(Conversions.ToSByte(Expression), TargetType);
			case TypeCode.Byte:
				return Conversions.CastByteEnum(Conversions.ToByte(Expression), TargetType);
			case TypeCode.Int16:
				return Conversions.CastInt16Enum(Conversions.ToShort(Expression), TargetType);
			case TypeCode.UInt16:
				return Conversions.CastUInt16Enum(Conversions.ToUShort(Expression), TargetType);
			case TypeCode.Int32:
				return Conversions.CastInt32Enum(Conversions.ToInteger(Expression), TargetType);
			case TypeCode.UInt32:
				return Conversions.CastUInt32Enum(Conversions.ToUInteger(Expression), TargetType);
			case TypeCode.Int64:
				return Conversions.CastInt64Enum(Conversions.ToLong(Expression), TargetType);
			case TypeCode.UInt64:
				return Conversions.CastUInt64Enum(Conversions.ToULong(Expression), TargetType);
			case TypeCode.Single:
				return Conversions.ToSingle(Expression);
			case TypeCode.Double:
				return Conversions.ToDouble(Expression);
			case TypeCode.Decimal:
				return Conversions.ToDecimal(Expression);
			case TypeCode.DateTime:
				return Conversions.ToDate(Expression);
			case TypeCode.String:
				return Conversions.ToString(Expression);
			}
			throw new Exception();
		}

		/// <summary>
		///               Converts an object to the specified type.
		///           </summary>
		/// <returns>
		///               An object of the specified target type.
		///           </returns>
		/// <param name="Expression">
		///               The object to convert.
		///           </param>
		/// <param name="TargetType">
		///               The type to which to convert the object.
		///           </param>
		// Token: 0x06000384 RID: 900 RVA: 0x00015364 File Offset: 0x00014364
		public static object ChangeType(object Expression, Type TargetType)
		{
			if (TargetType == null)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"TargetType"
				}));
			}
			if (Expression == null)
			{
				if (Symbols.IsValueType(TargetType))
				{
					ReflectionPermission reflectionPermission = new ReflectionPermission(ReflectionPermissionFlag.NoFlags);
					reflectionPermission.Demand();
					return Activator.CreateInstance(TargetType);
				}
				return null;
			}
			else
			{
				Type type = Expression.GetType();
				if (TargetType.IsByRef)
				{
					TargetType = TargetType.GetElementType();
				}
				if (TargetType == type || Symbols.IsRootObjectType(TargetType))
				{
					return Expression;
				}
				TypeCode typeCode = Symbols.GetTypeCode(TargetType);
				if (Symbols.IsIntrinsicType(typeCode))
				{
					TypeCode typeCode2 = Symbols.GetTypeCode(type);
					if (Symbols.IsIntrinsicType(typeCode2))
					{
						return Conversions.ChangeIntrinsicType(Expression, TargetType);
					}
				}
				if (TargetType.IsInstanceOfType(Expression))
				{
					return Expression;
				}
				if (Symbols.IsCharArrayRankOne(TargetType) && Symbols.IsStringType(type))
				{
					return Conversions.ToCharArrayRankOne((string)Expression);
				}
				if (Symbols.IsStringType(TargetType) && Symbols.IsCharArrayRankOne(type))
				{
					return new string((char[])Expression);
				}
				if (ConversionResolution.ClassifyPredefinedConversion(TargetType, type) == ConversionResolution.ConversionClass.None && (Symbols.IsClassOrValueType(type) || Symbols.IsClassOrValueType(TargetType)) && (!Symbols.IsIntrinsicType(type) || !Symbols.IsIntrinsicType(TargetType)))
				{
					Symbols.Method method = null;
					ConversionResolution.ConversionClass conversionClass = ConversionResolution.ClassifyUserDefinedConversion(TargetType, type, ref method);
					if (method != null)
					{
						Symbols.Container container = new Symbols.Container(method.DeclaringType);
						object expression = container.InvokeMethod(method, new object[]
						{
							Expression
						}, null, BindingFlags.InvokeMethod);
						return Conversions.ChangeType(expression, TargetType);
					}
					if (conversionClass == ConversionResolution.ConversionClass.Ambiguous)
					{
						throw new InvalidCastException(Utils.GetResourceString("AmbiguousCast2", new string[]
						{
							Utils.VBFriendlyName(type),
							Utils.VBFriendlyName(TargetType)
						}));
					}
				}
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(type),
					Utils.VBFriendlyName(TargetType)
				}));
			}
		}
	}
}
