using System;
using System.ComponentModel;
using System.Windows.Forms;
using Janus.Data;

namespace Janus.Windows.GridEX.Data
{
	// Token: 0x0200012F RID: 303
	internal class JNSCT : BindableList
	{
		// Token: 0x060018FE RID: 6398 RVA: 0x0009A090 File Offset: 0x00098290
		internal JNSCT(CurrencyManager currencyManager) : base(currencyManager.List)
		{
			this.a = currencyManager;
		}

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x060018FF RID: 6399 RVA: 0x0009A0A5 File Offset: 0x000982A5
		// (remove) Token: 0x06001900 RID: 6400 RVA: 0x0009A0BB File Offset: 0x000982BB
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

		// Token: 0x04000A0F RID: 2575
		private CurrencyManager a;
	}
}
