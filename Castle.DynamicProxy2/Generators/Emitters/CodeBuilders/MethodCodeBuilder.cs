using System;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters.CodeBuilders
{
	// Token: 0x02000004 RID: 4
	public class MethodCodeBuilder : AbstractCodeBuilder
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002279 File Offset: 0x00001279
		public MethodCodeBuilder(Type baseType, MethodBuilder methodbuilder, ILGenerator generator) : base(generator)
		{
			this.baseType = baseType;
			this.methodbuilder = methodbuilder;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002290 File Offset: 0x00001290
		private MethodBuilder Builder
		{
			get
			{
				return this.methodbuilder;
			}
		}

		// Token: 0x04000006 RID: 6
		private readonly Type baseType;

		// Token: 0x04000007 RID: 7
		private readonly MethodBuilder methodbuilder;
	}
}
