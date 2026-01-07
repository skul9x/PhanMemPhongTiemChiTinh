using System;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x0200003C RID: 60
	public class TypeConstructorEmitter : ConstructorEmitter
	{
		// Token: 0x0600011E RID: 286 RVA: 0x00004EA5 File Offset: 0x00003EA5
		internal TypeConstructorEmitter(AbstractTypeEmitter maintype) : base(maintype, maintype.TypeBuilder.DefineTypeInitializer())
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00004EB9 File Offset: 0x00003EB9
		public override void EnsureValidCodeBlock()
		{
			if (this.CodeBuilder.IsEmpty)
			{
				this.CodeBuilder.AddStatement(new ReturnStatement());
			}
		}
	}
}
