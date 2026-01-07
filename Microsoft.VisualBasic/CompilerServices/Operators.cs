using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               Provides late-bound math operators, such as <see cref="M:Microsoft.VisualBasic.CompilerServices.Operators.AddObject(System.Object,System.Object)" /> and <see cref="M:Microsoft.VisualBasic.CompilerServices.Operators.CompareObject(System.Object,System.Object,System.Boolean)" />, which the Visual Basic compiler uses internally. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200009C RID: 156
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class Operators
	{
		// Token: 0x0600049E RID: 1182 RVA: 0x0002279C File Offset: 0x0002179C
		internal static List<Symbols.Method> CollectOperators(Symbols.UserDefinedOperator Op, Type Type1, Type Type2, ref bool FoundType1Operators, ref bool FoundType2Operators)
		{
			bool flag = Type2 != null;
			List<Symbols.Method> list;
			if (!Symbols.IsRootObjectType(Type1) && Symbols.IsClassOrValueType(Type1))
			{
				Symbols.Container container = new Symbols.Container(Type1);
				MemberInfo[] array = container.LookupNamedMembers(Symbols.OperatorCLSNames[(int)Op]);
				MemberInfo[] members = array;
				object[] arguments = null;
				int argumentCount = Interaction.IIf<int>(Symbols.IsUnaryOperator(Op), 1, 2);
				string[] argumentNames = null;
				Type[] typeArguments = null;
				bool collectOnlyOperators = true;
				Type terminatingScope = null;
				int num = 0;
				int num2 = 0;
				list = OverloadResolution.CollectOverloadCandidates(members, arguments, argumentCount, argumentNames, typeArguments, collectOnlyOperators, terminatingScope, ref num, ref num2);
				if (list.Count > 0)
				{
					FoundType1Operators = true;
				}
			}
			else
			{
				list = new List<Symbols.Method>();
			}
			if (flag && !Symbols.IsRootObjectType(Type2) && Symbols.IsClassOrValueType(Type2))
			{
				Type type;
				for (type = Type1; type != null; type = type.BaseType)
				{
					if (Symbols.IsOrInheritsFrom(Type2, type))
					{
						break;
					}
				}
				Symbols.Container container2 = new Symbols.Container(Type2);
				MemberInfo[] array2 = container2.LookupNamedMembers(Symbols.OperatorCLSNames[(int)Op]);
				MemberInfo[] members2 = array2;
				object[] arguments2 = null;
				int argumentCount2 = Interaction.IIf<int>(Symbols.IsUnaryOperator(Op), 1, 2);
				string[] argumentNames2 = null;
				Type[] typeArguments2 = null;
				bool collectOnlyOperators2 = true;
				Type terminatingScope2 = type;
				int num2 = 0;
				int num = 0;
				List<Symbols.Method> list2 = OverloadResolution.CollectOverloadCandidates(members2, arguments2, argumentCount2, argumentNames2, typeArguments2, collectOnlyOperators2, terminatingScope2, ref num2, ref num);
				if (list2.Count > 0)
				{
					FoundType2Operators = true;
				}
				list.AddRange(list2);
			}
			return list;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00022898 File Offset: 0x00021898
		internal static Symbols.Method ResolveUserDefinedOperator(Symbols.UserDefinedOperator Op, object[] Arguments, bool ReportErrors)
		{
			Arguments = (object[])Arguments.Clone();
			Type type = null;
			Type type2;
			if (Arguments[0] == null)
			{
				type = Arguments[1].GetType();
				type2 = type;
				Arguments[0] = new Symbols.TypedNothing(type2);
			}
			else
			{
				type2 = Arguments[0].GetType();
				if (Arguments.Length > 1)
				{
					if (Arguments[1] != null)
					{
						type = Arguments[1].GetType();
					}
					else
					{
						type = type2;
						Arguments[1] = new Symbols.TypedNothing(type);
					}
				}
			}
			bool flag;
			bool flag2;
			List<Symbols.Method> list = Operators.CollectOperators(Op, type2, type, ref flag, ref flag2);
			if (list.Count > 0)
			{
				OverloadResolution.ResolutionFailure resolutionFailure;
				return OverloadResolution.ResolveOverloadedCall(Symbols.OperatorNames[(int)Op], list, Arguments, Symbols.NoArgumentNames, Symbols.NoTypeArguments, BindingFlags.InvokeMethod, ReportErrors, ref resolutionFailure);
			}
			return null;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00022938 File Offset: 0x00021938
		internal static object InvokeUserDefinedOperator(Symbols.Method OperatorMethod, bool ForceArgumentValidation, params object[] Arguments)
		{
			if ((!OperatorMethod.ArgumentsValidated || ForceArgumentValidation) && !OverloadResolution.CanMatchArguments(OperatorMethod, Arguments, Symbols.NoArgumentNames, Symbols.NoTypeArguments, false, null))
			{
				string text = "";
				List<string> list = new List<string>();
				bool flag = OverloadResolution.CanMatchArguments(OperatorMethod, Arguments, Symbols.NoArgumentNames, Symbols.NoTypeArguments, false, list);
				try
				{
					foreach (string str in list)
					{
						text = text + "\r\n    " + str;
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				text = Utils.GetResourceString("MatchArgumentFailure2", new string[]
				{
					OperatorMethod.ToString(),
					text
				});
				throw new InvalidCastException(text);
			}
			Symbols.Container container = new Symbols.Container(OperatorMethod.DeclaringType);
			return container.InvokeMethod(OperatorMethod, Arguments, null, BindingFlags.InvokeMethod);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00022A1C File Offset: 0x00021A1C
		internal static object InvokeUserDefinedOperator(Symbols.UserDefinedOperator Op, params object[] Arguments)
		{
			Symbols.Method method = Operators.ResolveUserDefinedOperator(Op, Arguments, true);
			if (method != null)
			{
				return Operators.InvokeUserDefinedOperator(method, false, Arguments);
			}
			if (Arguments.Length > 1)
			{
				throw Operators.GetNoValidOperatorException(Op, Arguments[0], Arguments[1]);
			}
			throw Operators.GetNoValidOperatorException(Op, Arguments[0]);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00022A5C File Offset: 0x00021A5C
		internal static Symbols.Method GetCallableUserDefinedOperator(Symbols.UserDefinedOperator Op, params object[] Arguments)
		{
			Symbols.Method method = Operators.ResolveUserDefinedOperator(Op, Arguments, false);
			if (method != null && !method.ArgumentsValidated && !OverloadResolution.CanMatchArguments(method, Arguments, Symbols.NoArgumentNames, Symbols.NoTypeArguments, false, null))
			{
				return null;
			}
			return method;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00022B30 File Offset: 0x00021B30
		private Operators()
		{
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00022B38 File Offset: 0x00021B38
		private static sbyte ToVBBool(IConvertible conv)
		{
			return (-((conv.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00022B54 File Offset: 0x00021B54
		private static IConvertible ToVBBoolConv(IConvertible conv)
		{
			return (IConvertible)((-((conv.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00022B78 File Offset: 0x00021B78
		private static Type GetEnumResult(object Left, object Right)
		{
			if (Left != null)
			{
				if (Left is Enum)
				{
					if (Right == null)
					{
						return Left.GetType();
					}
					if (Right is Enum)
					{
						Type type = Left.GetType();
						if (type == Right.GetType())
						{
							return type;
						}
					}
				}
			}
			else if (Right is Enum)
			{
				return Right.GetType();
			}
			return null;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00022BC8 File Offset: 0x00021BC8
		private static Exception GetNoValidOperatorException(Symbols.UserDefinedOperator Op, object Operand)
		{
			return new InvalidCastException(Utils.GetResourceString("UnaryOperand2", new string[]
			{
				Symbols.OperatorNames[(int)Op],
				Utils.VBFriendlyName(Operand)
			}));
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00022C00 File Offset: 0x00021C00
		private static Exception GetNoValidOperatorException(Symbols.UserDefinedOperator Op, object Left, object Right)
		{
			string text;
			if (Left == null)
			{
				text = "'Nothing'";
			}
			else
			{
				string text2 = Left as string;
				if (text2 != null)
				{
					text = Utils.GetResourceString("NoValidOperator_StringType1", new string[]
					{
						Strings.Left(text2, 32)
					});
				}
				else
				{
					text = Utils.GetResourceString("NoValidOperator_NonStringType1", new string[]
					{
						Utils.VBFriendlyName(Left)
					});
				}
			}
			string text3;
			if (Right == null)
			{
				text3 = "'Nothing'";
			}
			else
			{
				string text4 = Right as string;
				if (text4 != null)
				{
					text3 = Utils.GetResourceString("NoValidOperator_StringType1", new string[]
					{
						Strings.Left(text4, 32)
					});
				}
				else
				{
					text3 = Utils.GetResourceString("NoValidOperator_NonStringType1", new string[]
					{
						Utils.VBFriendlyName(Right)
					});
				}
			}
			return new InvalidCastException(Utils.GetResourceString("BinaryOperands3", new string[]
			{
				Symbols.OperatorNames[(int)Op],
				text,
				text3
			}));
		}

		/// <summary>
		///               Represents the Visual Basic equal (=) operator.
		///           </summary>
		/// <returns>True if <paramref name="Left" /> and <paramref name="Right" /> are equal; otherwise, False.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004AA RID: 1194 RVA: 0x00022CEC File Offset: 0x00021CEC
		public static object CompareObjectEqual(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return false;
			case Operators.CompareClass.UserDefined:
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Equal, new object[]
				{
					Left,
					Right
				});
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Equal, Left, Right);
			default:
				return compareClass == Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the overloaded Visual Basic equals (=) operator.
		///           </summary>
		/// <returns>
		///               The result of the overloaded equals operator. False if operator overloading is not supported.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004AB RID: 1195 RVA: 0x00022D4C File Offset: 0x00021D4C
		public static bool ConditionalCompareObjectEqual(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return false;
			case Operators.CompareClass.UserDefined:
				return Conversions.ToBoolean(Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Equal, new object[]
				{
					Left,
					Right
				}));
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Equal, Left, Right);
			default:
				return compareClass == Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the Visual Basic not-equal (&lt;&gt;) operator.
		///           </summary>
		/// <returns>True if <paramref name="Left" /> is not equal to <paramref name="Right" />; otherwise, False.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004AC RID: 1196 RVA: 0x00022DA8 File Offset: 0x00021DA8
		public static object CompareObjectNotEqual(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return true;
			case Operators.CompareClass.UserDefined:
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.NotEqual, new object[]
				{
					Left,
					Right
				});
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.NotEqual, Left, Right);
			default:
				return compareClass != Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the overloaded Visual Basic not-equal (&lt;&gt;) operator.
		///           </summary>
		/// <returns>
		///               The result of the overloaded not-equal operator. False if operator overloading is not supported.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004AD RID: 1197 RVA: 0x00022E0C File Offset: 0x00021E0C
		public static bool ConditionalCompareObjectNotEqual(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return true;
			case Operators.CompareClass.UserDefined:
				return Conversions.ToBoolean(Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.NotEqual, new object[]
				{
					Left,
					Right
				}));
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.NotEqual, Left, Right);
			default:
				return compareClass != Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the Visual Basic less-than (&lt;) operator.
		///           </summary>
		/// <returns>True if <paramref name="Left" /> is less than <paramref name="Right" />; otherwise, False.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004AE RID: 1198 RVA: 0x00022E68 File Offset: 0x00021E68
		public static object CompareObjectLess(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return false;
			case Operators.CompareClass.UserDefined:
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Less, new object[]
				{
					Left,
					Right
				});
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Less, Left, Right);
			default:
				return compareClass < Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the overloaded Visual Basic less-than (&lt;) operator.
		///           </summary>
		/// <returns>
		///               The result of the overloaded less-than operator. False if operator overloading is not supported.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004AF RID: 1199 RVA: 0x00022EC8 File Offset: 0x00021EC8
		public static bool ConditionalCompareObjectLess(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return false;
			case Operators.CompareClass.UserDefined:
				return Conversions.ToBoolean(Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Less, new object[]
				{
					Left,
					Right
				}));
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Less, Left, Right);
			default:
				return compareClass < Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the Visual Basic less-than or equal-to (&lt;=) operator.
		///           </summary>
		/// <returns>True if <paramref name="Left" /> is less than or equal to <paramref name="Right" />; otherwise, False.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004B0 RID: 1200 RVA: 0x00022F24 File Offset: 0x00021F24
		public static object CompareObjectLessEqual(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return false;
			case Operators.CompareClass.UserDefined:
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.LessEqual, new object[]
				{
					Left,
					Right
				});
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.LessEqual, Left, Right);
			default:
				return compareClass <= Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the overloaded Visual Basic less-than or equal-to (&lt;=) operator.
		///           </summary>
		/// <returns>
		///               The result of the overloaded less-than or equal-to operator. False if operator overloading is not supported.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004B1 RID: 1201 RVA: 0x00022F88 File Offset: 0x00021F88
		public static bool ConditionalCompareObjectLessEqual(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return false;
			case Operators.CompareClass.UserDefined:
				return Conversions.ToBoolean(Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.LessEqual, new object[]
				{
					Left,
					Right
				}));
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.LessEqual, Left, Right);
			default:
				return compareClass <= Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the Visual Basic greater-than or equal-to (&gt;=) operator.
		///           </summary>
		/// <returns>True if <paramref name="Left" /> is greater than or equal to <paramref name="Right" />; otherwise, False.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004B2 RID: 1202 RVA: 0x00022FE4 File Offset: 0x00021FE4
		public static object CompareObjectGreaterEqual(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return false;
			case Operators.CompareClass.UserDefined:
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.GreaterEqual, new object[]
				{
					Left,
					Right
				});
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.GreaterEqual, Left, Right);
			default:
				return compareClass >= Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the overloaded Visual Basic greater-than or equal-to (&gt;=) operator.
		///           </summary>
		/// <returns>
		///               The result of the overloaded greater-than or equal-to operator. False if operator overloading is not supported.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004B3 RID: 1203 RVA: 0x00023048 File Offset: 0x00022048
		public static bool ConditionalCompareObjectGreaterEqual(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return false;
			case Operators.CompareClass.UserDefined:
				return Conversions.ToBoolean(Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.GreaterEqual, new object[]
				{
					Left,
					Right
				}));
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.GreaterEqual, Left, Right);
			default:
				return compareClass >= Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the Visual Basic greater-than (&gt;) operator.
		///           </summary>
		/// <returns>True if <paramref name="Left" /> is greater than <paramref name="Right" />; otherwise, False.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004B4 RID: 1204 RVA: 0x000230A4 File Offset: 0x000220A4
		public static object CompareObjectGreater(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return false;
			case Operators.CompareClass.UserDefined:
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Greater, new object[]
				{
					Left,
					Right
				});
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Greater, Left, Right);
			default:
				return compareClass > Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents the overloaded Visual Basic greater-than (&gt;) operator.
		///           </summary>
		/// <returns>
		///               The result of the overloaded greater-than operator. False if operator overloading is not supported.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004B5 RID: 1205 RVA: 0x00023104 File Offset: 0x00022104
		public static bool ConditionalCompareObjectGreater(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass compareClass = Operators.CompareObject2(Left, Right, TextCompare);
			switch (compareClass)
			{
			case Operators.CompareClass.Unordered:
				return false;
			case Operators.CompareClass.UserDefined:
				return Conversions.ToBoolean(Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Greater, new object[]
				{
					Left,
					Right
				}));
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Greater, Left, Right);
			default:
				return compareClass > Operators.CompareClass.Equal;
			}
		}

		/// <summary>
		///               Represents Visual Basic comparison operators.
		///           </summary>
		/// <returns>
		///               Value 
		///
		///               Condition 
		///
		///               -1 
		///           <paramref name="Left" /> is less than <paramref name="Right" />.
		///
		///               0 
		///           <paramref name="Left" /> and <paramref name="Right" /> are equal.
		///
		///               1 
		///           <paramref name="Left" /> is greater than <paramref name="Right" />.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004B6 RID: 1206 RVA: 0x00023160 File Offset: 0x00022160
		public static int CompareObject(object Left, object Right, bool TextCompare)
		{
			Operators.CompareClass result = Operators.CompareObject2(Left, Right, TextCompare);
			switch (result)
			{
			case Operators.CompareClass.Unordered:
				return 0;
			case Operators.CompareClass.UserDefined:
			case Operators.CompareClass.Undefined:
				throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.IsTrue, Left, Right);
			default:
				return (int)result;
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00023198 File Offset: 0x00022198
		private static Operators.CompareClass CompareObject2(object Left, object Right, bool TextCompare)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			if (typeCode == TypeCode.Object)
			{
				char[] array = Left as char[];
				if (array != null && (typeCode2 == TypeCode.String || typeCode2 == TypeCode.Empty || (typeCode2 == TypeCode.Object && Right is char[])))
				{
					Left = new string(array);
					convertible = (IConvertible)Left;
					typeCode = TypeCode.String;
				}
			}
			if (typeCode2 == TypeCode.Object)
			{
				char[] array2 = Right as char[];
				if (array2 != null && (typeCode == TypeCode.String || typeCode == TypeCode.Empty))
				{
					Right = new string(array2);
					convertible2 = (IConvertible)Right;
					typeCode2 = TypeCode.String;
				}
			}
			switch (checked(typeCode * (TypeCode)19 + (int)typeCode2))
			{
			case TypeCode.Empty:
				return Operators.CompareClass.Equal;
			case TypeCode.Boolean:
				return Operators.CompareBoolean(false, convertible2.ToBoolean(null));
			case TypeCode.Char:
				return Operators.CompareChar('\0', convertible2.ToChar(null));
			case TypeCode.SByte:
				return Operators.CompareInt32(0, (int)convertible2.ToSByte(null));
			case TypeCode.Byte:
				return Operators.CompareInt32(0, (int)convertible2.ToByte(null));
			case TypeCode.Int16:
				return Operators.CompareInt32(0, (int)convertible2.ToInt16(null));
			case TypeCode.UInt16:
				return Operators.CompareInt32(0, (int)convertible2.ToUInt16(null));
			case TypeCode.Int32:
				return Operators.CompareInt32(0, convertible2.ToInt32(null));
			case TypeCode.UInt32:
				return Operators.CompareUInt32(0U, convertible2.ToUInt32(null));
			case TypeCode.Int64:
				return Operators.CompareInt64(0L, convertible2.ToInt64(null));
			case TypeCode.UInt64:
				return Operators.CompareUInt64(0UL, convertible2.ToUInt64(null));
			case TypeCode.Single:
				return Operators.CompareSingle(0f, convertible2.ToSingle(null));
			case TypeCode.Double:
				return Operators.CompareDouble(0.0, convertible2.ToDouble(null));
			case TypeCode.Decimal:
				return Operators.CompareDecimal((IConvertible)0m, convertible2);
			case TypeCode.DateTime:
				return Operators.CompareDate(DateTime.MinValue, convertible2.ToDateTime(null));
			case TypeCode.String:
				return (Operators.CompareClass)Operators.CompareString(null, convertible2.ToString(null), TextCompare);
			case (TypeCode)57:
				return Operators.CompareBoolean(convertible.ToBoolean(null), false);
			case (TypeCode)60:
				return Operators.CompareBoolean(convertible.ToBoolean(null), convertible2.ToBoolean(null));
			case (TypeCode)62:
				return Operators.CompareInt32((int)Operators.ToVBBool(convertible), (int)convertible2.ToSByte(null));
			case (TypeCode)63:
			case (TypeCode)64:
				return Operators.CompareInt32((int)Operators.ToVBBool(convertible), (int)convertible2.ToInt16(null));
			case (TypeCode)65:
			case (TypeCode)66:
				return Operators.CompareInt32((int)Operators.ToVBBool(convertible), convertible2.ToInt32(null));
			case (TypeCode)67:
			case (TypeCode)68:
				return Operators.CompareInt64((long)Operators.ToVBBool(convertible), convertible2.ToInt64(null));
			case (TypeCode)69:
			case (TypeCode)72:
				return Operators.CompareDecimal(Operators.ToVBBoolConv(convertible), convertible2);
			case (TypeCode)70:
				return Operators.CompareSingle((float)Operators.ToVBBool(convertible), convertible2.ToSingle(null));
			case (TypeCode)71:
				return Operators.CompareDouble((double)Operators.ToVBBool(convertible), convertible2.ToDouble(null));
			case (TypeCode)75:
				return Operators.CompareBoolean(convertible.ToBoolean(null), Conversions.ToBoolean(convertible2.ToString(null)));
			case (TypeCode)76:
				return Operators.CompareChar(convertible.ToChar(null), '\0');
			case (TypeCode)80:
				return Operators.CompareChar(convertible.ToChar(null), convertible2.ToChar(null));
			case (TypeCode)94:
			case (TypeCode)346:
			case (TypeCode)360:
				return (Operators.CompareClass)Operators.CompareString(convertible.ToString(null), convertible2.ToString(null), TextCompare);
			case (TypeCode)95:
				return Operators.CompareInt32((int)convertible.ToSByte(null), 0);
			case (TypeCode)98:
				return Operators.CompareInt32((int)convertible.ToSByte(null), (int)Operators.ToVBBool(convertible2));
			case (TypeCode)100:
				return Operators.CompareInt32((int)convertible.ToSByte(null), (int)convertible2.ToSByte(null));
			case (TypeCode)101:
			case (TypeCode)102:
			case (TypeCode)119:
			case (TypeCode)121:
			case (TypeCode)138:
			case (TypeCode)139:
			case (TypeCode)140:
				return Operators.CompareInt32((int)convertible.ToInt16(null), (int)convertible2.ToInt16(null));
			case (TypeCode)103:
			case (TypeCode)104:
			case (TypeCode)123:
			case (TypeCode)141:
			case (TypeCode)142:
			case (TypeCode)157:
			case (TypeCode)159:
			case (TypeCode)161:
			case (TypeCode)176:
			case (TypeCode)177:
			case (TypeCode)178:
			case (TypeCode)179:
			case (TypeCode)180:
				return Operators.CompareInt32(convertible.ToInt32(null), convertible2.ToInt32(null));
			case (TypeCode)105:
			case (TypeCode)106:
			case (TypeCode)125:
			case (TypeCode)143:
			case (TypeCode)144:
			case (TypeCode)163:
			case (TypeCode)181:
			case (TypeCode)182:
			case (TypeCode)195:
			case (TypeCode)197:
			case (TypeCode)199:
			case (TypeCode)201:
			case (TypeCode)214:
			case (TypeCode)215:
			case (TypeCode)216:
			case (TypeCode)217:
			case (TypeCode)218:
			case (TypeCode)219:
			case (TypeCode)220:
				return Operators.CompareInt64(convertible.ToInt64(null), convertible2.ToInt64(null));
			case (TypeCode)107:
			case (TypeCode)110:
			case (TypeCode)129:
			case (TypeCode)145:
			case (TypeCode)148:
			case (TypeCode)167:
			case (TypeCode)183:
			case (TypeCode)186:
			case (TypeCode)205:
			case (TypeCode)221:
			case (TypeCode)224:
			case (TypeCode)233:
			case (TypeCode)235:
			case (TypeCode)237:
			case (TypeCode)239:
			case (TypeCode)243:
			case (TypeCode)290:
			case (TypeCode)291:
			case (TypeCode)292:
			case (TypeCode)293:
			case (TypeCode)294:
			case (TypeCode)295:
			case (TypeCode)296:
			case (TypeCode)297:
			case (TypeCode)300:
				return Operators.CompareDecimal(convertible, convertible2);
			case (TypeCode)108:
			case (TypeCode)127:
			case (TypeCode)146:
			case (TypeCode)165:
			case (TypeCode)184:
			case (TypeCode)203:
			case (TypeCode)222:
			case (TypeCode)241:
			case (TypeCode)252:
			case (TypeCode)253:
			case (TypeCode)254:
			case (TypeCode)255:
			case (TypeCode)256:
			case (TypeCode)257:
			case (TypeCode)258:
			case (TypeCode)259:
			case (TypeCode)260:
			case (TypeCode)262:
			case (TypeCode)298:
				return Operators.CompareSingle(convertible.ToSingle(null), convertible2.ToSingle(null));
			case (TypeCode)109:
			case (TypeCode)128:
			case (TypeCode)147:
			case (TypeCode)166:
			case (TypeCode)185:
			case (TypeCode)204:
			case (TypeCode)223:
			case (TypeCode)242:
			case (TypeCode)261:
			case (TypeCode)271:
			case (TypeCode)272:
			case (TypeCode)273:
			case (TypeCode)274:
			case (TypeCode)275:
			case (TypeCode)276:
			case (TypeCode)277:
			case (TypeCode)278:
			case (TypeCode)279:
			case (TypeCode)280:
			case (TypeCode)281:
			case (TypeCode)299:
				return Operators.CompareDouble(convertible.ToDouble(null), convertible2.ToDouble(null));
			case (TypeCode)113:
			case (TypeCode)132:
			case (TypeCode)151:
			case (TypeCode)170:
			case (TypeCode)189:
			case (TypeCode)208:
			case (TypeCode)227:
			case (TypeCode)246:
			case (TypeCode)265:
			case (TypeCode)284:
			case (TypeCode)303:
				return Operators.CompareDouble(convertible.ToDouble(null), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)114:
				return Operators.CompareInt32((int)convertible.ToByte(null), 0);
			case (TypeCode)117:
				return Operators.CompareInt32((int)convertible.ToInt16(null), (int)Operators.ToVBBool(convertible2));
			case (TypeCode)120:
				return Operators.CompareInt32((int)convertible.ToByte(null), (int)convertible2.ToByte(null));
			case (TypeCode)122:
			case (TypeCode)158:
			case (TypeCode)160:
				return Operators.CompareInt32((int)convertible.ToUInt16(null), (int)convertible2.ToUInt16(null));
			case (TypeCode)124:
			case (TypeCode)162:
			case (TypeCode)196:
			case (TypeCode)198:
			case (TypeCode)200:
				return Operators.CompareUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null));
			case (TypeCode)126:
			case (TypeCode)164:
			case (TypeCode)202:
			case (TypeCode)234:
			case (TypeCode)236:
			case (TypeCode)238:
			case (TypeCode)240:
				return Operators.CompareUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null));
			case (TypeCode)133:
				return Operators.CompareInt32((int)convertible.ToInt16(null), 0);
			case (TypeCode)136:
				return Operators.CompareInt32((int)convertible.ToInt16(null), (int)Operators.ToVBBool(convertible2));
			case (TypeCode)152:
				return Operators.CompareInt32((int)convertible.ToUInt16(null), 0);
			case (TypeCode)155:
				return Operators.CompareInt32(convertible.ToInt32(null), (int)Operators.ToVBBool(convertible2));
			case (TypeCode)171:
				return Operators.CompareInt32(convertible.ToInt32(null), 0);
			case (TypeCode)174:
				return Operators.CompareInt32(convertible.ToInt32(null), (int)Operators.ToVBBool(convertible2));
			case (TypeCode)190:
				return Operators.CompareUInt32(convertible.ToUInt32(null), 0U);
			case (TypeCode)193:
				return Operators.CompareInt64(convertible.ToInt64(null), (long)Operators.ToVBBool(convertible2));
			case (TypeCode)209:
				return Operators.CompareInt64(convertible.ToInt64(null), 0L);
			case (TypeCode)212:
				return Operators.CompareInt64(convertible.ToInt64(null), (long)Operators.ToVBBool(convertible2));
			case (TypeCode)228:
				return Operators.CompareUInt64(convertible.ToUInt64(null), 0UL);
			case (TypeCode)231:
				return Operators.CompareDecimal(convertible, Operators.ToVBBoolConv(convertible2));
			case (TypeCode)247:
				return Operators.CompareSingle(convertible.ToSingle(null), 0f);
			case (TypeCode)250:
				return Operators.CompareSingle(convertible.ToSingle(null), (float)Operators.ToVBBool(convertible2));
			case (TypeCode)266:
				return Operators.CompareDouble(convertible.ToDouble(null), 0.0);
			case (TypeCode)269:
				return Operators.CompareDouble(convertible.ToDouble(null), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)285:
				return Operators.CompareDecimal(convertible, (IConvertible)0m);
			case (TypeCode)288:
				return Operators.CompareDecimal(convertible, Operators.ToVBBoolConv(convertible2));
			case (TypeCode)304:
				return Operators.CompareDate(convertible.ToDateTime(null), DateTime.MinValue);
			case (TypeCode)320:
				return Operators.CompareDate(convertible.ToDateTime(null), convertible2.ToDateTime(null));
			case (TypeCode)322:
				return Operators.CompareDate(convertible.ToDateTime(null), Conversions.ToDate(convertible2.ToString(null)));
			case (TypeCode)342:
				return (Operators.CompareClass)Operators.CompareString(convertible.ToString(null), null, TextCompare);
			case (TypeCode)345:
				return Operators.CompareBoolean(Conversions.ToBoolean(convertible.ToString(null)), convertible2.ToBoolean(null));
			case (TypeCode)347:
			case (TypeCode)348:
			case (TypeCode)349:
			case (TypeCode)350:
			case (TypeCode)351:
			case (TypeCode)352:
			case (TypeCode)353:
			case (TypeCode)354:
			case (TypeCode)355:
			case (TypeCode)356:
			case (TypeCode)357:
				return Operators.CompareDouble(Conversions.ToDouble(convertible.ToString(null)), convertible2.ToDouble(null));
			case (TypeCode)358:
				return Operators.CompareDate(Conversions.ToDate(convertible.ToString(null)), convertible2.ToDateTime(null));
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.CompareClass.UserDefined;
			}
			return Operators.CompareClass.Undefined;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00023CE8 File Offset: 0x00022CE8
		private static Operators.CompareClass CompareBoolean(bool Left, bool Right)
		{
			if (Left == Right)
			{
				return Operators.CompareClass.Equal;
			}
			if (Left < Right)
			{
				return Operators.CompareClass.Greater;
			}
			return Operators.CompareClass.Less;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00023D04 File Offset: 0x00022D04
		private static Operators.CompareClass CompareInt32(int Left, int Right)
		{
			if (Left == Right)
			{
				return Operators.CompareClass.Equal;
			}
			if (Left > Right)
			{
				return Operators.CompareClass.Greater;
			}
			return Operators.CompareClass.Less;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00023D20 File Offset: 0x00022D20
		private static Operators.CompareClass CompareUInt32(uint Left, uint Right)
		{
			if (Left == Right)
			{
				return Operators.CompareClass.Equal;
			}
			if (Left > Right)
			{
				return Operators.CompareClass.Greater;
			}
			return Operators.CompareClass.Less;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00023D3C File Offset: 0x00022D3C
		private static Operators.CompareClass CompareInt64(long Left, long Right)
		{
			if (Left == Right)
			{
				return Operators.CompareClass.Equal;
			}
			if (Left > Right)
			{
				return Operators.CompareClass.Greater;
			}
			return Operators.CompareClass.Less;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00023D58 File Offset: 0x00022D58
		private static Operators.CompareClass CompareUInt64(ulong Left, ulong Right)
		{
			if (Left == Right)
			{
				return Operators.CompareClass.Equal;
			}
			if (Left > Right)
			{
				return Operators.CompareClass.Greater;
			}
			return Operators.CompareClass.Less;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00023D74 File Offset: 0x00022D74
		private static Operators.CompareClass CompareDecimal(IConvertible Left, IConvertible Right)
		{
			int num = decimal.Compare(Left.ToDecimal(null), Right.ToDecimal(null));
			if (num == 0)
			{
				return Operators.CompareClass.Equal;
			}
			if (num > 0)
			{
				return Operators.CompareClass.Greater;
			}
			return Operators.CompareClass.Less;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00023DA4 File Offset: 0x00022DA4
		private static Operators.CompareClass CompareSingle(float Left, float Right)
		{
			if (Left == Right)
			{
				return Operators.CompareClass.Equal;
			}
			if (Left < Right)
			{
				return Operators.CompareClass.Less;
			}
			if (Left > Right)
			{
				return Operators.CompareClass.Greater;
			}
			return Operators.CompareClass.Unordered;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00023DC4 File Offset: 0x00022DC4
		private static Operators.CompareClass CompareDouble(double Left, double Right)
		{
			if (Left == Right)
			{
				return Operators.CompareClass.Equal;
			}
			if (Left < Right)
			{
				return Operators.CompareClass.Less;
			}
			if (Left > Right)
			{
				return Operators.CompareClass.Greater;
			}
			return Operators.CompareClass.Unordered;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00023DE4 File Offset: 0x00022DE4
		private static Operators.CompareClass CompareDate(DateTime Left, DateTime Right)
		{
			int num = DateTime.Compare(Left, Right);
			if (num == 0)
			{
				return Operators.CompareClass.Equal;
			}
			if (num > 0)
			{
				return Operators.CompareClass.Greater;
			}
			return Operators.CompareClass.Less;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00023E08 File Offset: 0x00022E08
		private static Operators.CompareClass CompareChar(char Left, char Right)
		{
			if (Left == Right)
			{
				return Operators.CompareClass.Equal;
			}
			if (Left > Right)
			{
				return Operators.CompareClass.Greater;
			}
			return Operators.CompareClass.Less;
		}

		/// <summary>
		///               Performs binary or text string comparison when given two strings.
		///           </summary>
		/// <returns>
		///               Value 
		///
		///               Condition 
		///
		///               -1 
		///           <paramref name="Left" /> is less than <paramref name="Right" />. 
		///
		///               0
		///           <paramref name="Left" /> is equal to <paramref name="Right" />. 
		///
		///               1 
		///           <paramref name="Left" /> is greater than <paramref name="Right" />. 
		///           </returns>
		/// <param name="Left">
		///               Required. Any String expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any String expression.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive string comparison; otherwise, False.
		///           </param>
		// Token: 0x060004C2 RID: 1218 RVA: 0x00023E24 File Offset: 0x00022E24
		public static int CompareString(string Left, string Right, bool TextCompare)
		{
			if (Left == Right)
			{
				return 0;
			}
			if (Left == null)
			{
				if (Right.Length == 0)
				{
					return 0;
				}
				return -1;
			}
			else if (Right == null)
			{
				if (Left.Length == 0)
				{
					return 0;
				}
				return 1;
			}
			else
			{
				int num;
				if (TextCompare)
				{
					num = Utils.GetCultureInfo().CompareInfo.Compare(Left, Right, CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);
				}
				else
				{
					num = string.CompareOrdinal(Left, Right);
				}
				if (num == 0)
				{
					return 0;
				}
				if (num > 0)
				{
					return 1;
				}
				return -1;
			}
		}

		/// <summary>
		///               Represents the Visual Basic unary plus (+) operator.
		///           </summary>
		/// <returns>
		///               The value of <paramref name="Operand" />. (The sign of the <paramref name="Operand" /> is unchanged.)
		///           </returns>
		/// <param name="Operand">
		///               Required. Any numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004C3 RID: 1219 RVA: 0x00023E88 File Offset: 0x00022E88
		public static object PlusObject(object Operand)
		{
			if (Operand == null)
			{
				return Operators.Boxed_ZeroInteger;
			}
			IConvertible convertible = Operand as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Operand == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			switch (typeCode)
			{
			case TypeCode.Empty:
				return Operators.Boxed_ZeroInteger;
			case TypeCode.Object:
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.UnaryPlus, new object[]
				{
					Operand
				});
			case TypeCode.Boolean:
				return (-((convertible.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0;
			case TypeCode.SByte:
				return convertible.ToSByte(null);
			case TypeCode.Byte:
				return convertible.ToByte(null);
			case TypeCode.Int16:
				return convertible.ToInt16(null);
			case TypeCode.UInt16:
				return convertible.ToUInt16(null);
			case TypeCode.Int32:
				return convertible.ToInt32(null);
			case TypeCode.UInt32:
				return convertible.ToUInt32(null);
			case TypeCode.Int64:
				return convertible.ToInt64(null);
			case TypeCode.UInt64:
				return convertible.ToUInt64(null);
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return Operand;
			case TypeCode.String:
				return Conversions.ToDouble(convertible.ToString(null));
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.UnaryPlus, Operand);
		}

		/// <summary>
		///               Represents the Visual Basic unary minus (–) operator.
		///           </summary>
		/// <returns>
		///               The negative value of <paramref name="Operand" />.
		///           </returns>
		/// <param name="Operand">
		///               Required. Any numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004C4 RID: 1220 RVA: 0x00023FC4 File Offset: 0x00022FC4
		public static object NegateObject(object Operand)
		{
			IConvertible convertible = Operand as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Operand == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			switch (typeCode)
			{
			case TypeCode.Empty:
				return Operators.Boxed_ZeroInteger;
			case TypeCode.Object:
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Negate, new object[]
				{
					Operand
				});
			case TypeCode.Boolean:
				if (Operand is bool)
				{
					return Operators.NegateBoolean((bool)Operand);
				}
				return Operators.NegateBoolean(convertible.ToBoolean(null));
			case TypeCode.SByte:
				if (Operand is sbyte)
				{
					return Operators.NegateSByte((sbyte)Operand);
				}
				return Operators.NegateSByte(convertible.ToSByte(null));
			case TypeCode.Byte:
				if (Operand is byte)
				{
					return Operators.NegateByte((byte)Operand);
				}
				return Operators.NegateByte(convertible.ToByte(null));
			case TypeCode.Int16:
				if (Operand is short)
				{
					return Operators.NegateInt16((short)Operand);
				}
				return Operators.NegateInt16(convertible.ToInt16(null));
			case TypeCode.UInt16:
				if (Operand is ushort)
				{
					return Operators.NegateUInt16((ushort)Operand);
				}
				return Operators.NegateUInt16(convertible.ToUInt16(null));
			case TypeCode.Int32:
				if (Operand is int)
				{
					return Operators.NegateInt32((int)Operand);
				}
				return Operators.NegateInt32(convertible.ToInt32(null));
			case TypeCode.UInt32:
				if (Operand is uint)
				{
					return Operators.NegateUInt32((uint)Operand);
				}
				return Operators.NegateUInt32(convertible.ToUInt32(null));
			case TypeCode.Int64:
				if (Operand is long)
				{
					return Operators.NegateInt64((long)Operand);
				}
				return Operators.NegateInt64(convertible.ToInt64(null));
			case TypeCode.UInt64:
				if (Operand is ulong)
				{
					return Operators.NegateUInt64((ulong)Operand);
				}
				return Operators.NegateUInt64(convertible.ToUInt64(null));
			case TypeCode.Single:
				if (Operand is float)
				{
					return Operators.NegateSingle((float)Operand);
				}
				return Operators.NegateSingle(convertible.ToSingle(null));
			case TypeCode.Double:
				if (Operand is double)
				{
					return Operators.NegateDouble((double)Operand);
				}
				return Operators.NegateDouble(convertible.ToDouble(null));
			case TypeCode.Decimal:
				if (Operand is decimal)
				{
					return Operators.NegateDecimal((decimal)Operand);
				}
				return Operators.NegateDecimal(convertible.ToDecimal(null));
			case TypeCode.String:
			{
				string text = Operand as string;
				if (text != null)
				{
					return Operators.NegateString(text);
				}
				return Operators.NegateString(convertible.ToString(null));
			}
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Negate, Operand);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00024250 File Offset: 0x00023250
		private static object NegateBoolean(bool Operand)
		{
			return -((-((Operand > false) ? 1 : 0)) ? 1 : 0);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0002426C File Offset: 0x0002326C
		private static object NegateSByte(sbyte Operand)
		{
			if (Operand == -128)
			{
				return 128;
			}
			return -Operand;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00024294 File Offset: 0x00023294
		private static object NegateByte(byte Operand)
		{
			return checked((short)unchecked(-(short)Operand));
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000242AC File Offset: 0x000232AC
		private static object NegateInt16(short Operand)
		{
			if (Operand == -32768)
			{
				return 32768;
			}
			return -Operand;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x000242D4 File Offset: 0x000232D4
		private static object NegateUInt16(ushort Operand)
		{
			return (int)(checked(0 - Operand));
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x000242EC File Offset: 0x000232EC
		private static object NegateInt32(int Operand)
		{
			if (Operand == -2147483648)
			{
				return (long)((ulong)int.MinValue);
			}
			return checked(0 - Operand);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00024318 File Offset: 0x00023318
		private static object NegateUInt32(uint Operand)
		{
			return (long)(checked(0UL - unchecked((ulong)Operand)));
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00024330 File Offset: 0x00023330
		private static object NegateInt64(long Operand)
		{
			if (Operand == -9223372036854775808L)
			{
				return 9223372036854775808m;
			}
			return checked(0L - Operand);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00024378 File Offset: 0x00023378
		private static object NegateUInt64(ulong Operand)
		{
			return decimal.Negate(new decimal(Operand));
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00024398 File Offset: 0x00023398
		private static object NegateDecimal(decimal Operand)
		{
			object result;
			try
			{
				result = decimal.Negate(Operand);
			}
			catch (OverflowException ex)
			{
				result = -Convert.ToDouble(Operand);
			}
			return result;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x000243D4 File Offset: 0x000233D4
		private static object NegateSingle(float Operand)
		{
			return -Operand;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x000243E8 File Offset: 0x000233E8
		private static object NegateDouble(double Operand)
		{
			return -Operand;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000243FC File Offset: 0x000233FC
		private static object NegateString(string Operand)
		{
			return -Conversions.ToDouble(Operand);
		}

		/// <summary>
		///               Represents the Visual Basic Not operator.
		///           </summary>
		/// <returns>
		///               For Boolean operations, False if <paramref name="Operand" /> is True; otherwise, True. For bitwise operations, 1 if <paramref name="Operand" /> is 0; otherwise, 0.
		///           </returns>
		/// <param name="Operand">
		///               Required. Any Boolean or numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004D2 RID: 1234 RVA: 0x00024418 File Offset: 0x00023418
		public static object NotObject(object Operand)
		{
			IConvertible convertible = Operand as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Operand == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			switch (typeCode)
			{
			case TypeCode.Empty:
				return -1;
			case TypeCode.Object:
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Not, new object[]
				{
					Operand
				});
			case TypeCode.Boolean:
				return Operators.NotBoolean(convertible.ToBoolean(null));
			case TypeCode.SByte:
				return Operators.NotSByte(convertible.ToSByte(null), Operand.GetType());
			case TypeCode.Byte:
				return Operators.NotByte(convertible.ToByte(null), Operand.GetType());
			case TypeCode.Int16:
				return Operators.NotInt16(convertible.ToInt16(null), Operand.GetType());
			case TypeCode.UInt16:
				return Operators.NotUInt16(convertible.ToUInt16(null), Operand.GetType());
			case TypeCode.Int32:
				return Operators.NotInt32(convertible.ToInt32(null), Operand.GetType());
			case TypeCode.UInt32:
				return Operators.NotUInt32(convertible.ToUInt32(null), Operand.GetType());
			case TypeCode.Int64:
				return Operators.NotInt64(convertible.ToInt64(null), Operand.GetType());
			case TypeCode.UInt64:
				return Operators.NotUInt64(convertible.ToUInt64(null), Operand.GetType());
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return Operators.NotInt64(convertible.ToInt64(null));
			case TypeCode.String:
				return Operators.NotInt64(Conversions.ToLong(convertible.ToString(null)));
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Not, Operand);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00024584 File Offset: 0x00023584
		private static object NotBoolean(bool Operand)
		{
			return !Operand;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0002459C File Offset: 0x0002359C
		private static object NotSByte(sbyte Operand, Type OperandType)
		{
			sbyte b = ~Operand;
			if (OperandType.IsEnum)
			{
				return Enum.ToObject(OperandType, b);
			}
			return b;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x000245C4 File Offset: 0x000235C4
		private static object NotByte(byte Operand, Type OperandType)
		{
			byte b = ~Operand;
			if (OperandType.IsEnum)
			{
				return Enum.ToObject(OperandType, b);
			}
			return b;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000245EC File Offset: 0x000235EC
		private static object NotInt16(short Operand, Type OperandType)
		{
			short num = ~Operand;
			if (OperandType.IsEnum)
			{
				return Enum.ToObject(OperandType, num);
			}
			return num;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00024614 File Offset: 0x00023614
		private static object NotUInt16(ushort Operand, Type OperandType)
		{
			ushort num = ~Operand;
			if (OperandType.IsEnum)
			{
				return Enum.ToObject(OperandType, num);
			}
			return num;
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0002463C File Offset: 0x0002363C
		private static object NotInt32(int Operand, Type OperandType)
		{
			int num = ~Operand;
			if (OperandType.IsEnum)
			{
				return Enum.ToObject(OperandType, num);
			}
			return num;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00024664 File Offset: 0x00023664
		private static object NotUInt32(uint Operand, Type OperandType)
		{
			uint num = ~Operand;
			if (OperandType.IsEnum)
			{
				return Enum.ToObject(OperandType, num);
			}
			return num;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0002468C File Offset: 0x0002368C
		private static object NotInt64(long Operand)
		{
			return ~Operand;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x000246A0 File Offset: 0x000236A0
		private static object NotInt64(long Operand, Type OperandType)
		{
			long num = ~Operand;
			if (OperandType.IsEnum)
			{
				return Enum.ToObject(OperandType, num);
			}
			return num;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000246C8 File Offset: 0x000236C8
		private static object NotUInt64(ulong Operand, Type OperandType)
		{
			ulong num = ~Operand;
			if (OperandType.IsEnum)
			{
				return Enum.ToObject(OperandType, num);
			}
			return num;
		}

		/// <summary>
		///               Represents the Visual Basic And operator.
		///           </summary>
		/// <returns>
		///               For Boolean operations, True if both <paramref name="Left" /> and <paramref name="Right" /> evaluate to True; otherwise, False. For bitwise operations, 1 if both <paramref name="Left" /> and <paramref name="Right" /> evaluate to 1; otherwise, 0.
		///           </returns>
		/// <param name="Left">
		///               Required. Any Boolean or numeric expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any Boolean or numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004DD RID: 1245 RVA: 0x000246F0 File Offset: 0x000236F0
		public static object AndObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			switch (checked(typeCode * (TypeCode)19 + (int)typeCode2))
			{
			case TypeCode.Empty:
				return Operators.Boxed_ZeroInteger;
			case TypeCode.Boolean:
			case (TypeCode)57:
				return false;
			case TypeCode.SByte:
			case (TypeCode)95:
				return Operators.AndSByte(0, 0, Operators.GetEnumResult(Left, Right));
			case TypeCode.Byte:
			case (TypeCode)114:
				return Operators.AndByte(0, 0, Operators.GetEnumResult(Left, Right));
			case TypeCode.Int16:
			case (TypeCode)133:
				return Operators.AndInt16(0, 0, Operators.GetEnumResult(Left, Right));
			case TypeCode.UInt16:
			case (TypeCode)152:
				return Operators.AndUInt16(0, 0, Operators.GetEnumResult(Left, Right));
			case TypeCode.Int32:
			case (TypeCode)171:
				return Operators.AndInt32(0, 0, Operators.GetEnumResult(Left, Right));
			case TypeCode.UInt32:
			case (TypeCode)190:
				return Operators.AndUInt32(0U, 0U, Operators.GetEnumResult(Left, Right));
			case TypeCode.Int64:
			case (TypeCode)209:
				return Operators.AndInt64(0L, 0L, Operators.GetEnumResult(Left, Right));
			case TypeCode.UInt64:
			case (TypeCode)228:
				return Operators.AndUInt64(0UL, 0UL, Operators.GetEnumResult(Left, Right));
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return Operators.AndInt64(0L, convertible2.ToInt64(null), null);
			case TypeCode.String:
				return Operators.AndInt64(0L, Conversions.ToLong(convertible2.ToString(null)), null);
			case (TypeCode)60:
				return Operators.AndBoolean(convertible.ToBoolean(null), convertible2.ToBoolean(null));
			case (TypeCode)62:
				return Operators.AndSByte(Operators.ToVBBool(convertible), convertible2.ToSByte(null), null);
			case (TypeCode)63:
			case (TypeCode)64:
				return Operators.AndInt16((short)Operators.ToVBBool(convertible), convertible2.ToInt16(null), null);
			case (TypeCode)65:
			case (TypeCode)66:
				return Operators.AndInt32((int)Operators.ToVBBool(convertible), convertible2.ToInt32(null), null);
			case (TypeCode)67:
			case (TypeCode)68:
			case (TypeCode)69:
			case (TypeCode)70:
			case (TypeCode)71:
			case (TypeCode)72:
				return Operators.AndInt64((long)Operators.ToVBBool(convertible), convertible2.ToInt64(null), null);
			case (TypeCode)75:
				return Operators.AndBoolean(convertible.ToBoolean(null), Conversions.ToBoolean(convertible2.ToString(null)));
			case (TypeCode)98:
				return Operators.AndSByte(convertible.ToSByte(null), Operators.ToVBBool(convertible2), null);
			case (TypeCode)100:
				return Operators.AndSByte(convertible.ToSByte(null), convertible2.ToSByte(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)101:
			case (TypeCode)102:
			case (TypeCode)119:
			case (TypeCode)121:
			case (TypeCode)138:
			case (TypeCode)139:
				return Operators.AndInt16(convertible.ToInt16(null), convertible2.ToInt16(null), null);
			case (TypeCode)103:
			case (TypeCode)104:
			case (TypeCode)123:
			case (TypeCode)141:
			case (TypeCode)142:
			case (TypeCode)157:
			case (TypeCode)159:
			case (TypeCode)161:
			case (TypeCode)176:
			case (TypeCode)177:
			case (TypeCode)178:
			case (TypeCode)179:
				return Operators.AndInt32(convertible.ToInt32(null), convertible2.ToInt32(null), null);
			case (TypeCode)105:
			case (TypeCode)106:
			case (TypeCode)107:
			case (TypeCode)108:
			case (TypeCode)109:
			case (TypeCode)110:
			case (TypeCode)125:
			case (TypeCode)127:
			case (TypeCode)128:
			case (TypeCode)129:
			case (TypeCode)143:
			case (TypeCode)144:
			case (TypeCode)145:
			case (TypeCode)146:
			case (TypeCode)147:
			case (TypeCode)148:
			case (TypeCode)163:
			case (TypeCode)165:
			case (TypeCode)166:
			case (TypeCode)167:
			case (TypeCode)181:
			case (TypeCode)182:
			case (TypeCode)183:
			case (TypeCode)184:
			case (TypeCode)185:
			case (TypeCode)186:
			case (TypeCode)195:
			case (TypeCode)197:
			case (TypeCode)199:
			case (TypeCode)201:
			case (TypeCode)203:
			case (TypeCode)204:
			case (TypeCode)205:
			case (TypeCode)214:
			case (TypeCode)215:
			case (TypeCode)216:
			case (TypeCode)217:
			case (TypeCode)218:
			case (TypeCode)219:
			case (TypeCode)221:
			case (TypeCode)222:
			case (TypeCode)223:
			case (TypeCode)224:
			case (TypeCode)233:
			case (TypeCode)235:
			case (TypeCode)237:
			case (TypeCode)239:
			case (TypeCode)241:
			case (TypeCode)242:
			case (TypeCode)243:
			case (TypeCode)252:
			case (TypeCode)253:
			case (TypeCode)254:
			case (TypeCode)255:
			case (TypeCode)256:
			case (TypeCode)257:
			case (TypeCode)258:
			case (TypeCode)259:
			case (TypeCode)260:
			case (TypeCode)261:
			case (TypeCode)262:
			case (TypeCode)271:
			case (TypeCode)272:
			case (TypeCode)273:
			case (TypeCode)274:
			case (TypeCode)275:
			case (TypeCode)276:
			case (TypeCode)277:
			case (TypeCode)278:
			case (TypeCode)279:
			case (TypeCode)280:
			case (TypeCode)281:
			case (TypeCode)290:
			case (TypeCode)291:
			case (TypeCode)292:
			case (TypeCode)293:
			case (TypeCode)294:
			case (TypeCode)295:
			case (TypeCode)296:
			case (TypeCode)297:
			case (TypeCode)298:
			case (TypeCode)299:
			case (TypeCode)300:
				return Operators.AndInt64(convertible.ToInt64(null), convertible2.ToInt64(null), null);
			case (TypeCode)113:
			case (TypeCode)132:
			case (TypeCode)151:
			case (TypeCode)170:
			case (TypeCode)189:
			case (TypeCode)208:
			case (TypeCode)227:
			case (TypeCode)246:
			case (TypeCode)265:
			case (TypeCode)284:
			case (TypeCode)303:
				return Operators.AndInt64(convertible.ToInt64(null), Conversions.ToLong(convertible2.ToString(null)), null);
			case (TypeCode)117:
			case (TypeCode)136:
				return Operators.AndInt16(convertible.ToInt16(null), (short)Operators.ToVBBool(convertible2), null);
			case (TypeCode)120:
				return Operators.AndByte(convertible.ToByte(null), convertible2.ToByte(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)122:
			case (TypeCode)158:
				return Operators.AndUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null), null);
			case (TypeCode)124:
			case (TypeCode)162:
			case (TypeCode)196:
			case (TypeCode)198:
				return Operators.AndUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null), null);
			case (TypeCode)126:
			case (TypeCode)164:
			case (TypeCode)202:
			case (TypeCode)234:
			case (TypeCode)236:
			case (TypeCode)238:
				return Operators.AndUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null), null);
			case (TypeCode)140:
				return Operators.AndInt16(convertible.ToInt16(null), convertible2.ToInt16(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)155:
			case (TypeCode)174:
				return Operators.AndInt32(convertible.ToInt32(null), (int)Operators.ToVBBool(convertible2), null);
			case (TypeCode)160:
				return Operators.AndUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)180:
				return Operators.AndInt32(convertible.ToInt32(null), convertible2.ToInt32(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)193:
			case (TypeCode)212:
			case (TypeCode)231:
			case (TypeCode)250:
			case (TypeCode)269:
			case (TypeCode)288:
				return Operators.AndInt64(convertible.ToInt64(null), (long)Operators.ToVBBool(convertible2), null);
			case (TypeCode)200:
				return Operators.AndUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)220:
				return Operators.AndInt64(convertible.ToInt64(null), convertible2.ToInt64(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)240:
				return Operators.AndUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)247:
			case (TypeCode)266:
			case (TypeCode)285:
				return Operators.AndInt64(convertible.ToInt64(null), 0L, null);
			case (TypeCode)342:
				return Operators.AndInt64(Conversions.ToLong(convertible.ToString(null)), 0L, null);
			case (TypeCode)345:
				return Operators.AndBoolean(Conversions.ToBoolean(convertible.ToString(null)), convertible2.ToBoolean(null));
			case (TypeCode)347:
			case (TypeCode)348:
			case (TypeCode)349:
			case (TypeCode)350:
			case (TypeCode)351:
			case (TypeCode)352:
			case (TypeCode)353:
			case (TypeCode)354:
			case (TypeCode)355:
			case (TypeCode)356:
			case (TypeCode)357:
				return Operators.AndInt64(Conversions.ToLong(convertible.ToString(null)), convertible2.ToInt64(null), null);
			case (TypeCode)360:
				return Operators.AndInt64(Conversions.ToLong(convertible.ToString(null)), Conversions.ToLong(convertible2.ToString(null)), null);
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.And, new object[]
				{
					Left,
					Right
				});
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.And, Left, Right);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00025080 File Offset: 0x00024080
		private static object AndBoolean(bool Left, bool Right)
		{
			return Left && Right;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00025098 File Offset: 0x00024098
		private static object AndSByte(sbyte Left, sbyte Right, Type EnumType = null)
		{
			sbyte b = Left & Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, b);
			}
			return b;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000250BC File Offset: 0x000240BC
		private static object AndByte(byte Left, byte Right, Type EnumType = null)
		{
			byte b = Left & Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, b);
			}
			return b;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x000250E0 File Offset: 0x000240E0
		private static object AndInt16(short Left, short Right, Type EnumType = null)
		{
			short num = Left & Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00025104 File Offset: 0x00024104
		private static object AndUInt16(ushort Left, ushort Right, Type EnumType = null)
		{
			ushort num = Left & Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00025128 File Offset: 0x00024128
		private static object AndInt32(int Left, int Right, Type EnumType = null)
		{
			int num = Left & Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0002514C File Offset: 0x0002414C
		private static object AndUInt32(uint Left, uint Right, Type EnumType = null)
		{
			uint num = Left & Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00025170 File Offset: 0x00024170
		private static object AndInt64(long Left, long Right, Type EnumType = null)
		{
			long num = Left & Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00025194 File Offset: 0x00024194
		private static object AndUInt64(ulong Left, ulong Right, Type EnumType = null)
		{
			ulong num = Left & Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		/// <summary>
		///               Represents the Visual Basic Or operator.
		///           </summary>
		/// <returns>
		///               For Boolean operations, False if both <paramref name="Left" /> and <paramref name="Right" /> evaluate to False; otherwise, True. For bitwise operations, 0 if both <paramref name="Left" /> and <paramref name="Right" /> evaluate to 0; otherwise, 1.
		///           </returns>
		/// <param name="Left">
		///               Required. Any Boolean or numeric expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any Boolean or numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004E7 RID: 1255 RVA: 0x000251B8 File Offset: 0x000241B8
		public static object OrObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			switch (checked(typeCode * (TypeCode)19 + (int)typeCode2))
			{
			case TypeCode.Empty:
				return Operators.Boxed_ZeroInteger;
			case TypeCode.Boolean:
				return Operators.OrBoolean(false, convertible2.ToBoolean(null));
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
				return Right;
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return Operators.OrInt64(0L, convertible2.ToInt64(null), null);
			case TypeCode.String:
				return Operators.OrInt64(0L, Conversions.ToLong(convertible2.ToString(null)), null);
			case (TypeCode)57:
				return Operators.OrBoolean(convertible.ToBoolean(null), false);
			case (TypeCode)60:
				return Operators.OrBoolean(convertible.ToBoolean(null), convertible2.ToBoolean(null));
			case (TypeCode)62:
				return Operators.OrSByte(Operators.ToVBBool(convertible), convertible2.ToSByte(null), null);
			case (TypeCode)63:
			case (TypeCode)64:
				return Operators.OrInt16((short)Operators.ToVBBool(convertible), convertible2.ToInt16(null), null);
			case (TypeCode)65:
			case (TypeCode)66:
				return Operators.OrInt32((int)Operators.ToVBBool(convertible), convertible2.ToInt32(null), null);
			case (TypeCode)67:
			case (TypeCode)68:
			case (TypeCode)69:
			case (TypeCode)70:
			case (TypeCode)71:
			case (TypeCode)72:
				return Operators.OrInt64((long)Operators.ToVBBool(convertible), convertible2.ToInt64(null), null);
			case (TypeCode)75:
				return Operators.OrBoolean(convertible.ToBoolean(null), Conversions.ToBoolean(convertible2.ToString(null)));
			case (TypeCode)95:
			case (TypeCode)114:
			case (TypeCode)133:
			case (TypeCode)152:
			case (TypeCode)171:
			case (TypeCode)190:
			case (TypeCode)209:
			case (TypeCode)228:
				return Left;
			case (TypeCode)98:
				return Operators.OrSByte(convertible.ToSByte(null), Operators.ToVBBool(convertible2), null);
			case (TypeCode)100:
				return Operators.OrSByte(convertible.ToSByte(null), convertible2.ToSByte(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)101:
			case (TypeCode)102:
			case (TypeCode)119:
			case (TypeCode)121:
			case (TypeCode)138:
			case (TypeCode)139:
				return Operators.OrInt16(convertible.ToInt16(null), convertible2.ToInt16(null), null);
			case (TypeCode)103:
			case (TypeCode)104:
			case (TypeCode)123:
			case (TypeCode)141:
			case (TypeCode)142:
			case (TypeCode)157:
			case (TypeCode)159:
			case (TypeCode)161:
			case (TypeCode)176:
			case (TypeCode)177:
			case (TypeCode)178:
			case (TypeCode)179:
				return Operators.OrInt32(convertible.ToInt32(null), convertible2.ToInt32(null), null);
			case (TypeCode)105:
			case (TypeCode)106:
			case (TypeCode)107:
			case (TypeCode)108:
			case (TypeCode)109:
			case (TypeCode)110:
			case (TypeCode)125:
			case (TypeCode)127:
			case (TypeCode)128:
			case (TypeCode)129:
			case (TypeCode)143:
			case (TypeCode)144:
			case (TypeCode)145:
			case (TypeCode)146:
			case (TypeCode)147:
			case (TypeCode)148:
			case (TypeCode)163:
			case (TypeCode)165:
			case (TypeCode)166:
			case (TypeCode)167:
			case (TypeCode)181:
			case (TypeCode)182:
			case (TypeCode)183:
			case (TypeCode)184:
			case (TypeCode)185:
			case (TypeCode)186:
			case (TypeCode)195:
			case (TypeCode)197:
			case (TypeCode)199:
			case (TypeCode)201:
			case (TypeCode)203:
			case (TypeCode)204:
			case (TypeCode)205:
			case (TypeCode)214:
			case (TypeCode)215:
			case (TypeCode)216:
			case (TypeCode)217:
			case (TypeCode)218:
			case (TypeCode)219:
			case (TypeCode)221:
			case (TypeCode)222:
			case (TypeCode)223:
			case (TypeCode)224:
			case (TypeCode)233:
			case (TypeCode)235:
			case (TypeCode)237:
			case (TypeCode)239:
			case (TypeCode)241:
			case (TypeCode)242:
			case (TypeCode)243:
			case (TypeCode)252:
			case (TypeCode)253:
			case (TypeCode)254:
			case (TypeCode)255:
			case (TypeCode)256:
			case (TypeCode)257:
			case (TypeCode)258:
			case (TypeCode)259:
			case (TypeCode)260:
			case (TypeCode)261:
			case (TypeCode)262:
			case (TypeCode)271:
			case (TypeCode)272:
			case (TypeCode)273:
			case (TypeCode)274:
			case (TypeCode)275:
			case (TypeCode)276:
			case (TypeCode)277:
			case (TypeCode)278:
			case (TypeCode)279:
			case (TypeCode)280:
			case (TypeCode)281:
			case (TypeCode)290:
			case (TypeCode)291:
			case (TypeCode)292:
			case (TypeCode)293:
			case (TypeCode)294:
			case (TypeCode)295:
			case (TypeCode)296:
			case (TypeCode)297:
			case (TypeCode)298:
			case (TypeCode)299:
			case (TypeCode)300:
				return Operators.OrInt64(convertible.ToInt64(null), convertible2.ToInt64(null), null);
			case (TypeCode)113:
			case (TypeCode)132:
			case (TypeCode)151:
			case (TypeCode)170:
			case (TypeCode)189:
			case (TypeCode)208:
			case (TypeCode)227:
			case (TypeCode)246:
			case (TypeCode)265:
			case (TypeCode)284:
			case (TypeCode)303:
				return Operators.OrInt64(convertible.ToInt64(null), Conversions.ToLong(convertible2.ToString(null)), null);
			case (TypeCode)117:
			case (TypeCode)136:
				return Operators.OrInt16(convertible.ToInt16(null), (short)Operators.ToVBBool(convertible2), null);
			case (TypeCode)120:
				return Operators.OrByte(convertible.ToByte(null), convertible2.ToByte(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)122:
			case (TypeCode)158:
				return Operators.OrUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null), null);
			case (TypeCode)124:
			case (TypeCode)162:
			case (TypeCode)196:
			case (TypeCode)198:
				return Operators.OrUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null), null);
			case (TypeCode)126:
			case (TypeCode)164:
			case (TypeCode)202:
			case (TypeCode)234:
			case (TypeCode)236:
			case (TypeCode)238:
				return Operators.OrUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null), null);
			case (TypeCode)140:
				return Operators.OrInt16(convertible.ToInt16(null), convertible2.ToInt16(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)155:
			case (TypeCode)174:
				return Operators.OrInt32(convertible.ToInt32(null), (int)Operators.ToVBBool(convertible2), null);
			case (TypeCode)160:
				return Operators.OrUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)180:
				return Operators.OrInt32(convertible.ToInt32(null), convertible2.ToInt32(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)193:
			case (TypeCode)212:
			case (TypeCode)231:
			case (TypeCode)250:
			case (TypeCode)269:
			case (TypeCode)288:
				return Operators.OrInt64(convertible.ToInt64(null), (long)Operators.ToVBBool(convertible2), null);
			case (TypeCode)200:
				return Operators.OrUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)220:
				return Operators.OrInt64(convertible.ToInt64(null), convertible2.ToInt64(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)240:
				return Operators.OrUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)247:
			case (TypeCode)266:
			case (TypeCode)285:
				return Operators.OrInt64(convertible.ToInt64(null), 0L, null);
			case (TypeCode)342:
				return Operators.OrInt64(Conversions.ToLong(convertible.ToString(null)), 0L, null);
			case (TypeCode)345:
				return Operators.OrBoolean(Conversions.ToBoolean(convertible.ToString(null)), convertible2.ToBoolean(null));
			case (TypeCode)347:
			case (TypeCode)348:
			case (TypeCode)349:
			case (TypeCode)350:
			case (TypeCode)351:
			case (TypeCode)352:
			case (TypeCode)353:
			case (TypeCode)354:
			case (TypeCode)355:
			case (TypeCode)356:
			case (TypeCode)357:
				return Operators.OrInt64(Conversions.ToLong(convertible.ToString(null)), convertible2.ToInt64(null), null);
			case (TypeCode)360:
				return Operators.OrInt64(Conversions.ToLong(convertible.ToString(null)), Conversions.ToLong(convertible2.ToString(null)), null);
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Or, new object[]
				{
					Left,
					Right
				});
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Or, Left, Right);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00025AE4 File Offset: 0x00024AE4
		private static object OrBoolean(bool Left, bool Right)
		{
			return Left || Right;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00025AFC File Offset: 0x00024AFC
		private static object OrSByte(sbyte Left, sbyte Right, Type EnumType = null)
		{
			sbyte b = Left | Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, b);
			}
			return b;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00025B20 File Offset: 0x00024B20
		private static object OrByte(byte Left, byte Right, Type EnumType = null)
		{
			byte b = Left | Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, b);
			}
			return b;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00025B44 File Offset: 0x00024B44
		private static object OrInt16(short Left, short Right, Type EnumType = null)
		{
			short num = Left | Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00025B68 File Offset: 0x00024B68
		private static object OrUInt16(ushort Left, ushort Right, Type EnumType = null)
		{
			ushort num = Left | Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00025B8C File Offset: 0x00024B8C
		private static object OrInt32(int Left, int Right, Type EnumType = null)
		{
			int num = Left | Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00025BB0 File Offset: 0x00024BB0
		private static object OrUInt32(uint Left, uint Right, Type EnumType = null)
		{
			uint num = Left | Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00025BD4 File Offset: 0x00024BD4
		private static object OrInt64(long Left, long Right, Type EnumType = null)
		{
			long num = Left | Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00025BF8 File Offset: 0x00024BF8
		private static object OrUInt64(ulong Left, ulong Right, Type EnumType = null)
		{
			ulong num = Left | Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		/// <summary>
		///               Represents the Visual Basic Xor operator.
		///           </summary>
		/// <returns>
		///               A Boolean or numeric value. For a Boolean comparison, the return value is the logical exclusion (exclusive logical disjunction) of two Boolean values. For bitwise (numeric) operations, the return value is a numeric value that represents the bitwise exclusion (exclusive bitwise disjunction) of two numeric bit patterns. For more information, see Xor Operator (Visual Basic).
		///           </returns>
		/// <param name="Left">
		///               Required. Any Boolean or numeric expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any Boolean or numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004F1 RID: 1265 RVA: 0x00025C1C File Offset: 0x00024C1C
		public static object XorObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			switch (checked(typeCode * (TypeCode)19 + (int)typeCode2))
			{
			case TypeCode.Empty:
				return Operators.Boxed_ZeroInteger;
			case TypeCode.Boolean:
				return Operators.XorBoolean(false, convertible2.ToBoolean(null));
			case TypeCode.SByte:
				return Operators.XorSByte(0, convertible2.ToSByte(null), Operators.GetEnumResult(Left, Right));
			case TypeCode.Byte:
				return Operators.XorByte(0, convertible2.ToByte(null), Operators.GetEnumResult(Left, Right));
			case TypeCode.Int16:
				return Operators.XorInt16(0, convertible2.ToInt16(null), Operators.GetEnumResult(Left, Right));
			case TypeCode.UInt16:
				return Operators.XorUInt16(0, convertible2.ToUInt16(null), Operators.GetEnumResult(Left, Right));
			case TypeCode.Int32:
				return Operators.XorInt32(0, convertible2.ToInt32(null), Operators.GetEnumResult(Left, Right));
			case TypeCode.UInt32:
				return Operators.XorUInt32(0U, convertible2.ToUInt32(null), Operators.GetEnumResult(Left, Right));
			case TypeCode.Int64:
				return Operators.XorInt64(0L, convertible2.ToInt64(null), Operators.GetEnumResult(Left, Right));
			case TypeCode.UInt64:
				return Operators.XorUInt64(0UL, convertible2.ToUInt64(null), Operators.GetEnumResult(Left, Right));
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return Operators.XorInt64(0L, convertible2.ToInt64(null), null);
			case TypeCode.String:
				return Operators.XorInt64(0L, Conversions.ToLong(convertible2.ToString(null)), null);
			case (TypeCode)57:
				return Operators.XorBoolean(convertible.ToBoolean(null), false);
			case (TypeCode)60:
				return Operators.XorBoolean(convertible.ToBoolean(null), convertible2.ToBoolean(null));
			case (TypeCode)62:
				return Operators.XorSByte(Operators.ToVBBool(convertible), convertible2.ToSByte(null), null);
			case (TypeCode)63:
			case (TypeCode)64:
				return Operators.XorInt16((short)Operators.ToVBBool(convertible), convertible2.ToInt16(null), null);
			case (TypeCode)65:
			case (TypeCode)66:
				return Operators.XorInt32((int)Operators.ToVBBool(convertible), convertible2.ToInt32(null), null);
			case (TypeCode)67:
			case (TypeCode)68:
			case (TypeCode)69:
			case (TypeCode)70:
			case (TypeCode)71:
			case (TypeCode)72:
				return Operators.XorInt64((long)Operators.ToVBBool(convertible), convertible2.ToInt64(null), null);
			case (TypeCode)75:
				return Operators.XorBoolean(convertible.ToBoolean(null), Conversions.ToBoolean(convertible2.ToString(null)));
			case (TypeCode)95:
				return Operators.XorSByte(convertible.ToSByte(null), 0, Operators.GetEnumResult(Left, Right));
			case (TypeCode)98:
				return Operators.XorSByte(convertible.ToSByte(null), Operators.ToVBBool(convertible2), null);
			case (TypeCode)100:
				return Operators.XorSByte(convertible.ToSByte(null), convertible2.ToSByte(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)101:
			case (TypeCode)102:
			case (TypeCode)119:
			case (TypeCode)121:
			case (TypeCode)138:
			case (TypeCode)139:
				return Operators.XorInt16(convertible.ToInt16(null), convertible2.ToInt16(null), null);
			case (TypeCode)103:
			case (TypeCode)104:
			case (TypeCode)123:
			case (TypeCode)141:
			case (TypeCode)142:
			case (TypeCode)157:
			case (TypeCode)159:
			case (TypeCode)161:
			case (TypeCode)176:
			case (TypeCode)177:
			case (TypeCode)178:
			case (TypeCode)179:
				return Operators.XorInt32(convertible.ToInt32(null), convertible2.ToInt32(null), null);
			case (TypeCode)105:
			case (TypeCode)106:
			case (TypeCode)107:
			case (TypeCode)108:
			case (TypeCode)109:
			case (TypeCode)110:
			case (TypeCode)125:
			case (TypeCode)127:
			case (TypeCode)128:
			case (TypeCode)129:
			case (TypeCode)143:
			case (TypeCode)144:
			case (TypeCode)145:
			case (TypeCode)146:
			case (TypeCode)147:
			case (TypeCode)148:
			case (TypeCode)163:
			case (TypeCode)165:
			case (TypeCode)166:
			case (TypeCode)167:
			case (TypeCode)181:
			case (TypeCode)182:
			case (TypeCode)183:
			case (TypeCode)184:
			case (TypeCode)185:
			case (TypeCode)186:
			case (TypeCode)195:
			case (TypeCode)197:
			case (TypeCode)199:
			case (TypeCode)201:
			case (TypeCode)203:
			case (TypeCode)204:
			case (TypeCode)205:
			case (TypeCode)214:
			case (TypeCode)215:
			case (TypeCode)216:
			case (TypeCode)217:
			case (TypeCode)218:
			case (TypeCode)219:
			case (TypeCode)221:
			case (TypeCode)222:
			case (TypeCode)223:
			case (TypeCode)224:
			case (TypeCode)233:
			case (TypeCode)235:
			case (TypeCode)237:
			case (TypeCode)239:
			case (TypeCode)241:
			case (TypeCode)242:
			case (TypeCode)243:
			case (TypeCode)252:
			case (TypeCode)253:
			case (TypeCode)254:
			case (TypeCode)255:
			case (TypeCode)256:
			case (TypeCode)257:
			case (TypeCode)258:
			case (TypeCode)259:
			case (TypeCode)260:
			case (TypeCode)261:
			case (TypeCode)262:
			case (TypeCode)271:
			case (TypeCode)272:
			case (TypeCode)273:
			case (TypeCode)274:
			case (TypeCode)275:
			case (TypeCode)276:
			case (TypeCode)277:
			case (TypeCode)278:
			case (TypeCode)279:
			case (TypeCode)280:
			case (TypeCode)281:
			case (TypeCode)290:
			case (TypeCode)291:
			case (TypeCode)292:
			case (TypeCode)293:
			case (TypeCode)294:
			case (TypeCode)295:
			case (TypeCode)296:
			case (TypeCode)297:
			case (TypeCode)298:
			case (TypeCode)299:
			case (TypeCode)300:
				return Operators.XorInt64(convertible.ToInt64(null), convertible2.ToInt64(null), null);
			case (TypeCode)113:
			case (TypeCode)132:
			case (TypeCode)151:
			case (TypeCode)170:
			case (TypeCode)189:
			case (TypeCode)208:
			case (TypeCode)227:
			case (TypeCode)246:
			case (TypeCode)265:
			case (TypeCode)284:
			case (TypeCode)303:
				return Operators.XorInt64(convertible.ToInt64(null), Conversions.ToLong(convertible2.ToString(null)), null);
			case (TypeCode)114:
				return Operators.XorByte(convertible.ToByte(null), 0, Operators.GetEnumResult(Left, Right));
			case (TypeCode)117:
			case (TypeCode)136:
				return Operators.XorInt16(convertible.ToInt16(null), (short)Operators.ToVBBool(convertible2), null);
			case (TypeCode)120:
				return Operators.XorByte(convertible.ToByte(null), convertible2.ToByte(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)122:
			case (TypeCode)158:
				return Operators.XorUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null), null);
			case (TypeCode)124:
			case (TypeCode)162:
			case (TypeCode)196:
			case (TypeCode)198:
				return Operators.XorUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null), null);
			case (TypeCode)126:
			case (TypeCode)164:
			case (TypeCode)202:
			case (TypeCode)234:
			case (TypeCode)236:
			case (TypeCode)238:
				return Operators.XorUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null), null);
			case (TypeCode)133:
				return Operators.XorInt16(convertible.ToInt16(null), 0, Operators.GetEnumResult(Left, Right));
			case (TypeCode)140:
				return Operators.XorInt16(convertible.ToInt16(null), convertible2.ToInt16(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)152:
				return Operators.XorUInt16(convertible.ToUInt16(null), 0, Operators.GetEnumResult(Left, Right));
			case (TypeCode)155:
			case (TypeCode)174:
				return Operators.XorInt32(convertible.ToInt32(null), (int)Operators.ToVBBool(convertible2), null);
			case (TypeCode)160:
				return Operators.XorUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)171:
				return Operators.XorInt32(convertible.ToInt32(null), 0, Operators.GetEnumResult(Left, Right));
			case (TypeCode)180:
				return Operators.XorInt32(convertible.ToInt32(null), convertible2.ToInt32(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)190:
				return Operators.XorUInt32(convertible.ToUInt32(null), 0U, Operators.GetEnumResult(Left, Right));
			case (TypeCode)193:
			case (TypeCode)212:
			case (TypeCode)231:
			case (TypeCode)250:
			case (TypeCode)269:
			case (TypeCode)288:
				return Operators.XorInt64(convertible.ToInt64(null), (long)Operators.ToVBBool(convertible2), null);
			case (TypeCode)200:
				return Operators.XorUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)209:
				return Operators.XorInt64(convertible.ToInt64(null), 0L, Operators.GetEnumResult(Left, Right));
			case (TypeCode)220:
				return Operators.XorInt64(convertible.ToInt64(null), convertible2.ToInt64(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)228:
				return Operators.XorUInt64(convertible.ToUInt64(null), 0UL, Operators.GetEnumResult(Left, Right));
			case (TypeCode)240:
				return Operators.XorUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null), Operators.GetEnumResult(Left, Right));
			case (TypeCode)247:
			case (TypeCode)266:
			case (TypeCode)285:
				return Operators.XorInt64(convertible.ToInt64(null), 0L, null);
			case (TypeCode)342:
				return Operators.XorInt64(Conversions.ToLong(convertible.ToString(null)), 0L, null);
			case (TypeCode)345:
				return Operators.XorBoolean(Conversions.ToBoolean(convertible.ToString(null)), convertible2.ToBoolean(null));
			case (TypeCode)347:
			case (TypeCode)348:
			case (TypeCode)349:
			case (TypeCode)350:
			case (TypeCode)351:
			case (TypeCode)352:
			case (TypeCode)353:
			case (TypeCode)354:
			case (TypeCode)355:
			case (TypeCode)356:
			case (TypeCode)357:
				return Operators.XorInt64(Conversions.ToLong(convertible.ToString(null)), convertible2.ToInt64(null), null);
			case (TypeCode)360:
				return Operators.XorInt64(Conversions.ToLong(convertible.ToString(null)), Conversions.ToLong(convertible2.ToString(null)), null);
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Xor, new object[]
				{
					Left,
					Right
				});
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Xor, Left, Right);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00026694 File Offset: 0x00025694
		private static object XorBoolean(bool Left, bool Right)
		{
			return Left ^ Right;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000266AC File Offset: 0x000256AC
		private static object XorSByte(sbyte Left, sbyte Right, Type EnumType = null)
		{
			sbyte b = Left ^ Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, b);
			}
			return b;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000266D0 File Offset: 0x000256D0
		private static object XorByte(byte Left, byte Right, Type EnumType = null)
		{
			byte b = Left ^ Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, b);
			}
			return b;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000266F4 File Offset: 0x000256F4
		private static object XorInt16(short Left, short Right, Type EnumType = null)
		{
			short num = Left ^ Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00026718 File Offset: 0x00025718
		private static object XorUInt16(ushort Left, ushort Right, Type EnumType = null)
		{
			ushort num = Left ^ Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0002673C File Offset: 0x0002573C
		private static object XorInt32(int Left, int Right, Type EnumType = null)
		{
			int num = Left ^ Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00026760 File Offset: 0x00025760
		private static object XorUInt32(uint Left, uint Right, Type EnumType = null)
		{
			uint num = Left ^ Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00026784 File Offset: 0x00025784
		private static object XorInt64(long Left, long Right, Type EnumType = null)
		{
			long num = Left ^ Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000267A8 File Offset: 0x000257A8
		private static object XorUInt64(ulong Left, ulong Right, Type EnumType = null)
		{
			ulong num = Left ^ Right;
			if (EnumType != null)
			{
				return Enum.ToObject(EnumType, num);
			}
			return num;
		}

		/// <summary>
		///               Represents the Visual Basic addition (+) operator.
		///           </summary>
		/// <returns>
		///               The sum of <paramref name="Left" /> and <paramref name="Right" />.
		///           </returns>
		/// <param name="Left">
		///               Required. Any numeric expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060004FB RID: 1275 RVA: 0x000267CC File Offset: 0x000257CC
		public static object AddObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			if (typeCode == TypeCode.Object)
			{
				char[] array = Left as char[];
				if (array != null && (typeCode2 == TypeCode.String || typeCode2 == TypeCode.Empty || (typeCode2 == TypeCode.Object && Right is char[])))
				{
					Left = new string(array);
					convertible = (IConvertible)Left;
					typeCode = TypeCode.String;
				}
			}
			if (typeCode2 == TypeCode.Object)
			{
				char[] array2 = Right as char[];
				if (array2 != null && (typeCode == TypeCode.String || typeCode == TypeCode.Empty))
				{
					Right = new string(array2);
					convertible2 = (IConvertible)Right;
					typeCode2 = TypeCode.String;
				}
			}
			switch (checked(typeCode * (TypeCode)19 + (int)typeCode2))
			{
			case TypeCode.Empty:
				return Operators.Boxed_ZeroInteger;
			case TypeCode.Boolean:
				return Operators.AddInt16(0, (short)Operators.ToVBBool(convertible2));
			case TypeCode.Char:
				return Operators.AddString("\0", convertible2.ToString(null));
			case TypeCode.SByte:
				return convertible2.ToSByte(null);
			case TypeCode.Byte:
				return convertible2.ToByte(null);
			case TypeCode.Int16:
				return convertible2.ToInt16(null);
			case TypeCode.UInt16:
				return convertible2.ToUInt16(null);
			case TypeCode.Int32:
				return convertible2.ToInt32(null);
			case TypeCode.UInt32:
				return convertible2.ToUInt32(null);
			case TypeCode.Int64:
				return convertible2.ToInt64(null);
			case TypeCode.UInt64:
				return convertible2.ToUInt64(null);
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
			case TypeCode.String:
			case (TypeCode)56:
				return Right;
			case TypeCode.DateTime:
				return Operators.AddString(Conversions.ToString(DateTime.MinValue), Conversions.ToString(convertible2.ToDateTime(null)));
			case (TypeCode)57:
				return Operators.AddInt16((short)Operators.ToVBBool(convertible), 0);
			case (TypeCode)60:
				return Operators.AddInt16((short)Operators.ToVBBool(convertible), (short)Operators.ToVBBool(convertible2));
			case (TypeCode)62:
				return Operators.AddSByte(Operators.ToVBBool(convertible), convertible2.ToSByte(null));
			case (TypeCode)63:
			case (TypeCode)64:
				return Operators.AddInt16((short)Operators.ToVBBool(convertible), convertible2.ToInt16(null));
			case (TypeCode)65:
			case (TypeCode)66:
				return Operators.AddInt32((int)Operators.ToVBBool(convertible), convertible2.ToInt32(null));
			case (TypeCode)67:
			case (TypeCode)68:
				return Operators.AddInt64((long)Operators.ToVBBool(convertible), convertible2.ToInt64(null));
			case (TypeCode)69:
			case (TypeCode)72:
				return Operators.AddDecimal(Operators.ToVBBoolConv(convertible), (IConvertible)convertible2.ToDecimal(null));
			case (TypeCode)70:
				return Operators.AddSingle((float)Operators.ToVBBool(convertible), convertible2.ToSingle(null));
			case (TypeCode)71:
				return Operators.AddDouble((double)Operators.ToVBBool(convertible), convertible2.ToDouble(null));
			case (TypeCode)75:
				return Operators.AddDouble((double)Operators.ToVBBool(convertible), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)76:
				return Operators.AddString(convertible.ToString(null), "\0");
			case (TypeCode)80:
			case (TypeCode)94:
			case (TypeCode)346:
				return Operators.AddString(convertible.ToString(null), convertible2.ToString(null));
			case (TypeCode)95:
				return convertible.ToSByte(null);
			case (TypeCode)98:
				return Operators.AddSByte(convertible.ToSByte(null), Operators.ToVBBool(convertible2));
			case (TypeCode)100:
				return Operators.AddSByte(convertible.ToSByte(null), convertible2.ToSByte(null));
			case (TypeCode)101:
			case (TypeCode)102:
			case (TypeCode)119:
			case (TypeCode)121:
			case (TypeCode)138:
			case (TypeCode)139:
			case (TypeCode)140:
				return Operators.AddInt16(convertible.ToInt16(null), convertible2.ToInt16(null));
			case (TypeCode)103:
			case (TypeCode)104:
			case (TypeCode)123:
			case (TypeCode)141:
			case (TypeCode)142:
			case (TypeCode)157:
			case (TypeCode)159:
			case (TypeCode)161:
			case (TypeCode)176:
			case (TypeCode)177:
			case (TypeCode)178:
			case (TypeCode)179:
			case (TypeCode)180:
				return Operators.AddInt32(convertible.ToInt32(null), convertible2.ToInt32(null));
			case (TypeCode)105:
			case (TypeCode)106:
			case (TypeCode)125:
			case (TypeCode)143:
			case (TypeCode)144:
			case (TypeCode)163:
			case (TypeCode)181:
			case (TypeCode)182:
			case (TypeCode)195:
			case (TypeCode)197:
			case (TypeCode)199:
			case (TypeCode)201:
			case (TypeCode)214:
			case (TypeCode)215:
			case (TypeCode)216:
			case (TypeCode)217:
			case (TypeCode)218:
			case (TypeCode)219:
			case (TypeCode)220:
				return Operators.AddInt64(convertible.ToInt64(null), convertible2.ToInt64(null));
			case (TypeCode)107:
			case (TypeCode)110:
			case (TypeCode)129:
			case (TypeCode)145:
			case (TypeCode)148:
			case (TypeCode)167:
			case (TypeCode)183:
			case (TypeCode)186:
			case (TypeCode)205:
			case (TypeCode)221:
			case (TypeCode)224:
			case (TypeCode)233:
			case (TypeCode)235:
			case (TypeCode)237:
			case (TypeCode)239:
			case (TypeCode)243:
			case (TypeCode)290:
			case (TypeCode)291:
			case (TypeCode)292:
			case (TypeCode)293:
			case (TypeCode)294:
			case (TypeCode)295:
			case (TypeCode)296:
			case (TypeCode)297:
			case (TypeCode)300:
				return Operators.AddDecimal(convertible, convertible2);
			case (TypeCode)108:
			case (TypeCode)127:
			case (TypeCode)146:
			case (TypeCode)165:
			case (TypeCode)184:
			case (TypeCode)203:
			case (TypeCode)222:
			case (TypeCode)241:
			case (TypeCode)252:
			case (TypeCode)253:
			case (TypeCode)254:
			case (TypeCode)255:
			case (TypeCode)256:
			case (TypeCode)257:
			case (TypeCode)258:
			case (TypeCode)259:
			case (TypeCode)260:
			case (TypeCode)262:
			case (TypeCode)298:
				return Operators.AddSingle(convertible.ToSingle(null), convertible2.ToSingle(null));
			case (TypeCode)109:
			case (TypeCode)128:
			case (TypeCode)147:
			case (TypeCode)166:
			case (TypeCode)185:
			case (TypeCode)204:
			case (TypeCode)223:
			case (TypeCode)242:
			case (TypeCode)261:
			case (TypeCode)271:
			case (TypeCode)272:
			case (TypeCode)273:
			case (TypeCode)274:
			case (TypeCode)275:
			case (TypeCode)276:
			case (TypeCode)277:
			case (TypeCode)278:
			case (TypeCode)279:
			case (TypeCode)280:
			case (TypeCode)281:
			case (TypeCode)299:
				return Operators.AddDouble(convertible.ToDouble(null), convertible2.ToDouble(null));
			case (TypeCode)113:
			case (TypeCode)132:
			case (TypeCode)151:
			case (TypeCode)170:
			case (TypeCode)189:
			case (TypeCode)208:
			case (TypeCode)227:
			case (TypeCode)246:
			case (TypeCode)265:
			case (TypeCode)284:
			case (TypeCode)303:
				return Operators.AddDouble(convertible.ToDouble(null), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)114:
				return convertible.ToByte(null);
			case (TypeCode)117:
			case (TypeCode)136:
				return Operators.AddInt16(convertible.ToInt16(null), (short)Operators.ToVBBool(convertible2));
			case (TypeCode)120:
				return Operators.AddByte(convertible.ToByte(null), convertible2.ToByte(null));
			case (TypeCode)122:
			case (TypeCode)158:
			case (TypeCode)160:
				return Operators.AddUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null));
			case (TypeCode)124:
			case (TypeCode)162:
			case (TypeCode)196:
			case (TypeCode)198:
			case (TypeCode)200:
				return Operators.AddUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null));
			case (TypeCode)126:
			case (TypeCode)164:
			case (TypeCode)202:
			case (TypeCode)234:
			case (TypeCode)236:
			case (TypeCode)238:
			case (TypeCode)240:
				return Operators.AddUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null));
			case (TypeCode)133:
				return convertible.ToInt16(null);
			case (TypeCode)152:
				return convertible.ToUInt16(null);
			case (TypeCode)155:
			case (TypeCode)174:
				return Operators.AddInt32(convertible.ToInt32(null), (int)Operators.ToVBBool(convertible2));
			case (TypeCode)171:
				return convertible.ToInt32(null);
			case (TypeCode)190:
				return convertible.ToUInt32(null);
			case (TypeCode)193:
			case (TypeCode)212:
				return Operators.AddInt64(convertible.ToInt64(null), (long)Operators.ToVBBool(convertible2));
			case (TypeCode)209:
				return convertible.ToInt64(null);
			case (TypeCode)228:
				return convertible.ToUInt64(null);
			case (TypeCode)231:
			case (TypeCode)288:
				return Operators.AddDecimal(convertible, Operators.ToVBBoolConv(convertible2));
			case (TypeCode)247:
			case (TypeCode)266:
			case (TypeCode)285:
			case (TypeCode)342:
			case (TypeCode)344:
				return Left;
			case (TypeCode)250:
				return Operators.AddSingle(convertible.ToSingle(null), (float)Operators.ToVBBool(convertible2));
			case (TypeCode)269:
				return Operators.AddDouble(convertible.ToDouble(null), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)304:
				return Operators.AddString(Conversions.ToString(convertible.ToDateTime(null)), Conversions.ToString(DateTime.MinValue));
			case (TypeCode)320:
				return Operators.AddString(Conversions.ToString(convertible.ToDateTime(null)), Conversions.ToString(convertible2.ToDateTime(null)));
			case (TypeCode)322:
				return Operators.AddString(Conversions.ToString(convertible.ToDateTime(null)), convertible2.ToString(null));
			case (TypeCode)345:
				return Operators.AddDouble(Conversions.ToDouble(convertible.ToString(null)), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)347:
			case (TypeCode)348:
			case (TypeCode)349:
			case (TypeCode)350:
			case (TypeCode)351:
			case (TypeCode)352:
			case (TypeCode)353:
			case (TypeCode)354:
			case (TypeCode)355:
			case (TypeCode)356:
			case (TypeCode)357:
				return Operators.AddDouble(Conversions.ToDouble(convertible.ToString(null)), convertible2.ToDouble(null));
			case (TypeCode)358:
				return Operators.AddString(convertible.ToString(null), Conversions.ToString(convertible2.ToDateTime(null)));
			case (TypeCode)360:
				return Operators.AddString(convertible.ToString(null), convertible2.ToString(null));
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Plus, new object[]
				{
					Left,
					Right
				});
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Plus, Left, Right);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00027280 File Offset: 0x00026280
		private static object AddByte(byte Left, byte Right)
		{
			checked
			{
				short num = (short)(unchecked(Left + Right));
				if (num > 255)
				{
					return num;
				}
				return (byte)num;
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000272A8 File Offset: 0x000262A8
		private static object AddSByte(sbyte Left, sbyte Right)
		{
			checked
			{
				short num = (short)(unchecked(Left + Right));
				if (num > 127 || num < -128)
				{
					return num;
				}
				return (sbyte)num;
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000272D4 File Offset: 0x000262D4
		private static object AddInt16(short Left, short Right)
		{
			checked
			{
				int num = (int)(Left + Right);
				if (num > 32767 || num < -32768)
				{
					return num;
				}
				return (short)num;
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00027304 File Offset: 0x00026304
		private static object AddUInt16(ushort Left, ushort Right)
		{
			checked
			{
				int num = (int)(Left + Right);
				if (num > 65535)
				{
					return num;
				}
				return (ushort)num;
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0002732C File Offset: 0x0002632C
		private static object AddInt32(int Left, int Right)
		{
			checked
			{
				long num = unchecked((long)Left) + unchecked((long)Right);
				if (num > 2147483647L || num < -2147483648L)
				{
					return num;
				}
				return (int)num;
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00027360 File Offset: 0x00026360
		private static object AddUInt32(uint Left, uint Right)
		{
			long num = (long)(checked(unchecked((ulong)Left) + unchecked((ulong)Right)));
			if (num > (long)((ulong)-1))
			{
				return num;
			}
			return checked((uint)num);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00027388 File Offset: 0x00026388
		private static object AddInt64(long Left, long Right)
		{
			object result;
			try
			{
				result = checked(Left + Right);
			}
			catch (OverflowException ex)
			{
				result = decimal.Add(new decimal(Left), new decimal(Right));
			}
			return result;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000273CC File Offset: 0x000263CC
		private static object AddUInt64(ulong Left, ulong Right)
		{
			object result;
			try
			{
				result = checked(Left + Right);
			}
			catch (OverflowException ex)
			{
				result = decimal.Add(new decimal(Left), new decimal(Right));
			}
			return result;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00027410 File Offset: 0x00026410
		private static object AddDecimal(IConvertible Left, IConvertible Right)
		{
			decimal num = Left.ToDecimal(null);
			decimal num2 = Right.ToDecimal(null);
			object result;
			try
			{
				result = decimal.Add(num, num2);
			}
			catch (OverflowException ex)
			{
				result = Convert.ToDouble(num) + Convert.ToDouble(num2);
			}
			return result;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00027464 File Offset: 0x00026464
		private static object AddSingle(float Left, float Right)
		{
			double num = (double)Left + (double)Right;
			if (num <= 3.4028234663852886E+38 && num >= -3.4028234663852886E+38)
			{
				return (float)num;
			}
			if (double.IsInfinity(num) && (float.IsInfinity(Left) || float.IsInfinity(Right)))
			{
				return (float)num;
			}
			return num;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x000274C0 File Offset: 0x000264C0
		private static object AddDouble(double Left, double Right)
		{
			return Left + Right;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x000274D8 File Offset: 0x000264D8
		private static object AddString(string Left, string Right)
		{
			return Left + Right;
		}

		/// <summary>
		///               Represents the Visual Basic subtraction (–) operator.
		///           </summary>
		/// <returns>
		///               The difference between <paramref name="Left" /> and <paramref name="Right" />.
		///           </returns>
		/// <param name="Left">
		///               Required. Any numeric expression. 
		///           </param>
		/// <param name="Right">
		///               Required. Any numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000508 RID: 1288 RVA: 0x000274EC File Offset: 0x000264EC
		public static object SubtractObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			switch (checked(typeCode * (TypeCode)19 + (int)typeCode2))
			{
			case TypeCode.Empty:
				return Operators.Boxed_ZeroInteger;
			case TypeCode.Boolean:
				return Operators.SubtractInt16(0, (short)Operators.ToVBBool(convertible2));
			case TypeCode.SByte:
				return Operators.SubtractSByte(0, convertible2.ToSByte(null));
			case TypeCode.Byte:
				return Operators.SubtractByte(0, convertible2.ToByte(null));
			case TypeCode.Int16:
				return Operators.SubtractInt16(0, convertible2.ToInt16(null));
			case TypeCode.UInt16:
				return Operators.SubtractUInt16(0, convertible2.ToUInt16(null));
			case TypeCode.Int32:
				return Operators.SubtractInt32(0, convertible2.ToInt32(null));
			case TypeCode.UInt32:
				return Operators.SubtractUInt32(0U, convertible2.ToUInt32(null));
			case TypeCode.Int64:
				return Operators.SubtractInt64(0L, convertible2.ToInt64(null));
			case TypeCode.UInt64:
				return Operators.SubtractUInt64(0UL, convertible2.ToUInt64(null));
			case TypeCode.Single:
				return Operators.SubtractSingle(0f, convertible2.ToSingle(null));
			case TypeCode.Double:
				return Operators.SubtractDouble(0.0, convertible2.ToDouble(null));
			case TypeCode.Decimal:
				return Operators.SubtractDecimal((IConvertible)0m, convertible2);
			case TypeCode.String:
				return Operators.SubtractDouble(0.0, Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)57:
				return Operators.SubtractInt16((short)Operators.ToVBBool(convertible), 0);
			case (TypeCode)60:
				return Operators.SubtractInt16((short)Operators.ToVBBool(convertible), (short)Operators.ToVBBool(convertible2));
			case (TypeCode)62:
				return Operators.SubtractSByte(Operators.ToVBBool(convertible), convertible2.ToSByte(null));
			case (TypeCode)63:
			case (TypeCode)64:
				return Operators.SubtractInt16((short)Operators.ToVBBool(convertible), convertible2.ToInt16(null));
			case (TypeCode)65:
			case (TypeCode)66:
				return Operators.SubtractInt32((int)Operators.ToVBBool(convertible), convertible2.ToInt32(null));
			case (TypeCode)67:
			case (TypeCode)68:
				return Operators.SubtractInt64((long)Operators.ToVBBool(convertible), convertible2.ToInt64(null));
			case (TypeCode)69:
			case (TypeCode)72:
				return Operators.SubtractDecimal(Operators.ToVBBoolConv(convertible), (IConvertible)convertible2.ToDecimal(null));
			case (TypeCode)70:
				return Operators.SubtractSingle((float)Operators.ToVBBool(convertible), convertible2.ToSingle(null));
			case (TypeCode)71:
				return Operators.SubtractDouble((double)Operators.ToVBBool(convertible), convertible2.ToDouble(null));
			case (TypeCode)75:
				return Operators.SubtractDouble((double)Operators.ToVBBool(convertible), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)95:
				return convertible.ToSByte(null);
			case (TypeCode)98:
				return Operators.SubtractSByte(convertible.ToSByte(null), Operators.ToVBBool(convertible2));
			case (TypeCode)100:
				return Operators.SubtractSByte(convertible.ToSByte(null), convertible2.ToSByte(null));
			case (TypeCode)101:
			case (TypeCode)102:
			case (TypeCode)119:
			case (TypeCode)121:
			case (TypeCode)138:
			case (TypeCode)139:
			case (TypeCode)140:
				return Operators.SubtractInt16(convertible.ToInt16(null), convertible2.ToInt16(null));
			case (TypeCode)103:
			case (TypeCode)104:
			case (TypeCode)123:
			case (TypeCode)141:
			case (TypeCode)142:
			case (TypeCode)157:
			case (TypeCode)159:
			case (TypeCode)161:
			case (TypeCode)176:
			case (TypeCode)177:
			case (TypeCode)178:
			case (TypeCode)179:
			case (TypeCode)180:
				return Operators.SubtractInt32(convertible.ToInt32(null), convertible2.ToInt32(null));
			case (TypeCode)105:
			case (TypeCode)106:
			case (TypeCode)125:
			case (TypeCode)143:
			case (TypeCode)144:
			case (TypeCode)163:
			case (TypeCode)181:
			case (TypeCode)182:
			case (TypeCode)195:
			case (TypeCode)197:
			case (TypeCode)199:
			case (TypeCode)201:
			case (TypeCode)214:
			case (TypeCode)215:
			case (TypeCode)216:
			case (TypeCode)217:
			case (TypeCode)218:
			case (TypeCode)219:
			case (TypeCode)220:
				return Operators.SubtractInt64(convertible.ToInt64(null), convertible2.ToInt64(null));
			case (TypeCode)107:
			case (TypeCode)110:
			case (TypeCode)129:
			case (TypeCode)145:
			case (TypeCode)148:
			case (TypeCode)167:
			case (TypeCode)183:
			case (TypeCode)186:
			case (TypeCode)205:
			case (TypeCode)221:
			case (TypeCode)224:
			case (TypeCode)233:
			case (TypeCode)235:
			case (TypeCode)237:
			case (TypeCode)239:
			case (TypeCode)243:
			case (TypeCode)290:
			case (TypeCode)291:
			case (TypeCode)292:
			case (TypeCode)293:
			case (TypeCode)294:
			case (TypeCode)295:
			case (TypeCode)296:
			case (TypeCode)297:
			case (TypeCode)300:
				return Operators.SubtractDecimal(convertible, convertible2);
			case (TypeCode)108:
			case (TypeCode)127:
			case (TypeCode)146:
			case (TypeCode)165:
			case (TypeCode)184:
			case (TypeCode)203:
			case (TypeCode)222:
			case (TypeCode)241:
			case (TypeCode)252:
			case (TypeCode)253:
			case (TypeCode)254:
			case (TypeCode)255:
			case (TypeCode)256:
			case (TypeCode)257:
			case (TypeCode)258:
			case (TypeCode)259:
			case (TypeCode)260:
			case (TypeCode)262:
			case (TypeCode)298:
				return Operators.SubtractSingle(convertible.ToSingle(null), convertible2.ToSingle(null));
			case (TypeCode)109:
			case (TypeCode)128:
			case (TypeCode)147:
			case (TypeCode)166:
			case (TypeCode)185:
			case (TypeCode)204:
			case (TypeCode)223:
			case (TypeCode)242:
			case (TypeCode)261:
			case (TypeCode)271:
			case (TypeCode)272:
			case (TypeCode)273:
			case (TypeCode)274:
			case (TypeCode)275:
			case (TypeCode)276:
			case (TypeCode)277:
			case (TypeCode)278:
			case (TypeCode)279:
			case (TypeCode)280:
			case (TypeCode)281:
			case (TypeCode)299:
				return Operators.SubtractDouble(convertible.ToDouble(null), convertible2.ToDouble(null));
			case (TypeCode)113:
			case (TypeCode)132:
			case (TypeCode)151:
			case (TypeCode)170:
			case (TypeCode)189:
			case (TypeCode)208:
			case (TypeCode)227:
			case (TypeCode)246:
			case (TypeCode)265:
			case (TypeCode)284:
			case (TypeCode)303:
				return Operators.SubtractDouble(convertible.ToDouble(null), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)114:
				return convertible.ToByte(null);
			case (TypeCode)117:
			case (TypeCode)136:
				return Operators.SubtractInt16(convertible.ToInt16(null), (short)Operators.ToVBBool(convertible2));
			case (TypeCode)120:
				return Operators.SubtractByte(convertible.ToByte(null), convertible2.ToByte(null));
			case (TypeCode)122:
			case (TypeCode)158:
			case (TypeCode)160:
				return Operators.SubtractUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null));
			case (TypeCode)124:
			case (TypeCode)162:
			case (TypeCode)196:
			case (TypeCode)198:
			case (TypeCode)200:
				return Operators.SubtractUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null));
			case (TypeCode)126:
			case (TypeCode)164:
			case (TypeCode)202:
			case (TypeCode)234:
			case (TypeCode)236:
			case (TypeCode)238:
			case (TypeCode)240:
				return Operators.SubtractUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null));
			case (TypeCode)133:
				return convertible.ToInt16(null);
			case (TypeCode)152:
				return convertible.ToUInt16(null);
			case (TypeCode)155:
			case (TypeCode)174:
				return Operators.SubtractInt32(convertible.ToInt32(null), (int)Operators.ToVBBool(convertible2));
			case (TypeCode)171:
				return convertible.ToInt32(null);
			case (TypeCode)190:
				return convertible.ToUInt32(null);
			case (TypeCode)193:
			case (TypeCode)212:
				return Operators.SubtractInt64(convertible.ToInt64(null), (long)Operators.ToVBBool(convertible2));
			case (TypeCode)209:
				return convertible.ToInt64(null);
			case (TypeCode)228:
				return convertible.ToUInt64(null);
			case (TypeCode)231:
			case (TypeCode)288:
				return Operators.SubtractDecimal(convertible, Operators.ToVBBoolConv(convertible2));
			case (TypeCode)247:
			case (TypeCode)266:
			case (TypeCode)285:
				return Left;
			case (TypeCode)250:
				return Operators.SubtractSingle(convertible.ToSingle(null), (float)Operators.ToVBBool(convertible2));
			case (TypeCode)269:
				return Operators.SubtractDouble(convertible.ToDouble(null), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)342:
				return Conversions.ToDouble(convertible.ToString(null));
			case (TypeCode)345:
				return Operators.SubtractDouble(Conversions.ToDouble(convertible.ToString(null)), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)347:
			case (TypeCode)348:
			case (TypeCode)349:
			case (TypeCode)350:
			case (TypeCode)351:
			case (TypeCode)352:
			case (TypeCode)353:
			case (TypeCode)354:
			case (TypeCode)355:
			case (TypeCode)356:
			case (TypeCode)357:
				return Operators.SubtractDouble(Conversions.ToDouble(convertible.ToString(null)), convertible2.ToDouble(null));
			case (TypeCode)360:
				return Operators.SubtractDouble(Conversions.ToDouble(convertible.ToString(null)), Conversions.ToDouble(convertible2.ToString(null)));
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object || (typeCode == TypeCode.DateTime && typeCode2 == TypeCode.DateTime) || (typeCode == TypeCode.DateTime && typeCode2 == TypeCode.Empty) || (typeCode == TypeCode.Empty && typeCode2 == TypeCode.DateTime))
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Minus, new object[]
				{
					Left,
					Right
				});
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Minus, Left, Right);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00027F18 File Offset: 0x00026F18
		private static object SubtractByte(byte Left, byte Right)
		{
			checked
			{
				short num = (short)(unchecked(Left - Right));
				if (num < 0)
				{
					return num;
				}
				return (byte)num;
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00027F3C File Offset: 0x00026F3C
		private static object SubtractSByte(sbyte Left, sbyte Right)
		{
			checked
			{
				short num = (short)(unchecked(Left - Right));
				if (num < -128 || num > 127)
				{
					return num;
				}
				return (sbyte)num;
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00027F68 File Offset: 0x00026F68
		private static object SubtractInt16(short Left, short Right)
		{
			checked
			{
				int num = (int)(Left - Right);
				if (num < -32768 || num > 32767)
				{
					return num;
				}
				return (short)num;
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00027F98 File Offset: 0x00026F98
		private static object SubtractUInt16(ushort Left, ushort Right)
		{
			checked
			{
				int num = (int)(Left - Right);
				if (num < 0)
				{
					return num;
				}
				return (ushort)num;
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00027FBC File Offset: 0x00026FBC
		private static object SubtractInt32(int Left, int Right)
		{
			checked
			{
				long num = unchecked((long)Left) - unchecked((long)Right);
				if (num < -2147483648L || num > 2147483647L)
				{
					return num;
				}
				return (int)num;
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00027FF0 File Offset: 0x00026FF0
		private static object SubtractUInt32(uint Left, uint Right)
		{
			checked
			{
				long num = (long)(unchecked((ulong)Left) - unchecked((ulong)Right));
				if (num < 0L)
				{
					return num;
				}
				return (uint)num;
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00028018 File Offset: 0x00027018
		private static object SubtractInt64(long Left, long Right)
		{
			object result;
			try
			{
				result = checked(Left - Right);
			}
			catch (OverflowException ex)
			{
				result = decimal.Subtract(new decimal(Left), new decimal(Right));
			}
			return result;
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0002805C File Offset: 0x0002705C
		private static object SubtractUInt64(ulong Left, ulong Right)
		{
			object result;
			try
			{
				result = checked(Left - Right);
			}
			catch (OverflowException ex)
			{
				result = decimal.Subtract(new decimal(Left), new decimal(Right));
			}
			return result;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x000280A0 File Offset: 0x000270A0
		private static object SubtractDecimal(IConvertible Left, IConvertible Right)
		{
			decimal num = Left.ToDecimal(null);
			decimal num2 = Right.ToDecimal(null);
			object result;
			try
			{
				result = decimal.Subtract(num, num2);
			}
			catch (OverflowException ex)
			{
				result = Convert.ToDouble(num) - Convert.ToDouble(num2);
			}
			return result;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x000280F4 File Offset: 0x000270F4
		private static object SubtractSingle(float Left, float Right)
		{
			double num = (double)Left - (double)Right;
			if (num <= 3.4028234663852886E+38 && num >= -3.4028234663852886E+38)
			{
				return (float)num;
			}
			if (double.IsInfinity(num) && (float.IsInfinity(Left) || float.IsInfinity(Right)))
			{
				return (float)num;
			}
			return num;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00028150 File Offset: 0x00027150
		private static object SubtractDouble(double Left, double Right)
		{
			return Left - Right;
		}

		/// <summary>
		///               Represents the Visual Basic multiply (*) operator.
		///           </summary>
		/// <returns>
		///               The product of <paramref name="Left" /> and <paramref name="Right" />.
		///           </returns>
		/// <param name="Left">
		///               Required. Any numeric expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000514 RID: 1300 RVA: 0x00028168 File Offset: 0x00027168
		public static object MultiplyObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			switch (checked(typeCode * (TypeCode)19 + (int)typeCode2))
			{
			case TypeCode.Empty:
			case TypeCode.Int32:
			case (TypeCode)171:
				return Operators.Boxed_ZeroInteger;
			case TypeCode.Boolean:
			case TypeCode.Int16:
			case (TypeCode)57:
			case (TypeCode)133:
				return Operators.Boxed_ZeroShort;
			case TypeCode.SByte:
			case (TypeCode)95:
				return Operators.Boxed_ZeroSByte;
			case TypeCode.Byte:
			case (TypeCode)114:
				return Operators.Boxed_ZeroByte;
			case TypeCode.UInt16:
			case (TypeCode)152:
				return Operators.Boxed_ZeroUShort;
			case TypeCode.UInt32:
			case (TypeCode)190:
				return Operators.Boxed_ZeroUInteger;
			case TypeCode.Int64:
			case (TypeCode)209:
				return Operators.Boxed_ZeroLong;
			case TypeCode.UInt64:
			case (TypeCode)228:
				return Operators.Boxed_ZeroULong;
			case TypeCode.Single:
			case (TypeCode)247:
				return Operators.Boxed_ZeroSinge;
			case TypeCode.Double:
			case (TypeCode)266:
				return Operators.Boxed_ZeroDouble;
			case TypeCode.Decimal:
			case (TypeCode)285:
				return Operators.Boxed_ZeroDecimal;
			case TypeCode.String:
				return Operators.MultiplyDouble(0.0, Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)60:
				return Operators.MultiplyInt16((short)Operators.ToVBBool(convertible), (short)Operators.ToVBBool(convertible2));
			case (TypeCode)62:
				return Operators.MultiplySByte(Operators.ToVBBool(convertible), convertible2.ToSByte(null));
			case (TypeCode)63:
			case (TypeCode)64:
				return Operators.MultiplyInt16((short)Operators.ToVBBool(convertible), convertible2.ToInt16(null));
			case (TypeCode)65:
			case (TypeCode)66:
				return Operators.MultiplyInt32((int)Operators.ToVBBool(convertible), convertible2.ToInt32(null));
			case (TypeCode)67:
			case (TypeCode)68:
				return Operators.MultiplyInt64((long)Operators.ToVBBool(convertible), convertible2.ToInt64(null));
			case (TypeCode)69:
			case (TypeCode)72:
				return Operators.MultiplyDecimal(Operators.ToVBBoolConv(convertible), (IConvertible)convertible2.ToDecimal(null));
			case (TypeCode)70:
				return Operators.MultiplySingle((float)Operators.ToVBBool(convertible), convertible2.ToSingle(null));
			case (TypeCode)71:
				return Operators.MultiplyDouble((double)Operators.ToVBBool(convertible), convertible2.ToDouble(null));
			case (TypeCode)75:
				return Operators.MultiplyDouble((double)Operators.ToVBBool(convertible), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)98:
				return Operators.MultiplySByte(convertible.ToSByte(null), Operators.ToVBBool(convertible2));
			case (TypeCode)100:
				return Operators.MultiplySByte(convertible.ToSByte(null), convertible2.ToSByte(null));
			case (TypeCode)101:
			case (TypeCode)102:
			case (TypeCode)119:
			case (TypeCode)121:
			case (TypeCode)138:
			case (TypeCode)139:
			case (TypeCode)140:
				return Operators.MultiplyInt16(convertible.ToInt16(null), convertible2.ToInt16(null));
			case (TypeCode)103:
			case (TypeCode)104:
			case (TypeCode)123:
			case (TypeCode)141:
			case (TypeCode)142:
			case (TypeCode)157:
			case (TypeCode)159:
			case (TypeCode)161:
			case (TypeCode)176:
			case (TypeCode)177:
			case (TypeCode)178:
			case (TypeCode)179:
			case (TypeCode)180:
				return Operators.MultiplyInt32(convertible.ToInt32(null), convertible2.ToInt32(null));
			case (TypeCode)105:
			case (TypeCode)106:
			case (TypeCode)125:
			case (TypeCode)143:
			case (TypeCode)144:
			case (TypeCode)163:
			case (TypeCode)181:
			case (TypeCode)182:
			case (TypeCode)195:
			case (TypeCode)197:
			case (TypeCode)199:
			case (TypeCode)201:
			case (TypeCode)214:
			case (TypeCode)215:
			case (TypeCode)216:
			case (TypeCode)217:
			case (TypeCode)218:
			case (TypeCode)219:
			case (TypeCode)220:
				return Operators.MultiplyInt64(convertible.ToInt64(null), convertible2.ToInt64(null));
			case (TypeCode)107:
			case (TypeCode)110:
			case (TypeCode)129:
			case (TypeCode)145:
			case (TypeCode)148:
			case (TypeCode)167:
			case (TypeCode)183:
			case (TypeCode)186:
			case (TypeCode)205:
			case (TypeCode)221:
			case (TypeCode)224:
			case (TypeCode)233:
			case (TypeCode)235:
			case (TypeCode)237:
			case (TypeCode)239:
			case (TypeCode)243:
			case (TypeCode)290:
			case (TypeCode)291:
			case (TypeCode)292:
			case (TypeCode)293:
			case (TypeCode)294:
			case (TypeCode)295:
			case (TypeCode)296:
			case (TypeCode)297:
			case (TypeCode)300:
				return Operators.MultiplyDecimal(convertible, convertible2);
			case (TypeCode)108:
			case (TypeCode)127:
			case (TypeCode)146:
			case (TypeCode)165:
			case (TypeCode)184:
			case (TypeCode)203:
			case (TypeCode)222:
			case (TypeCode)241:
			case (TypeCode)252:
			case (TypeCode)253:
			case (TypeCode)254:
			case (TypeCode)255:
			case (TypeCode)256:
			case (TypeCode)257:
			case (TypeCode)258:
			case (TypeCode)259:
			case (TypeCode)260:
			case (TypeCode)262:
			case (TypeCode)298:
				return Operators.MultiplySingle(convertible.ToSingle(null), convertible2.ToSingle(null));
			case (TypeCode)109:
			case (TypeCode)128:
			case (TypeCode)147:
			case (TypeCode)166:
			case (TypeCode)185:
			case (TypeCode)204:
			case (TypeCode)223:
			case (TypeCode)242:
			case (TypeCode)261:
			case (TypeCode)271:
			case (TypeCode)272:
			case (TypeCode)273:
			case (TypeCode)274:
			case (TypeCode)275:
			case (TypeCode)276:
			case (TypeCode)277:
			case (TypeCode)278:
			case (TypeCode)279:
			case (TypeCode)280:
			case (TypeCode)281:
			case (TypeCode)299:
				return Operators.MultiplyDouble(convertible.ToDouble(null), convertible2.ToDouble(null));
			case (TypeCode)113:
			case (TypeCode)132:
			case (TypeCode)151:
			case (TypeCode)170:
			case (TypeCode)189:
			case (TypeCode)208:
			case (TypeCode)227:
			case (TypeCode)246:
			case (TypeCode)265:
			case (TypeCode)284:
			case (TypeCode)303:
				return Operators.MultiplyDouble(convertible.ToDouble(null), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)117:
			case (TypeCode)136:
				return Operators.MultiplyInt16(convertible.ToInt16(null), (short)Operators.ToVBBool(convertible2));
			case (TypeCode)120:
				return Operators.MultiplyByte(convertible.ToByte(null), convertible2.ToByte(null));
			case (TypeCode)122:
			case (TypeCode)158:
			case (TypeCode)160:
				return Operators.MultiplyUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null));
			case (TypeCode)124:
			case (TypeCode)162:
			case (TypeCode)196:
			case (TypeCode)198:
			case (TypeCode)200:
				return Operators.MultiplyUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null));
			case (TypeCode)126:
			case (TypeCode)164:
			case (TypeCode)202:
			case (TypeCode)234:
			case (TypeCode)236:
			case (TypeCode)238:
			case (TypeCode)240:
				return Operators.MultiplyUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null));
			case (TypeCode)155:
			case (TypeCode)174:
				return Operators.MultiplyInt32(convertible.ToInt32(null), (int)Operators.ToVBBool(convertible2));
			case (TypeCode)193:
			case (TypeCode)212:
				return Operators.MultiplyInt64(convertible.ToInt64(null), (long)Operators.ToVBBool(convertible2));
			case (TypeCode)231:
			case (TypeCode)288:
				return Operators.MultiplyDecimal(convertible, Operators.ToVBBoolConv(convertible2));
			case (TypeCode)250:
				return Operators.MultiplySingle(convertible.ToSingle(null), (float)Operators.ToVBBool(convertible2));
			case (TypeCode)269:
				return Operators.MultiplyDouble(convertible.ToDouble(null), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)342:
				return Operators.MultiplyDouble(Conversions.ToDouble(convertible.ToString(null)), 0.0);
			case (TypeCode)345:
				return Operators.MultiplyDouble(Conversions.ToDouble(convertible.ToString(null)), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)347:
			case (TypeCode)348:
			case (TypeCode)349:
			case (TypeCode)350:
			case (TypeCode)351:
			case (TypeCode)352:
			case (TypeCode)353:
			case (TypeCode)354:
			case (TypeCode)355:
			case (TypeCode)356:
			case (TypeCode)357:
				return Operators.MultiplyDouble(Conversions.ToDouble(convertible.ToString(null)), convertible2.ToDouble(null));
			case (TypeCode)360:
				return Operators.MultiplyDouble(Conversions.ToDouble(convertible.ToString(null)), Conversions.ToDouble(convertible2.ToString(null)));
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Multiply, new object[]
				{
					Left,
					Right
				});
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Multiply, Left, Right);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00028A84 File Offset: 0x00027A84
		private static object MultiplyByte(byte Left, byte Right)
		{
			checked
			{
				int num = (int)(Left * Right);
				if (num <= 255)
				{
					return (byte)num;
				}
				if (num > 32767)
				{
					return num;
				}
				return (short)num;
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00028ABC File Offset: 0x00027ABC
		private static object MultiplySByte(sbyte Left, sbyte Right)
		{
			checked
			{
				short num = (short)(unchecked(Left * Right));
				if (num > 127 || num < -128)
				{
					return num;
				}
				return (sbyte)num;
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00028AE8 File Offset: 0x00027AE8
		private static object MultiplyInt16(short Left, short Right)
		{
			checked
			{
				int num = (int)(Left * Right);
				if (num > 32767 || num < -32768)
				{
					return num;
				}
				return (short)num;
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00028B18 File Offset: 0x00027B18
		private static object MultiplyUInt16(ushort Left, ushort Right)
		{
			checked
			{
				long num = (long)(unchecked((ulong)Left) * unchecked((ulong)Right));
				if (num <= 65535L)
				{
					return (ushort)num;
				}
				if (num > 2147483647L)
				{
					return num;
				}
				return (int)num;
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00028B54 File Offset: 0x00027B54
		private static object MultiplyInt32(int Left, int Right)
		{
			checked
			{
				long num = unchecked((long)Left) * unchecked((long)Right);
				if (num > 2147483647L || num < -2147483648L)
				{
					return num;
				}
				return (int)num;
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00028B88 File Offset: 0x00027B88
		private static object MultiplyUInt32(uint Left, uint Right)
		{
			checked
			{
				ulong num = unchecked((ulong)Left) * unchecked((ulong)Right);
				if (num <= unchecked((ulong)-1))
				{
					return (uint)num;
				}
				if (decimal.Compare(new decimal(num), 9223372036854775807m) > 0)
				{
					return new decimal(num);
				}
				return (long)num;
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00028BE8 File Offset: 0x00027BE8
		private static object MultiplyInt64(long Left, long Right)
		{
			try
			{
				return checked(Left * Right);
			}
			catch (OverflowException ex)
			{
			}
			object result;
			try
			{
				result = decimal.Multiply(new decimal(Left), new decimal(Right));
			}
			catch (OverflowException ex2)
			{
				result = (double)Left * (double)Right;
			}
			return result;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00028C48 File Offset: 0x00027C48
		private static object MultiplyUInt64(ulong Left, ulong Right)
		{
			try
			{
				return checked(Left * Right);
			}
			catch (OverflowException ex)
			{
			}
			object result;
			try
			{
				result = decimal.Multiply(new decimal(Left), new decimal(Right));
			}
			catch (OverflowException ex2)
			{
				result = Left * Right;
			}
			return result;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00028CAC File Offset: 0x00027CAC
		private static object MultiplyDecimal(IConvertible Left, IConvertible Right)
		{
			decimal num = Left.ToDecimal(null);
			decimal num2 = Right.ToDecimal(null);
			object result;
			try
			{
				result = decimal.Multiply(num, num2);
			}
			catch (OverflowException ex)
			{
				result = Convert.ToDouble(num) * Convert.ToDouble(num2);
			}
			return result;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00028D00 File Offset: 0x00027D00
		private static object MultiplySingle(float Left, float Right)
		{
			double num = (double)Left * (double)Right;
			if (num <= 3.4028234663852886E+38 && num >= -3.4028234663852886E+38)
			{
				return (float)num;
			}
			if (double.IsInfinity(num) && (float.IsInfinity(Left) || float.IsInfinity(Right)))
			{
				return (float)num;
			}
			return num;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00028D5C File Offset: 0x00027D5C
		private static object MultiplyDouble(double Left, double Right)
		{
			return Left * Right;
		}

		/// <summary>
		///               Represents the Visual Basic division (/) operator.
		///           </summary>
		/// <returns>
		///               The full quotient of <paramref name="Left" /> divided by <paramref name="Right" />, including any remainder.
		///           </returns>
		/// <param name="Left">
		///               Required. Any numeric expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000520 RID: 1312 RVA: 0x00028D74 File Offset: 0x00027D74
		public static object DivideObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			switch (checked(typeCode * (TypeCode)19 + (int)typeCode2))
			{
			case TypeCode.Empty:
				return Operators.DivideDouble(0.0, 0.0);
			case TypeCode.Boolean:
				return Operators.DivideDouble(0.0, (double)Operators.ToVBBool(convertible2));
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
			case TypeCode.Double:
				return Operators.DivideDouble(0.0, convertible2.ToDouble(null));
			case TypeCode.Single:
				return Operators.DivideSingle(0f, convertible2.ToSingle(null));
			case TypeCode.Decimal:
				return Operators.DivideDecimal((IConvertible)0m, convertible2);
			case TypeCode.String:
				return Operators.DivideDouble(0.0, Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)57:
				return Operators.DivideDouble((double)Operators.ToVBBool(convertible), 0.0);
			case (TypeCode)60:
				return Operators.DivideDouble((double)Operators.ToVBBool(convertible), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)62:
			case (TypeCode)63:
			case (TypeCode)64:
			case (TypeCode)65:
			case (TypeCode)66:
			case (TypeCode)67:
			case (TypeCode)68:
			case (TypeCode)69:
			case (TypeCode)71:
				return Operators.DivideDouble((double)Operators.ToVBBool(convertible), convertible2.ToDouble(null));
			case (TypeCode)70:
				return Operators.DivideSingle((float)Operators.ToVBBool(convertible), convertible2.ToSingle(null));
			case (TypeCode)72:
				return Operators.DivideDecimal(Operators.ToVBBoolConv(convertible), convertible2);
			case (TypeCode)75:
				return Operators.DivideDouble((double)Operators.ToVBBool(convertible), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)95:
			case (TypeCode)114:
			case (TypeCode)133:
			case (TypeCode)152:
			case (TypeCode)171:
			case (TypeCode)190:
			case (TypeCode)209:
			case (TypeCode)228:
			case (TypeCode)266:
				return Operators.DivideDouble(convertible.ToDouble(null), 0.0);
			case (TypeCode)98:
			case (TypeCode)117:
			case (TypeCode)136:
			case (TypeCode)155:
			case (TypeCode)174:
			case (TypeCode)193:
			case (TypeCode)212:
			case (TypeCode)231:
			case (TypeCode)269:
				return Operators.DivideDouble(convertible.ToDouble(null), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)100:
			case (TypeCode)101:
			case (TypeCode)102:
			case (TypeCode)103:
			case (TypeCode)104:
			case (TypeCode)105:
			case (TypeCode)106:
			case (TypeCode)107:
			case (TypeCode)109:
			case (TypeCode)119:
			case (TypeCode)120:
			case (TypeCode)121:
			case (TypeCode)122:
			case (TypeCode)123:
			case (TypeCode)124:
			case (TypeCode)125:
			case (TypeCode)126:
			case (TypeCode)128:
			case (TypeCode)138:
			case (TypeCode)139:
			case (TypeCode)140:
			case (TypeCode)141:
			case (TypeCode)142:
			case (TypeCode)143:
			case (TypeCode)144:
			case (TypeCode)145:
			case (TypeCode)147:
			case (TypeCode)157:
			case (TypeCode)158:
			case (TypeCode)159:
			case (TypeCode)160:
			case (TypeCode)161:
			case (TypeCode)162:
			case (TypeCode)163:
			case (TypeCode)164:
			case (TypeCode)166:
			case (TypeCode)176:
			case (TypeCode)177:
			case (TypeCode)178:
			case (TypeCode)179:
			case (TypeCode)180:
			case (TypeCode)181:
			case (TypeCode)182:
			case (TypeCode)183:
			case (TypeCode)185:
			case (TypeCode)195:
			case (TypeCode)196:
			case (TypeCode)197:
			case (TypeCode)198:
			case (TypeCode)199:
			case (TypeCode)200:
			case (TypeCode)201:
			case (TypeCode)202:
			case (TypeCode)204:
			case (TypeCode)214:
			case (TypeCode)215:
			case (TypeCode)216:
			case (TypeCode)217:
			case (TypeCode)218:
			case (TypeCode)219:
			case (TypeCode)220:
			case (TypeCode)221:
			case (TypeCode)223:
			case (TypeCode)233:
			case (TypeCode)234:
			case (TypeCode)235:
			case (TypeCode)236:
			case (TypeCode)237:
			case (TypeCode)238:
			case (TypeCode)239:
			case (TypeCode)240:
			case (TypeCode)242:
			case (TypeCode)261:
			case (TypeCode)271:
			case (TypeCode)272:
			case (TypeCode)273:
			case (TypeCode)274:
			case (TypeCode)275:
			case (TypeCode)276:
			case (TypeCode)277:
			case (TypeCode)278:
			case (TypeCode)279:
			case (TypeCode)280:
			case (TypeCode)281:
			case (TypeCode)299:
				return Operators.DivideDouble(convertible.ToDouble(null), convertible2.ToDouble(null));
			case (TypeCode)108:
			case (TypeCode)127:
			case (TypeCode)146:
			case (TypeCode)165:
			case (TypeCode)184:
			case (TypeCode)203:
			case (TypeCode)222:
			case (TypeCode)241:
			case (TypeCode)252:
			case (TypeCode)253:
			case (TypeCode)254:
			case (TypeCode)255:
			case (TypeCode)256:
			case (TypeCode)257:
			case (TypeCode)258:
			case (TypeCode)259:
			case (TypeCode)260:
			case (TypeCode)262:
			case (TypeCode)298:
				return Operators.DivideSingle(convertible.ToSingle(null), convertible2.ToSingle(null));
			case (TypeCode)110:
			case (TypeCode)129:
			case (TypeCode)148:
			case (TypeCode)167:
			case (TypeCode)186:
			case (TypeCode)205:
			case (TypeCode)224:
			case (TypeCode)243:
			case (TypeCode)290:
			case (TypeCode)291:
			case (TypeCode)292:
			case (TypeCode)293:
			case (TypeCode)294:
			case (TypeCode)295:
			case (TypeCode)296:
			case (TypeCode)297:
			case (TypeCode)300:
				return Operators.DivideDecimal(convertible, convertible2);
			case (TypeCode)113:
			case (TypeCode)132:
			case (TypeCode)151:
			case (TypeCode)170:
			case (TypeCode)189:
			case (TypeCode)208:
			case (TypeCode)227:
			case (TypeCode)246:
			case (TypeCode)265:
			case (TypeCode)284:
			case (TypeCode)303:
				return Operators.DivideDouble(convertible.ToDouble(null), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)247:
				return Operators.DivideSingle(convertible.ToSingle(null), 0f);
			case (TypeCode)250:
				return Operators.DivideSingle(convertible.ToSingle(null), (float)Operators.ToVBBool(convertible2));
			case (TypeCode)285:
				return Operators.DivideDecimal(convertible, (IConvertible)0m);
			case (TypeCode)288:
				return Operators.DivideDecimal(convertible, Operators.ToVBBoolConv(convertible2));
			case (TypeCode)342:
				return Operators.DivideDouble(Conversions.ToDouble(convertible.ToString(null)), 0.0);
			case (TypeCode)345:
				return Operators.DivideDouble(Conversions.ToDouble(convertible.ToString(null)), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)347:
			case (TypeCode)348:
			case (TypeCode)349:
			case (TypeCode)350:
			case (TypeCode)351:
			case (TypeCode)352:
			case (TypeCode)353:
			case (TypeCode)354:
			case (TypeCode)355:
			case (TypeCode)356:
			case (TypeCode)357:
				return Operators.DivideDouble(Conversions.ToDouble(convertible.ToString(null)), convertible2.ToDouble(null));
			case (TypeCode)360:
				return Operators.DivideDouble(Conversions.ToDouble(convertible.ToString(null)), Conversions.ToDouble(convertible2.ToString(null)));
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Divide, new object[]
				{
					Left,
					Right
				});
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Divide, Left, Right);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x000295C8 File Offset: 0x000285C8
		private static object DivideDecimal(IConvertible Left, IConvertible Right)
		{
			decimal num = Left.ToDecimal(null);
			decimal num2 = Right.ToDecimal(null);
			object result;
			try
			{
				result = decimal.Divide(num, num2);
			}
			catch (OverflowException ex)
			{
				result = Convert.ToSingle(num) / Convert.ToSingle(num2);
			}
			return result;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0002961C File Offset: 0x0002861C
		private static object DivideSingle(float Left, float Right)
		{
			float num = Left / Right;
			if (!float.IsInfinity(num))
			{
				return num;
			}
			if (float.IsInfinity(Left) || float.IsInfinity(Right))
			{
				return num;
			}
			return (double)Left / (double)Right;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00029660 File Offset: 0x00028660
		private static object DivideDouble(double Left, double Right)
		{
			return Left / Right;
		}

		/// <summary>
		///               Represents the Visual Basic exponent (^) operator.
		///           </summary>
		/// <returns>
		///               The result of <paramref name="Left" /> raised to the power of <paramref name="Right" />.
		///           </returns>
		/// <param name="Left">
		///               Required. Any numeric expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000524 RID: 1316 RVA: 0x00029678 File Offset: 0x00028678
		public static object ExponentObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			double x;
			switch (typeCode)
			{
			case TypeCode.Empty:
				x = 0.0;
				goto IL_CC;
			case TypeCode.Boolean:
				x = (double)Operators.ToVBBool(convertible);
				goto IL_CC;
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
				x = convertible.ToDouble(null);
				goto IL_CC;
			case TypeCode.String:
				x = Conversions.ToDouble(convertible.ToString(null));
				goto IL_CC;
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Power, Left, Right);
			IL_CC:
			double y;
			switch (typeCode2)
			{
			case TypeCode.Empty:
				y = 0.0;
				goto IL_15E;
			case TypeCode.Boolean:
				y = (double)Operators.ToVBBool(convertible2);
				goto IL_15E;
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
				y = convertible2.ToDouble(null);
				goto IL_15E;
			case TypeCode.String:
				y = Conversions.ToDouble(convertible2.ToString(null));
				goto IL_15E;
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Power, Left, Right);
			IL_15E:
			return Math.Pow(x, y);
		}

		/// <summary>
		///               Represents the Visual Basic Mod operator.
		///           </summary>
		/// <returns>
		///               The remainder after <paramref name="Left" /> is divided by <paramref name="Right" />. 
		///           </returns>
		/// <param name="Left">
		///               Required. Any numeric expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000525 RID: 1317 RVA: 0x000297F0 File Offset: 0x000287F0
		public static object ModObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			switch (checked(typeCode * (TypeCode)19 + (int)typeCode2))
			{
			case TypeCode.Empty:
				return Operators.ModInt32(0, 0);
			case TypeCode.Boolean:
				return Operators.ModInt16(0, (short)Operators.ToVBBool(convertible2));
			case TypeCode.SByte:
				return Operators.ModSByte(0, convertible2.ToSByte(null));
			case TypeCode.Byte:
				return Operators.ModByte(0, convertible2.ToByte(null));
			case TypeCode.Int16:
				return Operators.ModInt16(0, convertible2.ToInt16(null));
			case TypeCode.UInt16:
				return Operators.ModUInt16(0, convertible2.ToUInt16(null));
			case TypeCode.Int32:
				return Operators.ModInt32(0, convertible2.ToInt32(null));
			case TypeCode.UInt32:
				return Operators.ModUInt32(0U, convertible2.ToUInt32(null));
			case TypeCode.Int64:
				return Operators.ModInt64(0L, convertible2.ToInt64(null));
			case TypeCode.UInt64:
				return Operators.ModUInt64(0UL, convertible2.ToUInt64(null));
			case TypeCode.Single:
				return Operators.ModSingle(0f, convertible2.ToSingle(null));
			case TypeCode.Double:
				return Operators.ModDouble(0.0, convertible2.ToDouble(null));
			case TypeCode.Decimal:
				return Operators.ModDecimal((IConvertible)0m, (IConvertible)convertible2.ToDecimal(null));
			case TypeCode.String:
				return Operators.ModDouble(0.0, Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)57:
				return Operators.ModInt16((short)Operators.ToVBBool(convertible), 0);
			case (TypeCode)60:
				return Operators.ModInt16((short)Operators.ToVBBool(convertible), (short)Operators.ToVBBool(convertible2));
			case (TypeCode)62:
				return Operators.ModSByte(Operators.ToVBBool(convertible), convertible2.ToSByte(null));
			case (TypeCode)63:
			case (TypeCode)64:
				return Operators.ModInt16((short)Operators.ToVBBool(convertible), convertible2.ToInt16(null));
			case (TypeCode)65:
			case (TypeCode)66:
				return Operators.ModInt32((int)Operators.ToVBBool(convertible), convertible2.ToInt32(null));
			case (TypeCode)67:
			case (TypeCode)68:
				return Operators.ModInt64((long)Operators.ToVBBool(convertible), convertible2.ToInt64(null));
			case (TypeCode)69:
			case (TypeCode)72:
				return Operators.ModDecimal(Operators.ToVBBoolConv(convertible), (IConvertible)convertible2.ToDecimal(null));
			case (TypeCode)70:
				return Operators.ModSingle((float)Operators.ToVBBool(convertible), convertible2.ToSingle(null));
			case (TypeCode)71:
				return Operators.ModDouble((double)Operators.ToVBBool(convertible), convertible2.ToDouble(null));
			case (TypeCode)75:
				return Operators.ModDouble((double)Operators.ToVBBool(convertible), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)95:
				return Operators.ModSByte(convertible.ToSByte(null), 0);
			case (TypeCode)98:
				return Operators.ModSByte(convertible.ToSByte(null), Operators.ToVBBool(convertible2));
			case (TypeCode)100:
				return Operators.ModSByte(convertible.ToSByte(null), convertible2.ToSByte(null));
			case (TypeCode)101:
			case (TypeCode)102:
			case (TypeCode)119:
			case (TypeCode)121:
			case (TypeCode)138:
			case (TypeCode)139:
			case (TypeCode)140:
				return Operators.ModInt16(convertible.ToInt16(null), convertible2.ToInt16(null));
			case (TypeCode)103:
			case (TypeCode)104:
			case (TypeCode)123:
			case (TypeCode)141:
			case (TypeCode)142:
			case (TypeCode)157:
			case (TypeCode)159:
			case (TypeCode)161:
			case (TypeCode)176:
			case (TypeCode)177:
			case (TypeCode)178:
			case (TypeCode)179:
			case (TypeCode)180:
				return Operators.ModInt32(convertible.ToInt32(null), convertible2.ToInt32(null));
			case (TypeCode)105:
			case (TypeCode)106:
			case (TypeCode)125:
			case (TypeCode)143:
			case (TypeCode)144:
			case (TypeCode)163:
			case (TypeCode)181:
			case (TypeCode)182:
			case (TypeCode)195:
			case (TypeCode)197:
			case (TypeCode)199:
			case (TypeCode)201:
			case (TypeCode)214:
			case (TypeCode)215:
			case (TypeCode)216:
			case (TypeCode)217:
			case (TypeCode)218:
			case (TypeCode)219:
			case (TypeCode)220:
				return Operators.ModInt64(convertible.ToInt64(null), convertible2.ToInt64(null));
			case (TypeCode)107:
			case (TypeCode)110:
			case (TypeCode)129:
			case (TypeCode)145:
			case (TypeCode)148:
			case (TypeCode)167:
			case (TypeCode)183:
			case (TypeCode)186:
			case (TypeCode)205:
			case (TypeCode)221:
			case (TypeCode)224:
			case (TypeCode)233:
			case (TypeCode)235:
			case (TypeCode)237:
			case (TypeCode)239:
			case (TypeCode)243:
			case (TypeCode)290:
			case (TypeCode)291:
			case (TypeCode)292:
			case (TypeCode)293:
			case (TypeCode)294:
			case (TypeCode)295:
			case (TypeCode)296:
			case (TypeCode)297:
			case (TypeCode)300:
				return Operators.ModDecimal(convertible, convertible2);
			case (TypeCode)108:
			case (TypeCode)127:
			case (TypeCode)146:
			case (TypeCode)165:
			case (TypeCode)184:
			case (TypeCode)203:
			case (TypeCode)222:
			case (TypeCode)241:
			case (TypeCode)252:
			case (TypeCode)253:
			case (TypeCode)254:
			case (TypeCode)255:
			case (TypeCode)256:
			case (TypeCode)257:
			case (TypeCode)258:
			case (TypeCode)259:
			case (TypeCode)260:
			case (TypeCode)262:
			case (TypeCode)298:
				return Operators.ModSingle(convertible.ToSingle(null), convertible2.ToSingle(null));
			case (TypeCode)109:
			case (TypeCode)128:
			case (TypeCode)147:
			case (TypeCode)166:
			case (TypeCode)185:
			case (TypeCode)204:
			case (TypeCode)223:
			case (TypeCode)242:
			case (TypeCode)261:
			case (TypeCode)271:
			case (TypeCode)272:
			case (TypeCode)273:
			case (TypeCode)274:
			case (TypeCode)275:
			case (TypeCode)276:
			case (TypeCode)277:
			case (TypeCode)278:
			case (TypeCode)279:
			case (TypeCode)280:
			case (TypeCode)281:
			case (TypeCode)299:
				return Operators.ModDouble(convertible.ToDouble(null), convertible2.ToDouble(null));
			case (TypeCode)113:
			case (TypeCode)132:
			case (TypeCode)151:
			case (TypeCode)170:
			case (TypeCode)189:
			case (TypeCode)208:
			case (TypeCode)227:
			case (TypeCode)246:
			case (TypeCode)265:
			case (TypeCode)284:
			case (TypeCode)303:
				return Operators.ModDouble(convertible.ToDouble(null), Conversions.ToDouble(convertible2.ToString(null)));
			case (TypeCode)114:
				return Operators.ModByte(convertible.ToByte(null), 0);
			case (TypeCode)117:
			case (TypeCode)136:
				return Operators.ModInt16(convertible.ToInt16(null), (short)Operators.ToVBBool(convertible2));
			case (TypeCode)120:
				return Operators.ModByte(convertible.ToByte(null), convertible2.ToByte(null));
			case (TypeCode)122:
			case (TypeCode)158:
			case (TypeCode)160:
				return Operators.ModUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null));
			case (TypeCode)124:
			case (TypeCode)162:
			case (TypeCode)196:
			case (TypeCode)198:
			case (TypeCode)200:
				return Operators.ModUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null));
			case (TypeCode)126:
			case (TypeCode)164:
			case (TypeCode)202:
			case (TypeCode)234:
			case (TypeCode)236:
			case (TypeCode)238:
			case (TypeCode)240:
				return Operators.ModUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null));
			case (TypeCode)133:
				return Operators.ModInt16(convertible.ToInt16(null), 0);
			case (TypeCode)152:
				return Operators.ModUInt16(convertible.ToUInt16(null), 0);
			case (TypeCode)155:
			case (TypeCode)174:
				return Operators.ModInt32(convertible.ToInt32(null), (int)Operators.ToVBBool(convertible2));
			case (TypeCode)171:
				return Operators.ModInt32(convertible.ToInt32(null), 0);
			case (TypeCode)190:
				return Operators.ModUInt32(convertible.ToUInt32(null), 0U);
			case (TypeCode)193:
			case (TypeCode)212:
				return Operators.ModInt64(convertible.ToInt64(null), (long)Operators.ToVBBool(convertible2));
			case (TypeCode)209:
				return Operators.ModInt64(convertible.ToInt64(null), 0L);
			case (TypeCode)228:
				return Operators.ModUInt64(convertible.ToUInt64(null), 0UL);
			case (TypeCode)231:
			case (TypeCode)288:
				return Operators.ModDecimal(convertible, Operators.ToVBBoolConv(convertible2));
			case (TypeCode)247:
				return Operators.ModSingle(convertible.ToSingle(null), 0f);
			case (TypeCode)250:
				return Operators.ModSingle(convertible.ToSingle(null), (float)Operators.ToVBBool(convertible2));
			case (TypeCode)266:
				return Operators.ModDouble(convertible.ToDouble(null), 0.0);
			case (TypeCode)269:
				return Operators.ModDouble(convertible.ToDouble(null), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)285:
				return Operators.ModDecimal(convertible, (IConvertible)0m);
			case (TypeCode)342:
				return Operators.ModDouble(Conversions.ToDouble(convertible.ToString(null)), 0.0);
			case (TypeCode)345:
				return Operators.ModDouble(Conversions.ToDouble(convertible.ToString(null)), (double)Operators.ToVBBool(convertible2));
			case (TypeCode)347:
			case (TypeCode)348:
			case (TypeCode)349:
			case (TypeCode)350:
			case (TypeCode)351:
			case (TypeCode)352:
			case (TypeCode)353:
			case (TypeCode)354:
			case (TypeCode)355:
			case (TypeCode)356:
			case (TypeCode)357:
				return Operators.ModDouble(Conversions.ToDouble(convertible.ToString(null)), convertible2.ToDouble(null));
			case (TypeCode)360:
				return Operators.ModDouble(Conversions.ToDouble(convertible.ToString(null)), Conversions.ToDouble(convertible2.ToString(null)));
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Modulus, new object[]
				{
					Left,
					Right
				});
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.Modulus, Left, Right);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0002A25C File Offset: 0x0002925C
		private static object ModSByte(sbyte Left, sbyte Right)
		{
			return Left % Right;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0002A274 File Offset: 0x00029274
		private static object ModByte(byte Left, byte Right)
		{
			return Left % Right;
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0002A28C File Offset: 0x0002928C
		private static object ModInt16(short Left, short Right)
		{
			int num = (int)(Left % Right);
			if (num < -32768 || num > 32767)
			{
				return num;
			}
			return checked((short)num);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0002A2BC File Offset: 0x000292BC
		private static object ModUInt16(ushort Left, ushort Right)
		{
			return Left % Right;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0002A2D4 File Offset: 0x000292D4
		private static object ModInt32(int Left, int Right)
		{
			long num = (long)Left % (long)Right;
			if (num < -2147483648L || num > 2147483647L)
			{
				return num;
			}
			return checked((int)num);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0002A308 File Offset: 0x00029308
		private static object ModUInt32(uint Left, uint Right)
		{
			return Left % Right;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0002A320 File Offset: 0x00029320
		private static object ModInt64(long Left, long Right)
		{
			if (Left == -9223372036854775808L && Right == -1L)
			{
				return 0L;
			}
			return Left % Right;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0002A350 File Offset: 0x00029350
		private static object ModUInt64(ulong Left, ulong Right)
		{
			return Left % Right;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0002A368 File Offset: 0x00029368
		private static object ModDecimal(IConvertible Left, IConvertible Right)
		{
			decimal d = Left.ToDecimal(null);
			decimal d2 = Right.ToDecimal(null);
			return decimal.Remainder(d, d2);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0002A394 File Offset: 0x00029394
		private static object ModSingle(float Left, float Right)
		{
			return Left % Right;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0002A3AC File Offset: 0x000293AC
		private static object ModDouble(double Left, double Right)
		{
			return Left % Right;
		}

		/// <summary>
		///               Represents the Visual Basic integer division (\) operator.
		///           </summary>
		/// <returns>
		///               The integer quotient of <paramref name="Left" /> divided by <paramref name="Right" />, which discards any remainder and retains only the integer portion.
		///           </returns>
		/// <param name="Left">
		///               Required. Any numeric expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any numeric expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000531 RID: 1329 RVA: 0x0002A3C4 File Offset: 0x000293C4
		public static object IntDivideObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			switch (checked(typeCode * (TypeCode)19 + (int)typeCode2))
			{
			case TypeCode.Empty:
				return Operators.IntDivideInt32(0, 0);
			case TypeCode.Boolean:
				return Operators.IntDivideInt16(0, (short)Operators.ToVBBool(convertible2));
			case TypeCode.SByte:
				return Operators.IntDivideSByte(0, convertible2.ToSByte(null));
			case TypeCode.Byte:
				return Operators.IntDivideByte(0, convertible2.ToByte(null));
			case TypeCode.Int16:
				return Operators.IntDivideInt16(0, convertible2.ToInt16(null));
			case TypeCode.UInt16:
				return Operators.IntDivideUInt16(0, convertible2.ToUInt16(null));
			case TypeCode.Int32:
				return Operators.IntDivideInt32(0, convertible2.ToInt32(null));
			case TypeCode.UInt32:
				return Operators.IntDivideUInt32(0U, convertible2.ToUInt32(null));
			case TypeCode.Int64:
				return Operators.IntDivideInt64(0L, convertible2.ToInt64(null));
			case TypeCode.UInt64:
				return Operators.IntDivideUInt64(0UL, convertible2.ToUInt64(null));
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return Operators.IntDivideInt64(0L, convertible2.ToInt64(null));
			case TypeCode.String:
				return Operators.IntDivideInt64(0L, Conversions.ToLong(convertible2.ToString(null)));
			case (TypeCode)57:
				return Operators.IntDivideInt16((short)Operators.ToVBBool(convertible), 0);
			case (TypeCode)60:
				return Operators.IntDivideInt16((short)Operators.ToVBBool(convertible), (short)Operators.ToVBBool(convertible2));
			case (TypeCode)62:
				return Operators.IntDivideSByte(Operators.ToVBBool(convertible), convertible2.ToSByte(null));
			case (TypeCode)63:
			case (TypeCode)64:
				return Operators.IntDivideInt16((short)Operators.ToVBBool(convertible), convertible2.ToInt16(null));
			case (TypeCode)65:
			case (TypeCode)66:
				return Operators.IntDivideInt32((int)Operators.ToVBBool(convertible), convertible2.ToInt32(null));
			case (TypeCode)67:
			case (TypeCode)68:
			case (TypeCode)69:
			case (TypeCode)70:
			case (TypeCode)71:
			case (TypeCode)72:
				return Operators.IntDivideInt64((long)Operators.ToVBBool(convertible), convertible2.ToInt64(null));
			case (TypeCode)75:
				return Operators.IntDivideInt64((long)Operators.ToVBBool(convertible), Conversions.ToLong(convertible2.ToString(null)));
			case (TypeCode)95:
				return Operators.IntDivideSByte(convertible.ToSByte(null), 0);
			case (TypeCode)98:
				return Operators.IntDivideSByte(convertible.ToSByte(null), Operators.ToVBBool(convertible2));
			case (TypeCode)100:
				return Operators.IntDivideSByte(convertible.ToSByte(null), convertible2.ToSByte(null));
			case (TypeCode)101:
			case (TypeCode)102:
			case (TypeCode)119:
			case (TypeCode)121:
			case (TypeCode)138:
			case (TypeCode)139:
			case (TypeCode)140:
				return Operators.IntDivideInt16(convertible.ToInt16(null), convertible2.ToInt16(null));
			case (TypeCode)103:
			case (TypeCode)104:
			case (TypeCode)123:
			case (TypeCode)141:
			case (TypeCode)142:
			case (TypeCode)157:
			case (TypeCode)159:
			case (TypeCode)161:
			case (TypeCode)176:
			case (TypeCode)177:
			case (TypeCode)178:
			case (TypeCode)179:
			case (TypeCode)180:
				return Operators.IntDivideInt32(convertible.ToInt32(null), convertible2.ToInt32(null));
			case (TypeCode)105:
			case (TypeCode)106:
			case (TypeCode)107:
			case (TypeCode)108:
			case (TypeCode)109:
			case (TypeCode)110:
			case (TypeCode)125:
			case (TypeCode)127:
			case (TypeCode)128:
			case (TypeCode)129:
			case (TypeCode)143:
			case (TypeCode)144:
			case (TypeCode)145:
			case (TypeCode)146:
			case (TypeCode)147:
			case (TypeCode)148:
			case (TypeCode)163:
			case (TypeCode)165:
			case (TypeCode)166:
			case (TypeCode)167:
			case (TypeCode)181:
			case (TypeCode)182:
			case (TypeCode)183:
			case (TypeCode)184:
			case (TypeCode)185:
			case (TypeCode)186:
			case (TypeCode)195:
			case (TypeCode)197:
			case (TypeCode)199:
			case (TypeCode)201:
			case (TypeCode)203:
			case (TypeCode)204:
			case (TypeCode)205:
			case (TypeCode)214:
			case (TypeCode)215:
			case (TypeCode)216:
			case (TypeCode)217:
			case (TypeCode)218:
			case (TypeCode)219:
			case (TypeCode)220:
			case (TypeCode)221:
			case (TypeCode)222:
			case (TypeCode)223:
			case (TypeCode)224:
			case (TypeCode)233:
			case (TypeCode)235:
			case (TypeCode)237:
			case (TypeCode)239:
			case (TypeCode)241:
			case (TypeCode)242:
			case (TypeCode)243:
			case (TypeCode)252:
			case (TypeCode)253:
			case (TypeCode)254:
			case (TypeCode)255:
			case (TypeCode)256:
			case (TypeCode)257:
			case (TypeCode)258:
			case (TypeCode)259:
			case (TypeCode)260:
			case (TypeCode)261:
			case (TypeCode)262:
			case (TypeCode)271:
			case (TypeCode)272:
			case (TypeCode)273:
			case (TypeCode)274:
			case (TypeCode)275:
			case (TypeCode)276:
			case (TypeCode)277:
			case (TypeCode)278:
			case (TypeCode)279:
			case (TypeCode)280:
			case (TypeCode)281:
			case (TypeCode)290:
			case (TypeCode)291:
			case (TypeCode)292:
			case (TypeCode)293:
			case (TypeCode)294:
			case (TypeCode)295:
			case (TypeCode)296:
			case (TypeCode)297:
			case (TypeCode)298:
			case (TypeCode)299:
			case (TypeCode)300:
				return Operators.IntDivideInt64(convertible.ToInt64(null), convertible2.ToInt64(null));
			case (TypeCode)113:
			case (TypeCode)132:
			case (TypeCode)151:
			case (TypeCode)170:
			case (TypeCode)189:
			case (TypeCode)208:
			case (TypeCode)227:
			case (TypeCode)246:
			case (TypeCode)265:
			case (TypeCode)284:
			case (TypeCode)303:
				return Operators.IntDivideInt64(convertible.ToInt64(null), Conversions.ToLong(convertible2.ToString(null)));
			case (TypeCode)114:
				return Operators.IntDivideByte(convertible.ToByte(null), 0);
			case (TypeCode)117:
			case (TypeCode)136:
				return Operators.IntDivideInt16(convertible.ToInt16(null), (short)Operators.ToVBBool(convertible2));
			case (TypeCode)120:
				return Operators.IntDivideByte(convertible.ToByte(null), convertible2.ToByte(null));
			case (TypeCode)122:
			case (TypeCode)158:
			case (TypeCode)160:
				return Operators.IntDivideUInt16(convertible.ToUInt16(null), convertible2.ToUInt16(null));
			case (TypeCode)124:
			case (TypeCode)162:
			case (TypeCode)196:
			case (TypeCode)198:
			case (TypeCode)200:
				return Operators.IntDivideUInt32(convertible.ToUInt32(null), convertible2.ToUInt32(null));
			case (TypeCode)126:
			case (TypeCode)164:
			case (TypeCode)202:
			case (TypeCode)234:
			case (TypeCode)236:
			case (TypeCode)238:
			case (TypeCode)240:
				return Operators.IntDivideUInt64(convertible.ToUInt64(null), convertible2.ToUInt64(null));
			case (TypeCode)133:
				return Operators.IntDivideInt16(convertible.ToInt16(null), 0);
			case (TypeCode)152:
				return Operators.IntDivideUInt16(convertible.ToUInt16(null), 0);
			case (TypeCode)155:
			case (TypeCode)174:
				return Operators.IntDivideInt32(convertible.ToInt32(null), (int)Operators.ToVBBool(convertible2));
			case (TypeCode)171:
				return Operators.IntDivideInt32(convertible.ToInt32(null), 0);
			case (TypeCode)190:
				return Operators.IntDivideUInt32(convertible.ToUInt32(null), 0U);
			case (TypeCode)193:
			case (TypeCode)212:
			case (TypeCode)231:
			case (TypeCode)250:
			case (TypeCode)269:
			case (TypeCode)288:
				return Operators.IntDivideInt64(convertible.ToInt64(null), (long)Operators.ToVBBool(convertible2));
			case (TypeCode)209:
				return Operators.IntDivideInt64(convertible.ToInt64(null), 0L);
			case (TypeCode)228:
				return Operators.IntDivideUInt64(convertible.ToUInt64(null), 0UL);
			case (TypeCode)247:
			case (TypeCode)266:
			case (TypeCode)285:
				return Operators.IntDivideInt64(convertible.ToInt64(null), 0L);
			case (TypeCode)342:
				return Operators.IntDivideInt64(Conversions.ToLong(convertible.ToString(null)), 0L);
			case (TypeCode)345:
				return Operators.IntDivideInt64(Conversions.ToLong(convertible.ToString(null)), (long)Operators.ToVBBool(convertible2));
			case (TypeCode)347:
			case (TypeCode)348:
			case (TypeCode)349:
			case (TypeCode)350:
			case (TypeCode)351:
			case (TypeCode)352:
			case (TypeCode)353:
			case (TypeCode)354:
			case (TypeCode)355:
			case (TypeCode)356:
			case (TypeCode)357:
				return Operators.IntDivideInt64(Conversions.ToLong(convertible.ToString(null)), convertible2.ToInt64(null));
			case (TypeCode)360:
				return Operators.IntDivideInt64(Conversions.ToLong(convertible.ToString(null)), Conversions.ToLong(convertible2.ToString(null)));
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.IntegralDivide, new object[]
				{
					Left,
					Right
				});
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.IntegralDivide, Left, Right);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0002AD0C File Offset: 0x00029D0C
		private static object IntDivideSByte(sbyte Left, sbyte Right)
		{
			if (Left == -128 && Right == -1)
			{
				return 128;
			}
			return Left / Right;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0002AD38 File Offset: 0x00029D38
		private static object IntDivideByte(byte Left, byte Right)
		{
			return Left / Right;
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0002AD50 File Offset: 0x00029D50
		private static object IntDivideInt16(short Left, short Right)
		{
			if (Left == -32768 && Right == -1)
			{
				return 32768;
			}
			return Left / Right;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0002AD80 File Offset: 0x00029D80
		private static object IntDivideUInt16(ushort Left, ushort Right)
		{
			return Left / Right;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0002AD98 File Offset: 0x00029D98
		private static object IntDivideInt32(int Left, int Right)
		{
			if (Left == -2147483648 && Right == -1)
			{
				return (long)((ulong)int.MinValue);
			}
			return Left / Right;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0002ADC8 File Offset: 0x00029DC8
		private static object IntDivideUInt32(uint Left, uint Right)
		{
			return Left / Right;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0002ADE0 File Offset: 0x00029DE0
		private static object IntDivideInt64(long Left, long Right)
		{
			return Left / Right;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0002ADF8 File Offset: 0x00029DF8
		private static object IntDivideUInt64(ulong Left, ulong Right)
		{
			return Left / Right;
		}

		/// <summary>
		///               Represents the Visual Basic arithmetic left shift (&lt;&lt;) operator.
		///           </summary>
		/// <returns>
		///               An integral numeric value. The result of shifting the bit pattern. The data type is the same as that of <paramref name="Operand" />.
		///           </returns>
		/// <param name="Operand">
		///               Required. Integral numeric expression. The bit pattern to be shifted. The data type must be an integral type (SByte, Byte, Short, UShort, Integer, UInteger, Long, or ULong).
		///           </param>
		/// <param name="Amount">
		///               Required. Numeric expression. The number of bits to shift the bit pattern. The data type must be Integer or widen to Integer.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600053A RID: 1338 RVA: 0x0002AE10 File Offset: 0x00029E10
		public static object LeftShiftObject(object Operand, object Amount)
		{
			IConvertible convertible = Operand as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Operand == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Amount as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Amount == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.ShiftLeft, new object[]
				{
					Operand,
					Amount
				});
			}
			switch (typeCode)
			{
			case TypeCode.Empty:
				return 0 << Conversions.ToInteger(Amount);
			case TypeCode.Boolean:
				return (short)(((-((convertible.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0) << (Conversions.ToInteger(Amount) & 15));
			case TypeCode.SByte:
				return (sbyte)(convertible.ToSByte(null) << (Conversions.ToInteger(Amount) & 7));
			case TypeCode.Byte:
				return (byte)(convertible.ToByte(null) << (Conversions.ToInteger(Amount) & 7));
			case TypeCode.Int16:
				return (short)(convertible.ToInt16(null) << (Conversions.ToInteger(Amount) & 15));
			case TypeCode.UInt16:
				return (ushort)(convertible.ToUInt16(null) << (Conversions.ToInteger(Amount) & 15));
			case TypeCode.Int32:
				return convertible.ToInt32(null) << Conversions.ToInteger(Amount);
			case TypeCode.UInt32:
				return convertible.ToUInt32(null) << Conversions.ToInteger(Amount);
			case TypeCode.Int64:
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return convertible.ToInt64(null) << Conversions.ToInteger(Amount);
			case TypeCode.UInt64:
				return convertible.ToUInt64(null) << Conversions.ToInteger(Amount);
			case TypeCode.String:
				return Conversions.ToLong(convertible.ToString(null)) << Conversions.ToInteger(Amount);
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.ShiftLeft, Operand);
		}

		/// <summary>
		///               Represents the Visual Basic arithmetic right shift (&gt;&gt;) operator.
		///           </summary>
		/// <returns>
		///               An integral numeric value. The result of shifting the bit pattern. The data type is the same as that of <paramref name="Operand" />.
		///           </returns>
		/// <param name="Operand">
		///               Required. Integral numeric expression. The bit pattern to be shifted. The data type must be an integral type (SByte, Byte, Short, UShort, Integer, UInteger, Long, or ULong).
		///           </param>
		/// <param name="Amount">
		///               Required. Numeric expression. The number of bits to shift the bit pattern. The data type must be Integer or widen to Integer.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600053B RID: 1339 RVA: 0x0002AFE0 File Offset: 0x00029FE0
		public static object RightShiftObject(object Operand, object Amount)
		{
			IConvertible convertible = Operand as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Operand == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Amount as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Amount == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.ShiftRight, new object[]
				{
					Operand,
					Amount
				});
			}
			switch (typeCode)
			{
			case TypeCode.Empty:
				return 0 >> Conversions.ToInteger(Amount);
			case TypeCode.Boolean:
				return (short)(((-((convertible.ToBoolean(null) > false) ? 1 : 0)) ? 1 : 0) >> (Conversions.ToInteger(Amount) & 15));
			case TypeCode.SByte:
				return (sbyte)(convertible.ToSByte(null) >> (Conversions.ToInteger(Amount) & 7));
			case TypeCode.Byte:
				return (byte)((uint)convertible.ToByte(null) >> (Conversions.ToInteger(Amount) & 7));
			case TypeCode.Int16:
				return (short)(convertible.ToInt16(null) >> (Conversions.ToInteger(Amount) & 15));
			case TypeCode.UInt16:
				return (ushort)((uint)convertible.ToUInt16(null) >> (Conversions.ToInteger(Amount) & 15));
			case TypeCode.Int32:
				return convertible.ToInt32(null) >> Conversions.ToInteger(Amount);
			case TypeCode.UInt32:
				return convertible.ToUInt32(null) >> Conversions.ToInteger(Amount);
			case TypeCode.Int64:
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return convertible.ToInt64(null) >> Conversions.ToInteger(Amount);
			case TypeCode.UInt64:
				return convertible.ToUInt64(null) >> Conversions.ToInteger(Amount);
			case TypeCode.String:
				return Conversions.ToLong(convertible.ToString(null)) >> Conversions.ToInteger(Amount);
			}
			throw Operators.GetNoValidOperatorException(Symbols.UserDefinedOperator.ShiftRight, Operand);
		}

		/// <summary>
		///               Represents the Visual Basic Like operator.
		///           </summary>
		/// <returns>True if the string representation of the value in <paramref name="Source" /> satisfies the pattern that is contained in <paramref name="Pattern" />; otherwise, False. True if both <paramref name="Source" /> and <paramref name="Pattern" /> are Nothing.
		///           </returns>
		/// <param name="Source">
		///               Required. Any expression.
		///           </param>
		/// <param name="Pattern">
		///               Required. Any string expression conforming to the pattern-matching conventions described in Like Operator (Visual Basic).
		///           </param>
		/// <param name="CompareOption">
		///               Required. A <see cref="T:Microsoft.VisualBasic.CompareMethod" /> value that specifies that the operation use either text or binary comparison.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x0600053C RID: 1340 RVA: 0x0002B1B0 File Offset: 0x0002A1B0
		public static object LikeObject(object Source, object Pattern, CompareMethod CompareOption)
		{
			IConvertible convertible = Source as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Source == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Pattern as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Pattern == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			if (typeCode == TypeCode.Object && Source is char[])
			{
				typeCode = TypeCode.String;
			}
			if (typeCode2 == TypeCode.Object && Pattern is char[])
			{
				typeCode2 = TypeCode.String;
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Like, new object[]
				{
					Source,
					Pattern
				});
			}
			return Operators.LikeString(Conversions.ToString(Source), Conversions.ToString(Pattern), CompareOption);
		}

		/// <summary>
		///               Represents the Visual Basic Like operator.
		///           </summary>
		/// <returns>True if the value in <paramref name="Source" /> satisfies the pattern that is contained in <paramref name="Pattern" />; otherwise, False. True if both <paramref name="Source" /> and <paramref name="Pattern" /> are empty.
		///           </returns>
		/// <param name="Source">
		///               Required. Any String expression. 
		///           </param>
		/// <param name="Pattern">
		///               Required. Any String expression conforming to the pattern-matching conventions described in Like Operator (Visual Basic).
		///           </param>
		/// <param name="CompareOption">
		///               Required. A <see cref="T:Microsoft.VisualBasic.CompareMethod" /> value that specifies that the operation use either text or binary comparison.
		///           </param>
		// Token: 0x0600053D RID: 1341 RVA: 0x0002B254 File Offset: 0x0002A254
		public static bool LikeString(string Source, string Pattern, CompareMethod CompareOption)
		{
			if (CompareOption == CompareMethod.Binary)
			{
				return Operators.LikeStringBinary(Source, Pattern);
			}
			return Operators.LikeStringText(Source, Pattern);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0002B274 File Offset: 0x0002A274
		private static bool LikeStringBinary(string Source, string Pattern)
		{
			bool flag = false;
			int num;
			if (Pattern == null)
			{
				num = 0;
			}
			else
			{
				num = Pattern.Length;
			}
			int num2;
			if (Source == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = Source.Length;
			}
			int num3;
			char c;
			if (num3 < num2)
			{
				c = Source[num3];
			}
			checked
			{
				int i;
				bool flag2;
				while (i < num)
				{
					char c2 = Pattern[i];
					bool flag3;
					bool flag4;
					bool flag5;
					if (c2 == '*' && !flag2)
					{
						int num4 = Operators.AsteriskSkip(Pattern.Substring(i + 1), Source.Substring(num3), num2 - num3, CompareMethod.Binary, Strings.m_InvariantCompareInfo);
						if (num4 < 0)
						{
							return false;
						}
						if (num4 > 0)
						{
							num3 += num4;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
					}
					else if (c2 == '?' && !flag2)
					{
						num3++;
						if (num3 < num2)
						{
							c = Source[num3];
						}
					}
					else if (c2 == '#' && !flag2)
					{
						if (!char.IsDigit(c))
						{
							break;
						}
						num3++;
						if (num3 < num2)
						{
							c = Source[num3];
						}
					}
					else if (c2 == '-' && flag2 && flag3 && !flag && !flag4 && (i + 1 >= num || Pattern[i + 1] != ']'))
					{
						flag4 = true;
					}
					else if (c2 == '!' && flag2 && !flag5)
					{
						flag5 = true;
						bool flag6 = true;
					}
					else if (c2 == '[' && !flag2)
					{
						flag2 = true;
						char c3 = '\0';
						flag3 = false;
					}
					else if (c2 == ']' && flag2)
					{
						flag2 = false;
						bool flag6;
						if (flag3)
						{
							if (!flag6)
							{
								break;
							}
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
						else if (flag4)
						{
							if (!flag6)
							{
								break;
							}
						}
						else if (flag5)
						{
							if ('!' != c)
							{
								break;
							}
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
						flag6 = false;
						flag3 = false;
						flag5 = false;
						flag4 = false;
					}
					else
					{
						flag3 = true;
						flag = false;
						if (flag2)
						{
							if (flag4)
							{
								flag4 = false;
								flag = true;
								char c4 = c2;
								char c3;
								if (c3 > c4)
								{
									throw ExceptionUtils.VbMakeException(93);
								}
								bool flag6;
								if (!flag5 || !flag6)
								{
									if (flag5 || flag6)
									{
										goto IL_260;
									}
								}
								flag6 = (c > c3 && c <= c4);
								if (flag5)
								{
									flag6 = !flag6;
								}
							}
							else
							{
								char c3 = c2;
								bool flag6 = Operators.LikeStringCompareBinary(flag5, flag6, c2, c);
							}
						}
						else
						{
							if (c2 != c && !flag5)
							{
								break;
							}
							flag5 = false;
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
							else if (num3 > num2)
							{
								return false;
							}
						}
					}
					IL_260:
					i++;
				}
				if (!flag2)
				{
					return i == num && num3 == num2;
				}
				if (num2 == 0)
				{
					return false;
				}
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Pattern"
				}));
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0002B52C File Offset: 0x0002A52C
		private static bool LikeStringText(string Source, string Pattern)
		{
			bool flag = false;
			int num;
			if (Pattern == null)
			{
				num = 0;
			}
			else
			{
				num = Pattern.Length;
			}
			int num2;
			if (Source == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = Source.Length;
			}
			int num3;
			char c;
			if (num3 < num2)
			{
				c = Source[num3];
			}
			CompareInfo compareInfo = Utils.GetCultureInfo().CompareInfo;
			CompareOptions compareOptions = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth;
			checked
			{
				int i;
				bool flag2;
				while (i < num)
				{
					char c2 = Pattern[i];
					bool flag3;
					bool flag4;
					bool flag5;
					if (c2 == '*' && !flag2)
					{
						int num4 = Operators.AsteriskSkip(Pattern.Substring(i + 1), Source.Substring(num3), num2 - num3, CompareMethod.Text, compareInfo);
						if (num4 < 0)
						{
							return false;
						}
						if (num4 > 0)
						{
							num3 += num4;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
					}
					else if (c2 == '?' && !flag2)
					{
						num3++;
						if (num3 < num2)
						{
							c = Source[num3];
						}
					}
					else if (c2 == '#' && !flag2)
					{
						if (!char.IsDigit(c))
						{
							break;
						}
						num3++;
						if (num3 < num2)
						{
							c = Source[num3];
						}
					}
					else if (c2 == '-' && flag2 && flag3 && !flag && !flag4 && (i + 1 >= num || Pattern[i + 1] != ']'))
					{
						flag4 = true;
					}
					else if (c2 == '!' && flag2 && !flag5)
					{
						flag5 = true;
						bool flag6 = true;
					}
					else if (c2 == '[' && !flag2)
					{
						flag2 = true;
						char c3 = '\0';
						flag3 = false;
					}
					else if (c2 == ']' && flag2)
					{
						flag2 = false;
						bool flag6;
						if (flag3)
						{
							if (!flag6)
							{
								break;
							}
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
						else if (flag4)
						{
							if (!flag6)
							{
								break;
							}
						}
						else if (flag5)
						{
							if (compareInfo.Compare("!", Conversions.ToString(c)) != 0)
							{
								break;
							}
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
						flag6 = false;
						flag3 = false;
						flag5 = false;
						flag4 = false;
					}
					else
					{
						flag3 = true;
						flag = false;
						if (flag2)
						{
							if (flag4)
							{
								flag4 = false;
								flag = true;
								char c4 = c2;
								char c3;
								if (c3 > c4)
								{
									throw ExceptionUtils.VbMakeException(93);
								}
								bool flag6;
								if (!flag5 || !flag6)
								{
									if (flag5 || flag6)
									{
										goto IL_3A3;
									}
								}
								if (compareOptions == CompareOptions.Ordinal)
								{
									flag6 = (c > c3 && c <= c4);
								}
								else
								{
									flag6 = (compareInfo.Compare(Conversions.ToString(c3), Conversions.ToString(c), compareOptions) < 0 && compareInfo.Compare(Conversions.ToString(c4), Conversions.ToString(c), compareOptions) >= 0);
								}
								if (flag5)
								{
									flag6 = !flag6;
								}
							}
							else
							{
								char c3 = c2;
								bool flag6 = Operators.LikeStringCompare(compareInfo, flag5, flag6, c2, c, compareOptions);
							}
						}
						else
						{
							if (compareOptions == CompareOptions.Ordinal)
							{
								if (c2 != c && !flag5)
								{
									break;
								}
							}
							else
							{
								string text = Conversions.ToString(c2);
								string text2 = Conversions.ToString(c);
								while (i + 1 < num)
								{
									if (UnicodeCategory.ModifierSymbol != char.GetUnicodeCategory(Pattern[i + 1]) && UnicodeCategory.NonSpacingMark != char.GetUnicodeCategory(Pattern[i + 1]))
									{
										break;
									}
									text += Conversions.ToString(Pattern[i + 1]);
									i++;
								}
								while (num3 + 1 < num2 && (UnicodeCategory.ModifierSymbol == char.GetUnicodeCategory(Source[num3 + 1]) || UnicodeCategory.NonSpacingMark == char.GetUnicodeCategory(Source[num3 + 1])))
								{
									text2 += Conversions.ToString(Source[num3 + 1]);
									num3++;
								}
								if (compareInfo.Compare(text, text2, CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth) != 0 && !flag5)
								{
									break;
								}
							}
							flag5 = false;
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
							else if (num3 > num2)
							{
								return false;
							}
						}
					}
					IL_3A3:
					i++;
				}
				if (!flag2)
				{
					return i == num && num3 == num2;
				}
				if (num2 == 0)
				{
					return false;
				}
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Pattern"
				}));
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0002B928 File Offset: 0x0002A928
		private static bool LikeStringCompareBinary(bool SeenNot, bool Match, char p, char s)
		{
			if (SeenNot && Match)
			{
				return p != s;
			}
			if (!SeenNot && !Match)
			{
				return p == s;
			}
			return Match;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0002B950 File Offset: 0x0002A950
		private static bool LikeStringCompare(CompareInfo ci, bool SeenNot, bool Match, char p, char s, CompareOptions Options)
		{
			if (SeenNot && Match)
			{
				if (Options == CompareOptions.Ordinal)
				{
					return p != s;
				}
				return ci.Compare(Conversions.ToString(p), Conversions.ToString(s), Options) != 0;
			}
			else
			{
				if (SeenNot || Match)
				{
					return Match;
				}
				if (Options == CompareOptions.Ordinal)
				{
					return p == s;
				}
				return ci.Compare(Conversions.ToString(p), Conversions.ToString(s), Options) == 0;
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0002B9C0 File Offset: 0x0002A9C0
		private static int AsteriskSkip(string Pattern, string Source, int SourceEndIndex, CompareMethod CompareOption, CompareInfo ci)
		{
			int num = Strings.Len(Pattern);
			checked
			{
				int i;
				int num2;
				while (i < num)
				{
					char c = Pattern[i];
					char c2 = c;
					bool flag3;
					if (c2 == '*')
					{
						if (num2 > 0)
						{
							bool flag;
							if (flag)
							{
								num2 = Operators.MultipleAsteriskSkip(Pattern, Source, num2, CompareOption);
								return SourceEndIndex - num2;
							}
							string value = Pattern.Substring(0, i);
							CompareOptions options;
							if (CompareOption == CompareMethod.Binary)
							{
								options = CompareOptions.Ordinal;
							}
							else
							{
								options = (CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);
							}
							num2 = ci.LastIndexOf(Source, value, options);
							return num2;
						}
					}
					else if (c2 == '-')
					{
						if (Pattern[i + 1] == ']')
						{
							bool flag2 = true;
						}
					}
					else if (c2 == '!')
					{
						if (Pattern[i + 1] == ']')
						{
							bool flag2 = true;
						}
						else
						{
							bool flag = true;
						}
					}
					else if (c2 == '[')
					{
						if (flag3)
						{
							bool flag2 = true;
						}
						else
						{
							flag3 = true;
						}
					}
					else if (c2 == ']')
					{
						bool flag2;
						if (flag2 || !flag3)
						{
							num2++;
							bool flag = true;
						}
						flag2 = false;
						flag3 = false;
					}
					else if (c2 == '?' || c2 == '#')
					{
						if (flag3)
						{
							bool flag2 = true;
						}
						else
						{
							num2++;
							bool flag = true;
						}
					}
					else if (flag3)
					{
						bool flag2 = true;
					}
					else
					{
						num2++;
					}
					i++;
				}
				return SourceEndIndex - num2;
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0002BAD0 File Offset: 0x0002AAD0
		private static int MultipleAsteriskSkip(string Pattern, string Source, int Count, CompareMethod CompareOption)
		{
			int num = Strings.Len(Source);
			checked
			{
				while (Count < num)
				{
					string source = Source.Substring(num - Count);
					bool flag;
					try
					{
						flag = Operators.LikeString(source, Pattern, CompareOption);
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
						flag = false;
					}
					if (flag)
					{
						break;
					}
					Count++;
				}
				return Count;
			}
		}

		/// <summary>
		///               Represents the Visual Basic concatenation (&amp;) operator.
		///           </summary>
		/// <returns>
		///               A string representing the concatenation of <paramref name="Left" /> and <paramref name="Right" />.
		///           </returns>
		/// <param name="Left">
		///               Required. Any expression.
		///           </param>
		/// <param name="Right">
		///               Required. Any expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000544 RID: 1348 RVA: 0x0002BB54 File Offset: 0x0002AB54
		public static object ConcatenateObject(object Left, object Right)
		{
			IConvertible convertible = Left as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Left == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Right as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Right == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			if (typeCode == TypeCode.Object && Left is char[])
			{
				typeCode = TypeCode.String;
			}
			if (typeCode2 == TypeCode.Object && Right is char[])
			{
				typeCode2 = TypeCode.String;
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Concatenate, new object[]
				{
					Left,
					Right
				});
			}
			bool flag = typeCode == TypeCode.DBNull;
			bool flag2 = typeCode2 == TypeCode.DBNull;
			if (flag && flag2)
			{
				return Left;
			}
			if (flag & !flag2)
			{
				Left = "";
			}
			else if (flag2 & !flag)
			{
				Right = "";
			}
			return Conversions.ToString(Left) + Conversions.ToString(Right);
		}

		// Token: 0x04000421 RID: 1057
		internal static readonly object Boxed_ZeroDouble = 0.0;

		// Token: 0x04000422 RID: 1058
		internal static readonly object Boxed_ZeroSinge = 0f;

		// Token: 0x04000423 RID: 1059
		internal static readonly object Boxed_ZeroDecimal = 0m;

		// Token: 0x04000424 RID: 1060
		internal static readonly object Boxed_ZeroLong = 0L;

		// Token: 0x04000425 RID: 1061
		internal static readonly object Boxed_ZeroInteger = 0;

		// Token: 0x04000426 RID: 1062
		internal static readonly object Boxed_ZeroShort = 0;

		// Token: 0x04000427 RID: 1063
		internal static readonly object Boxed_ZeroULong = 0UL;

		// Token: 0x04000428 RID: 1064
		internal static readonly object Boxed_ZeroUInteger = 0U;

		// Token: 0x04000429 RID: 1065
		internal static readonly object Boxed_ZeroUShort = 0;

		// Token: 0x0400042A RID: 1066
		internal static readonly object Boxed_ZeroSByte = 0;

		// Token: 0x0400042B RID: 1067
		internal static readonly object Boxed_ZeroByte = 0;

		// Token: 0x0400042C RID: 1068
		private const int TCMAX = 19;

		// Token: 0x0200009D RID: 157
		private enum CompareClass
		{
			// Token: 0x0400042E RID: 1070
			Less = -1,
			// Token: 0x0400042F RID: 1071
			Equal,
			// Token: 0x04000430 RID: 1072
			Greater,
			// Token: 0x04000431 RID: 1073
			Unordered,
			// Token: 0x04000432 RID: 1074
			UserDefined,
			// Token: 0x04000433 RID: 1075
			Undefined
		}
	}
}
