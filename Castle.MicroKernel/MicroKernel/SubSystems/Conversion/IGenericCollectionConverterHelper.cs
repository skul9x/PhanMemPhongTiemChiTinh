using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x0200006B RID: 107
	internal interface IGenericCollectionConverterHelper
	{
		// Token: 0x06000203 RID: 515
		object ConvertConfigurationToCollection(IConfiguration configuration);
	}
}
