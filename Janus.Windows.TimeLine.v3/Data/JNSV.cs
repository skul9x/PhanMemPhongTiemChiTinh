using System;
using System.ComponentModel;
using System.Windows.Forms;
using Janus.Data;

namespace Janus.Windows.TimeLine.Data
{
	// Token: 0x02000092 RID: 146
	internal class JNSV : BindableList
	{
		// Token: 0x06000B05 RID: 2821 RVA: 0x00043D81 File Offset: 0x00041F81
		internal JNSV(CurrencyManager currencyManager) : base(currencyManager.List)
		{
			this.a = currencyManager;
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06000B06 RID: 2822 RVA: 0x00043D96 File Offset: 0x00041F96
		// (remove) Token: 0x06000B07 RID: 2823 RVA: 0x00043DAC File Offset: 0x00041FAC
		public override event ListChangedEventHandler ListChanged
		{
			add
			{
				if (this.a != null)
				{
					this.a.ListChanged += value;
				}
			}
			remove
			{
				if (this.a != null)
				{
					this.a.ListChanged -= value;
				}
			}
		}

		// Token: 0x04000514 RID: 1300
		private CurrencyManager a;
	}
}
