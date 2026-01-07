using System;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000195 RID: 405
	internal struct PropertyMapItem
	{
		// Token: 0x060007D8 RID: 2008 RVA: 0x0001CEC2 File Offset: 0x0001BEC2
		internal PropertyMapItem(int key, bool keyValue)
		{
			this.Key = key;
			this.KeyValue = keyValue;
		}

		// Token: 0x04000FF8 RID: 4088
		internal int Key;

		// Token: 0x04000FF9 RID: 4089
		internal bool KeyValue;
	}
}
