using System;
using Castle.Core;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x0200007D RID: 125
	public interface ITypeConverterContext
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000246 RID: 582
		IKernel Kernel { get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000247 RID: 583
		ITypeConverter Composition { get; }

		// Token: 0x06000248 RID: 584
		void PushModel(ComponentModel model);

		// Token: 0x06000249 RID: 585
		void PopModel();

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600024A RID: 586
		ComponentModel CurrentModel { get; }
	}
}
