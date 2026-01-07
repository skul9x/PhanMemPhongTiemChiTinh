using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000069 RID: 105
	[Serializable]
	public abstract class AbstractTypeConverter : ITypeConverter
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00007D52 File Offset: 0x00006D52
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x00007D5A File Offset: 0x00006D5A
		public ITypeConverterContext Context
		{
			get
			{
				return this.context;
			}
			set
			{
				this.context = value;
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00007D63 File Offset: 0x00006D63
		public virtual bool CanHandleType(Type type, IConfiguration configuration)
		{
			return this.CanHandleType(type);
		}

		// Token: 0x060001FB RID: 507
		public abstract bool CanHandleType(Type type);

		// Token: 0x060001FC RID: 508
		public abstract object PerformConversion(string value, Type targetType);

		// Token: 0x060001FD RID: 509
		public abstract object PerformConversion(IConfiguration configuration, Type targetType);

		// Token: 0x0400007D RID: 125
		private ITypeConverterContext context;
	}
}
