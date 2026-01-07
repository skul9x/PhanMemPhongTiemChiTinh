using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.Validation
{
	/// <summary>Provides data for the <see cref="E:System.Web.Http.Validation.ModelValidationNode.Validated" /> event.</summary>
	// Token: 0x020000F0 RID: 240
	public sealed class ModelValidatedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Validation.ModelValidatedEventArgs" /> class.</summary>
		/// <param name="actionContext">The action context.</param>
		/// <param name="parentNode">The parent node.</param>
		// Token: 0x0600060E RID: 1550 RVA: 0x00015C97 File Offset: 0x00013E97
		public ModelValidatedEventArgs(HttpActionContext actionContext, ModelValidationNode parentNode)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			this.ActionContext = actionContext;
			this.ParentNode = parentNode;
		}

		/// <summary>Gets or sets the context for an action.</summary>
		/// <returns>The context for an action.</returns>
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00015CBB File Offset: 0x00013EBB
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x00015CC3 File Offset: 0x00013EC3
		public HttpActionContext ActionContext { get; private set; }

		/// <summary>Gets or sets the parent of this node.</summary>
		/// <returns>The parent of this node.</returns>
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00015CCC File Offset: 0x00013ECC
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x00015CD4 File Offset: 0x00013ED4
		public ModelValidationNode ParentNode { get; private set; }
	}
}
