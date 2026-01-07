using System;

namespace Janus.Windows.UI
{
	// Token: 0x020000A0 RID: 160
	public class ON
	{
		// Token: 0x060011C9 RID: 4553 RVA: 0x0006B202 File Offset: 0x00069402
		internal ON(object obj, string name)
		{
			this.a = obj;
			this.a = name;
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x0006B218 File Offset: 0x00069418
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x0006B220 File Offset: 0x00069420
		public object Object
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x0006B232 File Offset: 0x00069432
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x0006B23A File Offset: 0x0006943A
		public string Name
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x0006B243 File Offset: 0x00069443
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x040006EC RID: 1772
		private object a;

		// Token: 0x040006ED RID: 1773
		private string a;
	}
}
