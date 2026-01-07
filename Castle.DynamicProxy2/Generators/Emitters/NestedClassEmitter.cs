using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000036 RID: 54
	public class NestedClassEmitter : AbstractTypeEmitter
	{
		// Token: 0x060000FC RID: 252 RVA: 0x0000469C File Offset: 0x0000369C
		public NestedClassEmitter(ClassEmitter maintype, string name, Type baseType, Type[] interfaces) : base(NestedClassEmitter.CreateTypeBuilder(maintype, name, baseType, interfaces))
		{
			maintype.Nested.Add(this);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000046BA File Offset: 0x000036BA
		private static TypeBuilder CreateTypeBuilder(ClassEmitter maintype, string name, Type baseType, Type[] interfaces)
		{
			return maintype.TypeBuilder.DefineNestedType(name, TypeAttributes.NestedPublic | TypeAttributes.Sealed, baseType, interfaces);
		}
	}
}
