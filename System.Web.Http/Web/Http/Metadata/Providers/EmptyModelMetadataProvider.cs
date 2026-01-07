using System;
using System.Collections.Generic;

namespace System.Web.Http.Metadata.Providers
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x020000AC RID: 172
	public class EmptyModelMetadataProvider : AssociatedMetadataProvider<ModelMetadata>
	{
		/// <summary>Creates a prototype of the metadata provider of the <see cref="T:System.Web.Http.Metadata.Providers.EmptyModelMetadataProvider" />.</summary>
		/// <returns>A prototype of the metadata provider.</returns>
		/// <param name="attributes">The attributes.</param>
		/// <param name="containerType">The type of container.</param>
		/// <param name="modelType">The type of model.</param>
		/// <param name="propertyName">The name of the property.</param>
		// Token: 0x060003F7 RID: 1015 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
		protected override ModelMetadata CreateMetadataPrototype(IEnumerable<Attribute> attributes, Type containerType, Type modelType, string propertyName)
		{
			return new ModelMetadata(this, containerType, null, modelType, propertyName);
		}

		/// <summary>Creates metadata from prototype.</summary>
		/// <returns>The metadata.</returns>
		/// <param name="prototype">The model metadata prototype.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		// Token: 0x060003F8 RID: 1016 RVA: 0x0000FAFD File Offset: 0x0000DCFD
		protected override ModelMetadata CreateMetadataFromPrototype(ModelMetadata prototype, Func<object> modelAccessor)
		{
			return new ModelMetadata(this, prototype.ContainerType, modelAccessor, prototype.ModelType, prototype.PropertyName);
		}
	}
}
