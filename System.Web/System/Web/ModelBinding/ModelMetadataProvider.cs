using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x0200065A RID: 1626
	public abstract class ModelMetadataProvider
	{
		// Token: 0x06004FF6 RID: 20470
		public abstract IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType);

		// Token: 0x06004FF7 RID: 20471
		public abstract ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName);

		// Token: 0x06004FF8 RID: 20472
		public abstract ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType);
	}
}
