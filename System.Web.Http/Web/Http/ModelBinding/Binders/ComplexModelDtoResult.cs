using System;
using System.Web.Http.Validation;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Represents the result for <see cref="T:System.Web.Http.ModelBinding.Binders.ComplexModelDto" /> object.</summary>
	// Token: 0x020000B5 RID: 181
	public sealed class ComplexModelDtoResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.Binders.ComplexModelDtoResult" /> class.</summary>
		/// <param name="model">The object model.</param>
		/// <param name="validationNode">The validation node.</param>
		// Token: 0x06000415 RID: 1045 RVA: 0x00010016 File Offset: 0x0000E216
		public ComplexModelDtoResult(object model, ModelValidationNode validationNode)
		{
			if (validationNode == null)
			{
				throw Error.ArgumentNull("validationNode");
			}
			this.Model = model;
			this.ValidationNode = validationNode;
		}

		/// <summary>Gets or sets the model for this object.</summary>
		/// <returns>The model for this object.</returns>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x0001003A File Offset: 0x0000E23A
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x00010042 File Offset: 0x0000E242
		public object Model { get; private set; }

		/// <summary>Gets or sets the <see cref="T:System.Web.Http.Validation.ModelValidationNode" /> for this object.</summary>
		/// <returns>The <see cref="T:System.Web.Http.Validation.ModelValidationNode" /> for this object.</returns>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0001004B File Offset: 0x0000E24B
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x00010053 File Offset: 0x0000E253
		public ModelValidationNode ValidationNode { get; private set; }
	}
}
