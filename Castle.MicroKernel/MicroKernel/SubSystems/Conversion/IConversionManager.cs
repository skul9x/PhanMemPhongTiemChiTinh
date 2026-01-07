using System;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x0200007C RID: 124
	public interface IConversionManager : ITypeConverter, ISubSystem
	{
		// Token: 0x06000244 RID: 580
		void Add(ITypeConverter converter);

		// Token: 0x06000245 RID: 581
		bool IsSupportedAndPrimitiveType(Type type);
	}
}
