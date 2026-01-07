using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x02000039 RID: 57
	public class PropertyEmitter : IMemberEmitter
	{
		// Token: 0x06000106 RID: 262 RVA: 0x0000497C File Offset: 0x0000397C
		public PropertyEmitter(AbstractTypeEmitter parentTypeEmitter, string name, PropertyAttributes attributes, Type propertyType)
		{
			this.parentTypeEmitter = parentTypeEmitter;
			this.builder = parentTypeEmitter.TypeBuilder.DefineProperty(name, attributes, propertyType, new Type[0]);
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000107 RID: 263 RVA: 0x000049A6 File Offset: 0x000039A6
		// (set) Token: 0x06000108 RID: 264 RVA: 0x000049AE File Offset: 0x000039AE
		public MethodEmitter GetMethod
		{
			get
			{
				return this.getMethod;
			}
			set
			{
				this.getMethod = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000109 RID: 265 RVA: 0x000049B7 File Offset: 0x000039B7
		// (set) Token: 0x0600010A RID: 266 RVA: 0x000049BF File Offset: 0x000039BF
		public MethodEmitter SetMethod
		{
			get
			{
				return this.setMethod;
			}
			set
			{
				this.setMethod = value;
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000049C8 File Offset: 0x000039C8
		public MethodEmitter CreateGetMethod()
		{
			return this.CreateGetMethod(MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.SpecialName, new Type[0]);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000049DC File Offset: 0x000039DC
		public MethodEmitter CreateGetMethod(MethodAttributes attrs, params Type[] parameters)
		{
			if (this.getMethod != null)
			{
				throw new InvalidOperationException("A getMethod exists");
			}
			if (parameters.Length == 0)
			{
				this.getMethod = new MethodEmitter(this.parentTypeEmitter, "get_" + this.builder.Name, attrs);
			}
			else
			{
				this.getMethod = new MethodEmitter(this.parentTypeEmitter, "get_" + this.builder.Name, attrs, this.ReturnType, parameters);
			}
			return this.getMethod;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00004A5E File Offset: 0x00003A5E
		public MethodEmitter CreateSetMethod()
		{
			return this.CreateSetMethod(MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.SpecialName, new Type[0]);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00004A74 File Offset: 0x00003A74
		public MethodEmitter CreateSetMethod(Type arg)
		{
			return this.CreateSetMethod(MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.SpecialName, new Type[]
			{
				arg
			});
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00004A98 File Offset: 0x00003A98
		public MethodEmitter CreateSetMethod(MethodAttributes attrs, params Type[] parameters)
		{
			if (this.setMethod != null)
			{
				throw new InvalidOperationException("A setMethod exists");
			}
			if (parameters.Length == 0)
			{
				this.setMethod = new MethodEmitter(this.parentTypeEmitter, "set_" + this.builder.Name, attrs);
			}
			else
			{
				this.setMethod = new MethodEmitter(this.parentTypeEmitter, "set_" + this.builder.Name, attrs, typeof(void), parameters);
			}
			return this.setMethod;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00004B1E File Offset: 0x00003B1E
		public MemberInfo Member
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00004B21 File Offset: 0x00003B21
		public Type ReturnType
		{
			get
			{
				return this.builder.PropertyType;
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00004B30 File Offset: 0x00003B30
		public void Generate()
		{
			if (this.setMethod != null)
			{
				this.setMethod.Generate();
				this.builder.SetSetMethod(this.setMethod.MethodBuilder);
			}
			if (this.getMethod != null)
			{
				this.getMethod.Generate();
				this.builder.SetGetMethod(this.getMethod.MethodBuilder);
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00004B8F File Offset: 0x00003B8F
		public void EnsureValidCodeBlock()
		{
			if (this.setMethod != null)
			{
				this.setMethod.EnsureValidCodeBlock();
			}
			if (this.getMethod != null)
			{
				this.getMethod.EnsureValidCodeBlock();
			}
		}

		// Token: 0x04000054 RID: 84
		private PropertyBuilder builder;

		// Token: 0x04000055 RID: 85
		private AbstractTypeEmitter parentTypeEmitter;

		// Token: 0x04000056 RID: 86
		private MethodEmitter getMethod;

		// Token: 0x04000057 RID: 87
		private MethodEmitter setMethod;
	}
}
