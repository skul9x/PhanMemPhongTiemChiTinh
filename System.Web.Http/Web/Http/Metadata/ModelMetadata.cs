using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Internal;
using System.Web.Http.Validation;

namespace System.Web.Http.Metadata
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x020000A8 RID: 168
	public class ModelMetadata
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Metadata.ModelMetadata" /> class.</summary>
		/// <param name="provider">The provider.</param>
		/// <param name="containerType">The type of the container.</param>
		/// <param name="modelAccessor">The model accessor.</param>
		/// <param name="modelType">The type of the model.</param>
		/// <param name="propertyName">The name of the property.</param>
		// Token: 0x060003CA RID: 970 RVA: 0x0000F688 File Offset: 0x0000D888
		public ModelMetadata(ModelMetadataProvider provider, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName)
		{
			if (provider == null)
			{
				throw Error.ArgumentNull("provider");
			}
			if (modelType == null)
			{
				throw Error.ArgumentNull("modelType");
			}
			this.Provider = provider;
			this._containerType = containerType;
			this._modelAccessor = modelAccessor;
			this._modelType = modelType;
			this._propertyName = propertyName;
		}

		/// <summary>Gets a dictionary that contains additional metadata about the model.</summary>
		/// <returns>A dictionary that contains additional metadata about the model.</returns>
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0000F6FA File Offset: 0x0000D8FA
		public virtual Dictionary<string, object> AdditionalValues
		{
			get
			{
				return this._additionalValues;
			}
		}

		/// <summary>Gets or sets the type of the container for the model.</summary>
		/// <returns>The type of the container for the model.</returns>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000F702 File Offset: 0x0000D902
		public Type ContainerType
		{
			get
			{
				return this._containerType;
			}
		}

		/// <summary>Gets or sets a value that indicates whether empty strings that are posted back in forms should be converted to null.</summary>
		/// <returns>true if empty strings that are posted back in forms should be converted to null; otherwise, false. The default value is true.</returns>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060003CD RID: 973 RVA: 0x0000F70A File Offset: 0x0000D90A
		// (set) Token: 0x060003CE RID: 974 RVA: 0x0000F712 File Offset: 0x0000D912
		public virtual bool ConvertEmptyStringToNull
		{
			get
			{
				return this._convertEmptyStringToNull;
			}
			set
			{
				this._convertEmptyStringToNull = value;
			}
		}

		/// <summary>Gets or sets the description of the model.</summary>
		/// <returns>The description of the model. The default value is null.</returns>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0000F71B File Offset: 0x0000D91B
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x0000F723 File Offset: 0x0000D923
		public virtual string Description { get; set; }

		/// <summary>Gets or sets a value that indicates whether the model is a complex type.</summary>
		/// <returns>A value that indicates whether the model is considered a complex.</returns>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x0000F72C File Offset: 0x0000D92C
		public virtual bool IsComplexType
		{
			get
			{
				return !TypeHelper.HasStringConverter(this.ModelType);
			}
		}

		/// <summary>Gets a value that indicates whether the type is nullable.</summary>
		/// <returns>true if the type is nullable; otherwise, false.</returns>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000F73C File Offset: 0x0000D93C
		public bool IsNullableValueType
		{
			get
			{
				return TypeHelper.IsNullableValueType(this.ModelType);
			}
		}

		/// <summary>Gets or sets a value that indicates whether the model is read-only.</summary>
		/// <returns>true if the model is read-only; otherwise, false.</returns>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0000F749 File Offset: 0x0000D949
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x0000F751 File Offset: 0x0000D951
		public virtual bool IsReadOnly { get; set; }

		/// <summary>Gets the value of the model.</summary>
		/// <returns>The model value can be null.</returns>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x0000F75A File Offset: 0x0000D95A
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x0000F782 File Offset: 0x0000D982
		public object Model
		{
			get
			{
				if (this._modelAccessor != null)
				{
					this._model = this._modelAccessor();
					this._modelAccessor = null;
				}
				return this._model;
			}
			set
			{
				this._model = value;
				this._modelAccessor = null;
				this._properties = null;
				this._realModelType = null;
			}
		}

		/// <summary>Gets the type of the model.</summary>
		/// <returns>The type of the model.</returns>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000F7A0 File Offset: 0x0000D9A0
		public Type ModelType
		{
			get
			{
				return this._modelType;
			}
		}

		/// <summary>Gets a collection of model metadata objects that describe the properties of the model.</summary>
		/// <returns>A collection of model metadata objects that describe the properties of the model.</returns>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000F7A8 File Offset: 0x0000D9A8
		public virtual IEnumerable<ModelMetadata> Properties
		{
			get
			{
				if (this._properties == null)
				{
					this._properties = this.Provider.GetMetadataForProperties(this.Model, this.RealModelType);
				}
				return this._properties;
			}
		}

		/// <summary>Gets the property name.</summary>
		/// <returns>The property name.</returns>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0000F7D5 File Offset: 0x0000D9D5
		public string PropertyName
		{
			get
			{
				return this._propertyName;
			}
		}

		/// <summary>Gets or sets the provider.</summary>
		/// <returns>The provider.</returns>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000F7DD File Offset: 0x0000D9DD
		// (set) Token: 0x060003DB RID: 987 RVA: 0x0000F7E5 File Offset: 0x0000D9E5
		protected ModelMetadataProvider Provider { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0000F7F0 File Offset: 0x0000D9F0
		internal Type RealModelType
		{
			get
			{
				if (this._realModelType == null)
				{
					this._realModelType = this.ModelType;
					if (this.Model != null && !TypeHelper.IsNullableValueType(this.ModelType))
					{
						this._realModelType = this.Model.GetType();
					}
				}
				return this._realModelType;
			}
		}

		/// <summary>Gets the display name for the model.</summary>
		/// <returns>The display name for the model.</returns>
		// Token: 0x060003DD RID: 989 RVA: 0x0000F843 File Offset: 0x0000DA43
		public string GetDisplayName()
		{
			return this.PropertyName ?? this.ModelType.Name;
		}

		/// <summary>Gets a list of validators for the model.</summary>
		/// <returns>A list of validators for the model.</returns>
		/// <param name="validatorProviders">The validator providers for the model.</param>
		// Token: 0x060003DE RID: 990 RVA: 0x0000F878 File Offset: 0x0000DA78
		public virtual IEnumerable<ModelValidator> GetValidators(IEnumerable<ModelValidatorProvider> validatorProviders)
		{
			if (validatorProviders == null)
			{
				throw Error.ArgumentNull("validatorProviders");
			}
			return validatorProviders.SelectMany((ModelValidatorProvider provider) => provider.GetValidators(this, validatorProviders));
		}

		// Token: 0x04000123 RID: 291
		private readonly Type _containerType;

		// Token: 0x04000124 RID: 292
		private readonly Type _modelType;

		// Token: 0x04000125 RID: 293
		private readonly string _propertyName;

		// Token: 0x04000126 RID: 294
		private Dictionary<string, object> _additionalValues = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000127 RID: 295
		private bool _convertEmptyStringToNull = true;

		// Token: 0x04000128 RID: 296
		private object _model;

		// Token: 0x04000129 RID: 297
		private Func<object> _modelAccessor;

		// Token: 0x0400012A RID: 298
		private IEnumerable<ModelMetadata> _properties;

		// Token: 0x0400012B RID: 299
		private Type _realModelType;
	}
}
