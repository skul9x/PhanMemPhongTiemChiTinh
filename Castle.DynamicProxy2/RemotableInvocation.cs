using System;
using System.Reflection;
using System.Runtime.Serialization;
using Castle.Core.Interceptor;

namespace Castle.DynamicProxy
{
	// Token: 0x02000058 RID: 88
	[Serializable]
	public class RemotableInvocation : MarshalByRefObject, IInvocation, ISerializable
	{
		// Token: 0x0600021D RID: 541 RVA: 0x0000A335 File Offset: 0x00009335
		public RemotableInvocation(IInvocation parent)
		{
			this.parent = parent;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000A344 File Offset: 0x00009344
		protected RemotableInvocation(SerializationInfo info, StreamingContext context)
		{
			this.parent = (IInvocation)info.GetValue("invocation", typeof(IInvocation));
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000A36C File Offset: 0x0000936C
		public void SetArgumentValue(int index, object value)
		{
			this.parent.SetArgumentValue(index, value);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000A37B File Offset: 0x0000937B
		public object GetArgumentValue(int index)
		{
			return this.parent.GetArgumentValue(index);
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000A389 File Offset: 0x00009389
		public Type[] GenericArguments
		{
			get
			{
				return this.parent.GenericArguments;
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000A396 File Offset: 0x00009396
		public void Proceed()
		{
			this.parent.Proceed();
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000A3A3 File Offset: 0x000093A3
		public object Proxy
		{
			get
			{
				return this.parent.Proxy;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000A3B0 File Offset: 0x000093B0
		public object InvocationTarget
		{
			get
			{
				return this.parent.InvocationTarget;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000A3BD File Offset: 0x000093BD
		public Type TargetType
		{
			get
			{
				return this.parent.TargetType;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000A3CA File Offset: 0x000093CA
		public object[] Arguments
		{
			get
			{
				return this.parent.Arguments;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000A3D7 File Offset: 0x000093D7
		public MethodInfo Method
		{
			get
			{
				return this.parent.Method;
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000A3E4 File Offset: 0x000093E4
		public MethodInfo GetConcreteMethod()
		{
			return this.parent.GetConcreteMethod();
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000A3F1 File Offset: 0x000093F1
		public MethodInfo MethodInvocationTarget
		{
			get
			{
				return this.parent.MethodInvocationTarget;
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000A3FE File Offset: 0x000093FE
		public MethodInfo GetConcreteMethodInvocationTarget()
		{
			return this.parent.GetConcreteMethodInvocationTarget();
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000A40B File Offset: 0x0000940B
		// (set) Token: 0x0600022C RID: 556 RVA: 0x0000A418 File Offset: 0x00009418
		public object ReturnValue
		{
			get
			{
				return this.parent.ReturnValue;
			}
			set
			{
				this.parent.ReturnValue = value;
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000A426 File Offset: 0x00009426
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(RemotableInvocation));
			info.AddValue("invocation", new RemotableInvocation(this));
		}

		// Token: 0x040000B4 RID: 180
		private IInvocation parent;
	}
}
