using System;
using System.Drawing;
using Janus.Data;
using Janus.Windows.TimeLine.Data;

namespace Janus.Windows.TimeLine.Internal
{
	// Token: 0x0200000C RID: 12
	internal class JNSAG
	{
		// Token: 0x060003B1 RID: 945 RVA: 0x0001D204 File Offset: 0x0001B404
		public JNSAG(RowType type, int groupIndex, JNSAG parentRow)
		{
			this.a = type;
			this.c = groupIndex;
			this.a = parentRow;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0001D274 File Offset: 0x0001B474
		public JNSAG(RowType type, JanusRow node, JNSAG parentRow)
		{
			this.a = type;
			this.a = node;
			this.a = parentRow;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001D2E2 File Offset: 0x0001B4E2
		public JNSAG a()
		{
			return this.a;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0001D2EA File Offset: 0x0001B4EA
		public void a(JNSAG A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0001D2F3 File Offset: 0x0001B4F3
		public JanusRow a()
		{
			return this.a;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0001D2FB File Offset: 0x0001B4FB
		public void a(JanusRow A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0001D304 File Offset: 0x0001B504
		public TimeLineGroupRow a()
		{
			return this.a;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0001D30C File Offset: 0x0001B50C
		public void a(TimeLineGroupRow A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0001D318 File Offset: 0x0001B518
		public bool a()
		{
			JanusGroupRow janusGroupRow = this.a as JanusGroupRow;
			if (janusGroupRow != null)
			{
				JNSL jnsl = janusGroupRow.DataSourceManager as JNSL;
				if (jnsl != null)
				{
					TimeLineGroupRow timeLineGroupRow = jnsl.a(janusGroupRow);
					return timeLineGroupRow.Selected;
				}
			}
			return false;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0001D353 File Offset: 0x0001B553
		public bool b()
		{
			return this.a;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0001D35B File Offset: 0x0001B55B
		public void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0001D364 File Offset: 0x0001B564
		public Rectangle a()
		{
			return this.a;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0001D36C File Offset: 0x0001B56C
		public void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001D375 File Offset: 0x0001B575
		public Rectangle b()
		{
			return this.b;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001D37D File Offset: 0x0001B57D
		public void b(Rectangle A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001D386 File Offset: 0x0001B586
		internal RowType a()
		{
			return this.a;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0001D38E File Offset: 0x0001B58E
		internal void a(RowType A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0001D397 File Offset: 0x0001B597
		public Rectangle c()
		{
			return this.c;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0001D39F File Offset: 0x0001B59F
		public void c(Rectangle A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0001D3A8 File Offset: 0x0001B5A8
		public string a()
		{
			return this.a;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0001D3B0 File Offset: 0x0001B5B0
		public void a(string A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001D3B9 File Offset: 0x0001B5B9
		public int a()
		{
			return this.a;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0001D3C1 File Offset: 0x0001B5C1
		public void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0001D3CA File Offset: 0x0001B5CA
		public int b()
		{
			return this.b;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0001D3D2 File Offset: 0x0001B5D2
		public void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0001D3DB File Offset: 0x0001B5DB
		public int c()
		{
			return this.c;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001D3E3 File Offset: 0x0001B5E3
		public void c(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0001D3EC File Offset: 0x0001B5EC
		public bool c()
		{
			return this.a == null || this.a.Expanded;
		}

		// Token: 0x0400015A RID: 346
		private JNSAG a;

		// Token: 0x0400015B RID: 347
		private JanusRow a;

		// Token: 0x0400015C RID: 348
		private TimeLineGroupRow a;

		// Token: 0x0400015D RID: 349
		private bool a;

		// Token: 0x0400015E RID: 350
		private Rectangle a = Rectangle.Empty;

		// Token: 0x0400015F RID: 351
		private Rectangle b = Rectangle.Empty;

		// Token: 0x04000160 RID: 352
		private RowType a = RowType.Record;

		// Token: 0x04000161 RID: 353
		private Rectangle c = Rectangle.Empty;

		// Token: 0x04000162 RID: 354
		private string a = global::a.a("");

		// Token: 0x04000163 RID: 355
		private int a;

		// Token: 0x04000164 RID: 356
		private int b = -1;

		// Token: 0x04000165 RID: 357
		private int c = -1;
	}
}
