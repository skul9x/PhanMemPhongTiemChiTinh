using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x0200002E RID: 46
	public class EventEmitter : IMemberEmitter
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x00003BDD File Offset: 0x00002BDD
		public EventEmitter(AbstractTypeEmitter typeEmitter, string name, EventAttributes attributes, Type type)
		{
			this.typeEmitter = typeEmitter;
			this.type = type;
			this.name = name;
			this.eventBuilder = typeEmitter.TypeBuilder.DefineEvent(name, attributes, type);
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00003C10 File Offset: 0x00002C10
		public MemberInfo Member
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00003C13 File Offset: 0x00002C13
		public Type ReturnType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003C1C File Offset: 0x00002C1C
		public void Generate()
		{
			MethodAttributes atts = MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.SpecialName;
			if (this.addMethod == null)
			{
				this.CreateAddMethod(atts);
			}
			if (this.removeMethod == null)
			{
				this.CreateRemoveMethod(atts);
			}
			this.addMethod.Generate();
			this.removeMethod.Generate();
			this.eventBuilder.SetAddOnMethod(this.addMethod.MethodBuilder);
			this.eventBuilder.SetRemoveOnMethod(this.removeMethod.MethodBuilder);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00003C91 File Offset: 0x00002C91
		public MethodEmitter CreateAddMethod(MethodAttributes atts)
		{
			if (this.addMethod != null)
			{
				throw new InvalidOperationException("An add method exists");
			}
			this.addMethod = this.typeEmitter.CreateMethod("add_" + this.name, atts);
			return this.addMethod;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00003CCE File Offset: 0x00002CCE
		public MethodEmitter CreateRemoveMethod(MethodAttributes atts)
		{
			if (this.removeMethod != null)
			{
				throw new InvalidOperationException("A remove method exists");
			}
			this.removeMethod = this.typeEmitter.CreateMethod("remove_" + this.name, atts);
			return this.removeMethod;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00003D0B File Offset: 0x00002D0B
		public void EnsureValidCodeBlock()
		{
			this.addMethod.EnsureValidCodeBlock();
			this.removeMethod.EnsureValidCodeBlock();
		}

		// Token: 0x04000042 RID: 66
		private readonly AbstractTypeEmitter typeEmitter;

		// Token: 0x04000043 RID: 67
		private Type type;

		// Token: 0x04000044 RID: 68
		private string name;

		// Token: 0x04000045 RID: 69
		private EventBuilder eventBuilder;

		// Token: 0x04000046 RID: 70
		private MethodEmitter addMethod;

		// Token: 0x04000047 RID: 71
		private MethodEmitter removeMethod;
	}
}
