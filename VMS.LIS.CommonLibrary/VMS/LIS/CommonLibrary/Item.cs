using System;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200005B RID: 91
	internal class Item
	{
		// Token: 0x0600036E RID: 878 RVA: 0x0001E0EC File Offset: 0x0001C2EC
		public Item(string name, string value, string desc)
		{
			this.Name = name;
			this.Value = value;
			this.Desc = desc;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0001E110 File Offset: 0x0001C310
		// (set) Token: 0x06000370 RID: 880 RVA: 0x0001E127 File Offset: 0x0001C327
		public string Name { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0001E130 File Offset: 0x0001C330
		// (set) Token: 0x06000372 RID: 882 RVA: 0x0001E147 File Offset: 0x0001C347
		public string Value { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0001E150 File Offset: 0x0001C350
		// (set) Token: 0x06000374 RID: 884 RVA: 0x0001E167 File Offset: 0x0001C367
		public string Desc { get; set; }
	}
}
