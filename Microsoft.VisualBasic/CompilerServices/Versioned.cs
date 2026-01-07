using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               The <see cref="T:Microsoft.VisualBasic.CompilerServices.Versioned" /> module contains procedures used to interact with objects, applications, and systems.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000CD RID: 205
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class Versioned
	{
		// Token: 0x0600078A RID: 1930 RVA: 0x00039FAC File Offset: 0x00038FAC
		private Versioned()
		{
		}

		/// <summary>
		///               Executes a method on an object, or sets or returns a property on an object.
		///           </summary>
		/// <returns>
		///               Executes a method on an object, or sets or returns a property on an object.
		///           </returns>
		/// <param name="Instance">
		///               Required. Object. A pointer to the object exposing the property or method.
		///           </param>
		/// <param name="MethodName">
		///               Required. String. A string expression containing the name of the property or method on the object.
		///           </param>
		/// <param name="UseCallType">
		///               Required. An enumeration member of type CallType Enumeration representing the type of procedure being called. The value of CallType can be Method, Get, or Set.
		///           </param>
		/// <param name="Arguments">
		///               Optional. ParamArray. A parameter array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600078B RID: 1931 RVA: 0x00039FB4 File Offset: 0x00038FB4
		public static object CallByName(object Instance, string MethodName, CallType UseCallType, params object[] Arguments)
		{
			switch (UseCallType)
			{
			case CallType.Method:
				return NewLateBinding.LateCall(Instance, null, MethodName, Arguments, null, null, null, false);
			case CallType.Get:
				return NewLateBinding.LateGet(Instance, null, MethodName, Arguments, null, null, null);
			case CallType.Let:
			case CallType.Set:
				NewLateBinding.LateSet(Instance, null, MethodName, Arguments, null, null, false, false, UseCallType);
				return null;
			}
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
			{
				"CallType"
			}));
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
		// Token: 0x0600078C RID: 1932 RVA: 0x0003A038 File Offset: 0x00039038
		public static bool IsNumeric(object Expression)
		{
			IConvertible convertible = Expression as IConvertible;
			if (convertible == null)
			{
				return false;
			}
			switch (convertible.GetTypeCode())
			{
			case TypeCode.Boolean:
				return true;
			case TypeCode.Char:
			case TypeCode.String:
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
				catch (FormatException ex)
				{
					return false;
				}
				double num2;
				return Conversions.TryParseDouble(value, ref num2);
			}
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
				return true;
			}
			return false;
		}

		/// <summary>
		///               Returns a string value containing data type information about a variable.
		///           </summary>
		/// <returns>
		///               Returns a string value containing data type information about a variable.
		///           </returns>
		/// <param name="Expression">
		///               Required. Object variable. If Option Strict is Off, you can pass a variable of any data type except a structure.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600078D RID: 1933 RVA: 0x0003A0E8 File Offset: 0x000390E8
		public static string TypeName(object Expression)
		{
			if (Expression == null)
			{
				return "Nothing";
			}
			Type type = Expression.GetType();
			string result;
			if (type.IsCOMObject && string.CompareOrdinal(type.Name, "__ComObject") == 0)
			{
				result = Information.TypeNameOfCOMObject(Expression, true);
			}
			else
			{
				result = Utils.VBFriendlyNameOfType(type, false);
			}
			return result;
		}

		/// <summary>
		///               Returns a string value containing the system data type name of a variable.
		///           </summary>
		/// <returns>
		///               Returns a string value containing the system data type name of a variable.
		///           </returns>
		/// <param name="VbName">
		///               Required. A string variable containing a Visual Basic type name.
		///           </param>
		// Token: 0x0600078E RID: 1934 RVA: 0x0003A134 File Offset: 0x00039134
		public static string SystemTypeName(string VbName)
		{
			string left = Strings.Trim(VbName).ToUpperInvariant();
			if (Operators.CompareString(left, "BOOLEAN", false) == 0)
			{
				return "System.Boolean";
			}
			if (Operators.CompareString(left, "SBYTE", false) == 0)
			{
				return "System.SByte";
			}
			if (Operators.CompareString(left, "BYTE", false) == 0)
			{
				return "System.Byte";
			}
			if (Operators.CompareString(left, "SHORT", false) == 0)
			{
				return "System.Int16";
			}
			if (Operators.CompareString(left, "USHORT", false) == 0)
			{
				return "System.UInt16";
			}
			if (Operators.CompareString(left, "INTEGER", false) == 0)
			{
				return "System.Int32";
			}
			if (Operators.CompareString(left, "UINTEGER", false) == 0)
			{
				return "System.UInt32";
			}
			if (Operators.CompareString(left, "LONG", false) == 0)
			{
				return "System.Int64";
			}
			if (Operators.CompareString(left, "ULONG", false) == 0)
			{
				return "System.UInt64";
			}
			if (Operators.CompareString(left, "DECIMAL", false) == 0)
			{
				return "System.Decimal";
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
			if (Operators.CompareString(left, "CHAR", false) == 0)
			{
				return "System.Char";
			}
			if (Operators.CompareString(left, "STRING", false) == 0)
			{
				return "System.String";
			}
			if (Operators.CompareString(left, "OBJECT", false) == 0)
			{
				return "System.Object";
			}
			return null;
		}

		/// <summary>
		///               Returns a string value containing the Visual Basic data type name of a variable.
		///           </summary>
		/// <returns>
		///               Returns a string value containing the Visual Basic data type name of a variable.
		///           </returns>
		/// <param name="SystemName">
		///               Required. String variable containing a type name used by the common language runtime.
		///           </param>
		// Token: 0x0600078F RID: 1935 RVA: 0x0003A2A0 File Offset: 0x000392A0
		public static string VbTypeName(string SystemName)
		{
			SystemName = Strings.Trim(SystemName).ToUpperInvariant();
			if (Operators.CompareString(Strings.Left(SystemName, 7), "SYSTEM.", false) == 0)
			{
				SystemName = Strings.Mid(SystemName, 8);
			}
			string left = SystemName;
			if (Operators.CompareString(left, "BOOLEAN", false) == 0)
			{
				return "Boolean";
			}
			if (Operators.CompareString(left, "SBYTE", false) == 0)
			{
				return "SByte";
			}
			if (Operators.CompareString(left, "BYTE", false) == 0)
			{
				return "Byte";
			}
			if (Operators.CompareString(left, "INT16", false) == 0)
			{
				return "Short";
			}
			if (Operators.CompareString(left, "UINT16", false) == 0)
			{
				return "UShort";
			}
			if (Operators.CompareString(left, "INT32", false) == 0)
			{
				return "Integer";
			}
			if (Operators.CompareString(left, "UINT32", false) == 0)
			{
				return "UInteger";
			}
			if (Operators.CompareString(left, "INT64", false) == 0)
			{
				return "Long";
			}
			if (Operators.CompareString(left, "UINT64", false) == 0)
			{
				return "ULong";
			}
			if (Operators.CompareString(left, "DECIMAL", false) == 0)
			{
				return "Decimal";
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
			if (Operators.CompareString(left, "CHAR", false) == 0)
			{
				return "Char";
			}
			if (Operators.CompareString(left, "STRING", false) == 0)
			{
				return "String";
			}
			if (Operators.CompareString(left, "OBJECT", false) == 0)
			{
				return "Object";
			}
			return null;
		}
	}
}
