using System;
using System.Collections.Generic;
using System.Security;

namespace System.Web.Http.Metadata.Providers
{
	/// <summary>Provides a container for common metadata, for the <see cref="T:System.Web.Http.Metadata.Providers.DataAnnotationsModelMetadataProvider" /> class, for a data model.</summary>
	// Token: 0x020000AA RID: 170
	public class CachedDataAnnotationsModelMetadata : CachedModelMetadata<CachedDataAnnotationsMetadataAttributes>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Metadata.Providers.CachedDataAnnotationsModelMetadata" /> class.</summary>
		/// <param name="prototype">The prototype used to initialize the model metadata.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		// Token: 0x060003EF RID: 1007 RVA: 0x0000FA15 File Offset: 0x0000DC15
		public CachedDataAnnotationsModelMetadata(CachedDataAnnotationsModelMetadata prototype, Func<object> modelAccessor) : base(prototype, modelAccessor)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Metadata.Providers.CachedDataAnnotationsModelMetadata" /> class.</summary>
		/// <param name="provider">The metadata provider.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property.</param>
		/// <param name="attributes">The attributes that provides data for the initialization.</param>
		// Token: 0x060003F0 RID: 1008 RVA: 0x0000FA1F File Offset: 0x0000DC1F
		public CachedDataAnnotationsModelMetadata(DataAnnotationsModelMetadataProvider provider, Type containerType, Type modelType, string propertyName, IEnumerable<Attribute> attributes) : base(provider, containerType, modelType, propertyName, new CachedDataAnnotationsMetadataAttributes(attributes))
		{
		}

		/// <summary>Retrieves a value that indicates whether empty strings that are posted back in forms should be converted to null.</summary>
		/// <returns>true if empty strings that are posted back in forms should be converted to null; otherwise, false.</returns>
		// Token: 0x060003F1 RID: 1009 RVA: 0x0000FA33 File Offset: 0x0000DC33
		[SecuritySafeCritical]
		protected override bool ComputeConvertEmptyStringToNull()
		{
			if (base.PrototypeCache.DisplayFormat == null)
			{
				return base.ComputeConvertEmptyStringToNull();
			}
			return base.PrototypeCache.DisplayFormat.ConvertEmptyStringToNull;
		}

		/// <summary>Retrieves the description of the model.</summary>
		/// <returns>The description of the model.</returns>
		// Token: 0x060003F2 RID: 1010 RVA: 0x0000FA59 File Offset: 0x0000DC59
		[SecuritySafeCritical]
		protected override string ComputeDescription()
		{
			if (base.PrototypeCache.Display == null)
			{
				return base.ComputeDescription();
			}
			return base.PrototypeCache.Display.GetDescription();
		}

		/// <summary>Retrieves a value that indicates whether the model is read-only.</summary>
		/// <returns>true if the model is read-only; otherwise, false.</returns>
		// Token: 0x060003F3 RID: 1011 RVA: 0x0000FA80 File Offset: 0x0000DC80
		[SecuritySafeCritical]
		protected override bool ComputeIsReadOnly()
		{
			if (base.PrototypeCache.Editable != null)
			{
				return !base.PrototypeCache.Editable.AllowEdit;
			}
			if (base.PrototypeCache.ReadOnly != null)
			{
				return base.PrototypeCache.ReadOnly.IsReadOnly;
			}
			return base.ComputeIsReadOnly();
		}
	}
}
