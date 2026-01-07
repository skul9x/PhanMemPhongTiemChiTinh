using System;
using System.Collections;
using System.Collections.Generic;

namespace Janus.Data
{
	// Token: 0x02000012 RID: 18
	public class JanusRowManager : IEnumerable
	{
		// Token: 0x0600011D RID: 285 RVA: 0x000052F3 File Offset: 0x000042F3
		internal JanusRowManager(JanusRootRow root, int indexSuspendCount)
		{
			this.a = root;
			if (indexSuspendCount == 0)
			{
				this.Refresh();
				return;
			}
			this.a = indexSuspendCount;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00005313 File Offset: 0x00004313
		private DataSourceManager a()
		{
			if (this.a != null)
			{
				return this.a.DataSourceManager;
			}
			return null;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000532C File Offset: 0x0000432C
		public void Refresh()
		{
			int num = 0;
			if (this.a != null)
			{
				num = this.a.Count;
				this.a(true);
			}
			this.a = new List<JanusRow>();
			if (this.a == null)
			{
				return;
			}
			JanusRowManager.a(this.a, this.a);
			this.a(false);
			if (num != this.a.Count)
			{
				this.a();
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00005396 File Offset: 0x00004396
		private static void a(JanusRow A_0, List<JanusRow> A_1)
		{
			if (A_0 != null)
			{
				A_0.FillList(A_1, false);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000121 RID: 289 RVA: 0x000053A3 File Offset: 0x000043A3
		public int Count
		{
			get
			{
				if (this.a == null)
				{
					return 0;
				}
				return this.a.Count;
			}
		}

		// Token: 0x17000046 RID: 70
		public JanusRow this[int index]
		{
			get
			{
				if (this.a != 0)
				{
					return null;
				}
				if (index != -1)
				{
					return this.a[index];
				}
				if (this.a == null)
				{
					return null;
				}
				return this.a.NewRow;
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000053EC File Offset: 0x000043EC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000053FE File Offset: 0x000043FE
		private void a()
		{
			this.a();
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005408 File Offset: 0x00004408
		internal void a(JanusRow A_1, RowChangeType A_2)
		{
			switch (A_2)
			{
			case RowChangeType.Delete:
				this.b(A_1);
				return;
			case RowChangeType.Add:
				this.a(A_1);
				return;
			case RowChangeType.Move:
				this.a(A_1.ParentRow);
				return;
			case RowChangeType.ChildRowReset:
				this.a(A_1);
				return;
			case RowChangeType.VisibleChanged:
				if (A_1.Visible)
				{
					this.a(A_1);
					return;
				}
				this.b(A_1);
				return;
			case RowChangeType.ExpandedChanged:
				this.c(A_1);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000547E File Offset: 0x0000447E
		private void a(JanusRow A_1)
		{
			if (this.a == 0)
			{
				this.Refresh();
				this.a().a(this);
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000549C File Offset: 0x0000449C
		internal void a(bool A_1)
		{
			if (A_1)
			{
				using (List<JanusRow>.Enumerator enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						JanusRow janusRow = enumerator.Current;
						janusRow.a(-1);
					}
					return;
				}
			}
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a[i].a(i);
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000551C File Offset: 0x0000451C
		private int a(JanusRow A_1)
		{
			if (this.a == 0)
			{
				this.Refresh();
			}
			return -1;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00005530 File Offset: 0x00004530
		private void b(JanusRow A_1)
		{
			if (this.a == 0)
			{
				int rowManagerPosition = A_1.RowManagerPosition;
				if (rowManagerPosition >= 0)
				{
					while (rowManagerPosition < this.Count && (this[rowManagerPosition] == A_1 || this[rowManagerPosition].IsDescendentOf(A_1)))
					{
						this.a.RemoveAt(rowManagerPosition);
					}
					this.a(false);
					this.a().a(this);
				}
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00005594 File Offset: 0x00004594
		private void c(JanusRow A_1)
		{
			if (this.a == 0 && A_1.IsRowVisible())
			{
				int num = A_1.RowManagerPosition + 1;
				if (A_1.Expanded)
				{
					List<JanusRow> list = new List<JanusRow>();
					A_1.FillList(list, true);
					for (int i = 0; i < list.Count; i++)
					{
						JanusRow janusRow = list[i];
						if (janusRow.RowManagerPosition == -1)
						{
							this.a.Insert(num, janusRow);
							num++;
						}
					}
					this.a(false);
				}
				else
				{
					this.Refresh();
				}
				this.a().a(this);
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000561E File Offset: 0x0000461E
		public void SuspendIndex()
		{
			if (this.a() == null)
			{
				return;
			}
			if (this.a == 0)
			{
				this.a().e();
			}
			this.a++;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000564C File Offset: 0x0000464C
		public void ResumeIndex()
		{
			if (this.a() == null)
			{
				return;
			}
			this.a--;
			if (this.a < 0)
			{
				throw new Exception(global::a.a("ᒻᓎᓜᓞᓖᓎᒲᓗᓍᓎᓡᒉᓠᓊᓜᒉᓌᓊᓕᓕᓎᓍᒉᓠᓒᓝᓑᓘᓞᓝᒉᓊᒉᓖᓊᓝᓌᓑᓒᓗᓐᒉᒼᓞᓜᓙᓎᓗᓍᒲᓗᓍᓎᓡᒉᓌᓊᓕᓕᒗ"));
			}
			if (this.a == 0)
			{
				this.Refresh();
				this.a().f();
				this.a().a(this);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000056AE File Offset: 0x000046AE
		public bool IsIndexSuspend
		{
			get
			{
				return this.a > 0;
			}
		}

		// Token: 0x0400003E RID: 62
		private JanusRootRow a;

		// Token: 0x0400003F RID: 63
		private List<JanusRow> a;

		// Token: 0x04000040 RID: 64
		internal int a;
	}
}
