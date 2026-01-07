using System;
using System.Reflection;
using System.Reflection.Emit;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;

namespace Castle.DynamicProxy.Generators.Emitters.CodeBuilders
{
	// Token: 0x02000003 RID: 3
	public class ConstructorCodeBuilder : AbstractCodeBuilder
	{
		// Token: 0x06000008 RID: 8 RVA: 0x000021FC File Offset: 0x000011FC
		public ConstructorCodeBuilder(Type baseType, ILGenerator generator) : base(generator)
		{
			this.baseType = baseType;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000220C File Offset: 0x0000120C
		public void InvokeBaseConstructor()
		{
			this.InvokeBaseConstructor(this.ObtainDefaultConstructor());
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000221A File Offset: 0x0000121A
		public void InvokeBaseConstructor(ConstructorInfo constructor)
		{
			base.AddStatement(new ConstructorInvocationStatement(constructor, new Expression[0]));
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000222F File Offset: 0x0000122F
		public void InvokeBaseConstructor(ConstructorInfo constructor, params ArgumentReference[] arguments)
		{
			base.AddStatement(new ConstructorInvocationStatement(constructor, ArgumentsUtil.ConvertArgumentReferenceToExpression(arguments)));
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002244 File Offset: 0x00001244
		internal ConstructorInfo ObtainDefaultConstructor()
		{
			Type genericTypeDefinition = this.baseType;
			if (genericTypeDefinition.ContainsGenericParameters)
			{
				genericTypeDefinition = genericTypeDefinition.GetGenericTypeDefinition();
			}
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			return genericTypeDefinition.GetConstructor(bindingAttr, null, new Type[0], null);
		}

		// Token: 0x04000005 RID: 5
		private readonly Type baseType;
	}
}
