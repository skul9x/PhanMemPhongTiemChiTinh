using System;
using System.Collections;
using System.Reflection;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020000D0 RID: 208
	[DefaultMember("Item")]
	internal class JNSEA
	{
		// Token: 0x0600151D RID: 5405 RVA: 0x00083230 File Offset: 0x00081430
		internal JNSEA()
		{
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x00083260 File Offset: 0x00081460
		internal JNSEA(GridEXTable table)
		{
			if (table.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				this.b(table);
				return;
			}
			this.a(table);
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x000832A4 File Offset: 0x000814A4
		private void a(GridEXTable A_1)
		{
			GridEXColumnSet[] array = new GridEXColumnSet[A_1.ColumnSets.Count];
			int num = 0;
			foreach (object obj in A_1.ColumnSets)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
				array[gridEXColumnSet.d] = gridEXColumnSet;
				if (gridEXColumnSet.Visible)
				{
					num += gridEXColumnSet.ColumnCount;
				}
			}
			this.a(A_1.ColumnSetRowCount, num);
			int num2 = 0;
			foreach (GridEXColumnSet gridEXColumnSet2 in array)
			{
				if (gridEXColumnSet2.Visible)
				{
					for (int j = 0; j < gridEXColumnSet2.ColumnCount; j++)
					{
						this.a[num2 + j] = gridEXColumnSet2;
						this.a[num2 + j] = gridEXColumnSet2.GetColumnWidth(j);
						for (int k = 0; k < A_1.ColumnSetRowCount; k++)
						{
							GridEXColumn gridEXColumn = gridEXColumnSet2[k, j];
							if (gridEXColumn != null && ((gridEXColumn.PrintMode == ColumnPrintMode.PrintWhenVisible && gridEXColumn.Visible) || gridEXColumn.PrintMode == ColumnPrintMode.PrintAlways) && this.a(k, num2 + j) == null)
							{
								JNSDZ a_ = new JNSDZ(gridEXColumn, k, num2 + j, gridEXColumn.m, gridEXColumn.l);
								this.a(a_);
							}
						}
					}
					num2 += gridEXColumnSet2.ColumnCount;
				}
			}
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x00083420 File Offset: 0x00081620
		private void b(GridEXTable A_1)
		{
			GridEXColumn[] array = new GridEXColumn[A_1.Columns.Count];
			int num = 0;
			foreach (object obj in A_1.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				array[gridEXColumn.b] = gridEXColumn;
				if ((gridEXColumn.PrintMode == ColumnPrintMode.PrintWhenVisible && gridEXColumn.Visible) || gridEXColumn.PrintMode == ColumnPrintMode.PrintAlways)
				{
					num++;
				}
			}
			this.a(1, num);
			int num2 = 0;
			foreach (GridEXColumn gridEXColumn2 in array)
			{
				if ((gridEXColumn2.PrintMode == ColumnPrintMode.PrintWhenVisible && gridEXColumn2.Visible) || gridEXColumn2.PrintMode == ColumnPrintMode.PrintAlways)
				{
					JNSDZ a_ = new JNSDZ(gridEXColumn2, 0, num2);
					this.a[num2] = gridEXColumn2.i;
					this.a(a_);
					num2++;
				}
			}
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x00083518 File Offset: 0x00081718
		internal int a()
		{
			if (this.a != null)
			{
				return this.a.GetLength(1);
			}
			return 0;
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x00083530 File Offset: 0x00081730
		internal JNSDZ a(int A_1, int A_2)
		{
			return this.a[A_1, A_2];
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x0008353F File Offset: 0x0008173F
		internal GridEXColumnSet a(int A_1)
		{
			return this.a[A_1];
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x00083549 File Offset: 0x00081749
		private void a(int A_1, int A_2)
		{
			this.a = new JNSDZ[A_1, A_2];
			this.a = new int[A_2];
			this.a = new GridEXColumnSet[A_2];
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x00083570 File Offset: 0x00081770
		private void a(JNSDZ A_1)
		{
			for (int i = A_1.b; i < A_1.b + A_1.d; i++)
			{
				for (int j = A_1.a; j < A_1.a + A_1.c; j++)
				{
					this.a[i, j] = A_1;
				}
			}
			this.b++;
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x000835D3 File Offset: 0x000817D3
		internal int b()
		{
			return this.a + this.a(0, this.a.GetLength(1) - 1);
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x000835F4 File Offset: 0x000817F4
		internal int a(int A_1, int A_2)
		{
			int num = 0;
			for (int i = A_1; i <= A_2; i++)
			{
				num += this.a[i];
			}
			return num;
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x0008361C File Offset: 0x0008181C
		internal void a(int A_1)
		{
			A_1 -= this.a;
			this.a();
			if (this.a != null)
			{
				if (A_1 < this.a() * 8)
				{
					A_1 = this.a() * 8;
				}
				int[] array = new int[this.a()];
				for (int i = 0; i < this.a(); i++)
				{
					array[i] = this.a[i];
				}
				int num = this.a(0, this.a() - 1);
				int num2 = 0;
				int num3 = A_1 - num;
				for (int j = 0; j < this.a(); j++)
				{
					int num4 = (int)((float)num3 * (float)array[j] / (float)num);
					if (array[j] + num4 < 8)
					{
						num4 = 8 - array[j];
					}
					array[j] += num4;
					num2 += num4;
				}
				array[this.a() - 1] += num3 - num2;
				this.a = array;
			}
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x0008370F File Offset: 0x0008190F
		internal void a(int A_1, bool A_2)
		{
			this.a(A_1, this.a(0, this.a() - 1) + A_1, A_2);
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x0008372C File Offset: 0x0008192C
		internal void a(int A_1, int A_2, bool A_3)
		{
			ArrayList arrayList = new ArrayList();
			int num = A_1;
			int num2 = -1;
			for (int i = 0; i < this.a.GetLength(1); i++)
			{
				if (num2 != -1 && num + this.a[i] > A_2)
				{
					arrayList.Add(num2);
					i = num2;
					num2 = -1;
					num = 0;
				}
				else
				{
					num += this.a[i];
					if (this.a(i))
					{
						num2 = i;
					}
				}
			}
			arrayList.Add(num2);
			this.a = new JNSEA[arrayList.Count];
			int num3 = 0;
			this.c = 0;
			for (int j = 0; j < arrayList.Count; j++)
			{
				JNSEA jnsea = new JNSEA();
				this.c++;
				int num4 = (int)arrayList[j];
				jnsea.a(this.a.GetLength(0), num4 - num3 + 1);
				int num5 = 0;
				for (int k = num3; k <= num4; k++)
				{
					for (int l = 0; l < this.a.GetLength(0); l++)
					{
						JNSDZ jnsdz = this.a[l, k];
						if (jnsdz != null && jnsea.a[l, num5] == null)
						{
							JNSDZ a_ = new JNSDZ(jnsdz.a, l, num5, jnsdz.d, jnsdz.c);
							jnsea.a(a_);
						}
					}
					jnsea.a[num5] = this.a[k];
					jnsea.a[num5] = this.a[k];
					num5++;
				}
				this.a[j] = jnsea;
				if (j == 0)
				{
					jnsea.a = A_1;
				}
				if (A_3)
				{
					int num6 = jnsea.b();
					if (num6 < A_2 && jnsea.a.Length > 0)
					{
						jnsea.a[jnsea.a.Length - 1] += A_2 - num6;
					}
				}
				num3 = num4 + 1;
			}
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x0008392C File Offset: 0x00081B2C
		private bool a(int A_1)
		{
			if (A_1 == this.a.GetLength(1) - 1)
			{
				return true;
			}
			for (int i = 0; i < this.a.GetLength(0); i++)
			{
				if (this.a[i, A_1] == this.a[i, A_1 + 1])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x00083984 File Offset: 0x00081B84
		internal int a(GridEXColumnSet A_1)
		{
			int num = 0;
			for (int i = 0; i < this.a.GetLength(1); i++)
			{
				if (this.a[i] == A_1)
				{
					num += this.a[i];
				}
			}
			return num;
		}

		// Token: 0x040007D9 RID: 2009
		private int a;

		// Token: 0x040007DA RID: 2010
		private int b;

		// Token: 0x040007DB RID: 2011
		private int[] a = new int[]
		{
			100
		};

		// Token: 0x040007DC RID: 2012
		private GridEXColumnSet[] a;

		// Token: 0x040007DD RID: 2013
		private JNSDZ[,] a;

		// Token: 0x040007DE RID: 2014
		internal int c = 1;

		// Token: 0x040007DF RID: 2015
		internal JNSEA[] a;
	}
}
