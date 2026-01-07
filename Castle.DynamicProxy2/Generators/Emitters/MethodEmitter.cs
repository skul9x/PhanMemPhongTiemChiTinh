using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Castle.DynamicProxy.Generators.Emitters.CodeBuilders;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000034 RID: 52
	public class MethodEmitter : IMemberEmitter
	{
		// Token: 0x060000EA RID: 234 RVA: 0x00004442 File Offset: 0x00003442
		protected internal MethodEmitter(MethodBuilder builder)
		{
			this.builder = builder;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000445C File Offset: 0x0000345C
		internal MethodEmitter(AbstractTypeEmitter maintype, string name, MethodAttributes attrs) : this(maintype.TypeBuilder.DefineMethod(name, attrs))
		{
			this.maintype = maintype;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00004478 File Offset: 0x00003478
		internal MethodEmitter(AbstractTypeEmitter maintype, string name, MethodAttributes attrs, Type returnType, params Type[] argumentTypes) : this(maintype, name, attrs)
		{
			this.SetParameters(argumentTypes);
			this.SetReturnType(returnType);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00004493 File Offset: 0x00003493
		public void SetReturnType(Type returnType)
		{
			this.builder.SetReturnType(returnType);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000044A1 File Offset: 0x000034A1
		public GenericTypeParameterBuilder[] GenericTypeParams
		{
			get
			{
				return this.genericTypeParams;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000044AC File Offset: 0x000034AC
		public void CopyParametersAndReturnTypeFrom(MethodInfo baseMethod, AbstractTypeEmitter parentEmitter)
		{
			GenericUtil.PopulateGenericArguments(parentEmitter, this.name2GenericType);
			Type[] genericArguments = baseMethod.GetGenericArguments();
			this.genericTypeParams = GenericUtil.DefineGenericArguments(genericArguments, this.builder, this.name2GenericType);
			ParameterInfo[] parameters = baseMethod.GetParameters();
			this.SetParameters(GenericUtil.ExtractParametersTypes(parameters, this.name2GenericType));
			this.SetReturnType(GenericUtil.ExtractCorrectType(baseMethod.ReturnType, this.name2GenericType));
			this.DefineParameters(parameters);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000451C File Offset: 0x0000351C
		public void SetParameters(Type[] paramTypes)
		{
			this.builder.SetParameters(paramTypes);
			this.arguments = new ArgumentReference[paramTypes.Length];
			for (int i = 0; i < paramTypes.Length; i++)
			{
				this.arguments[i] = new ArgumentReference(paramTypes[i]);
			}
			ArgumentsUtil.InitializeArgumentsByPosition(this.arguments, this.MethodBuilder.IsStatic);
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00004577 File Offset: 0x00003577
		public virtual MethodCodeBuilder CodeBuilder
		{
			get
			{
				if (this.codebuilder == null)
				{
					this.codebuilder = new MethodCodeBuilder(this.maintype.BaseType, this.builder, this.builder.GetILGenerator());
				}
				return this.codebuilder;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000045AE File Offset: 0x000035AE
		public ArgumentReference[] Arguments
		{
			get
			{
				return this.arguments;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x000045B6 File Offset: 0x000035B6
		public MethodBuilder MethodBuilder
		{
			get
			{
				return this.builder;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000045BE File Offset: 0x000035BE
		public Type ReturnType
		{
			get
			{
				return this.builder.ReturnType;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000045CB File Offset: 0x000035CB
		public MemberInfo Member
		{
			get
			{
				return this.builder;
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000045D3 File Offset: 0x000035D3
		public virtual void Generate()
		{
			this.codebuilder.Generate(this, this.builder.GetILGenerator());
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000045EC File Offset: 0x000035EC
		public virtual void EnsureValidCodeBlock()
		{
			if (this.CodeBuilder.IsEmpty)
			{
				this.CodeBuilder.AddStatement(new NopStatement());
				this.CodeBuilder.AddStatement(new ReturnStatement());
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00004620 File Offset: 0x00003620
		public void DefineCustomAttribute(Attribute attribute)
		{
			CustomAttributeBuilder customAttributeBuilder = CustomAttributeUtil.CreateCustomAttribute(attribute);
			if (customAttributeBuilder == null)
			{
				return;
			}
			this.builder.SetCustomAttribute(customAttributeBuilder);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004644 File Offset: 0x00003644
		private void DefineParameters(ParameterInfo[] info)
		{
			foreach (ParameterInfo parameterInfo in info)
			{
				this.builder.DefineParameter(parameterInfo.Position + 1, parameterInfo.Attributes, parameterInfo.Name);
			}
		}

		// Token: 0x0400004E RID: 78
		private readonly MethodBuilder builder;

		// Token: 0x0400004F RID: 79
		private readonly AbstractTypeEmitter maintype;

		// Token: 0x04000050 RID: 80
		private ArgumentReference[] arguments;

		// Token: 0x04000051 RID: 81
		private MethodCodeBuilder codebuilder;

		// Token: 0x04000052 RID: 82
		private GenericTypeParameterBuilder[] genericTypeParams;

		// Token: 0x04000053 RID: 83
		private Dictionary<string, GenericTypeParameterBuilder> name2GenericType = new Dictionary<string, GenericTypeParameterBuilder>();
	}
}
