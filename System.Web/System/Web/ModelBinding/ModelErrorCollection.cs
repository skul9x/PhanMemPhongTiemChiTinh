using System;
using System.Collections.ObjectModel;

namespace System.Web.ModelBinding
{
	// Token: 0x02000658 RID: 1624
	[Serializable]
	public class ModelErrorCollection : Collection<ModelError>
	{
		// Token: 0x06004FBE RID: 20414 RVA: 0x0011465E File Offset: 0x0011285E
		public void Add(Exception exception)
		{
			base.Add(new ModelError(exception));
		}

		// Token: 0x06004FBF RID: 20415 RVA: 0x0011466C File Offset: 0x0011286C
		public void Add(string errorMessage)
		{
			base.Add(new ModelError(errorMessage));
		}
	}
}
