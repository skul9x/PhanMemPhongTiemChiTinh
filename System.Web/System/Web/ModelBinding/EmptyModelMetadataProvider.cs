using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x0200064D RID: 1613
	public class EmptyModelMetadataProvider : AssociatedMetadataProvider
	{
		// Token: 0x06004F8D RID: 20365 RVA: 0x001143DF File Offset: 0x001125DF
		protected override ModelMetadata CreateMetadata(IEnumerable<Attribute> attributes, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName)
		{
			return new ModelMetadata(this, containerType, modelAccessor, modelType, propertyName);
		}
	}
}
