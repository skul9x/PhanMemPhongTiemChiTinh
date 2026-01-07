using System;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The Conversion module contains the procedures used to perform various conversion operations.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200001F RID: 31
	[StandardModule]
	public sealed class Conversion
	{
		/// <summary>
		///               Returns the error message that corresponds to a given error number.
		///           </summary>
		/// <returns>
		///               Returns the error message that corresponds to a given error number.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000D3 RID: 211 RVA: 0x000049FC File Offset: 0x000039FC
		public static string ErrorToString()
		{
			return Information.Err().Description;
		}

		/// <summary>
		///               Returns the error message that corresponds to a given error number.
		///           </summary>
		/// <returns>
		///               Returns the error message that corresponds to a given error number.
		///           </returns>
		/// <param name="ErrorNumber">
		///               Optional. Any valid error number.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000D4 RID: 212 RVA: 0x00004A14 File Offset: 0x00003A14
		public static string ErrorToString(int ErrorNumber)
		{
			if (ErrorNumber >= 65535)
			{
				throw new ArgumentException(Utils.GetResourceString("MaxErrNumber"));
			}
			if (ErrorNumber > 0)
			{
				ErrorNumber = (-2146828288 | ErrorNumber);
			}
			if ((ErrorNumber & 536805376) == 655360)
			{
				ErrorNumber &= 65535;
				return Utils.GetResourceString((vbErrors)ErrorNumber);
			}
			if (ErrorNumber != 0)
			{
				return Utils.GetResourceString(vbErrors.UserDefined);
			}
			return "";
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000D5 RID: 213 RVA: 0x00004A78 File Offset: 0x00003A78
		public static short Fix(short Number)
		{
			return Number;
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000D6 RID: 214 RVA: 0x00004A88 File Offset: 0x00003A88
		public static int Fix(int Number)
		{
			return Number;
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000D7 RID: 215 RVA: 0x00004A98 File Offset: 0x00003A98
		public static long Fix(long Number)
		{
			return Number;
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000D8 RID: 216 RVA: 0x00004AA8 File Offset: 0x00003AA8
		public static double Fix(double Number)
		{
			if (Number >= 0.0)
			{
				return Math.Floor(Number);
			}
			return -Math.Floor(-Number);
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000D9 RID: 217 RVA: 0x00004AD0 File Offset: 0x00003AD0
		public static float Fix(float Number)
		{
			if (Number >= 0f)
			{
				return (float)Math.Floor((double)Number);
			}
			return (float)(-(float)Math.Floor((double)(-(double)Number)));
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000DA RID: 218 RVA: 0x00004AF8 File Offset: 0x00003AF8
		public static decimal Fix(decimal Number)
		{
			if (Number < 0m)
			{
				return decimal.Negate(decimal.Floor(decimal.Negate(Number)));
			}
			return decimal.Floor(Number);
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000DB RID: 219 RVA: 0x00004B2C File Offset: 0x00003B2C
		public static object Fix(object Number)
		{
			if (Number == null)
			{
				throw new ArgumentNullException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"Number"
				}));
			}
			IConvertible convertible = Number as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
					return convertible.ToInt32(null);
				case TypeCode.SByte:
				case TypeCode.Byte:
				case TypeCode.Int16:
				case TypeCode.UInt16:
				case TypeCode.Int32:
				case TypeCode.UInt32:
				case TypeCode.Int64:
				case TypeCode.UInt64:
					return Number;
				case TypeCode.Single:
					return Conversion.Fix(convertible.ToSingle(null));
				case TypeCode.Double:
					return Conversion.Fix(convertible.ToDouble(null));
				case TypeCode.Decimal:
					return Conversion.Fix(convertible.ToDecimal(null));
				case TypeCode.String:
					return Conversion.Fix(Conversions.ToDouble(convertible.ToString(null)));
				}
			}
			throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_NotNumericType2", new string[]
			{
				"Number",
				Number.GetType().FullName
			})), 13);
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000DC RID: 220 RVA: 0x00004C48 File Offset: 0x00003C48
		public static short Int(short Number)
		{
			return Number;
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000DD RID: 221 RVA: 0x00004C58 File Offset: 0x00003C58
		public static int Int(int Number)
		{
			return Number;
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000DE RID: 222 RVA: 0x00004C68 File Offset: 0x00003C68
		public static long Int(long Number)
		{
			return Number;
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000DF RID: 223 RVA: 0x00004C78 File Offset: 0x00003C78
		public static double Int(double Number)
		{
			return Math.Floor(Number);
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000E0 RID: 224 RVA: 0x00004C8C File Offset: 0x00003C8C
		public static float Int(float Number)
		{
			return (float)Math.Floor((double)Number);
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000E1 RID: 225 RVA: 0x00004CA4 File Offset: 0x00003CA4
		public static decimal Int(decimal Number)
		{
			return decimal.Floor(Number);
		}

		/// <summary>
		///               Return the integer portion of a number.
		///           </summary>
		/// <returns>
		///               Return the integer portion of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. A number of type Double or any valid numeric expression. If <paramref name="Number" /> contains Nothing, Nothing is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000E2 RID: 226 RVA: 0x00004CB8 File Offset: 0x00003CB8
		public static object Int(object Number)
		{
			if (Number == null)
			{
				throw new ArgumentNullException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"Number"
				}));
			}
			IConvertible convertible = Number as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
					return convertible.ToInt32(null);
				case TypeCode.SByte:
				case TypeCode.Byte:
				case TypeCode.Int16:
				case TypeCode.UInt16:
				case TypeCode.Int32:
				case TypeCode.UInt32:
				case TypeCode.Int64:
				case TypeCode.UInt64:
					return Number;
				case TypeCode.Single:
					return Conversion.Int(convertible.ToSingle(null));
				case TypeCode.Double:
					return Conversion.Int(convertible.ToDouble(null));
				case TypeCode.Decimal:
					return Conversion.Int(convertible.ToDecimal(null));
				case TypeCode.String:
					return Conversion.Int(Conversions.ToDouble(convertible.ToString(null)));
				}
			}
			throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_NotNumericType2", new string[]
			{
				"Number",
				Number.GetType().FullName
			})), 13);
		}

		/// <summary>
		///               Returns a string representing the hexadecimal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the hexadecimal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000E3 RID: 227 RVA: 0x00004DD4 File Offset: 0x00003DD4
		[CLSCompliant(false)]
		public static string Hex(sbyte Number)
		{
			return Number.ToString("X");
		}

		/// <summary>
		///               Returns a string representing the hexadecimal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the hexadecimal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000E4 RID: 228 RVA: 0x00004DF0 File Offset: 0x00003DF0
		public static string Hex(byte Number)
		{
			return Number.ToString("X");
		}

		/// <summary>
		///               Returns a string representing the hexadecimal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the hexadecimal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000E5 RID: 229 RVA: 0x00004E0C File Offset: 0x00003E0C
		public static string Hex(short Number)
		{
			return Number.ToString("X");
		}

		/// <summary>
		///               Returns a string representing the hexadecimal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the hexadecimal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000E6 RID: 230 RVA: 0x00004E28 File Offset: 0x00003E28
		[CLSCompliant(false)]
		public static string Hex(ushort Number)
		{
			return Number.ToString("X");
		}

		/// <summary>
		///               Returns a string representing the hexadecimal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the hexadecimal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000E7 RID: 231 RVA: 0x00004E44 File Offset: 0x00003E44
		public static string Hex(int Number)
		{
			return Number.ToString("X");
		}

		/// <summary>
		///               Returns a string representing the hexadecimal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the hexadecimal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000E8 RID: 232 RVA: 0x00004E60 File Offset: 0x00003E60
		[CLSCompliant(false)]
		public static string Hex(uint Number)
		{
			return Number.ToString("X");
		}

		/// <summary>
		///               Returns a string representing the hexadecimal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the hexadecimal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000E9 RID: 233 RVA: 0x00004E7C File Offset: 0x00003E7C
		public static string Hex(long Number)
		{
			return Number.ToString("X");
		}

		/// <summary>
		///               Returns a string representing the hexadecimal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the hexadecimal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000EA RID: 234 RVA: 0x00004E98 File Offset: 0x00003E98
		[CLSCompliant(false)]
		public static string Hex(ulong Number)
		{
			return Number.ToString("X");
		}

		/// <summary>
		///               Returns a string representing the hexadecimal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the hexadecimal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000EB RID: 235 RVA: 0x00004EB4 File Offset: 0x00003EB4
		public static string Hex(object Number)
		{
			if (Number == null)
			{
				throw new ArgumentNullException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"Number"
				}));
			}
			IConvertible convertible = Number as IConvertible;
			if (convertible != null)
			{
				long num;
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
				case TypeCode.Char:
				case TypeCode.DateTime:
				case (TypeCode)17:
					goto IL_13D;
				case TypeCode.SByte:
					return Conversion.Hex(convertible.ToSByte(null));
				case TypeCode.Byte:
					return Conversion.Hex(convertible.ToByte(null));
				case TypeCode.Int16:
					return Conversion.Hex(convertible.ToInt16(null));
				case TypeCode.UInt16:
					return Conversion.Hex(convertible.ToUInt16(null));
				case TypeCode.Int32:
					return Conversion.Hex(convertible.ToInt32(null));
				case TypeCode.UInt32:
					return Conversion.Hex(convertible.ToUInt32(null));
				case TypeCode.Int64:
				case TypeCode.Single:
				case TypeCode.Double:
				case TypeCode.Decimal:
					num = convertible.ToInt64(null);
					break;
				case TypeCode.UInt64:
					return Conversion.Hex(convertible.ToUInt64(null));
				case TypeCode.String:
					try
					{
						num = Conversions.ToLong(convertible.ToString(null));
					}
					catch (OverflowException ex)
					{
						return Conversion.Hex(Conversions.ToULong(convertible.ToString(null)));
					}
					break;
				default:
					goto IL_13D;
				}
				if (num == 0L)
				{
					return "0";
				}
				if (num > 0L)
				{
					return Conversion.Hex(num);
				}
				if (num >= -2147483648L)
				{
					return Conversion.Hex(checked((int)num));
				}
				return Conversion.Hex(num);
			}
			IL_13D:
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValueType2", new string[]
			{
				"Number",
				Utils.VBFriendlyName(Number)
			}));
		}

		/// <summary>
		///               Returns a string representing the octal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the octal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000EC RID: 236 RVA: 0x0000503C File Offset: 0x0000403C
		[CLSCompliant(false)]
		public static string Oct(sbyte Number)
		{
			return Utils.OctFromLong((long)Number & 255L);
		}

		/// <summary>
		///               Returns a string representing the octal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the octal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000ED RID: 237 RVA: 0x00005058 File Offset: 0x00004058
		public static string Oct(byte Number)
		{
			return Utils.OctFromULong((ulong)Number);
		}

		/// <summary>
		///               Returns a string representing the octal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the octal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000EE RID: 238 RVA: 0x0000506C File Offset: 0x0000406C
		public static string Oct(short Number)
		{
			return Utils.OctFromLong((long)Number & 65535L);
		}

		/// <summary>
		///               Returns a string representing the octal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the octal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000EF RID: 239 RVA: 0x00005088 File Offset: 0x00004088
		[CLSCompliant(false)]
		public static string Oct(ushort Number)
		{
			return Utils.OctFromULong((ulong)Number);
		}

		/// <summary>
		///               Returns a string representing the octal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the octal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000F0 RID: 240 RVA: 0x0000509C File Offset: 0x0000409C
		public static string Oct(int Number)
		{
			return Utils.OctFromLong((long)Number & (long)((ulong)-1));
		}

		/// <summary>
		///               Returns a string representing the octal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the octal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000F1 RID: 241 RVA: 0x000050B4 File Offset: 0x000040B4
		[CLSCompliant(false)]
		public static string Oct(uint Number)
		{
			return Utils.OctFromULong((ulong)Number);
		}

		/// <summary>
		///               Returns a string representing the octal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the octal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000F2 RID: 242 RVA: 0x000050C8 File Offset: 0x000040C8
		public static string Oct(long Number)
		{
			return Utils.OctFromLong(Number);
		}

		/// <summary>
		///               Returns a string representing the octal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the octal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000F3 RID: 243 RVA: 0x000050DC File Offset: 0x000040DC
		[CLSCompliant(false)]
		public static string Oct(ulong Number)
		{
			return Utils.OctFromULong(Number);
		}

		/// <summary>
		///               Returns a string representing the octal value of a number.
		///           </summary>
		/// <returns>
		///               Returns a string representing the octal value of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. Any valid numeric expression or String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000F4 RID: 244 RVA: 0x000050F0 File Offset: 0x000040F0
		public static string Oct(object Number)
		{
			if (Number == null)
			{
				throw new ArgumentNullException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"Number"
				}));
			}
			IConvertible convertible = Number as IConvertible;
			if (convertible != null)
			{
				long num;
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
				case TypeCode.Char:
				case TypeCode.DateTime:
				case (TypeCode)17:
					goto IL_13D;
				case TypeCode.SByte:
					return Conversion.Oct(convertible.ToSByte(null));
				case TypeCode.Byte:
					return Conversion.Oct(convertible.ToByte(null));
				case TypeCode.Int16:
					return Conversion.Oct(convertible.ToInt16(null));
				case TypeCode.UInt16:
					return Conversion.Oct(convertible.ToUInt16(null));
				case TypeCode.Int32:
					return Conversion.Oct(convertible.ToInt32(null));
				case TypeCode.UInt32:
					return Conversion.Oct(convertible.ToUInt32(null));
				case TypeCode.Int64:
				case TypeCode.Single:
				case TypeCode.Double:
				case TypeCode.Decimal:
					num = convertible.ToInt64(null);
					break;
				case TypeCode.UInt64:
					return Conversion.Oct(convertible.ToUInt64(null));
				case TypeCode.String:
					try
					{
						num = Conversions.ToLong(convertible.ToString(null));
					}
					catch (OverflowException ex)
					{
						return Conversion.Oct(Conversions.ToULong(convertible.ToString(null)));
					}
					break;
				default:
					goto IL_13D;
				}
				if (num == 0L)
				{
					return "0";
				}
				if (num > 0L)
				{
					return Conversion.Oct(num);
				}
				if (num >= -2147483648L)
				{
					return Conversion.Oct(checked((int)num));
				}
				return Conversion.Oct(num);
			}
			IL_13D:
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValueType2", new string[]
			{
				"Number",
				Utils.VBFriendlyName(Number)
			}));
		}

		/// <summary>
		///               Returns a String representation of a number.
		///           </summary>
		/// <returns>
		///               Returns a String representation of a number.
		///           </returns>
		/// <param name="Number">
		///               Required. An Object containing any valid numeric expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000F5 RID: 245 RVA: 0x00005278 File Offset: 0x00004278
		public static string Str(object Number)
		{
			if (Number == null)
			{
				throw new ArgumentNullException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"Number"
				}));
			}
			IConvertible convertible = Number as IConvertible;
			if (convertible == null)
			{
				throw new InvalidCastException(Utils.GetResourceString("ArgumentNotNumeric1", new string[]
				{
					"Number"
				}));
			}
			TypeCode typeCode = convertible.GetTypeCode();
			string text;
			switch (typeCode)
			{
			case TypeCode.DBNull:
				return "Null";
			case TypeCode.Boolean:
				if (convertible.ToBoolean(null))
				{
					return "True";
				}
				return "False";
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				text = Conversions.ToString(Number);
				goto IL_10E;
			}
			if (typeCode == TypeCode.String)
			{
				try
				{
					text = Conversions.ToString(Conversions.ToDouble(convertible.ToString(null)));
					goto IL_10E;
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("ArgumentNotNumeric1", new string[]
			{
				"Number"
			}));
			IL_10E:
			if (text.Length > 0 && text[0] != '-')
			{
				return " " + Utils.StdFormat(text);
			}
			return Utils.StdFormat(text);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000053F4 File Offset: 0x000043F4
		private static double HexOrOctValue(string InputStr, int i)
		{
			int num = 0;
			int length = InputStr.Length;
			char c = InputStr[i];
			long num3;
			checked
			{
				i++;
				if (c != 'H')
				{
					if (c != 'h')
					{
						if (c != 'O')
						{
							if (c != 'o')
							{
								return 0.0;
							}
						}
						while (i < length && num < 22)
						{
							c = InputStr[i];
							i++;
							char c2 = c;
							if (c2 != '\t')
							{
								if (c2 != '\n')
								{
									if (c2 != '\r')
									{
										if (c2 != ' ')
										{
											if (c2 != '\u3000')
											{
												int num2;
												if (c2 == '0')
												{
													if (num == 0)
													{
														continue;
													}
													num2 = 0;
												}
												else
												{
													if (c2 < '1' || c2 > '7')
													{
														break;
													}
													num2 = (int)(c - '0');
												}
												if (num3 >= 1152921504606846976L)
												{
													num3 = (num3 & 1152921504606846975L) * 8L;
													num3 |= 1152921504606846976L;
												}
												else
												{
													num3 *= 8L;
												}
												num3 += unchecked((long)num2);
												num++;
											}
										}
									}
								}
							}
						}
						if (num == 22)
						{
							i++;
							if (i < length)
							{
								c = InputStr[i];
							}
						}
						if (num3 <= 4294967296L)
						{
							if (num3 > 65535L || c == '&')
							{
								if (num3 > 2147483647L)
								{
									num3 = -2147483648L + (num3 & 2147483647L);
								}
							}
							else if ((num3 > 255L || c == '%') && num3 > 32767L)
							{
								num3 = -32768L + (num3 & 32767L);
							}
						}
						unchecked
						{
							if (c == '%')
							{
								num3 = (long)(checked((short)num3));
							}
							else if (c == '&')
							{
								num3 = (long)(checked((int)num3));
							}
							return (double)num3;
						}
					}
				}
				while (i < length && num < 17)
				{
					c = InputStr[i];
					i++;
					char c3 = c;
					if (c3 != '\t')
					{
						if (c3 != '\n')
						{
							if (c3 != '\r')
							{
								if (c3 != ' ')
								{
									if (c3 != '\u3000')
									{
										int num2;
										if (c3 == '0')
										{
											if (num == 0)
											{
												continue;
											}
											num2 = 0;
										}
										else if (c3 >= '1' && c3 <= '9')
										{
											num2 = (int)(c - '0');
										}
										else if (c3 >= 'A' && c3 <= 'F')
										{
											num2 = (int)(c - '7');
										}
										else
										{
											if (c3 < 'a' || c3 > 'f')
											{
												break;
											}
											num2 = (int)(c - 'W');
										}
										if (num == 15 && num3 > 576460752303423487L)
										{
											num3 = (num3 & 576460752303423487L) * 16L;
											num3 |= long.MinValue;
										}
										else
										{
											num3 *= 16L;
										}
										num3 += unchecked((long)num2);
										num++;
									}
								}
							}
						}
					}
				}
				if (num == 16)
				{
					i++;
					if (i < length)
					{
						c = InputStr[i];
					}
				}
				if (num <= 8)
				{
					if (num > 4 || c == '&')
					{
						if (num3 > 2147483647L)
						{
							num3 = -2147483648L + (num3 & 2147483647L);
						}
					}
					else if ((num > 2 || c == '%') && num3 > 32767L)
					{
						num3 = -32768L + (num3 & 32767L);
					}
				}
			}
			if (c == '%')
			{
				num3 = (long)(checked((short)num3));
			}
			else if (c == '&')
			{
				num3 = (long)(checked((int)num3));
			}
			return (double)num3;
		}

		/// <summary>
		///               Returns the numbers contained in a string as a numeric value of appropriate type.
		///           </summary>
		/// <returns>
		///               Returns the numbers contained in a string as a numeric value of appropriate type.
		///           </returns>
		/// <param name="InputStr">
		///               Required. Any valid String expression, Object variable, or Char value. If <paramref name="Expression" /> is of type Object, its value must be convertible to String or an <see cref="T:System.ArgumentException" /> error occurs.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000F7 RID: 247 RVA: 0x000056F4 File Offset: 0x000046F4
		public static double Val(string InputStr)
		{
			int num;
			if (InputStr == null)
			{
				num = 0;
			}
			else
			{
				num = InputStr.Length;
			}
			checked
			{
				int i;
				char c;
				for (i = 0; i < num; i++)
				{
					c = InputStr[i];
					char c2 = c;
					if (c2 != '\t')
					{
						if (c2 != '\n')
						{
							if (c2 != '\r')
							{
								if (c2 != ' ')
								{
									if (c2 != '\u3000')
									{
										break;
									}
								}
							}
						}
					}
				}
				if (i >= num)
				{
					return 0.0;
				}
				c = InputStr[i];
				if (c == '&')
				{
					return Conversion.HexOrOctValue(InputStr, i + 1);
				}
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				double num2 = 0.0;
				c = InputStr[i];
				if (c == '-')
				{
					flag3 = true;
					i++;
				}
				else if (c == '+')
				{
					i++;
				}
				int num3;
				double num4;
				int num5;
				while (i < num)
				{
					c = InputStr[i];
					char c3 = c;
					if (c3 != '\t')
					{
						if (c3 != '\n')
						{
							if (c3 != '\r')
							{
								if (c3 != ' ')
								{
									if (c3 != '\u3000')
									{
										if (c3 == '0')
										{
											if (num3 != 0 || flag)
											{
												num4 = unchecked(num4 * 10.0 + (double)c - 48.0);
												i++;
												num3++;
												continue;
											}
											i++;
											continue;
										}
										else
										{
											if (c3 >= '1' && c3 <= '9')
											{
												num4 = unchecked(num4 * 10.0 + (double)c - 48.0);
												i++;
												num3++;
												continue;
											}
											if (c3 != '.')
											{
												if (c3 != 'e')
												{
													if (c3 != 'E')
													{
														if (c3 != 'd')
														{
															if (c3 != 'D')
															{
																break;
															}
														}
													}
												}
												flag2 = true;
												i++;
												break;
											}
											i++;
											if (!flag)
											{
												flag = true;
												num5 = num3;
												continue;
											}
											break;
										}
									}
								}
							}
						}
					}
					i++;
				}
				int num6;
				if (flag)
				{
					num6 = num3 - num5;
				}
				if (flag2)
				{
					bool flag4 = false;
					bool flag5 = false;
					while (i < num)
					{
						c = InputStr[i];
						char c4 = c;
						if (c4 != '\t')
						{
							if (c4 != '\n')
							{
								if (c4 != '\r')
								{
									if (c4 != ' ')
									{
										if (c4 != '\u3000')
										{
											if (c4 >= '0' && c4 <= '9')
											{
												num2 = unchecked(num2 * 10.0 + (double)c - 48.0);
												i++;
												continue;
											}
											if (c4 == '+')
											{
												if (!flag4)
												{
													flag4 = true;
													i++;
													continue;
												}
												break;
											}
											else
											{
												if (c4 == '-' && !flag4)
												{
													flag4 = true;
													flag5 = true;
													i++;
													continue;
												}
												break;
											}
										}
									}
								}
							}
						}
						i++;
					}
					unchecked
					{
						if (flag5)
						{
							num2 += (double)num6;
							num4 *= Math.Pow(10.0, -num2);
						}
						else
						{
							num2 -= (double)num6;
							num4 *= Math.Pow(10.0, num2);
						}
					}
				}
				else if (flag && num6 != 0)
				{
					num4 /= Math.Pow(10.0, (double)num6);
				}
				if (double.IsInfinity(num4))
				{
					throw ExceptionUtils.VbMakeException(6);
				}
				if (flag3)
				{
					num4 = unchecked(-num4);
				}
				char c5 = c;
				if (c5 == '%')
				{
					if (num6 > 0)
					{
						throw ExceptionUtils.VbMakeException(13);
					}
					num4 = (double)((short)Math.Round(num4));
				}
				else if (c5 == '&')
				{
					if (num6 > 0)
					{
						throw ExceptionUtils.VbMakeException(13);
					}
					num4 = (double)((int)Math.Round(num4));
				}
				else if (c5 == '!')
				{
					num4 = (double)((float)num4);
				}
				else if (c5 == '@')
				{
					num4 = Convert.ToDouble(new decimal(num4));
				}
				return num4;
			}
		}

		/// <summary>
		///               Returns the numbers contained in a string as a numeric value of appropriate type.
		///           </summary>
		/// <returns>
		///               Returns the numbers contained in a string as a numeric value of appropriate type.
		///           </returns>
		/// <param name="Expression">
		///               Required. Any valid String expression, Object variable, or Char value. If <paramref name="Expression" /> is of type Object, its value must be convertible to String or an <see cref="T:System.ArgumentException" /> error occurs.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000F8 RID: 248 RVA: 0x00005A4C File Offset: 0x00004A4C
		public static int Val(char Expression)
		{
			if (Expression >= '1' && Expression <= '9')
			{
				return (int)(checked(Expression - '0'));
			}
			return 0;
		}

		/// <summary>
		///               Returns the numbers contained in a string as a numeric value of appropriate type.
		///           </summary>
		/// <returns>
		///               Returns the numbers contained in a string as a numeric value of appropriate type.
		///           </returns>
		/// <param name="Expression">
		///               Required. Any valid String expression, Object variable, or Char value. If <paramref name="Expression" /> is of type Object, its value must be convertible to String or an <see cref="T:System.ArgumentException" /> error occurs.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060000F9 RID: 249 RVA: 0x00005A6C File Offset: 0x00004A6C
		public static double Val(object Expression)
		{
			string text = Expression as string;
			if (text != null)
			{
				return Conversion.Val(text);
			}
			if (Expression is char)
			{
				return (double)Conversion.Val((char)Expression);
			}
			if (Versioned.IsNumeric(Expression))
			{
				return Conversions.ToDouble(Expression);
			}
			string inputStr;
			try
			{
				inputStr = Conversions.ToString(Expression);
			}
			catch (StackOverflowException ex)
			{
				throw ex;
			}
			catch (OutOfMemoryException ex2)
			{
				throw ex2;
			}
			catch (ThreadAbortException ex3)
			{
				throw ex3;
			}
			catch (Exception)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Argument_InvalidValueType2", new string[]
				{
					"Expression",
					Utils.VBFriendlyName(Expression)
				})), 438);
			}
			return Conversion.Val(inputStr);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00005B3C File Offset: 0x00004B3C
		internal static object ParseInputField(object Value, VariantType vtInput)
		{
			string text = Conversions.ToString(Value);
			if (vtInput == VariantType.Empty && (Value == null || Strings.Len(Conversions.ToString(Value)) == 0))
			{
				return null;
			}
			ProjectData projectData = ProjectData.GetProjectData();
			byte[] numprsPtr = projectData.m_numprsPtr;
			byte[] digitArray = projectData.m_DigitArray;
			Array.Copy(BitConverter.GetBytes(Convert.ToInt32(digitArray.Length)), 0, numprsPtr, 0, 4);
			Array.Copy(BitConverter.GetBytes(Convert.ToInt32(2388)), 0, numprsPtr, 4, 4);
			checked
			{
				if (UnsafeNativeMethods.VarParseNumFromStr(text, 1033, -2147483648, numprsPtr, digitArray) < 0)
				{
					if (vtInput != VariantType.Empty)
					{
						return 0;
					}
					return text;
				}
				else
				{
					int num = BitConverter.ToInt32(numprsPtr, 8);
					int num2 = BitConverter.ToInt32(numprsPtr, 12);
					int num3 = BitConverter.ToInt32(numprsPtr, 16);
					int num4 = BitConverter.ToInt32(numprsPtr, 20);
					char c;
					if (num2 < text.Length)
					{
						c = text[num2];
					}
					char c2 = c;
					int vt;
					int num5;
					if (c2 == '%')
					{
						vt = 2;
						num5 = 0;
					}
					else if (c2 == '&')
					{
						vt = 3;
						num5 = 0;
					}
					else if (c2 == '@')
					{
						vt = 14;
						num5 = 4;
					}
					else if (c2 == '!')
					{
						if (vtInput == VariantType.Double)
						{
							vt = 5;
						}
						else
						{
							vt = 4;
						}
						num5 = int.MaxValue;
					}
					else if (c2 == '#')
					{
						vt = 5;
						num5 = int.MaxValue;
					}
					else
					{
						if (vtInput == VariantType.Empty)
						{
							int dwVtBits = 16428;
							if ((num & 2048) != 0)
							{
								dwVtBits = 32;
							}
							return UnsafeNativeMethods.VarNumFromParseNum(numprsPtr, digitArray, dwVtBits);
						}
						if (num3 != 0)
						{
							Value = UnsafeNativeMethods.VarNumFromParseNum(numprsPtr, digitArray, 8);
							int num6 = Conversions.ToInteger(Value);
							if ((num6 & -65536) == 0)
							{
								num6 = (int)((short)num6);
							}
							UnsafeNativeMethods.VariantChangeType(out Value, ref Value, 0, (short)vtInput);
							return Value;
						}
						return UnsafeNativeMethods.VarNumFromParseNum(numprsPtr, digitArray, Conversion.ShiftVTBits((int)vtInput));
					}
					if (0 - num4 > num5)
					{
						throw ExceptionUtils.VbMakeException(13);
					}
					Value = UnsafeNativeMethods.VarNumFromParseNum(numprsPtr, digitArray, Conversion.ShiftVTBits(vt));
					if (vtInput == VariantType.Empty)
					{
						return Value;
					}
					UnsafeNativeMethods.VariantChangeType(out Value, ref Value, 0, (short)vtInput);
					return Value;
				}
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00005D10 File Offset: 0x00004D10
		private static int ShiftVTBits(int vt)
		{
			switch (vt)
			{
			case 2:
				return 4;
			case 3:
				return 8;
			case 4:
				return 16;
			case 5:
				return 32;
			case 6:
			case 14:
				return 16384;
			case 7:
				return 128;
			case 8:
				return 256;
			case 9:
				return 512;
			case 10:
				return 1024;
			case 11:
				return 2048;
			case 12:
				return 4096;
			case 13:
				return 8192;
			case 17:
				return 131072;
			case 18:
				return 262144;
			case 20:
				return 1048576;
			}
			return 0;
		}

		// Token: 0x040000C5 RID: 197
		private const int NUMPRS_LEADING_WHITE = 1;

		// Token: 0x040000C6 RID: 198
		private const int NUMPRS_TRAILING_WHITE = 2;

		// Token: 0x040000C7 RID: 199
		private const int NUMPRS_LEADING_PLUS = 4;

		// Token: 0x040000C8 RID: 200
		private const int NUMPRS_TRAILING_PLUS = 8;

		// Token: 0x040000C9 RID: 201
		private const int NUMPRS_LEADING_MINUS = 16;

		// Token: 0x040000CA RID: 202
		private const int NUMPRS_TRAILING_MINUS = 32;

		// Token: 0x040000CB RID: 203
		private const int NUMPRS_HEX_OCT = 64;

		// Token: 0x040000CC RID: 204
		private const int NUMPRS_PARENS = 128;

		// Token: 0x040000CD RID: 205
		private const int NUMPRS_DECIMAL = 256;

		// Token: 0x040000CE RID: 206
		private const int NUMPRS_THOUSANDS = 512;

		// Token: 0x040000CF RID: 207
		private const int NUMPRS_CURRENCY = 1024;

		// Token: 0x040000D0 RID: 208
		private const int NUMPRS_EXPONENT = 2048;

		// Token: 0x040000D1 RID: 209
		private const int NUMPRS_USE_ALL = 4096;

		// Token: 0x040000D2 RID: 210
		private const int NUMPRS_STD = 8191;

		// Token: 0x040000D3 RID: 211
		private const int NUMPRS_NEG = 65536;

		// Token: 0x040000D4 RID: 212
		private const int NUMPRS_INEXACT = 131072;

		// Token: 0x040000D5 RID: 213
		private const int VTBIT_EMPTY = 0;

		// Token: 0x040000D6 RID: 214
		private const int VTBIT_NULL = 2;

		// Token: 0x040000D7 RID: 215
		private const int VTBIT_I2 = 4;

		// Token: 0x040000D8 RID: 216
		private const int VTBIT_I4 = 8;

		// Token: 0x040000D9 RID: 217
		private const int VTBIT_R4 = 16;

		// Token: 0x040000DA RID: 218
		private const int VTBIT_R8 = 32;

		// Token: 0x040000DB RID: 219
		private const int VTBIT_CY = 64;

		// Token: 0x040000DC RID: 220
		private const int VTBIT_DATE = 128;

		// Token: 0x040000DD RID: 221
		private const int VTBIT_BSTR = 256;

		// Token: 0x040000DE RID: 222
		private const int VTBIT_OBJECT = 512;

		// Token: 0x040000DF RID: 223
		private const int VTBIT_ERROR = 1024;

		// Token: 0x040000E0 RID: 224
		private const int VTBIT_BOOL = 2048;

		// Token: 0x040000E1 RID: 225
		private const int VTBIT_VARIANT = 4096;

		// Token: 0x040000E2 RID: 226
		private const int VTBIT_DATAOBJECT = 8192;

		// Token: 0x040000E3 RID: 227
		private const int VTBIT_DECIMAL = 16384;

		// Token: 0x040000E4 RID: 228
		private const int VTBIT_BYTE = 131072;

		// Token: 0x040000E5 RID: 229
		private const int VTBIT_CHAR = 262144;

		// Token: 0x040000E6 RID: 230
		private const int VTBIT_LONG = 1048576;

		// Token: 0x040000E7 RID: 231
		private const int MAX_ERR_NUMBER = 65535;

		// Token: 0x040000E8 RID: 232
		private const int LOCALE_NOUSEROVERRIDE = -2147483648;

		// Token: 0x040000E9 RID: 233
		private const int LCID_US_ENGLISH = 1033;

		// Token: 0x040000EA RID: 234
		private const int PRSFLAGS = 2388;

		// Token: 0x040000EB RID: 235
		private const int VTBITS = 16428;

		// Token: 0x040000EC RID: 236
		private const char TYPE_INDICATOR_INT16 = '%';

		// Token: 0x040000ED RID: 237
		private const char TYPE_INDICATOR_INT32 = '&';

		// Token: 0x040000EE RID: 238
		private const char TYPE_INDICATOR_SINGLE = '!';

		// Token: 0x040000EF RID: 239
		private const char TYPE_INDICATOR_DECIMAL = '@';
	}
}
