using System;
using System.Windows.Forms;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200014E RID: 334
	public class EndCustomEditEventArgs : EventArgs
	{
		// Token: 0x0600196C RID: 6508 RVA: 0x0009A850 File Offset: 0x00098A50
		internal EndCustomEditEventArgs(GridEXRow row, GridEXColumn column, Control editControl, object value)
		{
			this.a = row;
			this.a = column;
			this.a = value;
			this.a = editControl;
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x0009A875 File Offset: 0x00098A75
		public Control EditControl
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x0009A87D File Offset: 0x00098A7D
		public GridEXRow Row
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x0009A885 File Offset: 0x00098A85
		public GridEXColumn Column
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x0009A88D File Offset: 0x00098A8D
		// (set) Token: 0x06001971 RID: 6513 RVA: 0x0009A895 File Offset: 0x00098A95
		public object Value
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
					this.a = true;
				}
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001972 RID: 6514 RVA: 0x0009A8AE File Offset: 0x00098AAE
		// (set) Token: 0x06001973 RID: 6515 RVA: 0x0009A8B6 File Offset: 0x00098AB6
		public bool DataChanged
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

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001974 RID: 6516 RVA: 0x0009A8BF File Offset: 0x00098ABF
		// (set) Token: 0x06001975 RID: 6517 RVA: 0x0009A8C7 File Offset: 0x00098AC7
		public bool CancelUpdate
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x04000A9D RID: 2717
		private Control a;

		// Token: 0x04000A9E RID: 2718
		private readonly GridEXRow a;

		// Token: 0x04000A9F RID: 2719
		private readonly GridEXColumn a;

		// Token: 0x04000AA0 RID: 2720
		private object a;

		// Token: 0x04000AA1 RID: 2721
		private bool a;

		// Token: 0x04000AA2 RID: 2722
		private bool b;
	}
}
