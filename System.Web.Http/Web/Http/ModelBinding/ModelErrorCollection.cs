using System;
using System.Collections.ObjectModel;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Http.ModelBinding.ModelError" /> instances.</summary>
	// Token: 0x020000C1 RID: 193
	[Serializable]
	public class ModelErrorCollection : Collection<ModelError>
	{
		/// <summary>Adds the specified Exception object to the model-error collection.</summary>
		/// <param name="exception">The exception.</param>
		// Token: 0x0600046D RID: 1133 RVA: 0x00010767 File Offset: 0x0000E967
		public void Add(Exception exception)
		{
			base.Add(new ModelError(exception));
		}

		/// <summary>Adds the specified error message to the model-error collection.</summary>
		/// <param name="errorMessage">The error message.</param>
		// Token: 0x0600046E RID: 1134 RVA: 0x00010775 File Offset: 0x0000E975
		public void Add(string errorMessage)
		{
			base.Add(new ModelError(errorMessage));
		}
	}
}
