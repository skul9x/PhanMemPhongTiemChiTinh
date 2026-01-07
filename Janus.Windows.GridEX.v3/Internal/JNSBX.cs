using System;
using System.Collections;
using System.Drawing;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020000D4 RID: 212
	internal class JNSBX : JNSL
	{
		// Token: 0x0600155F RID: 5471 RVA: 0x000844A4 File Offset: 0x000826A4
		internal JNSBX(LayoutRowType rowType, GridEXTable table)
		{
			this.a = rowType;
			this.a = table;
			this.a = new ArrayList();
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x000844C5 File Offset: 0x000826C5
		IList JNSL.Items
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x000844CD File Offset: 0x000826CD
		public GridEXTable Table
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x000844D5 File Offset: 0x000826D5
		public int a()
		{
			if (this.a != null)
			{
				return this.a.Position;
			}
			return -1;
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x000844EC File Offset: 0x000826EC
		internal int b()
		{
			return this.a.a();
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x000844F9 File Offset: 0x000826F9
		public GridEXRow GridEXRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x00084504 File Offset: 0x00082704
		internal Rectangle a()
		{
			Rectangle result = new Rectangle(this.a, new Size(this.a.Width, this.a.Height));
			return result;
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x0008453C File Offset: 0x0008273C
		internal Rectangle b()
		{
			Rectangle result = new Rectangle(this.a.X, this.a.Y + this.a, this.a.Width, this.a.Height - this.a);
			return result;
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x0008458B File Offset: 0x0008278B
		public Rectangle GetItemRect(Rectangle rect)
		{
			rect.Offset(this.a);
			return rect;
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x0008459B File Offset: 0x0008279B
		internal int c()
		{
			return this.a.Height;
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x000845A8 File Offset: 0x000827A8
		internal int d()
		{
			return this.a.Width;
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x000845B5 File Offset: 0x000827B5
		internal void a(int A_1)
		{
			this.a.Width = A_1;
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x000845C3 File Offset: 0x000827C3
		public GridEX a()
		{
			return this.a;
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x000845CC File Offset: 0x000827CC
		public void a(GridEX A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Visible = false;
					if (this.a != null)
					{
						GridEX gridEX = this.a.GridEX;
						if (gridEX != null)
						{
							gridEX.Controls.Add(this.a);
						}
					}
				}
			}
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x00084625 File Offset: 0x00082825
		public void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x040007F3 RID: 2035
		internal ArrayList a;

		// Token: 0x040007F4 RID: 2036
		internal GridEXTable a;

		// Token: 0x040007F5 RID: 2037
		internal JNSN a;

		// Token: 0x040007F6 RID: 2038
		internal int a;

		// Token: 0x040007F7 RID: 2039
		internal int b;

		// Token: 0x040007F8 RID: 2040
		internal Size a;

		// Token: 0x040007F9 RID: 2041
		internal LayoutRowType a;

		// Token: 0x040007FA RID: 2042
		internal Point a;

		// Token: 0x040007FB RID: 2043
		internal GridEXRow a;

		// Token: 0x040007FC RID: 2044
		private GridEX a;
	}
}
