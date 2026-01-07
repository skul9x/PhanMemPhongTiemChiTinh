using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000068 RID: 104
	public interface ITypeConverter
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060001F2 RID: 498
		// (set) Token: 0x060001F3 RID: 499
		ITypeConverterContext Context { get; set; }

		// Token: 0x060001F4 RID: 500
		bool CanHandleType(Type type);

		// Token: 0x060001F5 RID: 501
		bool CanHandleType(Type type, IConfiguration configuration);

		// Token: 0x060001F6 RID: 502
		object PerformConversion(string value, Type targetType);

		// Token: 0x060001F7 RID: 503
		object PerformConversion(IConfiguration configuration, Type targetType);
	}
}
