using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000665 RID: 1637
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class QueryStringAttribute : ValueProviderSourceAttribute, IUnvalidatedValueProviderSource, IValueProviderSource
	{
		// Token: 0x17001725 RID: 5925
		// (get) Token: 0x06005038 RID: 20536 RVA: 0x0011504F File Offset: 0x0011324F
		// (set) Token: 0x06005039 RID: 20537 RVA: 0x00115057 File Offset: 0x00113257
		public string Key { get; private set; }

		// Token: 0x0600503A RID: 20538 RVA: 0x00115060 File Offset: 0x00113260
		public QueryStringAttribute() : this(null)
		{
		}

		// Token: 0x0600503B RID: 20539 RVA: 0x00115069 File Offset: 0x00113269
		public QueryStringAttribute(string key)
		{
			this.Key = key;
		}

		// Token: 0x0600503C RID: 20540 RVA: 0x0011507F File Offset: 0x0011327F
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new QueryStringValueProvider(modelBindingExecutionContext);
		}

		// Token: 0x0600503D RID: 20541 RVA: 0x00115095 File Offset: 0x00113295
		public override string GetModelName()
		{
			return this.Key;
		}

		// Token: 0x17001726 RID: 5926
		// (get) Token: 0x0600503E RID: 20542 RVA: 0x0011509D File Offset: 0x0011329D
		// (set) Token: 0x0600503F RID: 20543 RVA: 0x001150A5 File Offset: 0x001132A5
		public bool ValidateInput
		{
			get
			{
				return this._validateInput;
			}
			set
			{
				this._validateInput = value;
			}
		}

		// Token: 0x04002AB9 RID: 10937
		private bool _validateInput = true;
	}
}
