using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000132 RID: 306
	public class WorksheetPanes
	{
		// Token: 0x06000A01 RID: 2561 RVA: 0x00040912 File Offset: 0x0003F912
		public WorksheetPanes(PanesState state, float xSplit, float ySplit, string topLeftCell, PanePosition activePane)
		{
			this.a = state;
			this.b = xSplit;
			this.c = ySplit;
			this.d = topLeftCell;
			this.e = activePane;
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00040940 File Offset: 0x0003F940
		public WorksheetPanes(WorksheetPanes sourcePane)
		{
			this.a = sourcePane.a;
			this.b = sourcePane.b;
			this.c = sourcePane.c;
			this.d = sourcePane.d;
			this.e = sourcePane.e;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x0004098F File Offset: 0x0003F98F
		// (set) Token: 0x06000A04 RID: 2564 RVA: 0x00040997 File Offset: 0x0003F997
		public PanesState State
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

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x000409A0 File Offset: 0x0003F9A0
		// (set) Token: 0x06000A06 RID: 2566 RVA: 0x000409A8 File Offset: 0x0003F9A8
		public float XSplit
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

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x000409B1 File Offset: 0x0003F9B1
		// (set) Token: 0x06000A08 RID: 2568 RVA: 0x000409B9 File Offset: 0x0003F9B9
		public float YSplit
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x000409C2 File Offset: 0x0003F9C2
		// (set) Token: 0x06000A0A RID: 2570 RVA: 0x000409CA File Offset: 0x0003F9CA
		public string TopLeftCell
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x000409D3 File Offset: 0x0003F9D3
		// (set) Token: 0x06000A0C RID: 2572 RVA: 0x000409DB File Offset: 0x0003F9DB
		public PanePosition ActivePane
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x040006B4 RID: 1716
		private PanesState a;

		// Token: 0x040006B5 RID: 1717
		private float b;

		// Token: 0x040006B6 RID: 1718
		private float c;

		// Token: 0x040006B7 RID: 1719
		private string d;

		// Token: 0x040006B8 RID: 1720
		private PanePosition e;
	}
}
