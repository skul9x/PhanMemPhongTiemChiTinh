using System;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Encapsulates the state of model binding to a property of an action-method argument, or to the argument itself.</summary>
	// Token: 0x020000C2 RID: 194
	[Serializable]
	public class ModelState
	{
		/// <summary>Gets a <see cref="T:System.Web.Http.ValueProviders.ValueProviderResult" /> object that encapsulates the value that was being bound during model binding.</summary>
		/// <returns>The model state value.</returns>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0001078B File Offset: 0x0000E98B
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x00010793 File Offset: 0x0000E993
		public ValueProviderResult Value { get; set; }

		/// <summary>Gets a <see cref="T:System.Web.Http.ModelBinding.ModelErrorCollection" /> object that contains any errors that occurred during model binding.</summary>
		/// <returns>The model state errors.</returns>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0001079C File Offset: 0x0000E99C
		public ModelErrorCollection Errors
		{
			get
			{
				return this._errors;
			}
		}

		// Token: 0x0400015B RID: 347
		private ModelErrorCollection _errors = new ModelErrorCollection();
	}
}
