using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x02000674 RID: 1652
	public sealed class KeyValuePairModelBinder<TKey, TValue> : IModelBinder
	{
		// Token: 0x1700172C RID: 5932
		// (get) Token: 0x06005073 RID: 20595 RVA: 0x0011594F File Offset: 0x00113B4F
		// (set) Token: 0x06005074 RID: 20596 RVA: 0x0011596A File Offset: 0x00113B6A
		internal ModelMetadataProvider MetadataProvider
		{
			get
			{
				if (this._metadataProvider == null)
				{
					this._metadataProvider = ModelMetadataProviders.Current;
				}
				return this._metadataProvider;
			}
			set
			{
				this._metadataProvider = value;
			}
		}

		// Token: 0x06005075 RID: 20597 RVA: 0x00115974 File Offset: 0x00113B74
		public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext, typeof(KeyValuePair<TKey, TValue>), true);
			TKey key;
			bool flag = KeyValuePairModelBinderUtil.TryBindStrongModel<TKey>(modelBindingExecutionContext, bindingContext, "key", this.MetadataProvider, out key);
			TValue value;
			bool flag2 = KeyValuePairModelBinderUtil.TryBindStrongModel<TValue>(modelBindingExecutionContext, bindingContext, "value", this.MetadataProvider, out value);
			if (flag && flag2)
			{
				bindingContext.Model = new KeyValuePair<TKey, TValue>(key, value);
			}
			return flag || flag2;
		}

		// Token: 0x04002AC2 RID: 10946
		private ModelMetadataProvider _metadataProvider;
	}
}
