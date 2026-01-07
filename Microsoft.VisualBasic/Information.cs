using System;
using System.ComponentModel;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The Information module contains the procedures used to return, test for, or verify information. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000CE RID: 206
	[StandardModule]
	public sealed class Information
	{
		/// <summary>
		///               Contains information about run-time errors.
		///           </summary>
		/// <returns>
		///               Contains information about run-time errors.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000791 RID: 1937 RVA: 0x0003A4CC File Offset: 0x000394CC
		public static ErrObject Err()
		{
			ProjectData projectData = ProjectData.GetProjectData();
			if (projectData.m_Err == null)
			{
				projectData.m_Err = new ErrObject();
			}
			return projectData.m_Err;
		}

		/// <summary>
		///               Returns an integer indicating the line number of the last executed statement. Read-only.
		///           </summary>
		/// <returns>
		///               Returns an integer indicating the line number of the last executed statement. Read-only.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000792 RID: 1938 RVA: 0x0003A4FC File Offset: 0x000394FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static int Erl()
		{
			ProjectData projectData = ProjectData.GetProjectData();
			return projectData.m_Err.Erl;
		}

		/// <summary>
		///               Returns a Boolean value indicating whether a variable points to an array.
		///           </summary>
		/// <returns>
		///               Returns a Boolean value indicating whether a variable points to an array.
		///           </returns>
		/// <param name="VarName">
		///               Required. Object variable.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000793 RID: 1939 RVA: 0x0003A51C File Offset: 0x0003951C
		public static bool IsArray(object VarName)
		{
			return VarName != null && VarName is Array;
		}

		/// <summary>
		///               Returns a Boolean value indicating whether an expression represents a valid Date value.
		///           </summary>
		/// <returns>
		///               Returns a Boolean value indicating whether an expression represents a valid Date value.
		///           </returns>
		/// <param name="Expression">
		///               Required. Object expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000794 RID: 1940 RVA: 0x0003A538 File Offset: 0x00039538
		public static bool IsDate(object Expression)
		{
			if (Expression == null)
			{
				return false;
			}
			if (Expression is DateTime)
			{
				return true;
			}
			string text = Expression as string;
			DateTime dateTime;
			return text != null && Conversions.TryParseDate(text, ref dateTime);
		}

		/// <summary>
		///               Returns a Boolean value indicating whether an expression evaluates to the <see cref="T:System.DBNull" /> class.
		///           </summary>
		/// <returns>
		///               Returns a Boolean value indicating whether an expression evaluates to the <see cref="T:System.DBNull" /> class.
		///           </returns>
		/// <param name="Expression">
		///               Required. Object expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000795 RID: 1941 RVA: 0x0003A568 File Offset: 0x00039568
		public static bool IsDBNull(object Expression)
		{
			return Expression != null && Expression is DBNull;
		}

		/// <summary>
		///               Returns a Boolean value indicating whether an expression has no object assigned to it.
		///           </summary>
		/// <returns>
		///               Returns a Boolean value indicating whether an expression has no object assigned to it.
		///           </returns>
		/// <param name="Expression">
		///               Required. Object expression.
		///           </param>
		/// <filterpriority>3</filterpriority>
		// Token: 0x06000796 RID: 1942 RVA: 0x0003A588 File Offset: 0x00039588
		public static bool IsNothing(object Expression)
		{
			return Expression == null;
		}

		/// <summary>
		///               Returns a Boolean value indicating whether an expression is an exception type.
		///           </summary>
		/// <returns>
		///               Returns a Boolean value indicating whether an expression is an exception type.
		///           </returns>
		/// <param name="Expression">
		///               Required. Object expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000797 RID: 1943 RVA: 0x0003A59C File Offset: 0x0003959C
		public static bool IsError(object Expression)
		{
			return Expression != null && Expression is Exception;
		}

		/// <summary>
		///               Returns a Boolean value indicating whether an expression evaluates to a reference type.
		///           </summary>
		/// <returns>
		///               Returns a Boolean value indicating whether an expression evaluates to a reference type.
		///           </returns>
		/// <param name="Expression">
		///               Required. Object expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000798 RID: 1944 RVA: 0x0003A5B8 File Offset: 0x000395B8
		public static bool IsReference(object Expression)
		{
			return !(Expression is ValueType);
		}

		/// <summary>
		///               Returns the lowest available subscript for the indicated dimension of an array.
		///           </summary>
		/// <returns>Integer. The lowest value the subscript for the specified dimension can contain. LBound always returns 0 as long as <paramref name="Array" /> has been initialized, even if it has no elements, for example if it is a zero-length string. If <paramref name="Array" /> is Nothing, LBound throws an <see cref="T:System.ArgumentNullException" />.
		///           </returns>
		/// <param name="Array">
		///               Required. Array of any data type. The array in which you want to find the lowest possible subscript of a dimension.
		///           </param>
		/// <param name="Rank">
		///               Optional. Integer. The dimension for which the lowest possible subscript is to be returned. Use 1 for the first dimension, 2 for the second, and so on. If <paramref name="Rank" /> is omitted, 1 is assumed.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000799 RID: 1945 RVA: 0x0003A5D4 File Offset: 0x000395D4
		public static int LBound(Array Array, int Rank = 1)
		{
			if (Array == null)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentNullException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"Array"
				})), 9);
			}
			if (Rank < 1 || Rank > Array.Rank)
			{
				throw new RankException(Utils.GetResourceString("Argument_InvalidRank1", new string[]
				{
					"Rank"
				}));
			}
			return Array.GetLowerBound(checked(Rank - 1));
		}

		/// <summary>
		///               Returns the highest available subscript for the indicated dimension of an array.
		///           </summary>
		/// <returns>Integer. The highest value the subscript for the specified dimension can contain. If <paramref name="Array" /> has only one element, UBound returns 0. If <paramref name="Array" /> has no elements, for example if it is a zero-length string, UBound returns -1. 
		///           </returns>
		/// <param name="Array">
		///               Required. Array of any data type. The array in which you want to find the highest possible subscript of a dimension.
		///           </param>
		/// <param name="Rank">
		///               Optional. Integer. The dimension for which the highest possible subscript is to be returned. Use 1 for the first dimension, 2 for the second, and so on. If <paramref name="Rank" /> is omitted, 1 is assumed.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600079A RID: 1946 RVA: 0x0003A644 File Offset: 0x00039644
		public static int UBound(Array Array, int Rank = 1)
		{
			if (Array == null)
			{
				throw ExceptionUtils.VbMakeException(new ArgumentNullException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"Array"
				})), 9);
			}
			if (Rank < 1 || Rank > Array.Rank)
			{
				throw new RankException(Utils.GetResourceString("Argument_InvalidRank1", new string[]
				{
					"Rank"
				}));
			}
			return Array.GetUpperBound(checked(Rank - 1));
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0003A6B4 File Offset: 0x000396B4
		internal static string TypeNameOfCOMObject(object VarName, bool bThrowException)
		{
			string text = "__ComObject";
			try
			{
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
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
			catch (Exception ex4)
			{
				if (bThrowException)
				{
					throw ex4;
				}
				goto IL_BD;
			}
			UnsafeNativeMethods.ITypeInfo typeInfo = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			UnsafeNativeMethods.IProvideClassInfo provideClassInfo = VarName as UnsafeNativeMethods.IProvideClassInfo;
			if (provideClassInfo != null)
			{
				try
				{
					typeInfo = provideClassInfo.GetClassInfo();
					int num2;
					int num = typeInfo.GetDocumentation(-1, out text2, out text3, out num2, out text4);
					if (num >= 0)
					{
						text = text2;
						goto IL_BD;
					}
					typeInfo = null;
				}
				catch (StackOverflowException ex5)
				{
					throw ex5;
				}
				catch (OutOfMemoryException ex6)
				{
					throw ex6;
				}
				catch (ThreadAbortException ex7)
				{
					throw ex7;
				}
				catch (Exception)
				{
				}
			}
			UnsafeNativeMethods.IDispatch dispatch = VarName as UnsafeNativeMethods.IDispatch;
			if (dispatch != null)
			{
				int num = dispatch.GetTypeInfo(0, 1033, out typeInfo);
				if (num >= 0)
				{
					int num2;
					num = typeInfo.GetDocumentation(-1, out text2, out text3, out num2, out text4);
					if (num >= 0)
					{
						text = text2;
					}
				}
			}
			IL_BD:
			if (text[0] == '_')
			{
				text = text.Substring(1);
			}
			return text;
		}

		/// <summary>
		///               Returns an Integer value representing the RGB color code corresponding to the specified color number.
		///           </summary>
		/// <returns>
		///               Returns an Integer value representing the RGB color code corresponding to the specified color number.
		///           </returns>
		/// <param name="Color">
		///               Required. A whole number in the range 0–15.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600079C RID: 1948 RVA: 0x0003A7FC File Offset: 0x000397FC
		public static int QBColor(int Color)
		{
			if ((Color & 65520) != 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Color"
				}));
			}
			return Information.QBColorTable[Color];
		}

		/// <summary>
		///               Returns an Integer value representing an RGB color value from a set of red, green and blue color components.
		///           </summary>
		/// <returns>
		///               Returns an Integer value representing an RGB color value from a set of red, green and blue color components.
		///           </returns>
		/// <param name="Red">
		///               Required. Integer in the range 0–255, inclusive, that represents the intensity of the red component of the color.
		///           </param>
		/// <param name="Green">
		///               Required. Integer in the range 0–255, inclusive, that represents the intensity of the green component of the color.
		///           </param>
		/// <param name="Blue">
		///               Required. Integer in the range 0–255, inclusive, that represents the intensity of the blue component of the color.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600079D RID: 1949 RVA: 0x0003A83C File Offset: 0x0003983C
		public static int RGB(int Red, int Green, int Blue)
		{
			if ((Red & -2147483648) != 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Red"
				}));
			}
			if ((Green & -2147483648) != 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Green"
				}));
			}
			if ((Blue & -2147483648) != 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Blue"
				}));
			}
			if (Red > 255)
			{
				Red = 255;
			}
			if (Green > 255)
			{
				Green = 255;
			}
			if (Blue > 255)
			{
				Blue = 255;
			}
			return checked(Blue * 65536 + Green * 256 + Red);
		}

		/// <summary>
		///               Returns an Integer value containing the data type classification of a variable.
		///           </summary>
		/// <returns>
		///               Returns an Integer value containing the data type classification of a variable.
		///           </returns>
		/// <param name="VarName">
		///               Required. Object variable. If Option Strict is Off, you can pass a variable of any data type except a structure.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600079E RID: 1950 RVA: 0x0003A908 File Offset: 0x00039908
		public static VariantType VarType(object VarName)
		{
			if (VarName == null)
			{
				return VariantType.Object;
			}
			return Information.VarTypeFromComType(VarName.GetType());
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0003A928 File Offset: 0x00039928
		internal static VariantType VarTypeFromComType(Type typ)
		{
			if (typ == null)
			{
				return VariantType.Object;
			}
			if (typ.IsArray)
			{
				typ = typ.GetElementType();
				if (typ.IsArray)
				{
					return (VariantType)8201;
				}
				VariantType variantType = Information.VarTypeFromComType(typ);
				if ((variantType & VariantType.Array) != VariantType.Empty)
				{
					return (VariantType)8201;
				}
				return variantType | VariantType.Array;
			}
			else
			{
				if (typ.IsEnum)
				{
					typ = Enum.GetUnderlyingType(typ);
				}
				if (typ == null)
				{
					return VariantType.Empty;
				}
				switch (Type.GetTypeCode(typ))
				{
				case TypeCode.DBNull:
					return VariantType.Null;
				case TypeCode.Boolean:
					return VariantType.Boolean;
				case TypeCode.Char:
					return VariantType.Char;
				case TypeCode.Byte:
					return VariantType.Byte;
				case TypeCode.Int16:
					return VariantType.Short;
				case TypeCode.Int32:
					return VariantType.Integer;
				case TypeCode.Int64:
					return VariantType.Long;
				case TypeCode.Single:
					return VariantType.Single;
				case TypeCode.Double:
					return VariantType.Double;
				case TypeCode.Decimal:
					return VariantType.Decimal;
				case TypeCode.DateTime:
					return VariantType.Date;
				case TypeCode.String:
					return VariantType.String;
				}
				if (typ != typeof(Missing))
				{
					if (typ != typeof(Exception))
					{
						if (!typ.IsSubclassOf(typeof(Exception)))
						{
							if (typ.IsValueType)
							{
								return VariantType.UserDefinedType;
							}
							return VariantType.Object;
						}
					}
				}
				return VariantType.Error;
			}
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0003AA3C File Offset: 0x00039A3C
		internal static bool IsOldNumericTypeCode(TypeCode TypCode)
		{
			switch (TypCode)
			{
			case TypeCode.Boolean:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.Int32:
			case TypeCode.Int64:
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return true;
			}
			return false;
		}

		/// <summary>
		///               Returns a Boolean value indicating whether an expression can be evaluated as a number.
		///           </summary>
		/// <returns>
		///               Returns a Boolean value indicating whether an expression can be evaluated as a number.
		///           </returns>
		/// <param name="Expression">
		///               Required. Object expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060007A1 RID: 1953 RVA: 0x0003AA8C File Offset: 0x00039A8C
		public static bool IsNumeric(object Expression)
		{
			IConvertible convertible = Expression as IConvertible;
			if (convertible == null)
			{
				char[] array = Expression as char[];
				if (array == null)
				{
					return false;
				}
				Expression = new string(array);
			}
			TypeCode typeCode = convertible.GetTypeCode();
			if (typeCode == TypeCode.String || typeCode == TypeCode.Char)
			{
				string value = convertible.ToString(null);
				try
				{
					long num;
					if (Utils.IsHexOrOctValue(value, ref num))
					{
						return true;
					}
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
					return false;
				}
				double num2;
				return DoubleType.TryParse(value, ref num2);
			}
			return Information.IsOldNumericTypeCode(typeCode);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0003AB40 File Offset: 0x00039B40
		internal static string OldVBFriendlyNameOfTypeName(string typename)
		{
			string text = null;
			checked
			{
				int num = typename.Length - 1;
				if (typename[num] == ']')
				{
					int num2 = typename.IndexOf('[');
					if (num2 + 1 == num)
					{
						text = "()";
					}
					else
					{
						text = typename.Substring(num2, num - num2 + 1).Replace('[', '(').Replace(']', ')');
					}
					typename = typename.Substring(0, num2);
				}
				string text2 = Information.OldVbTypeName(typename);
				if (text2 == null)
				{
					text2 = typename;
				}
				if (text == null)
				{
					return text2;
				}
				return text2 + Utils.AdjustArraySuffix(text);
			}
		}

		/// <summary>
		///               Returns a String value containing data-type information about a variable.
		///           </summary>
		/// <returns>
		///               Returns a String value containing data-type information about a variable.
		///           </returns>
		/// <param name="VarName">
		///               Required. Object variable. If Option Strict is Off, you can pass a variable of any data type except a structure.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060007A3 RID: 1955 RVA: 0x0003ABC8 File Offset: 0x00039BC8
		public static string TypeName(object VarName)
		{
			if (VarName == null)
			{
				return "Nothing";
			}
			Type type = VarName.GetType();
			bool flag;
			if (type.IsArray)
			{
				flag = true;
				Type type2 = type;
				type = type2.GetElementType();
			}
			string text;
			if (type.IsEnum)
			{
				text = type.Name;
			}
			else
			{
				switch (Type.GetTypeCode(type))
				{
				case TypeCode.DBNull:
					text = "DBNull";
					goto IL_136;
				case TypeCode.Boolean:
					text = "Boolean";
					goto IL_136;
				case TypeCode.Char:
					text = "Char";
					goto IL_136;
				case TypeCode.Byte:
					text = "Byte";
					goto IL_136;
				case TypeCode.Int16:
					text = "Short";
					goto IL_136;
				case TypeCode.Int32:
					text = "Integer";
					goto IL_136;
				case TypeCode.Int64:
					text = "Long";
					goto IL_136;
				case TypeCode.Single:
					text = "Single";
					goto IL_136;
				case TypeCode.Double:
					text = "Double";
					goto IL_136;
				case TypeCode.Decimal:
					text = "Decimal";
					goto IL_136;
				case TypeCode.DateTime:
					text = "Date";
					goto IL_136;
				case TypeCode.String:
					text = "String";
					goto IL_136;
				}
				text = type.Name;
				if (type.IsCOMObject && string.CompareOrdinal(text, "__ComObject") == 0)
				{
					text = Information.LegacyTypeNameOfCOMObject(VarName, true);
				}
			}
			int num = text.IndexOf('+');
			checked
			{
				if (num >= 0)
				{
					text = text.Substring(num + 1);
				}
				IL_136:
				if (flag)
				{
					Array array = (Array)VarName;
					if (array.Rank == 1)
					{
						text += "[]";
					}
					else
					{
						text = text + "[" + new string(',', array.Rank - 1) + "]";
					}
					text = Information.OldVBFriendlyNameOfTypeName(text);
				}
				return text;
			}
		}

		/// <summary>
		///               Returns a String value containing the system data type name of a variable.
		///           </summary>
		/// <returns>
		///               Returns a String value containing the system data type name of a variable.
		///           </returns>
		/// <param name="VbName">
		///               Required. A String variable containing a Visual Basic type name.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060007A4 RID: 1956 RVA: 0x0003AD58 File Offset: 0x00039D58
		public static string SystemTypeName(string VbName)
		{
			string left = Strings.Trim(VbName).ToUpperInvariant();
			if (Operators.CompareString(left, "OBJECT", false) == 0)
			{
				return "System.Object";
			}
			if (Operators.CompareString(left, "SHORT", false) == 0)
			{
				return "System.Int16";
			}
			if (Operators.CompareString(left, "INTEGER", false) == 0)
			{
				return "System.Int32";
			}
			if (Operators.CompareString(left, "SINGLE", false) == 0)
			{
				return "System.Single";
			}
			if (Operators.CompareString(left, "DOUBLE", false) == 0)
			{
				return "System.Double";
			}
			if (Operators.CompareString(left, "DATE", false) == 0)
			{
				return "System.DateTime";
			}
			if (Operators.CompareString(left, "STRING", false) == 0)
			{
				return "System.String";
			}
			if (Operators.CompareString(left, "BOOLEAN", false) == 0)
			{
				return "System.Boolean";
			}
			if (Operators.CompareString(left, "DECIMAL", false) == 0)
			{
				return "System.Decimal";
			}
			if (Operators.CompareString(left, "BYTE", false) == 0)
			{
				return "System.Byte";
			}
			if (Operators.CompareString(left, "CHAR", false) == 0)
			{
				return "System.Char";
			}
			if (Operators.CompareString(left, "LONG", false) == 0)
			{
				return "System.Int64";
			}
			return null;
		}

		/// <summary>
		///               Returns a String value containing the Visual Basic data type name of a variable.
		///           </summary>
		/// <returns>
		///               Returns a String value containing the Visual Basic data type name of a variable.
		///           </returns>
		/// <param name="UrtName">
		///               Required. String variable containing a type name used by the common language runtime.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060007A5 RID: 1957 RVA: 0x0003AE70 File Offset: 0x00039E70
		public static string VbTypeName(string UrtName)
		{
			return Information.OldVbTypeName(UrtName);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0003AE84 File Offset: 0x00039E84
		internal static string OldVbTypeName(string UrtName)
		{
			UrtName = Strings.Trim(UrtName).ToUpperInvariant();
			if (Operators.CompareString(Strings.Left(UrtName, 7), "SYSTEM.", false) == 0)
			{
				UrtName = Strings.Mid(UrtName, 8);
			}
			string left = UrtName;
			if (Operators.CompareString(left, "OBJECT", false) == 0)
			{
				return "Object";
			}
			if (Operators.CompareString(left, "INT16", false) == 0)
			{
				return "Short";
			}
			if (Operators.CompareString(left, "INT32", false) == 0)
			{
				return "Integer";
			}
			if (Operators.CompareString(left, "SINGLE", false) == 0)
			{
				return "Single";
			}
			if (Operators.CompareString(left, "DOUBLE", false) == 0)
			{
				return "Double";
			}
			if (Operators.CompareString(left, "DATETIME", false) == 0)
			{
				return "Date";
			}
			if (Operators.CompareString(left, "STRING", false) == 0)
			{
				return "String";
			}
			if (Operators.CompareString(left, "BOOLEAN", false) == 0)
			{
				return "Boolean";
			}
			if (Operators.CompareString(left, "DECIMAL", false) == 0)
			{
				return "Decimal";
			}
			if (Operators.CompareString(left, "BYTE", false) == 0)
			{
				return "Byte";
			}
			if (Operators.CompareString(left, "CHAR", false) == 0)
			{
				return "Char";
			}
			if (Operators.CompareString(left, "INT64", false) == 0)
			{
				return "Long";
			}
			return null;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0003AFBC File Offset: 0x00039FBC
		internal static string LegacyTypeNameOfCOMObject(object VarName, bool bThrowException)
		{
			string text = "__ComObject";
			try
			{
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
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
			catch (Exception ex4)
			{
				if (bThrowException)
				{
					throw ex4;
				}
				goto IL_72;
			}
			UnsafeNativeMethods.ITypeInfo typeInfo = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			UnsafeNativeMethods.IDispatch dispatch = VarName as UnsafeNativeMethods.IDispatch;
			if (dispatch != null)
			{
				int num = dispatch.GetTypeInfo(0, 1033, out typeInfo);
				if (num >= 0)
				{
					int num2;
					num = typeInfo.GetDocumentation(-1, out text2, out text3, out num2, out text4);
					if (num >= 0)
					{
						text = text2;
					}
				}
			}
			IL_72:
			if (text[0] == '_')
			{
				text = text.Substring(1);
			}
			return text;
		}

		// Token: 0x04000612 RID: 1554
		private static readonly int[] QBColorTable = new int[]
		{
			0,
			8388608,
			32768,
			8421376,
			128,
			8388736,
			32896,
			12632256,
			8421504,
			16711680,
			65280,
			16776960,
			255,
			16711935,
			65535,
			16777215
		};

		// Token: 0x04000613 RID: 1555
		internal const string COMObjectName = "__ComObject";
	}
}
