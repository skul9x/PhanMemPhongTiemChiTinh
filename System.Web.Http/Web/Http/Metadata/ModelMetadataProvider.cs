using System;
using System.Collections.Generic;

namespace System.Web.Http.Metadata
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x020000A3 RID: 163
	public abstract class ModelMetadataProvider
	{
		/// <summary>Gets a ModelMetadata object for each property of a model.</summary>
		/// <returns>A ModelMetadata object for each property of a model.</returns>
		/// <param name="container">The container.</param>
		/// <param name="containerType">The type of the container.</param>
		// Token: 0x060003A3 RID: 931
		public abstract IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType);

		/// <summary>Get metadata for the specified property.</summary>
		/// <returns>The metadata model for the specified property.</returns>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="propertyName">The property to get the metadata model for.</param>
		// Token: 0x060003A4 RID: 932
		public abstract ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName);

		/// <summary>Gets the metadata for the specified model accessor and model type.</summary>
		/// <returns>The metadata.</returns>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the mode.</param>
		// Token: 0x060003A5 RID: 933
		public abstract ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType);
	}
}
