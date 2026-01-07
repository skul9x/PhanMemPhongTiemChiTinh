using System;
using System.Reflection;
using System.Reflection.Emit;
using Castle.DynamicProxy.Generators.Emitters.CodeBuilders;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x0200002B RID: 43
	public class ConstructorEmitter : IMemberEmitter
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x00003790 File Offset: 0x00002790
		internal ConstructorEmitter(AbstractTypeEmitter maintype, params ArgumentReference[] arguments)
		{
			this.maintype = maintype;
			Type[] parameterTypes = ArgumentsUtil.InitializeAndConvert(arguments);
			this.builder = maintype.TypeBuilder.DefineConstructor(MethodAttributes.Public, CallingConventions.Standard, parameterTypes);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000037C5 File Offset: 0x000027C5
		protected internal ConstructorEmitter(AbstractTypeEmitter maintype, ConstructorBuilder builder)
		{
			this.maintype = maintype;
			this.builder = builder;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x000037DB File Offset: 0x000027DB
		public AbstractTypeEmitter MainType
		{
			get
			{
				return this.maintype;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000037E3 File Offset: 0x000027E3
		public virtual ConstructorCodeBuilder CodeBuilder
		{
			get
			{
				if (this.constructorCodeBuilder == null)
				{
					this.constructorCodeBuilder = new ConstructorCodeBuilder(this.maintype.BaseType, this.builder.GetILGenerator());
				}
				return this.constructorCodeBuilder;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003814 File Offset: 0x00002814
		public ConstructorBuilder ConstructorBuilder
		{
			get
			{
				return this.builder;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x0000381C File Offset: 0x0000281C
		public MemberInfo Member
		{
			get
			{
				return this.builder;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00003824 File Offset: 0x00002824
		public Type ReturnType
		{
			get
			{
				return typeof(void);
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00003830 File Offset: 0x00002830
		public virtual void Generate()
		{
			this.CodeBuilder.Generate(this, this.builder.GetILGenerator());
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00003849 File Offset: 0x00002849
		public virtual void EnsureValidCodeBlock()
		{
			if (this.CodeBuilder.IsEmpty)
			{
				this.CodeBuilder.InvokeBaseConstructor();
				this.CodeBuilder.AddStatement(new ReturnStatement());
			}
		}

		// Token: 0x0400003F RID: 63
		private readonly ConstructorBuilder builder;

		// Token: 0x04000040 RID: 64
		private readonly AbstractTypeEmitter maintype;

		// Token: 0x04000041 RID: 65
		private ConstructorCodeBuilder constructorCodeBuilder;
	}
}
