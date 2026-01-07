using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated since Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200007F RID: 127
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class LateBinding
	{
		// Token: 0x060003DA RID: 986 RVA: 0x00017AE8 File Offset: 0x00016AE8
		private LateBinding()
		{
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00017AF0 File Offset: 0x00016AF0
		private static MemberInfo GetMostDerivedMemberInfo(IReflect objIReflect, string name, BindingFlags flags)
		{
			MemberInfo[] nonGenericMembers = LateBinding.GetNonGenericMembers(objIReflect.GetMember(name, flags));
			if (nonGenericMembers == null || nonGenericMembers.Length == 0)
			{
				return null;
			}
			MemberInfo memberInfo = nonGenericMembers[0];
			int num = 1;
			int upperBound = nonGenericMembers.GetUpperBound(0);
			checked
			{
				for (int i = num; i <= upperBound; i++)
				{
					if (nonGenericMembers[i].DeclaringType.IsSubclassOf(memberInfo.DeclaringType))
					{
						memberInfo = nonGenericMembers[i];
					}
				}
				return memberInfo;
			}
		}

		/// <summary>
		///               Returns a late-bound value from an object.
		///           </summary>
		/// <returns>
		///               If <paramref name="o" /> is an array, the value from <paramref name="o" /> at the location specified by <paramref name="args" />. If <paramref name="o" /> is an object, the return value of <paramref name="o" /> invoked by using the named parameters in <paramref name="paramnames" /> and their associated values in <paramref name="args" />.
		///           </returns>
		/// <param name="o">
		///               The object to return the value from.
		///           </param>
		/// <param name="objType">
		///               The type of the object.
		///           </param>
		/// <param name="name">
		///               The member name of <paramref name="o" /> to retrieve a value from.
		///           </param>
		/// <param name="args">
		///               An array of one or more index values that specify the location in <paramref name="o" /> if <paramref name="o" /> is a one-dimensional or multi-dimensional array, or argument values to pass to the object <paramref name="o" />.
		///           </param>
		/// <param name="paramnames">
		///               An array that contains the names of the parameters to which the values in the <paramref name="args" /> array are passed. 
		///           </param>
		/// <param name="CopyBack">
		///               An array of Boolean values, where True indicates that the associated parameter is passed ByRef.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060003DC RID: 988 RVA: 0x00017B4C File Offset: 0x00016B4C
		[DebuggerHidden]
		[DebuggerStepThrough]
		public static object LateGet(object o, Type objType, string name, object[] args, string[] paramnames, bool[] CopyBack)
		{
			BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.InvokeMethod | BindingFlags.GetProperty | BindingFlags.OptionalParamBinding;
			if (objType == null)
			{
				if (o == null)
				{
					throw ExceptionUtils.VbMakeException(91);
				}
				objType = o.GetType();
			}
			IReflect correctIReflect = LateBinding.GetCorrectIReflect(o, objType);
			if (name == null)
			{
				name = "";
			}
			if (objType.IsCOMObject)
			{
				LateBinding.CheckForClassExtendingCOMClass(objType);
			}
			else
			{
				MemberInfo mostDerivedMemberInfo = LateBinding.GetMostDerivedMemberInfo(correctIReflect, name, bindingFlags | BindingFlags.GetField);
				if (mostDerivedMemberInfo != null && mostDerivedMemberInfo.MemberType == MemberTypes.Field)
				{
					VBBinder.SecurityCheckForLateboundCalls(mostDerivedMemberInfo, objType, correctIReflect);
					object obj;
					if (objType != correctIReflect)
					{
						if (!((FieldInfo)mostDerivedMemberInfo).IsStatic)
						{
							if (!LateBinding.DoesTargetObjectMatch(o, mostDerivedMemberInfo))
							{
								obj = LateBinding.InvokeMemberOnIReflect(correctIReflect, mostDerivedMemberInfo, BindingFlags.GetField, o, null);
								goto IL_B0;
							}
						}
					}
					LateBinding.VerifyObjRefPresentForInstanceCall(o, mostDerivedMemberInfo);
					obj = ((FieldInfo)mostDerivedMemberInfo).GetValue(o);
					IL_B0:
					if (args == null || args.Length == 0)
					{
						return obj;
					}
					return LateBinding.LateIndexGet(obj, args, paramnames);
				}
			}
			VBBinder vbbinder = new VBBinder(CopyBack);
			object result;
			try
			{
				result = vbbinder.InvokeMember(name, bindingFlags, objType, correctIReflect, o, args, paramnames);
			}
			catch (Exception ex) when (LateBinding.IsMissingMemberException(ex))
			{
				if (objType.IsCOMObject || (args != null && args.Length > 0))
				{
					bindingFlags = (BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.InvokeMethod | BindingFlags.GetProperty | BindingFlags.OptionalParamBinding);
					if (!objType.IsCOMObject)
					{
						bindingFlags |= BindingFlags.GetField;
					}
					object obj3;
					try
					{
						obj3 = vbbinder.InvokeMember(name, bindingFlags, objType, correctIReflect, o, null, null);
					}
					catch (AccessViolationException ex2)
					{
						throw ex2;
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
					catch (Exception)
					{
						obj3 = null;
					}
					if (obj3 == null)
					{
						throw new MissingMemberException(Utils.GetResourceString("MissingMember_MemberNotFoundOnType2", new string[]
						{
							name,
							Utils.VBFriendlyName(objType, o)
						}));
					}
					try
					{
						return LateBinding.LateIndexGet(obj3, args, paramnames);
					}
					catch (Exception ex6) when ((LateBinding.IsMissingMemberException(ex6) && ex is MissingMemberException) ? 1 : 0)
					{
						throw ex;
					}
				}
				throw new MissingMemberException(Utils.GetResourceString("MissingMember_MemberNotFoundOnType2", new string[]
				{
					name,
					Utils.VBFriendlyName(objType, o)
				}));
			}
			catch (TargetInvocationException ex7)
			{
				throw ex7.InnerException;
			}
			return result;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00017DB0 File Offset: 0x00016DB0
		private static bool IsMissingMemberException(Exception ex)
		{
			if (ex is MissingMemberException)
			{
				return true;
			}
			if (ex is MemberAccessException)
			{
				return true;
			}
			COMException ex2 = ex as COMException;
			if (ex2 != null)
			{
				if (ex2.ErrorCode == -2147352570)
				{
					return true;
				}
				if (ex2.ErrorCode == -2146827850)
				{
					return true;
				}
			}
			else if (ex is TargetInvocationException && ex.InnerException is COMException && ((COMException)ex.InnerException).ErrorCode == -2147352559)
			{
				return true;
			}
			return false;
		}

		/// <summary>
		///               Sets a late-bound value of a member of an object, using the specified parameters.
		///           </summary>
		/// <param name="o">
		///               The object to set the member value for.
		///           </param>
		/// <param name="objType">
		///               The type of the object.
		///           </param>
		/// <param name="name">
		///               The member name to set.
		///           </param>
		/// <param name="args">
		///               An array of one or more parameter values to pass to the member of <paramref name="o" />.
		///           </param>
		/// <param name="paramnames">
		///               An array that contains the names of the parameters to which the values in the <paramref name="args" /> array are passed. 
		///           </param>
		/// <param name="OptimisticSet">True to suppress the exception thrown when the set member is not found.
		///           </param>
		/// <param name="RValueBase">True to identify <paramref name="o" /> as the result of a late-bound expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060003DE RID: 990 RVA: 0x00017E28 File Offset: 0x00016E28
		[DebuggerHidden]
		[DebuggerStepThrough]
		public static void LateSetComplex(object o, Type objType, string name, object[] args, string[] paramnames, bool OptimisticSet, bool RValueBase)
		{
			try
			{
				LateBinding.InternalLateSet(o, ref objType, name, args, paramnames, OptimisticSet, (CallType)0);
				if (RValueBase && objType.IsValueType)
				{
					throw new Exception(Utils.GetResourceString("RValueBaseForValueType", new string[]
					{
						Utils.VBFriendlyName(objType, o),
						Utils.VBFriendlyName(objType, o)
					}));
				}
			}
			catch (MissingMemberException obj) when (OptimisticSet)
			{
			}
		}

		/// <summary>
		///               Sets a late-bound value of a member of an object, using the specified parameters.
		///           </summary>
		/// <param name="o">
		///               The object to set the member value for.
		///           </param>
		/// <param name="objType">
		///               The type of the object.
		///           </param>
		/// <param name="name">
		///               The member name to set.
		///           </param>
		/// <param name="args">
		///               An array of one or parameter values to pass to the member of <paramref name="o" />.
		///           </param>
		/// <param name="paramnames">
		///               An array that contains the names of the parameters to which the values in the <paramref name="args" /> array are passed. 
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060003DF RID: 991 RVA: 0x00017EA8 File Offset: 0x00016EA8
		[DebuggerHidden]
		[DebuggerStepThrough]
		public static void LateSet(object o, Type objType, string name, object[] args, string[] paramnames)
		{
			LateBinding.InternalLateSet(o, ref objType, name, args, paramnames, false, (CallType)0);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00017EB8 File Offset: 0x00016EB8
		[DebuggerStepThrough]
		[DebuggerHidden]
		internal static void InternalLateSet(object o, ref Type objType, string name, object[] args, string[] paramnames, bool OptimisticSet, CallType UseCallType)
		{
			BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.OptionalParamBinding;
			if (objType == null)
			{
				if (o == null)
				{
					throw ExceptionUtils.VbMakeException(91);
				}
				objType = o.GetType();
			}
			IReflect correctIReflect = LateBinding.GetCorrectIReflect(o, objType);
			if (name == null)
			{
				name = "";
			}
			if (objType.IsCOMObject)
			{
				LateBinding.CheckForClassExtendingCOMClass(objType);
				if (UseCallType == CallType.Set)
				{
					bindingFlags |= BindingFlags.PutRefDispProperty;
					if (args[args.GetUpperBound(0)] == null)
					{
						args[args.GetUpperBound(0)] = new DispatchWrapper(null);
					}
				}
				else if (UseCallType == CallType.Let)
				{
					bindingFlags |= BindingFlags.PutDispProperty;
				}
				else
				{
					bindingFlags |= LateBinding.GetPropertyPutFlags(args[args.GetUpperBound(0)]);
				}
			}
			else
			{
				bindingFlags |= BindingFlags.SetProperty;
				MemberInfo mostDerivedMemberInfo = LateBinding.GetMostDerivedMemberInfo(correctIReflect, name, bindingFlags | BindingFlags.SetField);
				if (mostDerivedMemberInfo != null && mostDerivedMemberInfo.MemberType == MemberTypes.Field)
				{
					FieldInfo fieldInfo = (FieldInfo)mostDerivedMemberInfo;
					if (fieldInfo.IsInitOnly)
					{
						throw new MissingMemberException(Utils.GetResourceString("MissingMember_ReadOnlyField2", new string[]
						{
							name,
							Utils.VBFriendlyName(objType, o)
						}));
					}
					if (args == null || args.Length == 0)
					{
						throw new MissingMemberException(Utils.GetResourceString("MissingMember_MemberNotFoundOnType2", new string[]
						{
							name,
							Utils.VBFriendlyName(objType, o)
						}));
					}
					if (args.Length == 1)
					{
						object obj = args[0];
						VBBinder.SecurityCheckForLateboundCalls(fieldInfo, objType, correctIReflect);
						object obj2;
						if (obj == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = ObjectType.CTypeHelper(args[0], fieldInfo.FieldType);
						}
						if (objType != correctIReflect)
						{
							if (!fieldInfo.IsStatic)
							{
								if (!LateBinding.DoesTargetObjectMatch(o, fieldInfo))
								{
									LateBinding.InvokeMemberOnIReflect(correctIReflect, fieldInfo, BindingFlags.SetField, o, new object[]
									{
										obj2
									});
									return;
								}
							}
						}
						LateBinding.VerifyObjRefPresentForInstanceCall(o, fieldInfo);
						fieldInfo.SetValue(o, obj2);
						return;
					}
					if (args.Length > 1)
					{
						VBBinder.SecurityCheckForLateboundCalls(mostDerivedMemberInfo, objType, correctIReflect);
						object obj3 = null;
						if (objType != correctIReflect)
						{
							if (!((FieldInfo)mostDerivedMemberInfo).IsStatic)
							{
								if (!LateBinding.DoesTargetObjectMatch(o, mostDerivedMemberInfo))
								{
									obj3 = LateBinding.InvokeMemberOnIReflect(correctIReflect, mostDerivedMemberInfo, BindingFlags.GetField, o, new object[]
									{
										obj3
									});
									goto IL_211;
								}
							}
						}
						LateBinding.VerifyObjRefPresentForInstanceCall(o, mostDerivedMemberInfo);
						obj3 = ((FieldInfo)mostDerivedMemberInfo).GetValue(o);
						IL_211:
						LateBinding.LateIndexSet(obj3, args, paramnames);
						return;
					}
				}
			}
			VBBinder vbbinder = new VBBinder(null);
			checked
			{
				if (OptimisticSet && args.GetUpperBound(0) > 0)
				{
					BindingFlags bindingAttr = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.GetProperty | BindingFlags.OptionalParamBinding;
					Type[] array = new Type[args.GetUpperBound(0) - 1 + 1];
					int num = 0;
					int upperBound = array.GetUpperBound(0);
					for (int i = num; i <= upperBound; i++)
					{
						object obj4 = args[i];
						if (obj4 == null)
						{
							array[i] = null;
						}
						else
						{
							array[i] = obj4.GetType();
						}
					}
					try
					{
						PropertyInfo property = correctIReflect.GetProperty(name, bindingAttr, vbbinder, typeof(int), array, null);
						if (property == null || !property.CanWrite)
						{
							return;
						}
					}
					catch (MissingMemberException ex)
					{
						return;
					}
				}
				try
				{
					vbbinder.InvokeMember(name, bindingFlags, objType, correctIReflect, o, args, paramnames);
				}
				catch (Exception ex2) when (LateBinding.IsMissingMemberException(ex2))
				{
					if (args == null || args.Length <= 1)
					{
						throw new MissingMemberException(Utils.GetResourceString("MissingMember_MemberNotFoundOnType2", new string[]
						{
							name,
							Utils.VBFriendlyName(objType, o)
						}));
					}
					bindingFlags = (BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.GetProperty | BindingFlags.OptionalParamBinding);
					if (!objType.IsCOMObject)
					{
						bindingFlags |= BindingFlags.GetField;
					}
					object obj6;
					try
					{
						obj6 = vbbinder.InvokeMember(name, bindingFlags, objType, correctIReflect, o, null, null);
					}
					catch (Exception ex3) when ((LateBinding.IsMissingMemberException(ex3) && ex2 is MissingMemberException) ? 1 : 0)
					{
						throw ex2;
					}
					catch (AccessViolationException ex4)
					{
						throw ex4;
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
					catch (Exception ex8)
					{
						obj6 = null;
					}
					if (obj6 == null)
					{
						throw new MissingMemberException(Utils.GetResourceString("MissingMember_MemberNotFoundOnType2", new string[]
						{
							name,
							Utils.VBFriendlyName(objType, o)
						}));
					}
					try
					{
						LateBinding.LateIndexSet(obj6, args, paramnames);
					}
					catch (Exception ex9) when ((LateBinding.IsMissingMemberException(ex9) && ex2 is MissingMemberException) ? 1 : 0)
					{
						throw ex2;
					}
				}
				catch (TargetInvocationException ex10)
				{
					if (ex10.InnerException == null)
					{
						throw ex10;
					}
					if (!(ex10.InnerException is TargetParameterCountException))
					{
						throw ex10.InnerException;
					}
					if ((bindingFlags & BindingFlags.PutRefDispProperty) != BindingFlags.Default)
					{
						throw new MissingMemberException(Utils.GetResourceString("MissingMember_MemberSetNotFoundOnType2", new string[]
						{
							name,
							Utils.VBFriendlyName(objType, o)
						}));
					}
					throw new MissingMemberException(Utils.GetResourceString("MissingMember_MemberLetNotFoundOnType2", new string[]
					{
						name,
						Utils.VBFriendlyName(objType, o)
					}));
				}
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00018444 File Offset: 0x00017444
		private static void CheckForClassExtendingCOMClass(Type objType)
		{
			if (!objType.IsCOMObject)
			{
				return;
			}
			if (Operators.CompareString(objType.FullName, "System.__ComObject", false) == 0)
			{
				return;
			}
			if (Operators.CompareString(objType.BaseType.FullName, "System.__ComObject", false) == 0)
			{
				return;
			}
			throw new InvalidOperationException(Utils.GetResourceString("LateboundCallToInheritedComClass"));
		}

		/// <summary>
		///               Returns a late-bound value from an object, using the specified index or parameters.
		///           </summary>
		/// <returns>
		///               If <paramref name="o" /> is an array, the value from <paramref name="o" /> at the location specified by <paramref name="args" />. If <paramref name="o" /> is an object, the return value of <paramref name="o" /> invoked by using the named parameters in <paramref name="paramnames" /> and their associated values in <paramref name="args" />.
		///           </returns>
		/// <param name="o">
		///               The object to return the value from.
		///           </param>
		/// <param name="args">
		///               An array of one or more index values that specify the location in <paramref name="o" /> if <paramref name="o" /> is a one-dimensional or multi-dimensional array, or argument values to pass to the object <paramref name="o" />.
		///           </param>
		/// <param name="paramnames">
		///               An array that contains the names of the parameters to which the values in the <paramref name="args" /> array are passed. 
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060003E2 RID: 994 RVA: 0x00018498 File Offset: 0x00017498
		[DebuggerStepThrough]
		[DebuggerHidden]
		public static object LateIndexGet(object o, object[] args, string[] paramnames)
		{
			string bindToName = null;
			if (o == null)
			{
				throw ExceptionUtils.VbMakeException(91);
			}
			Type type = o.GetType();
			IReflect correctIReflect = LateBinding.GetCorrectIReflect(o, type);
			checked
			{
				if (!type.IsArray)
				{
					MethodBase[] array = null;
					BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.InvokeMethod | BindingFlags.GetProperty | BindingFlags.OptionalParamBinding;
					if (!type.IsCOMObject)
					{
						if (args == null || args.Length == 0)
						{
							bindingFlags |= BindingFlags.GetField;
						}
						MemberInfo[] defaultMembers = LateBinding.GetDefaultMembers(type, correctIReflect, ref bindToName);
						int num2;
						if (defaultMembers != null)
						{
							int num = 0;
							int upperBound = defaultMembers.GetUpperBound(0);
							for (int i = num; i <= upperBound; i++)
							{
								MemberInfo memberInfo = defaultMembers[i];
								if (memberInfo.MemberType == MemberTypes.Property)
								{
									memberInfo = ((PropertyInfo)memberInfo).GetGetMethod();
								}
								if (memberInfo != null && memberInfo.MemberType != MemberTypes.Field)
								{
									defaultMembers[num2] = memberInfo;
									num2++;
								}
							}
						}
						if (defaultMembers == null | num2 == 0)
						{
							throw new MissingMemberException(Utils.GetResourceString("MissingMember_NoDefaultMemberFound1", new string[]
							{
								Utils.VBFriendlyName(type, o)
							}));
						}
						array = new MethodBase[num2 - 1 + 1];
						int num3 = 0;
						int num4 = num2 - 1;
						for (int i = num3; i <= num4; i++)
						{
							try
							{
								array[i] = (MethodBase)defaultMembers[i];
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
							}
						}
					}
					else
					{
						LateBinding.CheckForClassExtendingCOMClass(type);
					}
					VBBinder vbbinder = new VBBinder(null);
					object result;
					try
					{
						if (type.IsCOMObject)
						{
							result = vbbinder.InvokeMember("", bindingFlags, type, correctIReflect, o, args, paramnames);
						}
						else
						{
							object objState = null;
							vbbinder.m_BindToName = bindToName;
							vbbinder.m_objType = type;
							MethodBase methodBase = vbbinder.BindToMethod(bindingFlags, array, ref args, null, null, paramnames, ref objState);
							VBBinder.SecurityCheckForLateboundCalls(methodBase, type, correctIReflect);
							object obj;
							if (type != correctIReflect)
							{
								if (!methodBase.IsStatic)
								{
									if (!LateBinding.DoesTargetObjectMatch(o, methodBase))
									{
										obj = LateBinding.InvokeMemberOnIReflect(correctIReflect, methodBase, BindingFlags.InvokeMethod, o, args);
										goto IL_27A;
									}
								}
							}
							LateBinding.VerifyObjRefPresentForInstanceCall(o, methodBase);
							obj = methodBase.Invoke(o, args);
							IL_27A:
							vbbinder.ReorderArgumentArray(ref args, objState);
							result = obj;
						}
					}
					catch (Exception ex5) when (LateBinding.IsMissingMemberException(ex5))
					{
						throw new MissingMemberException(Utils.GetResourceString("MissingMember_NoDefaultMemberFound1", new string[]
						{
							Utils.VBFriendlyName(type, o)
						}));
					}
					catch (TargetInvocationException ex6)
					{
						throw ex6.InnerException;
					}
					return result;
				}
				if (paramnames != null && paramnames.Length != 0)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidNamedArgs"));
				}
				Array array2 = (Array)o;
				int num5 = args.Length;
				if (num5 != array2.Rank)
				{
					throw new RankException();
				}
				if (num5 == 1)
				{
					return array2.GetValue(Conversions.ToInteger(args[0]));
				}
				if (num5 == 2)
				{
					return array2.GetValue(Conversions.ToInteger(args[0]), Conversions.ToInteger(args[1]));
				}
				int[] array3 = new int[num5 - 1 + 1];
				int num6 = 0;
				int num7 = num5 - 1;
				for (int j = num6; j <= num7; j++)
				{
					array3[j] = Conversions.ToInteger(args[j]);
				}
				return array2.GetValue(array3);
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000187C8 File Offset: 0x000177C8
		private static MemberInfo[] GetDefaultMembers(Type typ, IReflect objIReflect, ref string DefaultName)
		{
			MemberInfo[] array;
			if (typ == objIReflect)
			{
				object[] customAttributes;
				for (;;)
				{
					customAttributes = typ.GetCustomAttributes(typeof(DefaultMemberAttribute), false);
					if (customAttributes != null && customAttributes.Length != 0)
					{
						break;
					}
					typ = typ.BaseType;
					if (typ == null)
					{
						goto Block_4;
					}
				}
				DefaultName = ((DefaultMemberAttribute)customAttributes[0]).MemberName;
				array = typ.GetMember(DefaultName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
				array = LateBinding.GetNonGenericMembers(array);
				if (array == null || array.Length == 0)
				{
					DefaultName = "";
					return null;
				}
				return array;
				Block_4:
				DefaultName = "";
				return null;
			}
			array = objIReflect.GetMember("", BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			array = LateBinding.GetNonGenericMembers(array);
			if (array == null || array.Length == 0)
			{
				DefaultName = "";
				return null;
			}
			DefaultName = array[0].Name;
			return array;
		}

		/// <summary>
		///               Sets a late-bound value of an object, using the specified parameters.
		///           </summary>
		/// <param name="o">
		///               The object to set the value for.
		///           </param>
		/// <param name="args">
		///               An array of one or more parameter values to pass to the object <paramref name="o" />.
		///           </param>
		/// <param name="paramnames">
		///               An array that contains the names of the parameters to which the values in the <paramref name="args" /> array are passed. 
		///           </param>
		/// <param name="OptimisticSet">True to suppress the exception thrown when the set member is not found.
		///           </param>
		/// <param name="RValueBase">True to identify <paramref name="o" /> as the result of a late-bound expression.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060003E4 RID: 996 RVA: 0x00018870 File Offset: 0x00017870
		[DebuggerHidden]
		[DebuggerStepThrough]
		public static void LateIndexSetComplex(object o, object[] args, string[] paramnames, bool OptimisticSet, bool RValueBase)
		{
			try
			{
				LateBinding.LateIndexSet(o, args, paramnames);
				if (RValueBase && o.GetType().IsValueType)
				{
					throw new Exception(Utils.GetResourceString("RValueBaseForValueType", new string[]
					{
						o.GetType().Name,
						o.GetType().Name
					}));
				}
			}
			catch (MissingMemberException obj) when (OptimisticSet)
			{
			}
		}

		/// <summary>
		///               Sets a late-bound value of an object, using the specified parameters.
		///           </summary>
		/// <param name="o">
		///               The object to set the value for.
		///           </param>
		/// <param name="args">
		///               An array of one or more index values that specify the location in <paramref name="o" /> if <paramref name="o" /> is a one-dimensional or multi-dimensional array, or argument values to pass to the object <paramref name="o" />.
		///           </param>
		/// <param name="paramnames">
		///               An array that contains the names of the parameters to which the values in the <paramref name="args" /> array are passed. 
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060003E5 RID: 997 RVA: 0x000188F4 File Offset: 0x000178F4
		[DebuggerStepThrough]
		[DebuggerHidden]
		public static void LateIndexSet(object o, object[] args, string[] paramnames)
		{
			string bindToName = null;
			if (o == null)
			{
				throw ExceptionUtils.VbMakeException(91);
			}
			Type type = o.GetType();
			IReflect correctIReflect = LateBinding.GetCorrectIReflect(o, type);
			checked
			{
				if (type.IsArray)
				{
					if (paramnames != null && paramnames.Length != 0)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_InvalidNamedArgs"));
					}
					Array array = (Array)o;
					int num = args.Length - 1;
					object obj = args[num];
					if (obj != null)
					{
						Type elementType = type.GetElementType();
						if (obj.GetType() != elementType)
						{
							obj = ObjectType.CTypeHelper(obj, elementType);
						}
					}
					if (num != array.Rank)
					{
						throw new RankException();
					}
					if (num == 1)
					{
						array.SetValue(obj, Conversions.ToInteger(args[0]));
					}
					else if (num == 2)
					{
						array.SetValue(obj, Conversions.ToInteger(args[0]), Conversions.ToInteger(args[1]));
					}
					else
					{
						int[] array2 = new int[num - 1 + 1];
						int num2 = 0;
						int num3 = num - 1;
						for (int i = num2; i <= num3; i++)
						{
							array2[i] = Conversions.ToInteger(args[i]);
						}
						array.SetValue(obj, array2);
					}
				}
				else
				{
					MethodBase[] array3 = null;
					BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.OptionalParamBinding;
					if (type.IsCOMObject)
					{
						LateBinding.CheckForClassExtendingCOMClass(type);
						bindingFlags |= LateBinding.GetPropertyPutFlags(args[args.GetUpperBound(0)]);
					}
					else
					{
						bindingFlags |= BindingFlags.SetProperty;
						if (args.Length == 1)
						{
							bindingFlags |= BindingFlags.SetField;
						}
						MemberInfo[] defaultMembers = LateBinding.GetDefaultMembers(type, correctIReflect, ref bindToName);
						int num5;
						if (defaultMembers != null)
						{
							int num4 = 0;
							int upperBound = defaultMembers.GetUpperBound(0);
							for (int j = num4; j <= upperBound; j++)
							{
								MemberInfo memberInfo = defaultMembers[j];
								if (memberInfo.MemberType == MemberTypes.Property)
								{
									memberInfo = ((PropertyInfo)memberInfo).GetSetMethod();
								}
								if (memberInfo != null && memberInfo.MemberType != MemberTypes.Field)
								{
									defaultMembers[num5] = memberInfo;
									num5++;
								}
							}
						}
						if (defaultMembers == null | num5 == 0)
						{
							throw new MissingMemberException(Utils.GetResourceString("MissingMember_NoDefaultMemberFound1", new string[]
							{
								Utils.VBFriendlyName(type, o)
							}));
						}
						array3 = new MethodBase[num5 - 1 + 1];
						int num6 = 0;
						int num7 = num5 - 1;
						for (int j = num6; j <= num7; j++)
						{
							try
							{
								array3[j] = (MethodBase)defaultMembers[j];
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
					}
					VBBinder vbbinder = new VBBinder(null);
					try
					{
						if (type.IsCOMObject)
						{
							vbbinder.InvokeMember("", bindingFlags, type, correctIReflect, o, args, paramnames);
						}
						else
						{
							object objState = null;
							vbbinder.m_BindToName = bindToName;
							vbbinder.m_objType = type;
							MethodBase methodBase = vbbinder.BindToMethod(bindingFlags, array3, ref args, null, null, paramnames, ref objState);
							VBBinder.SecurityCheckForLateboundCalls(methodBase, type, correctIReflect);
							if (type != correctIReflect)
							{
								if (!methodBase.IsStatic)
								{
									if (!LateBinding.DoesTargetObjectMatch(o, methodBase))
									{
										LateBinding.InvokeMemberOnIReflect(correctIReflect, methodBase, BindingFlags.InvokeMethod, o, args);
										goto IL_2BF;
									}
								}
							}
							LateBinding.VerifyObjRefPresentForInstanceCall(o, methodBase);
							methodBase.Invoke(o, args);
							IL_2BF:
							vbbinder.ReorderArgumentArray(ref args, objState);
						}
					}
					catch (Exception ex4) when (LateBinding.IsMissingMemberException(ex4))
					{
						throw new MissingMemberException(Utils.GetResourceString("MissingMember_NoDefaultMemberFound1", new string[]
						{
							Utils.VBFriendlyName(type, o)
						}));
					}
					catch (TargetInvocationException ex5)
					{
						throw ex5.InnerException;
					}
				}
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00018C64 File Offset: 0x00017C64
		private static BindingFlags GetPropertyPutFlags(object NewValue)
		{
			if (NewValue == null)
			{
				return BindingFlags.SetProperty;
			}
			if (!(NewValue is ValueType))
			{
				if (!(NewValue is string))
				{
					if (!(NewValue is DBNull))
					{
						if (!(NewValue is Missing))
						{
							if (!(NewValue is Array))
							{
								if (!(NewValue is CurrencyWrapper))
								{
									return BindingFlags.PutRefDispProperty;
								}
							}
						}
					}
				}
			}
			return BindingFlags.PutDispProperty;
		}

		/// <summary>
		///               Performs a late-bound call to an object method.
		///           </summary>
		/// <param name="o">
		///               The object to call a method on.
		///           </param>
		/// <param name="objType">
		///               The type of the object.
		///           </param>
		/// <param name="name">
		///               The method name of <paramref name="o" /> to call.
		///           </param>
		/// <param name="args">
		///               An array of parameter values to pass to the method.
		///           </param>
		/// <param name="paramnames">
		///               An array that contains the names of the parameters to which the values in the <paramref name="args" /> array are passed. 
		///           </param>
		/// <param name="CopyBack">
		///               An array of Boolean values, where True indicates that the associated parameter is passed ByRef.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x060003E7 RID: 999 RVA: 0x00018CC0 File Offset: 0x00017CC0
		[DebuggerStepThrough]
		[DebuggerHidden]
		public static void LateCall(object o, Type objType, string name, object[] args, string[] paramnames, bool[] CopyBack)
		{
			LateBinding.InternalLateCall(o, objType, name, args, paramnames, CopyBack, true);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00018CD4 File Offset: 0x00017CD4
		[DebuggerStepThrough]
		[DebuggerHidden]
		internal static object InternalLateCall(object o, Type objType, string name, object[] args, string[] paramnames, bool[] CopyBack, bool IgnoreReturn)
		{
			BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.InvokeMethod | BindingFlags.OptionalParamBinding;
			if (IgnoreReturn)
			{
				bindingFlags |= BindingFlags.IgnoreReturn;
			}
			if (objType == null)
			{
				if (o == null)
				{
					throw ExceptionUtils.VbMakeException(91);
				}
				objType = o.GetType();
			}
			IReflect correctIReflect = LateBinding.GetCorrectIReflect(o, objType);
			if (objType.IsCOMObject)
			{
				LateBinding.CheckForClassExtendingCOMClass(objType);
			}
			if (name == null)
			{
				name = "";
			}
			VBBinder vbbinder = new VBBinder(CopyBack);
			if (!objType.IsCOMObject)
			{
				MemberInfo[] membersByName = LateBinding.GetMembersByName(correctIReflect, name, bindingFlags);
				if (membersByName == null || membersByName.Length == 0)
				{
					throw new MissingMemberException(Utils.GetResourceString("MissingMember_MemberNotFoundOnType2", new string[]
					{
						name,
						Utils.VBFriendlyName(objType, o)
					}));
				}
				if (LateBinding.MemberIsField(membersByName))
				{
					throw new ArgumentException(Utils.GetResourceString("ExpressionNotProcedure", new string[]
					{
						name,
						Utils.VBFriendlyName(objType, o)
					}));
				}
				if (membersByName.Length == 1 && (paramnames == null || paramnames.Length == 0))
				{
					MemberInfo memberInfo = membersByName[0];
					if (memberInfo.MemberType == MemberTypes.Property)
					{
						memberInfo = ((PropertyInfo)memberInfo).GetGetMethod();
						if (memberInfo == null)
						{
							throw new MissingMemberException(Utils.GetResourceString("MissingMember_MemberNotFoundOnType2", new string[]
							{
								name,
								Utils.VBFriendlyName(objType, o)
							}));
						}
					}
					MethodBase methodBase = (MethodBase)memberInfo;
					ParameterInfo[] parameters = methodBase.GetParameters();
					int num = args.Length;
					int num2 = parameters.Length;
					if (num2 == num)
					{
						if (num2 == 0)
						{
							return LateBinding.FastCall(o, methodBase, parameters, args, objType, correctIReflect);
						}
						if (CopyBack == null && LateBinding.NoByrefs(parameters))
						{
							ParameterInfo parameterInfo = parameters[checked(num2 - 1)];
							if (!parameterInfo.ParameterType.IsArray)
							{
								return LateBinding.FastCall(o, methodBase, parameters, args, objType, correctIReflect);
							}
							object[] customAttributes = parameterInfo.GetCustomAttributes(typeof(ParamArrayAttribute), false);
							if (customAttributes == null || customAttributes.Length == 0)
							{
								return LateBinding.FastCall(o, methodBase, parameters, args, objType, correctIReflect);
							}
						}
					}
				}
			}
			object result;
			try
			{
				result = vbbinder.InvokeMember(name, bindingFlags, objType, correctIReflect, o, args, paramnames);
			}
			catch (MissingMemberException ex)
			{
				throw;
			}
			catch (Exception ex2) when (LateBinding.IsMissingMemberException(ex2))
			{
				throw new MissingMemberException(Utils.GetResourceString("MissingMember_MemberNotFoundOnType2", new string[]
				{
					name,
					Utils.VBFriendlyName(objType, o)
				}));
			}
			catch (TargetInvocationException ex3)
			{
				throw ex3.InnerException;
			}
			return result;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00018F38 File Offset: 0x00017F38
		private static bool NoByrefs(ParameterInfo[] parameters)
		{
			int num = 0;
			checked
			{
				int num2 = parameters.Length - 1;
				for (int i = num; i <= num2; i++)
				{
					if (parameters[i].ParameterType.IsByRef)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00018F6C File Offset: 0x00017F6C
		[DebuggerHidden]
		[DebuggerStepThrough]
		private static object FastCall(object o, MethodBase method, ParameterInfo[] Parameters, object[] args, Type objType, IReflect objIReflect)
		{
			int num = 0;
			int upperBound = args.GetUpperBound(0);
			checked
			{
				for (int i = num; i <= upperBound; i++)
				{
					ParameterInfo parameterInfo = Parameters[i];
					object obj = args[i];
					if (obj is Missing && parameterInfo.IsOptional)
					{
						obj = parameterInfo.DefaultValue;
					}
					args[i] = ObjectType.CTypeHelper(obj, parameterInfo.ParameterType);
				}
				VBBinder.SecurityCheckForLateboundCalls(method, objType, objIReflect);
				if (objType != objIReflect)
				{
					if (!method.IsStatic)
					{
						if (!LateBinding.DoesTargetObjectMatch(o, method))
						{
							return LateBinding.InvokeMemberOnIReflect(objIReflect, method, BindingFlags.InvokeMethod, o, args);
						}
					}
				}
				LateBinding.VerifyObjRefPresentForInstanceCall(o, method);
				return method.Invoke(o, args);
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00019000 File Offset: 0x00018000
		private static MemberInfo[] GetMembersByName(IReflect objIReflect, string name, BindingFlags flags)
		{
			MemberInfo[] nonGenericMembers = LateBinding.GetNonGenericMembers(objIReflect.GetMember(name, flags));
			if (nonGenericMembers != null && nonGenericMembers.Length == 0)
			{
				return null;
			}
			return nonGenericMembers;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00019028 File Offset: 0x00018028
		private static bool MemberIsField(MemberInfo[] mi)
		{
			int num = 0;
			int upperBound = mi.GetUpperBound(0);
			checked
			{
				for (int i = num; i <= upperBound; i++)
				{
					MemberInfo memberInfo = mi[i];
					if (memberInfo != null)
					{
						if (memberInfo.MemberType == MemberTypes.Field)
						{
							int num2 = 0;
							int upperBound2 = mi.GetUpperBound(0);
							for (int j = num2; j <= upperBound2; j++)
							{
								if (i != j && mi[j] != null && memberInfo.DeclaringType.IsSubclassOf(mi[j].DeclaringType))
								{
									mi[j] = null;
								}
							}
						}
					}
				}
				foreach (MemberInfo memberInfo in mi)
				{
					MemberInfo memberInfo;
					if (memberInfo != null && memberInfo.MemberType != MemberTypes.Field)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x000190C0 File Offset: 0x000180C0
		internal static bool DoesTargetObjectMatch(object Value, MemberInfo Member)
		{
			return Value == null || Member.DeclaringType.IsAssignableFrom(Value.GetType());
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x000190E8 File Offset: 0x000180E8
		internal static object InvokeMemberOnIReflect(IReflect objIReflect, MemberInfo member, BindingFlags flags, object target, object[] args)
		{
			VBBinder vbbinder = new VBBinder(null);
			vbbinder.CacheMember(member);
			return objIReflect.InvokeMember(member.Name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.OptionalParamBinding | flags, vbbinder, target, args, null, null, null);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00019120 File Offset: 0x00018120
		private static IReflect GetCorrectIReflect(object o, Type objType)
		{
			if (o != null && !objType.IsCOMObject && !RemotingServices.IsTransparentProxy(o) && !(o is Type))
			{
				IReflect reflect = o as IReflect;
				if (reflect != null)
				{
					return reflect;
				}
			}
			return objType;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00019158 File Offset: 0x00018158
		internal static void VerifyObjRefPresentForInstanceCall(object Value, MemberInfo Member)
		{
			if (Value == null)
			{
				bool flag = true;
				switch (Member.MemberType)
				{
				case MemberTypes.Constructor:
					flag = ((ConstructorInfo)Member).IsStatic;
					break;
				case MemberTypes.Field:
					flag = ((FieldInfo)Member).IsStatic;
					break;
				case MemberTypes.Method:
					flag = ((MethodInfo)Member).IsStatic;
					break;
				}
				if (!flag)
				{
					throw new NullReferenceException(Utils.GetResourceString("NullReference_InstanceReqToAccessMember1", new string[]
					{
						Utils.MemberToString(Member)
					}));
				}
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001920C File Offset: 0x0001820C
		internal static MemberInfo[] GetNonGenericMembers(MemberInfo[] Members)
		{
			checked
			{
				if (Members != null && Members.Length > 0)
				{
					int num = 0;
					int num2 = 0;
					int upperBound = Members.GetUpperBound(0);
					for (int i = num2; i <= upperBound; i++)
					{
						if (LateBinding.LegacyIsGeneric(Members[i]))
						{
							Members[i] = null;
						}
						else
						{
							num++;
						}
					}
					if (num == Members.GetUpperBound(0) + 1)
					{
						return Members;
					}
					if (num > 0)
					{
						MemberInfo[] array = new MemberInfo[num - 1 + 1];
						int num3 = 0;
						int num4 = 0;
						int upperBound2 = Members.GetUpperBound(0);
						for (int j = num4; j <= upperBound2; j++)
						{
							if (Members[j] != null)
							{
								array[num3] = Members[j];
								num3++;
							}
						}
						return array;
					}
				}
				return null;
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x000192A4 File Offset: 0x000182A4
		internal static bool LegacyIsGeneric(MemberInfo Member)
		{
			MethodBase methodBase = Member as MethodBase;
			return methodBase != null && methodBase.IsGenericMethod;
		}

		// Token: 0x04000355 RID: 853
		private const CallType DefaultCallType = (CallType)0;

		// Token: 0x04000356 RID: 854
		private const BindingFlags VBLateBindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy | BindingFlags.OptionalParamBinding;
	}
}
