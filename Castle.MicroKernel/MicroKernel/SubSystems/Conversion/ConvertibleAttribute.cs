using System;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x0200007B RID: 123
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false, AllowMultiple = false)]
	public class ConvertibleAttribute : Attribute
	{
		// Token: 0x06000241 RID: 577 RVA: 0x00008E7C File Offset: 0x00007E7C
		public ConvertibleAttribute() : this(typeof(DefaultComplexConverter))
		{
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00008E8E File Offset: 0x00007E8E
		public ConvertibleAttribute(Type converterType)
		{
			if (!typeof(ITypeConverter).IsAssignableFrom(converterType))
			{
				throw new ArgumentException("converterType must implement ITypeConverter interface", "converterType");
			}
			this.converterType = converterType;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00008EBF File Offset: 0x00007EBF
		public Type ConverterType
		{
			get
			{
				return this.converterType;
			}
		}

		// Token: 0x04000082 RID: 130
		private readonly Type converterType;
	}
}
