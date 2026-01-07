using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000074 RID: 116
	public class ON
	{
		// Token: 0x06000AFA RID: 2810 RVA: 0x00054CAE File Offset: 0x00052EAE
		internal ON(object obj, string name)
		{
			this.a = obj;
			this.a = name;
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x00054CC4 File Offset: 0x00052EC4
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x00054CCC File Offset: 0x00052ECC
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

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00054CDE File Offset: 0x00052EDE
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x00054CE6 File Offset: 0x00052EE6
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

		// Token: 0x06000AFF RID: 2815 RVA: 0x00054CEF File Offset: 0x00052EEF
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x0400052F RID: 1327
		private object a;

		// Token: 0x04000530 RID: 1328
		private string a;
	}
}
