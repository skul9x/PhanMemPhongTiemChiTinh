using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000656 RID: 1622
	public static class ModelBinders
	{
		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x06004FB4 RID: 20404 RVA: 0x001145D4 File Offset: 0x001127D4
		public static ModelBinderDictionary Binders
		{
			get
			{
				return ModelBinders._binders;
			}
		}

		// Token: 0x06004FB5 RID: 20405 RVA: 0x001145DC File Offset: 0x001127DC
		private static ModelBinderDictionary CreateDefaultBinderDictionary()
		{
			return new ModelBinderDictionary();
		}

		// Token: 0x04002A8C RID: 10892
		private static readonly ModelBinderDictionary _binders = ModelBinders.CreateDefaultBinderDictionary();
	}
}
