using System;
using Janus.Data;
using Janus.Windows.GridEX.Data;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000EA RID: 234
	public class GridEXSelectedItem
	{
		// Token: 0x060016F5 RID: 5877 RVA: 0x0008CCE5 File Offset: 0x0008AEE5
		internal GridEXSelectedItem(GridEX gridEX, JanusRow row)
		{
			this.a = row;
			this.a = gridEX;
			this.a = true;
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x0008CD02 File Offset: 0x0008AF02
		internal GridEX a()
		{
			return this.a;
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x0008CD0A File Offset: 0x0008AF0A
		internal void a(GridEX A_1)
		{
			this.a = A_1;
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x060016F8 RID: 5880 RVA: 0x0008CD13 File Offset: 0x0008AF13
		public RowType RowType
		{
			get
			{
				this.a();
				return JNSEE.a(this.a);
			}
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x0008CD26 File Offset: 0x0008AF26
		private void a()
		{
			if (!this.a)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x060016FA RID: 5882 RVA: 0x0008CD36 File Offset: 0x0008AF36
		public int Position
		{
			get
			{
				this.a();
				if (this.a is JNSCB)
				{
					return -2;
				}
				if (this.a.DataSourceManager != null && this.a.IsRowVisible())
				{
					return this.a.RowManagerPosition;
				}
				return -4;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060016FB RID: 5883 RVA: 0x0008CD76 File Offset: 0x0008AF76
		public GridEXTable Table
		{
			get
			{
				this.a();
				return (GridEXTable)this.a.Table;
			}
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x0008CD8E File Offset: 0x0008AF8E
		public GridEXRow GetRow()
		{
			this.a();
			if (this.a != null && this.a != null)
			{
				return this.a.g(this.a);
			}
			return null;
		}

		// Token: 0x04000885 RID: 2181
		private GridEX a;

		// Token: 0x04000886 RID: 2182
		internal bool a;

		// Token: 0x04000887 RID: 2183
		internal JanusRow a;
	}
}
