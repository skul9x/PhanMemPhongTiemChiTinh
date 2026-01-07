using System;
using System.Collections.Generic;
using System.Reflection;

namespace Janus.Data
{
	// Token: 0x0200002C RID: 44
	[DefaultMember("Item")]
	public class JanusRowCache
	{
		// Token: 0x06000530 RID: 1328 RVA: 0x000114BE File Offset: 0x000104BE
		public JanusRowCache()
		{
			this.a = true;
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x000114CD File Offset: 0x000104CD
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x000114D5 File Offset: 0x000104D5
		protected bool SaveFieldValues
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

		// Token: 0x06000533 RID: 1331 RVA: 0x000114E0 File Offset: 0x000104E0
		internal void a(IJanusTable A_1, JNSI A_2, int A_3)
		{
			this.c(5);
			this.a(A_2.a());
			this.b(A_2.b());
			if (A_2.a() == null)
			{
				this.a(-2);
			}
			else
			{
				JNSI jnsi = A_2.a() as JNSI;
				if (jnsi == null)
				{
					this.a(-1);
				}
				else
				{
					this.a(jnsi.a);
				}
			}
			this.b(A_3);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00011549 File Offset: 0x00010549
		internal object a()
		{
			if (this.b != null)
			{
				return this.b[3];
			}
			return null;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001155D File Offset: 0x0001055D
		internal void a(object A_1)
		{
			if (this.b != null)
			{
				this.b[3] = A_1;
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00011570 File Offset: 0x00010570
		internal object b()
		{
			if (this.b != null)
			{
				return this.b[4];
			}
			return null;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00011584 File Offset: 0x00010584
		internal void b(object A_1)
		{
			if (this.b != null)
			{
				this.b[4] = A_1;
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00011597 File Offset: 0x00010597
		internal int a()
		{
			if (this.b != null)
			{
				return (int)this.b[5];
			}
			return -1;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x000115B0 File Offset: 0x000105B0
		internal void a(int A_1)
		{
			if (this.b != null)
			{
				this.b[5] = A_1;
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x000115C8 File Offset: 0x000105C8
		internal int b()
		{
			if (this.b != null)
			{
				return (int)this.b[6];
			}
			return -1;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x000115E1 File Offset: 0x000105E1
		internal void b(int A_1)
		{
			if (this.b != null)
			{
				this.b[6] = A_1;
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x000115F9 File Offset: 0x000105F9
		internal void a(JanusRow A_1)
		{
			this.SaveRowSettings(A_1);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00011604 File Offset: 0x00010604
		internal void a(List<JanusRowCache> A_1)
		{
			if (this.RowType == 0)
			{
				int num = this.c();
				if (num >= 0 && num < A_1.Count)
				{
					JanusRowCache janusRowCache = A_1[num];
					if (janusRowCache.RowType == 5)
					{
						janusRowCache.a = this.a;
						this.a = null;
						janusRowCache.c = this.c;
						this.c = null;
					}
				}
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00011664 File Offset: 0x00010664
		internal void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00011670 File Offset: 0x00010670
		protected virtual void SaveRowSettings(JanusRow row)
		{
			bool flag = true;
			if (row is DataHolderRow)
			{
				this.c(0);
				DataHolderRow dataHolderRow = row as DataHolderRow;
				if (this.a)
				{
					this.a = new object[row.a().Fields.Count];
					for (int i = 0; i < row.a().Fields.Count; i++)
					{
						if (!dataHolderRow.a().Fields[i].MultipleValues)
						{
							this.a[i] = dataHolderRow.GetValue((JanusFieldBase)dataHolderRow.a().Fields[i]);
						}
					}
				}
				JNSI jnsi = dataHolderRow.a();
				if (jnsi != null)
				{
					this.d(jnsi.a);
				}
				else
				{
					this.d(-1);
				}
				this.c(row.IsCheckedCore);
				this.c = dataHolderRow.DataRowKeys;
				flag = false;
			}
			else if (row is TableListHolderRow)
			{
				this.c(1);
				flag = false;
			}
			else if (row is JanusTableRow)
			{
				this.c(2);
				JanusTableRow janusTableRow = (JanusTableRow)row;
				if (this.a && janusTableRow.a() != null)
				{
					this.d(janusTableRow.a().a());
				}
				else if (row.Table.a())
				{
					this.d(-32768 - row.Table.a().Index);
				}
				else if (row.a().HierarchicalMode != HierarchicalMode.UseChildTables)
				{
					this.d(int.MinValue);
				}
				else
				{
					this.d(-row.Table.Index - 1);
				}
			}
			else if (row is JanusDataRow)
			{
				this.c(3);
				JanusDataRow janusDataRow = row as JanusDataRow;
				this.d(janusDataRow.DataHolder.a());
				this.c = janusDataRow.DataRowKeys;
			}
			else if (row is JanusGroupRow)
			{
				this.c(4);
				JanusGroupRow janusGroupRow = row as JanusGroupRow;
				JanusCustomGroupRowBase janusCustomGroupRowBase = janusGroupRow.GroupValue as JanusCustomGroupRowBase;
				if (janusCustomGroupRowBase != null)
				{
					this.a = new object[1];
					this.a[0] = janusCustomGroupRowBase.Index;
				}
				else if (this.a)
				{
					this.a = new object[3];
					this.a[0] = janusGroupRow.GroupValue;
					this.a[2] = janusGroupRow.GroupText;
				}
				else
				{
					this.a = new object[1];
					this.a[0] = janusGroupRow.GroupValue;
				}
			}
			if (row.ParentRow != null)
			{
				this.e(row.ParentRow.a());
			}
			else
			{
				this.e(-1);
			}
			if (flag)
			{
				this.c(row.IsCheckedCore);
				this.d(row.Expanded);
				this.b(row.Visible);
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001192D File Offset: 0x0001092D
		internal object a(int A_1)
		{
			if (this.a != null)
			{
				return this.a[A_1];
			}
			return null;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00011941 File Offset: 0x00010941
		internal void a(int A_1, object A_2)
		{
			if (this.a != null)
			{
				this.a[A_1] = A_2;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x00011954 File Offset: 0x00010954
		public int RowType
		{
			get
			{
				if (this.b != null)
				{
					return (int)this.b[0];
				}
				return -1;
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00011970 File Offset: 0x00010970
		internal void c(int A_1)
		{
			if (A_1 == this.RowType)
			{
				return;
			}
			int num = 0;
			switch (A_1)
			{
			case 0:
				num = 6;
				break;
			case 1:
				num = 2;
				break;
			case 2:
			case 3:
				num = 6;
				break;
			case 4:
				num = 5;
				break;
			case 5:
				num = 6;
				break;
			}
			this.b = new object[num + 1];
			this.b[0] = A_1;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000119D9 File Offset: 0x000109D9
		internal int c()
		{
			if (this.b != null)
			{
				return (int)this.b[6];
			}
			return -1;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x000119F2 File Offset: 0x000109F2
		internal void d(int A_1)
		{
			if (this.b != null)
			{
				this.b[6] = A_1;
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00011A0A File Offset: 0x00010A0A
		internal bool a()
		{
			return this.b == null || (bool)this.b[5];
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00011A23 File Offset: 0x00010A23
		internal void b(bool A_1)
		{
			if (this.b != null)
			{
				this.b[5] = A_1;
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00011A3B File Offset: 0x00010A3B
		internal bool b()
		{
			return this.b == null || (bool)this.b[3];
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00011A54 File Offset: 0x00010A54
		internal void c(bool A_1)
		{
			if (this.b != null)
			{
				this.b[3] = A_1;
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00011A6C File Offset: 0x00010A6C
		internal bool c()
		{
			return this.b == null || (bool)this.b[4];
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00011A85 File Offset: 0x00010A85
		internal void d(bool A_1)
		{
			if (this.b != null)
			{
				this.b[4] = A_1;
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00011A9D File Offset: 0x00010A9D
		internal int d()
		{
			if (this.b != null)
			{
				return (int)this.b[2];
			}
			return -1;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00011AB6 File Offset: 0x00010AB6
		internal void e(int A_1)
		{
			if (this.b != null)
			{
				this.b[2] = A_1;
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00011ACE File Offset: 0x00010ACE
		internal int e()
		{
			if (this.b != null)
			{
				return (int)this.b[1];
			}
			return -1;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00011AE7 File Offset: 0x00010AE7
		internal void f(int A_1)
		{
			if (this.b != null)
			{
				this.b[1] = A_1;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00011AFF File Offset: 0x00010AFF
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x00011B07 File Offset: 0x00010B07
		public object[] FieldValues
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

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x00011B10 File Offset: 0x00010B10
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x00011B18 File Offset: 0x00010B18
		public object[] RowSettings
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

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00011B21 File Offset: 0x00010B21
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x00011B29 File Offset: 0x00010B29
		public object[] DataRowKeys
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

		// Token: 0x04000111 RID: 273
		private const int _Deleted;

		// Token: 0x04000112 RID: 274
		private const int $FD$11B;

		// Token: 0x04000113 RID: 275
		private const int $FD$11C;

		// Token: 0x04000114 RID: 276
		private const int $FD$11D;

		// Token: 0x04000115 RID: 277
		private const int $FD$11E;

		// Token: 0x04000116 RID: 278
		private const int $FD$11F;

		// Token: 0x04000117 RID: 279
		private const int $FD$120;

		// Token: 0x04000118 RID: 280
		private const int $FD$121;

		// Token: 0x04000119 RID: 281
		private const int $FD$122;

		// Token: 0x0400011A RID: 282
		private const int $FD$123;

		// Token: 0x0400011B RID: 283
		private const int $FD$124;

		// Token: 0x0400011C RID: 284
		internal const int $FD$125;

		// Token: 0x0400011D RID: 285
		internal const int $FD$126;

		// Token: 0x0400011E RID: 286
		internal const int $FD$127;

		// Token: 0x0400011F RID: 287
		internal const int $FD$128;

		// Token: 0x04000120 RID: 288
		internal const int $FD$129;

		// Token: 0x04000121 RID: 289
		internal const int $FD$12A;

		// Token: 0x04000122 RID: 290
		internal const int $FD$12B;

		// Token: 0x04000123 RID: 291
		internal const int $FD$12C;

		// Token: 0x04000124 RID: 292
		internal const int $FD$12D;

		// Token: 0x04000125 RID: 293
		internal object[] a;

		// Token: 0x04000126 RID: 294
		internal object[] b;

		// Token: 0x04000127 RID: 295
		private bool a;

		// Token: 0x04000128 RID: 296
		private object[] c;

		// Token: 0x04000129 RID: 297
		internal List<JanusRowCache> a;

		// Token: 0x0400012A RID: 298
		internal List<JanusRowCache> b;
	}
}
