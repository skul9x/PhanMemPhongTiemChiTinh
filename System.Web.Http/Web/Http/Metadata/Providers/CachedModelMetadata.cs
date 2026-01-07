using System;

namespace System.Web.Http.Metadata.Providers
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	/// <typeparam name="TPrototypeCache">The type of prototype cache.</typeparam>
	// Token: 0x020000A9 RID: 169
	public abstract class CachedModelMetadata<TPrototypeCache> : ModelMetadata
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Metadata.Providers.CachedModelMetadata`1" /> class.</summary>
		/// <param name="prototype">The prototype.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		// Token: 0x060003DF RID: 991 RVA: 0x0000F8C3 File Offset: 0x0000DAC3
		protected CachedModelMetadata(CachedModelMetadata<TPrototypeCache> prototype, Func<object> modelAccessor) : base(prototype.Provider, prototype.ContainerType, modelAccessor, prototype.ModelType, prototype.PropertyName)
		{
			this.PrototypeCache = prototype.PrototypeCache;
			this._isComplexType = prototype.IsComplexType;
			this._isComplexTypeComputed = true;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Metadata.Providers.CachedModelMetadata`1" /> class.</summary>
		/// <param name="provider">The provider.</param>
		/// <param name="containerType">The type of container.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property.</param>
		/// <param name="prototypeCache">The prototype cache.</param>
		// Token: 0x060003E0 RID: 992 RVA: 0x0000F903 File Offset: 0x0000DB03
		protected CachedModelMetadata(DataAnnotationsModelMetadataProvider provider, Type containerType, Type modelType, string propertyName, TPrototypeCache prototypeCache) : base(provider, containerType, null, modelType, propertyName)
		{
			this.PrototypeCache = prototypeCache;
		}

		/// <summary>Gets or sets a value that indicates whether empty strings that are posted back in forms should be converted to null.</summary>
		/// <returns>true if empty strings that are posted back in forms should be converted to null; otherwise, false. The default value is true.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x0000F919 File Offset: 0x0000DB19
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x0000F939 File Offset: 0x0000DB39
		public sealed override bool ConvertEmptyStringToNull
		{
			get
			{
				return CachedModelMetadata<TPrototypeCache>.CacheOrCompute<bool>(new Func<bool>(this.ComputeConvertEmptyStringToNull), ref this._convertEmptyStringToNull, ref this._convertEmptyStringToNullComputed);
			}
			set
			{
				this._convertEmptyStringToNull = value;
				this._convertEmptyStringToNullComputed = true;
			}
		}

		/// <summary>Gets or sets the description of the model.</summary>
		/// <returns>The description of the model.</returns>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000F949 File Offset: 0x0000DB49
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x0000F969 File Offset: 0x0000DB69
		public sealed override string Description
		{
			get
			{
				return CachedModelMetadata<TPrototypeCache>.CacheOrCompute<string>(new Func<string>(this.ComputeDescription), ref this._description, ref this._descriptionComputed);
			}
			set
			{
				this._description = value;
				this._descriptionComputed = true;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the model is read-only.</summary>
		/// <returns>true if the model is read-only; otherwise, false.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000F979 File Offset: 0x0000DB79
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x0000F999 File Offset: 0x0000DB99
		public sealed override bool IsReadOnly
		{
			get
			{
				return CachedModelMetadata<TPrototypeCache>.CacheOrCompute<bool>(new Func<bool>(this.ComputeIsReadOnly), ref this._isReadOnly, ref this._isReadOnlyComputed);
			}
			set
			{
				this._isReadOnly = value;
				this._isReadOnlyComputed = true;
			}
		}

		/// <summary>Gets a value that indicates whether the model is a complex type.</summary>
		/// <returns>A value that indicates whether the model is considered a complex type by the Web API framework.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x0000F9A9 File Offset: 0x0000DBA9
		public sealed override bool IsComplexType
		{
			get
			{
				return CachedModelMetadata<TPrototypeCache>.CacheOrCompute<bool>(new Func<bool>(this.ComputeIsComplexType), ref this._isComplexType, ref this._isComplexTypeComputed);
			}
		}

		/// <summary>Gets or sets a value that indicates whether the prototype cache is updating.</summary>
		/// <returns>true if the prototype cache is updating; otherwise, false.</returns>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000F9C9 File Offset: 0x0000DBC9
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0000F9D1 File Offset: 0x0000DBD1
		protected TPrototypeCache PrototypeCache { get; set; }

		// Token: 0x060003EA RID: 1002 RVA: 0x0000F9DA File Offset: 0x0000DBDA
		private static TResult CacheOrCompute<TResult>(Func<TResult> computeThunk, ref TResult value, ref bool computed)
		{
			if (!computed)
			{
				value = computeThunk();
				computed = true;
			}
			return value;
		}

		/// <summary>Indicates whether empty strings that are posted back in forms should be computed and converted to null.</summary>
		/// <returns>true if empty strings that are posted back in forms should be computed and converted to null; otherwise, false.</returns>
		// Token: 0x060003EB RID: 1003 RVA: 0x0000F9F5 File Offset: 0x0000DBF5
		protected virtual bool ComputeConvertEmptyStringToNull()
		{
			return base.ConvertEmptyStringToNull;
		}

		/// <summary>Indicates the computation value.</summary>
		/// <returns>The computation value.</returns>
		// Token: 0x060003EC RID: 1004 RVA: 0x0000F9FD File Offset: 0x0000DBFD
		protected virtual string ComputeDescription()
		{
			return base.Description;
		}

		/// <summary>Gets a value that indicates whether the model to be computed is read-only.</summary>
		/// <returns>true if the model to be computed is read-only; otherwise, false.</returns>
		// Token: 0x060003ED RID: 1005 RVA: 0x0000FA05 File Offset: 0x0000DC05
		protected virtual bool ComputeIsReadOnly()
		{
			return base.IsReadOnly;
		}

		/// <summary>Gets a value that indicates whether the model is a complex type.</summary>
		/// <returns>A value that indicates whether the model is considered a complex type by the Web API framework.</returns>
		// Token: 0x060003EE RID: 1006 RVA: 0x0000FA0D File Offset: 0x0000DC0D
		protected virtual bool ComputeIsComplexType()
		{
			return base.IsComplexType;
		}

		// Token: 0x0400012F RID: 303
		private bool _convertEmptyStringToNull;

		// Token: 0x04000130 RID: 304
		private string _description;

		// Token: 0x04000131 RID: 305
		private bool _isReadOnly;

		// Token: 0x04000132 RID: 306
		private bool _isComplexType;

		// Token: 0x04000133 RID: 307
		private bool _convertEmptyStringToNullComputed;

		// Token: 0x04000134 RID: 308
		private bool _descriptionComputed;

		// Token: 0x04000135 RID: 309
		private bool _isReadOnlyComputed;

		// Token: 0x04000136 RID: 310
		private bool _isComplexTypeComputed;
	}
}
