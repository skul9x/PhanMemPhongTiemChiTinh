using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200001B RID: 27
	public class SelectedMemberWithParameters
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00002BB7 File Offset: 0x00001BB7
		public void AddParameterKey(string newKey)
		{
			this.parameterKeys.Add(newKey);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002BC5 File Offset: 0x00001BC5
		public string[] GetParameterKeys()
		{
			return this.parameterKeys.ToArray();
		}

		// Token: 0x0400001A RID: 26
		private List<string> parameterKeys = new List<string>();
	}
}
