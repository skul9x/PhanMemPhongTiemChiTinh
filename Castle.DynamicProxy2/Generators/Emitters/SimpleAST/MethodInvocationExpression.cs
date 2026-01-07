using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.SimpleAST
{
	// Token: 0x02000019 RID: 25
	public class MethodInvocationExpression : Expression
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00002A81 File Offset: 0x00001A81
		public MethodInvocationExpression(MethodInfo method, params Expression[] args) : this(SelfReference.Self, method, args)
		{
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002A90 File Offset: 0x00001A90
		public MethodInvocationExpression(MethodEmitter method, params Expression[] args) : this(SelfReference.Self, method.MethodBuilder, args)
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002AA4 File Offset: 0x00001AA4
		public MethodInvocationExpression(Reference owner, MethodEmitter method, params Expression[] args) : this(owner, method.MethodBuilder, args)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002AB4 File Offset: 0x00001AB4
		public MethodInvocationExpression(Reference owner, MethodInfo method, params Expression[] args)
		{
			this.owner = owner;
			this.method = method;
			this.args = args;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002AD1 File Offset: 0x00001AD1
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002AD9 File Offset: 0x00001AD9
		public bool VirtualCall
		{
			get
			{
				return this.virtualCall;
			}
			set
			{
				this.virtualCall = value;
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002AE4 File Offset: 0x00001AE4
		public override void Emit(IMemberEmitter member, ILGenerator gen)
		{
			ArgumentsUtil.EmitLoadOwnerAndReference(this.owner, gen);
			foreach (Expression expression in this.args)
			{
				expression.Emit(member, gen);
			}
			if (this.virtualCall)
			{
				gen.Emit(OpCodes.Callvirt, this.method);
				return;
			}
			gen.Emit(OpCodes.Call, this.method);
		}

		// Token: 0x04000022 RID: 34
		protected readonly MethodInfo method;

		// Token: 0x04000023 RID: 35
		protected readonly Expression[] args;

		// Token: 0x04000024 RID: 36
		protected readonly Reference owner;

		// Token: 0x04000025 RID: 37
		private bool virtualCall;
	}
}
