using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000028 RID: 40
	public class ClassEmitter : AbstractTypeEmitter
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x0000364C File Offset: 0x0000264C
		public ClassEmitter(ModuleScope modulescope, string name, Type baseType, Type[] interfaces) : this(modulescope, name, baseType, interfaces, TypeAttributes.Public | TypeAttributes.Serializable)
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000365E File Offset: 0x0000265E
		public ClassEmitter(ModuleScope modulescope, string name, Type baseType, Type[] interfaces, TypeAttributes flags) : this(modulescope, name, baseType, interfaces, flags, false)
		{
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00003670 File Offset: 0x00002670
		public ClassEmitter(ModuleScope modulescope, string name, Type baseType, Type[] interfaces, TypeAttributes flags, bool forceUnsigned) : base(ClassEmitter.CreateTypeBuilder(modulescope, name, baseType, interfaces, flags, forceUnsigned))
		{
			this.InitializeGenericArgumentsFromBases(ref baseType, ref interfaces);
			if (interfaces != null)
			{
				foreach (Type interfaceType in interfaces)
				{
					base.TypeBuilder.AddInterfaceImplementation(interfaceType);
				}
			}
			base.TypeBuilder.SetParent(baseType);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000036CC File Offset: 0x000026CC
		private static TypeBuilder CreateTypeBuilder(ModuleScope modulescope, string name, Type baseType, Type[] interfaces, TypeAttributes flags, bool forceUnsigned)
		{
			bool isStrongNamed = !forceUnsigned && !StrongNameUtil.IsAnyTypeFromUnsignedAssembly(baseType, interfaces);
			return modulescope.ObtainDynamicModule(isStrongNamed).DefineType(name, flags);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000036FA File Offset: 0x000026FA
		public ClassEmitter(TypeBuilder typeBuilder) : base(typeBuilder)
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00003704 File Offset: 0x00002704
		protected virtual void InitializeGenericArgumentsFromBases(ref Type baseType, ref Type[] interfaces)
		{
			if (baseType.IsGenericTypeDefinition)
			{
				throw new NotSupportedException("ClassEmitter does not support open generic base types. Type: " + baseType.FullName);
			}
			foreach (Type type in interfaces)
			{
				if (type.IsGenericTypeDefinition)
				{
					throw new NotSupportedException("ClassEmitter does not support open generic interfaces. Type: " + type.FullName);
				}
			}
		}
	}
}
