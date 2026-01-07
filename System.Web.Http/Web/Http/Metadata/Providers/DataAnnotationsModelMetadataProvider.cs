using System;
using System.Collections.Generic;

namespace System.Web.Http.Metadata.Providers
{
	/// <summary>Implements the default model metadata provider.</summary>
	// Token: 0x020000AB RID: 171
	public class DataAnnotationsModelMetadataProvider : AssociatedMetadataProvider<CachedDataAnnotationsModelMetadata>
	{
		/// <summary>Creates the metadata for the specified property.</summary>
		/// <returns>The metadata for the property.</returns>
		/// <param name="attributes">The attributes.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property.</param>
		// Token: 0x060003F4 RID: 1012 RVA: 0x0000FAD2 File Offset: 0x0000DCD2
		protected override CachedDataAnnotationsModelMetadata CreateMetadataPrototype(IEnumerable<Attribute> attributes, Type containerType, Type modelType, string propertyName)
		{
			return new CachedDataAnnotationsModelMetadata(this, containerType, modelType, propertyName, attributes);
		}

		/// <summary>Creates the metadata from prototype for the specified property.</summary>
		/// <returns>The metadata for the property.</returns>
		/// <param name="prototype">The prototype.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		// Token: 0x060003F5 RID: 1013 RVA: 0x0000FADF File Offset: 0x0000DCDF
		protected override CachedDataAnnotationsModelMetadata CreateMetadataFromPrototype(CachedDataAnnotationsModelMetadata prototype, Func<object> modelAccessor)
		{
			return new CachedDataAnnotationsModelMetadata(prototype, modelAccessor);
		}
	}
}
