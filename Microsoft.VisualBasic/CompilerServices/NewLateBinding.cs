using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class provides helpers that the Visual Basic compiler uses for late binding calls; it is not meant to be called directly from your code.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000097 RID: 151
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class NewLateBinding
	{
		// Token: 0x0600042E RID: 1070 RVA: 0x0001AEB4 File Offset: 0x00019EB4
		private NewLateBinding()
		{
		}

		/// <summary>
		///               Indicates whether a call requires late-bound evaluation. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <returns>
		///               A Boolean value that indicates whether the expression requires late-bound evaluation.
		///           </returns>
		/// <param name="instance">
		///               An instance of the call object exposing the property or method.
		///           </param>
		/// <param name="type">
		///               The type of the call object.
		///           </param>
		/// <param name="memberName">
		///               The name of the property or method on the call object.
		///           </param>
		/// <param name="arguments">
		///               An array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <param name="allowFunctionEvaluation">
		///               A Boolean value that specifies whether to allow function evaluation.
		///           </param>
		/// <param name="allowPropertyEvaluation">
		///               A Boolean value that specifies whether to allow property evaluation.
		///           </param>
		// Token: 0x0600042F RID: 1071 RVA: 0x0001AEBC File Offset: 0x00019EBC
		[DebuggerHidden]
		[DebuggerStepThrough]
		public static bool LateCanEvaluate(object instance, Type type, string memberName, object[] arguments, bool allowFunctionEvaluation, bool allowPropertyEvaluation)
		{
			Symbols.Container container;
			if (type != null)
			{
				container = new Symbols.Container(type);
			}
			else
			{
				container = new Symbols.Container(instance);
			}
			MemberInfo[] members = container.GetMembers(ref memberName, false);
			if (members.Length == 0)
			{
				return true;
			}
			if (members[0].MemberType == MemberTypes.Field)
			{
				if (arguments.Length == 0)
				{
					return true;
				}
				object fieldValue = container.GetFieldValue((FieldInfo)members[0]);
				container = new Symbols.Container(fieldValue);
				return container.IsArray || allowPropertyEvaluation;
			}
			else
			{
				if (members[0].MemberType == MemberTypes.Method)
				{
					return allowFunctionEvaluation;
				}
				return members[0].MemberType != MemberTypes.Property || allowPropertyEvaluation;
			}
		}

		/// <summary>
		///               Executes a late-bound method or function call. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <returns>
		///               An instance of the call object.
		///           </returns>
		/// <param name="Instance">
		///               An instance of the call object exposing the property or method.
		///           </param>
		/// <param name="Type">
		///               The type of the call object.
		///           </param>
		/// <param name="MemberName">
		///               The name of the property or method on the call object.
		///           </param>
		/// <param name="Arguments">
		///               An array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <param name="ArgumentNames">
		///               An array of argument names.
		///           </param>
		/// <param name="TypeArguments">
		///               An array of argument types; used only for generic calls to pass argument types.
		///           </param>
		/// <param name="CopyBack">
		///               An array of Boolean values that the late binder uses to communicate back to the call site which arguments match ByRef parameters. Each True value indicates that the arguments matched and should be copied out after the call to LateCall is complete.
		///           </param>
		/// <param name="IgnoreReturn">
		///               A Boolean value indicating whether or not the return value can be ignored.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000430 RID: 1072 RVA: 0x0001AF44 File Offset: 0x00019F44
		[DebuggerStepThrough]
		[DebuggerHidden]
		public static object LateCall(object Instance, Type Type, string MemberName, object[] Arguments, string[] ArgumentNames, Type[] TypeArguments, bool[] CopyBack, bool IgnoreReturn)
		{
			if (Arguments == null)
			{
				Arguments = Symbols.NoArguments;
			}
			if (ArgumentNames == null)
			{
				ArgumentNames = Symbols.NoArgumentNames;
			}
			if (TypeArguments == null)
			{
				TypeArguments = Symbols.NoTypeArguments;
			}
			Symbols.Container container;
			if (Type != null)
			{
				container = new Symbols.Container(Type);
			}
			else
			{
				container = new Symbols.Container(Instance);
			}
			if (container.IsCOMObject)
			{
				return LateBinding.InternalLateCall(Instance, Type, MemberName, Arguments, ArgumentNames, CopyBack, IgnoreReturn);
			}
			BindingFlags bindingFlags = BindingFlags.InvokeMethod | BindingFlags.GetProperty;
			if (IgnoreReturn)
			{
				bindingFlags |= BindingFlags.IgnoreReturn;
			}
			OverloadResolution.ResolutionFailure resolutionFailure;
			return NewLateBinding.CallMethod(container, MemberName, Arguments, ArgumentNames, TypeArguments, CopyBack, bindingFlags, true, ref resolutionFailure);
		}

		/// <summary>
		///               Executes a late-bound property get or field access call. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <returns>
		///               An instance of the call object.
		///           </returns>
		/// <param name="Instance">
		///               An instance of the call object exposing the property or method.
		///           </param>
		/// <param name="Arguments">
		///               An array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <param name="ArgumentNames">
		///               An array of argument names.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000431 RID: 1073 RVA: 0x0001AFC0 File Offset: 0x00019FC0
		[DebuggerHidden]
		[DebuggerStepThrough]
		public static object LateIndexGet(object Instance, object[] Arguments, string[] ArgumentNames)
		{
			OverloadResolution.ResolutionFailure resolutionFailure;
			return NewLateBinding.InternalLateIndexGet(Instance, Arguments, ArgumentNames, true, ref resolutionFailure);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001AFD8 File Offset: 0x00019FD8
		internal static object InternalLateIndexGet(object Instance, object[] Arguments, string[] ArgumentNames, bool ReportErrors, ref OverloadResolution.ResolutionFailure Failure)
		{
			Failure = OverloadResolution.ResolutionFailure.None;
			if (Arguments == null)
			{
				Arguments = Symbols.NoArguments;
			}
			if (ArgumentNames == null)
			{
				ArgumentNames = Symbols.NoArgumentNames;
			}
			Symbols.Container container = new Symbols.Container(Instance);
			if (container.IsCOMObject)
			{
				return LateBinding.LateIndexGet(Instance, Arguments, ArgumentNames);
			}
			if (!container.IsArray)
			{
				return NewLateBinding.CallMethod(container, "", Arguments, ArgumentNames, Symbols.NoTypeArguments, null, BindingFlags.InvokeMethod | BindingFlags.GetProperty, ReportErrors, ref Failure);
			}
			if (ArgumentNames.Length <= 0)
			{
				return container.GetArrayValue(Arguments);
			}
			Failure = OverloadResolution.ResolutionFailure.InvalidArgument;
			if (ReportErrors)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidNamedArgs"));
			}
			return null;
		}

		/// <summary>
		///               Executes a late-bound property get or field access call. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <returns>
		///               An instance of the call object.
		///           </returns>
		/// <param name="Instance">
		///               An instance of the call object exposing the property or method.
		///           </param>
		/// <param name="Type">
		///               The type of the call object.
		///           </param>
		/// <param name="MemberName">
		///               The name of the property or method on the call object.
		///           </param>
		/// <param name="Arguments">
		///               An array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <param name="ArgumentNames">
		///               An array of argument names.
		///           </param>
		/// <param name="TypeArguments">
		///               An array of argument types; used only for generic calls to pass argument types.
		///           </param>
		/// <param name="CopyBack">
		///               An array of Boolean values that the late binder uses to communicate back to the call site which arguments match ByRef parameters. Each True value indicates that the arguments matched and should be copied out after the call to LateCall is complete.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000433 RID: 1075 RVA: 0x0001B060 File Offset: 0x0001A060
		[DebuggerHidden]
		[DebuggerStepThrough]
		public static object LateGet(object Instance, Type Type, string MemberName, object[] Arguments, string[] ArgumentNames, Type[] TypeArguments, bool[] CopyBack)
		{
			if (Arguments == null)
			{
				Arguments = Symbols.NoArguments;
			}
			if (ArgumentNames == null)
			{
				ArgumentNames = Symbols.NoArgumentNames;
			}
			if (TypeArguments == null)
			{
				TypeArguments = Symbols.NoTypeArguments;
			}
			Symbols.Container container;
			if (Type != null)
			{
				container = new Symbols.Container(Type);
			}
			else
			{
				container = new Symbols.Container(Instance);
			}
			BindingFlags bindingFlags = BindingFlags.InvokeMethod | BindingFlags.GetProperty;
			if (container.IsCOMObject)
			{
				return LateBinding.LateGet(Instance, Type, MemberName, Arguments, ArgumentNames, CopyBack);
			}
			MemberInfo[] members = container.GetMembers(ref MemberName, true);
			if (members[0].MemberType == MemberTypes.Field)
			{
				if (TypeArguments.Length > 0)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
				}
				object fieldValue = container.GetFieldValue((FieldInfo)members[0]);
				if (Arguments.Length == 0)
				{
					return fieldValue;
				}
				return NewLateBinding.LateIndexGet(fieldValue, Arguments, ArgumentNames);
			}
			else
			{
				if (ArgumentNames.Length > Arguments.Length || (CopyBack != null && CopyBack.Length != Arguments.Length))
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
				}
				OverloadResolution.ResolutionFailure resolutionFailure;
				Symbols.Method method = NewLateBinding.ResolveCall(container, MemberName, members, Arguments, ArgumentNames, TypeArguments, bindingFlags, false, ref resolutionFailure);
				if (resolutionFailure == OverloadResolution.ResolutionFailure.None)
				{
					return container.InvokeMethod(method, Arguments, CopyBack, bindingFlags);
				}
				if (Arguments.Length > 0)
				{
					method = NewLateBinding.ResolveCall(container, MemberName, members, Symbols.NoArguments, Symbols.NoArgumentNames, TypeArguments, bindingFlags, false, ref resolutionFailure);
					if (resolutionFailure == OverloadResolution.ResolutionFailure.None)
					{
						object obj = container.InvokeMethod(method, Symbols.NoArguments, null, bindingFlags);
						if (obj == null)
						{
							throw new MissingMemberException(Utils.GetResourceString("IntermediateLateBoundNothingResult1", new string[]
							{
								method.ToString(),
								container.VBFriendlyName
							}));
						}
						obj = NewLateBinding.InternalLateIndexGet(obj, Arguments, ArgumentNames, false, ref resolutionFailure);
						if (resolutionFailure == OverloadResolution.ResolutionFailure.None)
						{
							return obj;
						}
					}
				}
				NewLateBinding.ResolveCall(container, MemberName, members, Arguments, ArgumentNames, TypeArguments, bindingFlags, true, ref resolutionFailure);
				throw new InternalErrorException();
			}
		}

		/// <summary>
		///               Executes a late-bound property set or field write call. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <param name="Instance">
		///               An instance of the call object exposing the property or method.
		///           </param>
		/// <param name="Arguments">
		///               An array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <param name="ArgumentNames">
		///               An array of argument names.
		///           </param>
		/// <param name="OptimisticSet">
		///               A Boolean value used to determine whether the set operation will work. Set to True when you believe that an intermediate value has been set in the property or field; otherwise False.
		///           </param>
		/// <param name="RValueBase">
		///               A Boolean value that specifies when the base reference of the late reference is an RValue. Set to True when the base reference of the late reference is an RValue; this allows you to generate a run-time exception for late assignments to fields of RValues of value types. Otherwise, set to False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000434 RID: 1076 RVA: 0x0001B1F4 File Offset: 0x0001A1F4
		[DebuggerHidden]
		[DebuggerStepThrough]
		public static void LateIndexSetComplex(object Instance, object[] Arguments, string[] ArgumentNames, bool OptimisticSet, bool RValueBase)
		{
			if (Arguments == null)
			{
				Arguments = Symbols.NoArguments;
			}
			if (ArgumentNames == null)
			{
				ArgumentNames = Symbols.NoArgumentNames;
			}
			Symbols.Container container = new Symbols.Container(Instance);
			if (container.IsArray)
			{
				if (ArgumentNames.Length > 0)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidNamedArgs"));
				}
				container.SetArrayValue(Arguments);
				return;
			}
			else
			{
				if (ArgumentNames.Length > Arguments.Length)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
				}
				if (Arguments.Length < 1)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
				}
				string methodName = "";
				if (container.IsCOMObject)
				{
					LateBinding.LateIndexSetComplex(Instance, Arguments, ArgumentNames, OptimisticSet, RValueBase);
					return;
				}
				BindingFlags bindingFlags = BindingFlags.SetProperty;
				MemberInfo[] members = container.GetMembers(ref methodName, true);
				OverloadResolution.ResolutionFailure resolutionFailure;
				Symbols.Method targetProcedure = NewLateBinding.ResolveCall(container, methodName, members, Arguments, ArgumentNames, Symbols.NoTypeArguments, bindingFlags, false, ref resolutionFailure);
				if (resolutionFailure == OverloadResolution.ResolutionFailure.None)
				{
					if (RValueBase && container.IsValueType)
					{
						throw new Exception(Utils.GetResourceString("RValueBaseForValueType", new string[]
						{
							container.VBFriendlyName,
							container.VBFriendlyName
						}));
					}
					container.InvokeMethod(targetProcedure, Arguments, null, bindingFlags);
					return;
				}
				else
				{
					if (OptimisticSet)
					{
						return;
					}
					NewLateBinding.ResolveCall(container, methodName, members, Arguments, ArgumentNames, Symbols.NoTypeArguments, bindingFlags, true, ref resolutionFailure);
					throw new InternalErrorException();
				}
			}
		}

		/// <summary>
		///               Executes a late-bound property set or field write call. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <param name="Instance">
		///               An instance of the call object exposing the property or method.
		///           </param>
		/// <param name="Arguments">
		///               An array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <param name="ArgumentNames">
		///               An array of argument names.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000435 RID: 1077 RVA: 0x0001B31C File Offset: 0x0001A31C
		[DebuggerStepThrough]
		[DebuggerHidden]
		public static void LateIndexSet(object Instance, object[] Arguments, string[] ArgumentNames)
		{
			NewLateBinding.LateIndexSetComplex(Instance, Arguments, ArgumentNames, false, false);
		}

		/// <summary>
		///               Executes a late-bound property set or field write call. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <param name="Instance">
		///               An instance of the call object exposing the property or method.
		///           </param>
		/// <param name="Type">
		///               The type of the call object.
		///           </param>
		/// <param name="MemberName">
		///               The name of the property or method on the call object.
		///           </param>
		/// <param name="Arguments">
		///               An array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <param name="ArgumentNames">
		///               An array of argument names.
		///           </param>
		/// <param name="TypeArguments">
		///               An array of argument types; used only for generic calls to pass argument types.
		///           </param>
		/// <param name="OptimisticSet">
		///               A Boolean value used to determine whether the set operation will work. Set to True when you believe that an intermediate value has been set in the property or field; otherwise False.
		///           </param>
		/// <param name="RValueBase">
		///               A Boolean value that specifies when the base reference of the late reference is an RValue. Set to True when the base reference of the late reference is an RValue; this allows you to generate a run-time exception for late assignments to fields of RValues of value types. Otherwise, set to False.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000436 RID: 1078 RVA: 0x0001B328 File Offset: 0x0001A328
		[DebuggerStepThrough]
		[DebuggerHidden]
		public static void LateSetComplex(object Instance, Type Type, string MemberName, object[] Arguments, string[] ArgumentNames, Type[] TypeArguments, bool OptimisticSet, bool RValueBase)
		{
			NewLateBinding.LateSet(Instance, Type, MemberName, Arguments, ArgumentNames, TypeArguments, OptimisticSet, RValueBase, (CallType)0);
		}

		/// <summary>
		///               Executes a late-bound property set or field write call. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <param name="Instance">
		///               An instance of the call object exposing the property or method.
		///           </param>
		/// <param name="Type">
		///               The type of the call object.
		///           </param>
		/// <param name="MemberName">
		///               The name of the property or method on the call object.
		///           </param>
		/// <param name="Arguments">
		///               An array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <param name="ArgumentNames">
		///               An array of argument names.
		///           </param>
		/// <param name="TypeArguments">
		///               An array of argument types; used only for generic calls to pass argument types.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000437 RID: 1079 RVA: 0x0001B348 File Offset: 0x0001A348
		[DebuggerHidden]
		[DebuggerStepThrough]
		public static void LateSet(object Instance, Type Type, string MemberName, object[] Arguments, string[] ArgumentNames, Type[] TypeArguments)
		{
			NewLateBinding.LateSet(Instance, Type, MemberName, Arguments, ArgumentNames, TypeArguments, false, false, (CallType)0);
		}

		/// <summary>
		///               Executes a late-bound property set or field write call. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <param name="Instance">
		///               An instance of the call object exposing the property or method.
		///           </param>
		/// <param name="Type">
		///               The type of the call object.
		///           </param>
		/// <param name="MemberName">
		///               The name of the property or method on the call object.
		///           </param>
		/// <param name="Arguments">
		///               An array containing the arguments to be passed to the property or method being called.
		///           </param>
		/// <param name="ArgumentNames">
		///               An array of argument names.
		///           </param>
		/// <param name="TypeArguments">
		///               An array of argument types; used only for generic calls to pass argument types.
		///           </param>
		/// <param name="OptimisticSet">
		///               A Boolean value used to determine whether the set operation will work. Set to True when you believe that an intermediate value has been set in the property or field; otherwise False.
		///           </param>
		/// <param name="RValueBase">
		///               A Boolean value that specifies when the base reference of the late reference is an RValue. Set to True when the base reference of the late reference is an RValue; this allows you to generate a run-time exception for late assignments to fields of RValues of value types. Otherwise, set to False.
		///           </param>
		/// <param name="CallType">
		///               An enumeration member of type CallType Enumeration representing the type of procedure being called. The value of CallType can be Method, Get, or Set. Only Set is used.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000438 RID: 1080 RVA: 0x0001B368 File Offset: 0x0001A368
		[DebuggerHidden]
		[DebuggerStepThrough]
		public static void LateSet(object Instance, Type Type, string MemberName, object[] Arguments, string[] ArgumentNames, Type[] TypeArguments, bool OptimisticSet, bool RValueBase, CallType CallType)
		{
			if (Arguments == null)
			{
				Arguments = Symbols.NoArguments;
			}
			if (ArgumentNames == null)
			{
				ArgumentNames = Symbols.NoArgumentNames;
			}
			if (TypeArguments == null)
			{
				TypeArguments = Symbols.NoTypeArguments;
			}
			Symbols.Container container;
			if (Type != null)
			{
				container = new Symbols.Container(Type);
			}
			else
			{
				container = new Symbols.Container(Instance);
			}
			if (container.IsCOMObject)
			{
				try
				{
					LateBinding.InternalLateSet(Instance, ref Type, MemberName, Arguments, ArgumentNames, OptimisticSet, CallType);
					if (RValueBase && Type.IsValueType)
					{
						throw new Exception(Utils.GetResourceString("RValueBaseForValueType", new string[]
						{
							Utils.VBFriendlyName(Type, Instance),
							Utils.VBFriendlyName(Type, Instance)
						}));
					}
					return;
				}
				catch (MissingMemberException obj) when (OptimisticSet)
				{
					return;
				}
			}
			MemberInfo[] members = container.GetMembers(ref MemberName, true);
			if (members[0].MemberType == MemberTypes.Field)
			{
				if (TypeArguments.Length > 0)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
				}
				if (Arguments.Length != 1)
				{
					object fieldValue = container.GetFieldValue((FieldInfo)members[0]);
					NewLateBinding.LateIndexSetComplex(fieldValue, Arguments, ArgumentNames, OptimisticSet, true);
					return;
				}
				if (RValueBase && container.IsValueType)
				{
					throw new Exception(Utils.GetResourceString("RValueBaseForValueType", new string[]
					{
						container.VBFriendlyName,
						container.VBFriendlyName
					}));
				}
				container.SetFieldValue((FieldInfo)members[0], Arguments[0]);
				return;
			}
			else
			{
				BindingFlags bindingFlags = BindingFlags.SetProperty;
				if (ArgumentNames.Length > Arguments.Length)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
				}
				OverloadResolution.ResolutionFailure resolutionFailure;
				if (TypeArguments.Length == 0)
				{
					Symbols.Method method = NewLateBinding.ResolveCall(container, MemberName, members, Arguments, ArgumentNames, Symbols.NoTypeArguments, bindingFlags, false, ref resolutionFailure);
					if (resolutionFailure == OverloadResolution.ResolutionFailure.None)
					{
						if (RValueBase && container.IsValueType)
						{
							throw new Exception(Utils.GetResourceString("RValueBaseForValueType", new string[]
							{
								container.VBFriendlyName,
								container.VBFriendlyName
							}));
						}
						container.InvokeMethod(method, Arguments, null, bindingFlags);
						return;
					}
				}
				BindingFlags bindingFlags2 = BindingFlags.InvokeMethod | BindingFlags.GetProperty;
				if (resolutionFailure == OverloadResolution.ResolutionFailure.None || resolutionFailure == OverloadResolution.ResolutionFailure.MissingMember)
				{
					Symbols.Method method = NewLateBinding.ResolveCall(container, MemberName, members, Symbols.NoArguments, Symbols.NoArgumentNames, TypeArguments, bindingFlags2, false, ref resolutionFailure);
					if (resolutionFailure == OverloadResolution.ResolutionFailure.None)
					{
						object obj2 = container.InvokeMethod(method, Symbols.NoArguments, null, bindingFlags2);
						if (obj2 == null)
						{
							throw new MissingMemberException(Utils.GetResourceString("IntermediateLateBoundNothingResult1", new string[]
							{
								method.ToString(),
								container.VBFriendlyName
							}));
						}
						NewLateBinding.LateIndexSetComplex(obj2, Arguments, ArgumentNames, OptimisticSet, true);
						return;
					}
				}
				if (OptimisticSet)
				{
					return;
				}
				if (TypeArguments.Length == 0)
				{
					NewLateBinding.ResolveCall(container, MemberName, members, Arguments, ArgumentNames, TypeArguments, bindingFlags, true, ref resolutionFailure);
				}
				else
				{
					NewLateBinding.ResolveCall(container, MemberName, members, Symbols.NoArguments, Symbols.NoArgumentNames, TypeArguments, bindingFlags2, true, ref resolutionFailure);
				}
				throw new InternalErrorException();
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0001B614 File Offset: 0x0001A614
		private static object CallMethod(Symbols.Container BaseReference, string MethodName, object[] Arguments, string[] ArgumentNames, Type[] TypeArguments, bool[] CopyBack, BindingFlags InvocationFlags, bool ReportErrors, ref OverloadResolution.ResolutionFailure Failure)
		{
			Failure = OverloadResolution.ResolutionFailure.None;
			if (ArgumentNames.Length > Arguments.Length || (CopyBack != null && CopyBack.Length != Arguments.Length))
			{
				Failure = OverloadResolution.ResolutionFailure.InvalidArgument;
				if (ReportErrors)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
				}
				return null;
			}
			else if (Symbols.HasFlag(InvocationFlags, BindingFlags.SetProperty) && Arguments.Length < 1)
			{
				Failure = OverloadResolution.ResolutionFailure.InvalidArgument;
				if (ReportErrors)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue"));
				}
				return null;
			}
			else
			{
				MemberInfo[] members = BaseReference.GetMembers(ref MethodName, ReportErrors);
				if (members == null || members.Length == 0)
				{
					Failure = OverloadResolution.ResolutionFailure.MissingMember;
					if (ReportErrors)
					{
						members = BaseReference.GetMembers(ref MethodName, true);
					}
					return null;
				}
				Symbols.Method targetProcedure = NewLateBinding.ResolveCall(BaseReference, MethodName, members, Arguments, ArgumentNames, TypeArguments, InvocationFlags, ReportErrors, ref Failure);
				if (Failure == OverloadResolution.ResolutionFailure.None)
				{
					return BaseReference.InvokeMethod(targetProcedure, Arguments, CopyBack, InvocationFlags);
				}
				return null;
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001B6D4 File Offset: 0x0001A6D4
		internal static MethodInfo MatchesPropertyRequirements(Symbols.Method TargetProcedure, BindingFlags Flags)
		{
			if (Symbols.HasFlag(Flags, BindingFlags.SetProperty))
			{
				return TargetProcedure.AsProperty().GetSetMethod();
			}
			return TargetProcedure.AsProperty().GetGetMethod();
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0001B708 File Offset: 0x0001A708
		internal static Exception ReportPropertyMismatch(Symbols.Method TargetProcedure, BindingFlags Flags)
		{
			if (Symbols.HasFlag(Flags, BindingFlags.SetProperty))
			{
				return new MissingMemberException(Utils.GetResourceString("NoSetProperty1", new string[]
				{
					TargetProcedure.AsProperty().Name
				}));
			}
			return new MissingMemberException(Utils.GetResourceString("NoGetProperty1", new string[]
			{
				TargetProcedure.AsProperty().Name
			}));
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001B770 File Offset: 0x0001A770
		internal static Symbols.Method ResolveCall(Symbols.Container BaseReference, string MethodName, MemberInfo[] Members, object[] Arguments, string[] ArgumentNames, Type[] TypeArguments, BindingFlags LookupFlags, bool ReportErrors, ref OverloadResolution.ResolutionFailure Failure)
		{
			Failure = OverloadResolution.ResolutionFailure.None;
			checked
			{
				if (Members[0].MemberType != MemberTypes.Method && Members[0].MemberType != MemberTypes.Property)
				{
					Failure = OverloadResolution.ResolutionFailure.InvalidTarget;
					if (ReportErrors)
					{
						throw new ArgumentException(Utils.GetResourceString("ExpressionNotProcedure", new string[]
						{
							MethodName,
							BaseReference.VBFriendlyName
						}));
					}
					return null;
				}
				else
				{
					int num = Arguments.Length;
					object obj = null;
					if (Symbols.HasFlag(LookupFlags, BindingFlags.SetProperty))
					{
						if (Arguments.Length == 0)
						{
							Failure = OverloadResolution.ResolutionFailure.InvalidArgument;
							if (ReportErrors)
							{
								throw new InvalidCastException(Utils.GetResourceString("PropertySetMissingArgument1", new string[]
								{
									MethodName
								}));
							}
							return null;
						}
						else
						{
							object[] array = Arguments;
							Arguments = new object[num - 2 + 1];
							Array.Copy(array, Arguments, Arguments.Length);
							obj = array[num - 1];
						}
					}
					Symbols.Method method = OverloadResolution.ResolveOverloadedCall(MethodName, Members, Arguments, ArgumentNames, TypeArguments, LookupFlags, ReportErrors, ref Failure);
					if (Failure != OverloadResolution.ResolutionFailure.None)
					{
						return null;
					}
					if (method.ArgumentsValidated || OverloadResolution.CanMatchArguments(method, Arguments, ArgumentNames, TypeArguments, false, null))
					{
						if (method.IsProperty)
						{
							if (NewLateBinding.MatchesPropertyRequirements(method, LookupFlags) == null)
							{
								Failure = OverloadResolution.ResolutionFailure.InvalidTarget;
								if (ReportErrors)
								{
									throw NewLateBinding.ReportPropertyMismatch(method, LookupFlags);
								}
								return null;
							}
						}
						else if (Symbols.HasFlag(LookupFlags, BindingFlags.SetProperty))
						{
							Failure = OverloadResolution.ResolutionFailure.InvalidTarget;
							if (ReportErrors)
							{
								throw new MissingMemberException(Utils.GetResourceString("MethodAssignment1", new string[]
								{
									method.AsMethod().Name
								}));
							}
							return null;
						}
						if (Symbols.HasFlag(LookupFlags, BindingFlags.SetProperty))
						{
							ParameterInfo[] parameters = NewLateBinding.GetCallTarget(method, LookupFlags).GetParameters();
							ParameterInfo parameterInfo = parameters[parameters.Length - 1];
							Symbols.Method targetProcedure = method;
							object argument = obj;
							ParameterInfo parameter = parameterInfo;
							bool isExpandedParamArray = false;
							bool rejectNarrowingConversions = false;
							List<string> errors = null;
							bool flag = false;
							bool flag2 = false;
							if (!OverloadResolution.CanPassToParameter(targetProcedure, argument, parameter, isExpandedParamArray, rejectNarrowingConversions, errors, ref flag, ref flag2))
							{
								Failure = OverloadResolution.ResolutionFailure.InvalidArgument;
								if (ReportErrors)
								{
									string text = "";
									List<string> list = new List<string>();
									Symbols.Method targetProcedure2 = method;
									object argument2 = obj;
									ParameterInfo parameter2 = parameterInfo;
									bool isExpandedParamArray2 = false;
									bool rejectNarrowingConversions2 = false;
									List<string> errors2 = list;
									flag2 = false;
									flag = false;
									bool flag3 = OverloadResolution.CanPassToParameter(targetProcedure2, argument2, parameter2, isExpandedParamArray2, rejectNarrowingConversions2, errors2, ref flag2, ref flag);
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
										method.ToString(),
										text
									});
									throw new InvalidCastException(text);
								}
								return null;
							}
						}
						return method;
					}
					Failure = OverloadResolution.ResolutionFailure.InvalidArgument;
					if (ReportErrors)
					{
						string text2 = "";
						List<string> list2 = new List<string>();
						bool flag4 = OverloadResolution.CanMatchArguments(method, Arguments, ArgumentNames, TypeArguments, false, list2);
						try
						{
							foreach (string str2 in list2)
							{
								text2 = text2 + "\r\n    " + str2;
							}
						}
						finally
						{
							List<string>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						text2 = Utils.GetResourceString("MatchArgumentFailure2", new string[]
						{
							method.ToString(),
							text2
						});
						throw new InvalidCastException(text2);
					}
					return null;
				}
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001BA68 File Offset: 0x0001AA68
		internal static MethodBase GetCallTarget(Symbols.Method TargetProcedure, BindingFlags Flags)
		{
			if (TargetProcedure.IsMethod)
			{
				return TargetProcedure.AsMethod();
			}
			if (TargetProcedure.IsProperty)
			{
				return NewLateBinding.MatchesPropertyRequirements(TargetProcedure, Flags);
			}
			return null;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001BA98 File Offset: 0x0001AA98
		internal static object[] ConstructCallArguments(Symbols.Method TargetProcedure, object[] Arguments, BindingFlags LookupFlags)
		{
			ParameterInfo[] parameters = NewLateBinding.GetCallTarget(TargetProcedure, LookupFlags).GetParameters();
			checked
			{
				object[] array = new object[parameters.Length - 1 + 1];
				int num = Arguments.Length;
				object argument = null;
				if (Symbols.HasFlag(LookupFlags, BindingFlags.SetProperty))
				{
					object[] array2 = Arguments;
					Arguments = new object[num - 2 + 1];
					Array.Copy(array2, Arguments, Arguments.Length);
					argument = array2[num - 1];
				}
				OverloadResolution.MatchArguments(TargetProcedure, Arguments, array);
				if (Symbols.HasFlag(LookupFlags, BindingFlags.SetProperty))
				{
					ParameterInfo parameterInfo = parameters[parameters.Length - 1];
					array[parameters.Length - 1] = OverloadResolution.PassToParameter(argument, parameterInfo, parameterInfo.ParameterType);
				}
				return array;
			}
		}
	}
}
