using System;
using System.Diagnostics;
using System.Reflection;
using Microsoft.QualityTools.Testing.Fakes.Shims;
using Microsoft.QualityTools.Testing.Fakes.Utils;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x02000100 RID: 256
	[DebuggerNonUserCode]
	public static class StubRuntime
	{
		// Token: 0x0600037E RID: 894 RVA: 0x00008CA8 File Offset: 0x00006EA8
		public static Delegate BindProperty(Type delegateType, object target, Type type, string propertyName, bool isGetter, Type returnType)
		{
			return StubRuntime.BindAccessor(delegateType, target, type, propertyName, isGetter, returnType, Type.EmptyTypes);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00008CBC File Offset: 0x00006EBC
		public static Delegate BindIndexer(Type delegateType, object target, Type type, string propertyName, bool isGetter, Type returnType, Type argumentType)
		{
			return StubRuntime.BindAccessor(delegateType, target, type, propertyName, isGetter, returnType, new Type[]
			{
				argumentType
			});
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00008CE3 File Offset: 0x00006EE3
		public static Delegate BindIndexer(Type delegateType, object target, Type type, string propertyName, bool isGetter, Type returnType, params Type[] argumentTypes)
		{
			return StubRuntime.BindAccessor(delegateType, target, type, propertyName, isGetter, returnType, argumentTypes);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00008CF4 File Offset: 0x00006EF4
		private static Delegate BindAccessor(Type delegateType, object target, Type type, string propertyName, bool getter, Type returnType, Type[] argumentTypes)
		{
			Delegate result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				if (delegateType == null)
				{
					throw new ArgumentNullException("delegateType");
				}
				if (target == null)
				{
					throw new ArgumentNullException("target");
				}
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				if (propertyName == null)
				{
					throw new ArgumentNullException("propertyName");
				}
				if (returnType == null)
				{
					throw new ArgumentNullException("returnType");
				}
				if (argumentTypes == null)
				{
					throw new ArgumentNullException("argumentTypes");
				}
				MethodInfo methodInfo = StubRuntime.ResolveAccessor(type, propertyName, getter, returnType, argumentTypes);
				if (methodInfo == null)
				{
					result = null;
				}
				else
				{
					result = Delegate.CreateDelegate(delegateType, target, methodInfo);
				}
			}
			return result;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00008D98 File Offset: 0x00006F98
		private static MethodInfo ResolveAccessor(Type type, string propertyName, bool getter, Type returnType, Type[] argumentTypes)
		{
			BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			PropertyInfo property;
			try
			{
				property = type.GetProperty(propertyName, bindingAttr, null, returnType, argumentTypes, null);
				if (property == null)
				{
					return null;
				}
			}
			catch (AmbiguousMatchException)
			{
				return null;
			}
			MethodInfo result;
			if (getter)
			{
				if (!property.CanRead)
				{
					return null;
				}
				result = property.GetGetMethod();
			}
			else
			{
				if (!property.CanWrite)
				{
					return null;
				}
				result = property.GetSetMethod();
			}
			return result;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00008E00 File Offset: 0x00007000
		public static MethodInfo ResolveStubbedMethod(Type stubbedType, Delegate stubCall)
		{
			if (stubbedType == null)
			{
				throw new ArgumentNullException("stubbedType");
			}
			if (stubCall == null)
			{
				throw new ArgumentNullException("stubCall");
			}
			if (stubCall.Target == null)
			{
				throw new ArgumentException(FakesFrameworkResources.DelegateTargetIsANullReference, "stubCall");
			}
			if (stubbedType.IsInterface)
			{
				return StubRuntime.ResolveStubbedInterfaceMethod(stubbedType, stubCall);
			}
			return StubRuntime.ResolveStubbedBaseMethod(stubbedType, stubCall);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00008E58 File Offset: 0x00007058
		private static MethodInfo ResolveStubbedBaseMethod(Type stubbedType, Delegate stubCall)
		{
			object target = stubCall.Target;
			target.GetType();
			MethodInfo method = stubCall.Method;
			MethodInfo methodInfo = (MethodInfo)ReflectionHelper.GetMethodDefinition(method);
			MethodInfo methodInfo2 = methodInfo.GetBaseDefinition();
			if (method.IsGenericMethod)
			{
				methodInfo2 = ReflectionHelper.Instantiate(methodInfo2, method.GetGenericArguments());
			}
			return methodInfo2;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00008EA4 File Offset: 0x000070A4
		private static MethodInfo ResolveStubbedInterfaceMethod(Type stubbedType, Delegate stubCall)
		{
			object target = stubCall.Target;
			Type type = target.GetType();
			MethodInfo method = stubCall.Method;
			MethodInfo methodInfo = (MethodInfo)ReflectionHelper.GetMethodDefinition(method);
			InterfaceMapping interfaceMap = type.GetInterfaceMap(stubbedType);
			MethodInfo[] targetMethods = interfaceMap.TargetMethods;
			MethodInfo[] interfaceMethods = interfaceMap.InterfaceMethods;
			for (int i = 0; i < targetMethods.Length; i++)
			{
				MethodInfo methodInfo2 = targetMethods[i];
				if (methodInfo2 == methodInfo)
				{
					MethodInfo methodInfo3 = interfaceMethods[i];
					if (method.IsGenericMethod)
					{
						methodInfo3 = ReflectionHelper.Instantiate(methodInfo3, method.GetGenericArguments());
					}
					return methodInfo3;
				}
			}
			return null;
		}
	}
}
