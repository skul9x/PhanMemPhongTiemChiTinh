using System;
using System.Reflection;
using System.Runtime.Serialization;
using Castle.Core.Interceptor;

namespace Castle.DynamicProxy
{
	// Token: 0x0200004D RID: 77
	[Serializable]
	public abstract class AbstractInvocation : IInvocation, ISerializable
	{
		// Token: 0x060001A5 RID: 421 RVA: 0x00009112 File Offset: 0x00008112
		protected AbstractInvocation(object target, object proxy, IInterceptor[] interceptors, Type targetType, MethodInfo targetMethod, object[] arguments)
		{
			this.proxy = proxy;
			this.target = target;
			this.interceptors = interceptors;
			this.targetType = targetType;
			this.targetMethod = targetMethod;
			this.arguments = arguments;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000914E File Offset: 0x0000814E
		protected AbstractInvocation(object target, object proxy, IInterceptor[] interceptors, Type targetType, MethodInfo targetMethod, MethodInfo interfMethod, object[] arguments) : this(target, proxy, interceptors, targetType, targetMethod, arguments)
		{
			this.interfMethod = interfMethod;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00009167 File Offset: 0x00008167
		public void SetGenericMethodArguments(Type[] arguments)
		{
			this.genericMethodArguments = arguments;
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00009170 File Offset: 0x00008170
		public Type[] GenericArguments
		{
			get
			{
				return this.genericMethodArguments;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00009178 File Offset: 0x00008178
		public object Proxy
		{
			get
			{
				return this.proxy;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00009180 File Offset: 0x00008180
		public object InvocationTarget
		{
			get
			{
				return this.target;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00009188 File Offset: 0x00008188
		public Type TargetType
		{
			get
			{
				return this.targetType;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00009190 File Offset: 0x00008190
		public MethodInfo Method
		{
			get
			{
				if (this.interfMethod == null)
				{
					return this.targetMethod;
				}
				return this.interfMethod;
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000091A7 File Offset: 0x000081A7
		public MethodInfo GetConcreteMethod()
		{
			return this.EnsureClosedMethod(this.Method);
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001AE RID: 430 RVA: 0x000091B5 File Offset: 0x000081B5
		public MethodInfo MethodInvocationTarget
		{
			get
			{
				return this.targetMethod;
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x000091BD File Offset: 0x000081BD
		public MethodInfo GetConcreteMethodInvocationTarget()
		{
			return this.EnsureClosedMethod(this.MethodInvocationTarget);
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x000091CB File Offset: 0x000081CB
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x000091D3 File Offset: 0x000081D3
		public object ReturnValue
		{
			get
			{
				return this.returnValue;
			}
			set
			{
				this.returnValue = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x000091DC File Offset: 0x000081DC
		public object[] Arguments
		{
			get
			{
				return this.arguments;
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000091E4 File Offset: 0x000081E4
		public void SetArgumentValue(int index, object value)
		{
			this.arguments[index] = value;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000091EF File Offset: 0x000081EF
		public object GetArgumentValue(int index)
		{
			return this.arguments[index];
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x000091FC File Offset: 0x000081FC
		public void Proceed()
		{
			this.execIndex++;
			if (this.execIndex == this.interceptors.Length)
			{
				this.InvokeMethodOnTarget();
				return;
			}
			if (this.execIndex > this.interceptors.Length)
			{
				throw new InvalidOperationException("Proceed() cannot delegate to another interceptor. This usually signify a bug in the calling code");
			}
			this.interceptors[this.execIndex].Intercept(this);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000925C File Offset: 0x0000825C
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(RemotableInvocation));
			info.AddValue("invocation", new RemotableInvocation(this));
		}

		// Token: 0x060001B7 RID: 439
		protected abstract void InvokeMethodOnTarget();

		// Token: 0x060001B8 RID: 440 RVA: 0x0000927F File Offset: 0x0000827F
		private MethodInfo EnsureClosedMethod(MethodInfo method)
		{
			if (method.ContainsGenericParameters)
			{
				return method.GetGenericMethodDefinition().MakeGenericMethod(this.genericMethodArguments);
			}
			return method;
		}

		// Token: 0x04000093 RID: 147
		private readonly object proxy;

		// Token: 0x04000094 RID: 148
		private readonly object target;

		// Token: 0x04000095 RID: 149
		private readonly IInterceptor[] interceptors;

		// Token: 0x04000096 RID: 150
		private readonly Type targetType;

		// Token: 0x04000097 RID: 151
		private readonly MethodInfo targetMethod;

		// Token: 0x04000098 RID: 152
		private readonly MethodInfo interfMethod;

		// Token: 0x04000099 RID: 153
		private object returnValue;

		// Token: 0x0400009A RID: 154
		private object[] arguments;

		// Token: 0x0400009B RID: 155
		private int execIndex = -1;

		// Token: 0x0400009C RID: 156
		private Type[] genericMethodArguments;
	}
}
