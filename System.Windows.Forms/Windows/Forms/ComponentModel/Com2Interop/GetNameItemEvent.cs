using System;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004A6 RID: 1190
	internal class GetNameItemEvent : EventArgs
	{
		// Token: 0x06004F2B RID: 20267 RVA: 0x0014602F File Offset: 0x0014422F
		public GetNameItemEvent(object defName)
		{
			this.nameItem = defName;
		}

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x06004F2C RID: 20268 RVA: 0x0014603E File Offset: 0x0014423E
		// (set) Token: 0x06004F2D RID: 20269 RVA: 0x00146046 File Offset: 0x00144246
		public object Name
		{
			get
			{
				return this.nameItem;
			}
			set
			{
				this.nameItem = value;
			}
		}

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x06004F2E RID: 20270 RVA: 0x0014604F File Offset: 0x0014424F
		public string NameString
		{
			get
			{
				if (this.nameItem != null)
				{
					return this.nameItem.ToString();
				}
				return "";
			}
		}

		// Token: 0x0400343E RID: 13374
		private object nameItem;
	}
}
