using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using Janus.Data;

namespace Janus.Windows.GridEX.Export
{
	// Token: 0x020000F7 RID: 247
	internal class JNSCU
	{
		// Token: 0x06001748 RID: 5960 RVA: 0x0008D44F File Offset: 0x0008B64F
		public JNSCU()
		{
			this.b = global::a.a("ᓜᓜ");
			this.a = global::a.a("ᓞᓛᓗᒣᓜᓌᓑᓎᓖᓊᓜᒖᓖᓒᓌᓛᓘᓜᓘᓏᓝᒖᓌᓘᓖᒣᓘᓏᓏᓒᓌᓎᒣᓜᓙᓛᓎᓊᓍᓜᓑᓎᓎᓝ");
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x0008D477 File Offset: 0x0008B677
		private string a()
		{
			return this.a;
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x0008D47F File Offset: 0x0008B67F
		private string b()
		{
			return this.b;
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x0008D488 File Offset: 0x0008B688
		private float a(Control A_1)
		{
			Graphics graphics = A_1.CreateGraphics();
			float dpiX = graphics.DpiX;
			graphics.Dispose();
			return dpiX;
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x0008D4AA File Offset: 0x0008B6AA
		private float a(int A_1)
		{
			return (float)A_1 / this.a * 72f;
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x0008D4BC File Offset: 0x0008B6BC
		private JNSBK[] a(JNSCE A_1, GridEX A_2, GridEXTable[] A_3)
		{
			int num = 1;
			int num2 = 0;
			int num3 = 0;
			foreach (GridEXTable gridEXTable in A_3)
			{
				int num4 = 0;
				if (gridEXTable.p())
				{
					num4 = 1;
					num2 = 1;
					num3 = 1;
				}
				if (gridEXTable.CellLayoutMode == CellLayoutMode.UseColumnSets)
				{
					if (gridEXTable.b())
					{
						num4++;
						num3++;
					}
					if (gridEXTable.d())
					{
						num4 += gridEXTable.ColumnSetRowCount;
					}
				}
				else if (gridEXTable.d())
				{
					num4++;
				}
				if (num4 > num)
				{
					num = num4;
				}
			}
			JNSBK[] array = new JNSBK[num];
			for (int j = 0; j < num; j++)
			{
				array[j] = new JNSBK();
			}
			int num5 = 1;
			foreach (GridEXTable gridEXTable2 in A_3)
			{
				this.a.Add(gridEXTable2, num5);
				GridEXFormatStyle gridEXFormatStyle = A_2.b(gridEXTable2);
				for (int l = 0; l < gridEXTable2.Groups.Count; l++)
				{
					A_1.a().Add(new JNSBL(this.a(A_2.GroupIndent)));
					for (int m = 0; m < array.Length; m++)
					{
						JNSDE jnsde = this.a(null, global::a.a(""));
						jnsde.a().a(gridEXFormatStyle, A_2);
						array[m].a().Add(jnsde);
					}
					num5++;
				}
				if (gridEXTable2.CellLayoutMode == CellLayoutMode.UseColumns)
				{
					for (int n = 0; n < gridEXTable2.Columns.Count; n++)
					{
						GridEXColumn columnInPosition = gridEXTable2.Columns.GetColumnInPosition(n);
						if (columnInPosition != null && columnInPosition.Visible)
						{
							A_1.a().Add(new JNSBL(this.a(columnInPosition.Width)));
							GridEXFormatStyle a_ = gridEXFormatStyle.a(columnInPosition.HeaderStyle);
							JNSDE jnsde = this.a(columnInPosition.Caption, columnInPosition.Caption);
							jnsde.a().a(a_, A_2);
							array[array.Length - 1].a().Add(jnsde);
							num5++;
						}
					}
				}
				else
				{
					for (int num6 = 0; num6 < gridEXTable2.ColumnSets.Count; num6++)
					{
						GridEXColumnSet columnSetInPosition = gridEXTable2.ColumnSets.GetColumnSetInPosition(num6);
						if (columnSetInPosition.Visible)
						{
							int num7 = num5;
							for (int num8 = 0; num8 < columnSetInPosition.ColumnCount; num8++)
							{
								A_1.a().Add(new JNSBL(this.a(columnSetInPosition.GetColumnWidth(num8))));
								for (int num9 = 0; num9 < gridEXTable2.ColumnSetRowCount; num9++)
								{
									if (gridEXTable2.d())
									{
										GridEXColumn gridEXColumn = columnSetInPosition[num9, num8];
										if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.ColumnSetRow == num9 && gridEXColumn.ColumnSetColumn == num8)
										{
											GridEXFormatStyle a_2 = gridEXFormatStyle.a(gridEXColumn.HeaderStyle);
											JNSDE jnsde = this.a(gridEXColumn.Caption, gridEXColumn.Caption);
											jnsde.a().a(a_2, A_2);
											jnsde.a(gridEXColumn.ColSpan - 1);
											array[num3 + num9].a().Add(jnsde);
										}
										else if (gridEXColumn == null || gridEXColumn.ColumnSetRow != num9)
										{
											JNSDE jnsde = this.a(global::a.a(""), global::a.a(""));
											jnsde.a().a(gridEXFormatStyle, A_2);
											array[num3 + num9].a().Add(jnsde);
										}
									}
								}
								num5++;
							}
							if (gridEXTable2.b())
							{
								GridEXFormatStyle a_3 = gridEXFormatStyle.a(columnSetInPosition.HeaderStyle);
								JNSDE jnsde = this.a(columnSetInPosition.Caption, columnSetInPosition.Caption);
								jnsde.a().a(a_3, A_2);
								jnsde.a(num5 - num7 - 1);
								array[num2].a().Add(jnsde);
							}
						}
					}
				}
				if (gridEXTable2.p())
				{
					JNSDE jnsde = this.a(gridEXTable2.Caption, gridEXTable2.Caption);
					jnsde.a().a(gridEXFormatStyle, A_2);
					jnsde.a(num5 - (int)this.a[gridEXTable2] - 1);
					array[0].a().Add(jnsde);
				}
			}
			return array;
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x0008D918 File Offset: 0x0008BB18
		private void a(JNSCE A_1, GridEXExporter A_2, GridEXRow[] A_3, GridEXTable[] A_4)
		{
			new JNSBJ();
			GridEX gridEX = A_2.GridEX;
			JNSBK[] array = this.a(A_1, gridEX, A_4);
			if (A_2.IncludeHeaders)
			{
				foreach (JNSBK item in array)
				{
					A_1.a().Add(item);
				}
			}
			foreach (GridEXRow a_ in A_3)
			{
				this.a(A_1, A_2, a_);
			}
			if ((A_2.GridEX.RootTable.TotalRow != InheritableBoolean.False || A_2.GridEX.TotalRow == InheritableBoolean.True) && A_2.ExportMode == ExportMode.AllRows)
			{
				this.a(A_1, A_2, A_2.GridEX.GetTotalRow());
			}
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x0008D9D0 File Offset: 0x0008BBD0
		private void a(JNSCE A_1, GridEXExporter A_2, GridEXRow A_3)
		{
			if (A_3 == null)
			{
				return;
			}
			bool flag = true;
			switch (A_2.ExportMode)
			{
			case ExportMode.SelectedRows:
				flag = A_3.Selected;
				break;
			case ExportMode.CheckedRows:
				flag = (A_3.CheckState != RowCheckState.Unchecked);
				break;
			}
			if (flag)
			{
				switch (A_3.RowType)
				{
				case RowType.Record:
					this.c(A_1, A_2.GridEX, A_3);
					break;
				case RowType.GroupHeader:
					this.a(A_1, A_2.GridEX, A_3);
					break;
				case RowType.GroupFooter:
					this.b(A_1, A_2.GridEX, A_3);
					break;
				case RowType.TotalRow:
					this.d(A_1, A_2.GridEX, A_3);
					break;
				}
			}
			if (A_3.RowType == RowType.GroupHeader)
			{
				if (A_3.Expanded || A_2.IncludeCollapsedRows)
				{
					foreach (GridEXRow a_ in A_3.GetChildRows())
					{
						this.a(A_1, A_2, a_);
					}
					return;
				}
				if (!A_3.Expanded && A_3.Table.a() == GroupTotals.Always)
				{
					GridEXRow a_2 = A_2.GridEX.g(((JanusGroupRow)A_3.a()).TotalRow);
					this.a(A_1, A_2, a_2);
					return;
				}
			}
			else if (A_3.RowType == RowType.Record)
			{
				bool flag2 = A_3.Table.ChildTables.Count > 0 && A_2.IncludeChildTables;
				if (!flag2)
				{
					flag2 = A_3.Table.t();
				}
				if (flag2 && (A_3.Expanded || A_2.IncludeCollapsedRows))
				{
					foreach (GridEXRow a_3 in A_3.GetChildRows())
					{
						this.a(A_1, A_2, a_3);
					}
				}
			}
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x0008DB74 File Offset: 0x0008BD74
		private JNSDE a(object A_1, string A_2)
		{
			JNSDE jnsde = new JNSDE();
			jnsde.a(A_1);
			jnsde.b(A_2);
			return jnsde;
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x0008DB98 File Offset: 0x0008BD98
		private void a(JNSCE A_1, GridEX A_2, GridEXRow A_3)
		{
			JNSBK jnsbk = new JNSBK();
			jnsbk.a = (int)this.a[A_3.Table];
			GridEXFormatStyle gridEXFormatStyle = A_2.g(A_3.Table);
			GridEXFormatStyle a_;
			for (int i = 0; i < A_3.Group.Index; i++)
			{
				if (A_3.Table.Groups[i].Column != null)
				{
					a_ = gridEXFormatStyle.a(A_3.Table.Groups[i].Column.GroupRowStyle);
				}
				else
				{
					a_ = gridEXFormatStyle;
				}
				JNSDE jnsde = this.a(null, global::a.a(""));
				jnsde.a().a(a_, A_2);
				jnsbk.a().Add(jnsde);
			}
			JNSDE jnsde2 = this.a(null, A_3.Group.GroupPrefix + global::a.a("ᒉ") + A_3.GroupCaption);
			jnsde2.a(true);
			if (A_3.Group.Column != null)
			{
				a_ = gridEXFormatStyle.a(A_3.Group.Column.GroupRowStyle);
			}
			else
			{
				a_ = gridEXFormatStyle;
			}
			jnsde2.a().a(a_, A_2);
			bool flag = false;
			foreach (object obj in ((IEnumerable)A_3.Cells))
			{
				GridEXCell gridEXCell = (GridEXCell)obj;
				if (gridEXCell.Text.Length > 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				jnsde2.a(A_3.Table.Groups.Count - A_3.Group.Index - 1);
				jnsbk.a().Add(jnsde2);
				bool flag2 = false;
				for (int j = 0; j < A_3.Table.Columns.Count; j++)
				{
					GridEXColumn columnInPosition = A_3.Table.Columns.GetColumnInPosition(j);
					if (columnInPosition.Visible)
					{
						if (A_3.Cells[columnInPosition].Text.Length > 0 || flag2)
						{
							flag2 = true;
							JNSDE jnsde3 = this.a(A_3.Cells[columnInPosition].Value, A_3.Cells[columnInPosition].Text);
							jnsde3.a().a(a_, A_2);
							GridEXGroupHeaderTotal gridEXGroupHeaderTotal = A_3.Cells[columnInPosition].c as GridEXGroupHeaderTotal;
							if (gridEXGroupHeaderTotal != null && gridEXGroupHeaderTotal.TotalFormatMode == FormatMode.UseIFormattable)
							{
								jnsde3.a(false);
								jnsde3.c(gridEXGroupHeaderTotal.TotalFormatString);
								jnsde3.a(TypeCode.Double);
							}
							else
							{
								jnsde3.a(true);
							}
							jnsbk.a().Add(jnsde3);
						}
						else if (!flag2)
						{
							JNSDE jnsde4 = jnsde2;
							jnsde4.a(jnsde4.a() + 1);
						}
					}
				}
			}
			else
			{
				jnsde2.a(A_3.Table.Columns.a() + (A_3.Table.Groups.Count - A_3.Group.Index) - 1);
				jnsbk.a().Add(jnsde2);
			}
			A_1.a().Add(jnsbk);
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x0008DEC4 File Offset: 0x0008C0C4
		private void b(JNSCE A_1, GridEX A_2, GridEXRow A_3)
		{
			int num;
			if (A_3.Table.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				num = 1;
			}
			else
			{
				num = A_3.Table.ColumnSetRowCount;
			}
			JNSBK[] array = new JNSBK[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new JNSBK();
				array[i].a = (int)this.a[A_3.Table];
			}
			GridEXFormatStyle gridEXFormatStyle = A_2.g(A_3.Table);
			GridEXFormatStyle gridEXFormatStyle2;
			for (int j = 0; j < A_3.Table.Groups.Count; j++)
			{
				GridEXColumn column;
				if (j > A_3.Group.Index)
				{
					column = A_3.Group.Column;
				}
				else
				{
					column = A_3.Table.Groups[j].Column;
				}
				if (column != null)
				{
					gridEXFormatStyle2 = gridEXFormatStyle.a(column.GroupRowStyle);
				}
				else
				{
					gridEXFormatStyle2 = gridEXFormatStyle;
				}
				for (int k = 0; k < num; k++)
				{
					JNSDE jnsde = this.a(null, global::a.a(""));
					jnsde.a().a(gridEXFormatStyle2, A_2);
					array[k].a().Add(jnsde);
				}
			}
			if (A_3.Group.Column != null)
			{
				gridEXFormatStyle2 = gridEXFormatStyle.a(A_3.Group.Column.GroupRowStyle);
			}
			else
			{
				gridEXFormatStyle2 = gridEXFormatStyle;
			}
			if (A_3.Table.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				for (int l = 0; l < A_3.Table.Columns.Count; l++)
				{
					GridEXColumn columnInPosition = A_3.Table.Columns.GetColumnInPosition(l);
					if (columnInPosition.Visible)
					{
						GridEXFormatStyle a_ = gridEXFormatStyle2.a(A_3.Cells[columnInPosition].FormatStyle);
						JNSDE jnsde = this.a(A_3.Cells[columnInPosition].Value, A_3.Cells[columnInPosition].Text);
						switch (columnInPosition.AggregateFunction)
						{
						case AggregateFunction.Count:
						case AggregateFunction.Sum:
						case AggregateFunction.Average:
						case AggregateFunction.StdDeviation:
						case AggregateFunction.ValueCount:
							jnsde.a(TypeCode.Double);
							break;
						case AggregateFunction.Min:
						case AggregateFunction.Max:
							goto IL_1FF;
						default:
							goto IL_1FF;
						}
						IL_20D:
						jnsde.a().a(a_, A_2);
						if (columnInPosition.TotalFormatString.Length > 0)
						{
							if (columnInPosition.TotalFormatMode == FormatMode.UseIFormattable)
							{
								string text = columnInPosition.a(A_3.Cells[columnInPosition].Value, true);
								if (text == A_3.Cells[columnInPosition].Text)
								{
									jnsde.c(columnInPosition.FormatString);
								}
								else
								{
									jnsde.a(true);
								}
							}
							else
							{
								jnsde.a(true);
							}
						}
						if (jnsde.a() == null || jnsde.a() == DBNull.Value)
						{
							jnsde.a(true);
						}
						array[0].a().Add(jnsde);
						goto IL_2BC;
						IL_1FF:
						jnsde.a(columnInPosition.DataTypeCode);
						goto IL_20D;
					}
					IL_2BC:;
				}
			}
			else
			{
				for (int m = 0; m < A_3.Table.ColumnSets.Count; m++)
				{
					GridEXColumnSet columnSetInPosition = A_3.Table.ColumnSets.GetColumnSetInPosition(m);
					if (columnSetInPosition.Visible)
					{
						for (int n = 0; n < columnSetInPosition.ColumnCount; n++)
						{
							for (int num2 = 0; num2 < A_3.Table.ColumnSetRowCount; num2++)
							{
								GridEXColumn gridEXColumn = columnSetInPosition[num2, n];
								if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.j == num2 && gridEXColumn.ColumnSetColumn == n)
								{
									GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle.a(gridEXColumn.CellStyle);
									GridEXFormatStyle a_2 = gridEXFormatStyle3.a(A_3.Cells[gridEXColumn].FormatStyle);
									JNSDE jnsde = this.a(A_3.Cells[gridEXColumn].Value, A_3.Cells[gridEXColumn].Text);
									switch (gridEXColumn.AggregateFunction)
									{
									case AggregateFunction.Count:
									case AggregateFunction.Sum:
									case AggregateFunction.Average:
									case AggregateFunction.StdDeviation:
									case AggregateFunction.ValueCount:
										jnsde.a(TypeCode.Double);
										break;
									case AggregateFunction.Min:
									case AggregateFunction.Max:
										goto IL_3E3;
									default:
										goto IL_3E3;
									}
									IL_3F1:
									jnsde.a().a(a_2, A_2);
									if (gridEXColumn.TotalFormatString.Length > 0)
									{
										if (gridEXColumn.TotalFormatMode == FormatMode.UseIFormattable)
										{
											string text2 = gridEXColumn.a(A_3.Cells[gridEXColumn].Value, true);
											if (text2 == A_3.Cells[gridEXColumn].Text)
											{
												jnsde.c(gridEXColumn.FormatString);
											}
											else
											{
												jnsde.a(true);
											}
										}
										else
										{
											jnsde.a(true);
										}
									}
									if (jnsde.a() == null || jnsde.a() == DBNull.Value)
									{
										jnsde.a(true);
									}
									jnsde.a(gridEXColumn.ColSpan - 1);
									array[num2].a().Add(jnsde);
									goto IL_4FC;
									IL_3E3:
									jnsde.a(gridEXColumn.DataTypeCode);
									goto IL_3F1;
								}
								if (gridEXColumn == null || gridEXColumn.ColumnSetRow != num2)
								{
									JNSDE jnsde = this.a(global::a.a(""), global::a.a(""));
									jnsde.a().a(gridEXFormatStyle, A_2);
									array[num2].a().Add(jnsde);
								}
								IL_4FC:;
							}
						}
					}
				}
			}
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				A_1.a().Add(array[num3]);
			}
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x0008E438 File Offset: 0x0008C638
		private void c(JNSCE A_1, GridEX A_2, GridEXRow A_3)
		{
			int num;
			if (A_3.Table.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				num = 1;
			}
			else
			{
				num = A_3.Table.ColumnSetRowCount;
			}
			JNSBK[] array = new JNSBK[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new JNSBK();
				array[i].a = (int)this.a[A_3.Table];
			}
			GridEXFormatStyle gridEXFormatStyle;
			if (A_3.Table.Groups.Count > 0)
			{
				gridEXFormatStyle = A_2.g(A_3.Table);
				for (int j = 0; j < A_3.Table.Groups.Count; j++)
				{
					GridEXFormatStyle a_;
					if (A_3.Table.Groups[j].Column != null)
					{
						a_ = gridEXFormatStyle.a(A_3.Table.Groups[j].Column.GroupRowStyle);
					}
					else
					{
						a_ = gridEXFormatStyle;
					}
					for (int k = 0; k < num; k++)
					{
						JNSDE jnsde = this.a(null, global::a.a(""));
						jnsde.a().a(a_, A_2);
						array[k].a().Add(jnsde);
					}
				}
			}
			gridEXFormatStyle = A_2.a(A_3.Table, A_3.a());
			GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(A_3.RowStyle);
			gridEXFormatStyle2 = gridEXFormatStyle2.a(A_3.a());
			if (A_3.Table.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				for (int l = 0; l < A_3.Table.Columns.Count; l++)
				{
					GridEXColumn columnInPosition = A_3.Table.Columns.GetColumnInPosition(l);
					if (columnInPosition.Visible)
					{
						GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle2.a(columnInPosition.CellStyle);
						GridEXFormatStyle gridEXFormatStyle4 = gridEXFormatStyle3.a(A_3.Cells[columnInPosition.Index].a());
						GridEXFormatStyle a_2 = gridEXFormatStyle4.a(A_3.Cells[columnInPosition].FormatStyle);
						JNSDE jnsde = this.a(A_3.Cells[columnInPosition].Value, A_3.Cells[columnInPosition].Text);
						if (columnInPosition.Type.IsEnum)
						{
							jnsde.a(true);
						}
						jnsde.a(columnInPosition.DataTypeCode);
						jnsde.a().a(a_2, A_2);
						if (columnInPosition.FormatString.Length > 0)
						{
							if (columnInPosition.FormatMode == FormatMode.UseIFormattable)
							{
								string text = columnInPosition.a(A_3.Cells[columnInPosition].Value, true);
								if (text == A_3.Cells[columnInPosition].Text)
								{
									jnsde.c(columnInPosition.FormatString);
								}
								else
								{
									jnsde.a(true);
								}
							}
							else
							{
								jnsde.a(true);
							}
						}
						else
						{
							string text2 = columnInPosition.a(A_3.Cells[columnInPosition].Value, true);
							if (text2 != A_3.Cells[columnInPosition].Text)
							{
								jnsde.a(true);
							}
						}
						if (columnInPosition.HasValueList && columnInPosition.ValueList.ReplaceValues)
						{
							jnsde.a(true);
						}
						else if (columnInPosition.DropDown != null && columnInPosition.DropDown.ReplaceValues)
						{
							jnsde.a(true);
						}
						array[0].a().Add(jnsde);
					}
				}
			}
			else
			{
				for (int m = 0; m < A_3.Table.ColumnSets.Count; m++)
				{
					GridEXColumnSet columnSetInPosition = A_3.Table.ColumnSets.GetColumnSetInPosition(m);
					if (columnSetInPosition.Visible)
					{
						for (int n = 0; n < A_3.Table.ColumnSetRowCount; n++)
						{
							for (int num2 = 0; num2 < columnSetInPosition.ColumnCount; num2++)
							{
								GridEXColumn gridEXColumn = columnSetInPosition[n, num2];
								if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.j == n && gridEXColumn.ColumnSetColumn == num2)
								{
									GridEXFormatStyle gridEXFormatStyle5 = gridEXFormatStyle2.a(gridEXColumn.CellStyle);
									GridEXFormatStyle a_3 = gridEXFormatStyle5.a(A_3.Cells[gridEXColumn].FormatStyle);
									JNSDE jnsde = this.a(A_3.Cells[gridEXColumn].Value, A_3.Cells[gridEXColumn].Text);
									jnsde.a(gridEXColumn.DataTypeCode);
									jnsde.a().a(a_3, A_2);
									if (gridEXColumn.FormatString.Length > 0)
									{
										if (gridEXColumn.FormatMode == FormatMode.UseIFormattable)
										{
											string text3 = gridEXColumn.a(A_3.Cells[gridEXColumn].Value, true);
											if (text3 == A_3.Cells[gridEXColumn].Text)
											{
												jnsde.c(gridEXColumn.FormatString);
											}
											else
											{
												jnsde.a(true);
											}
										}
										else
										{
											jnsde.a(true);
										}
									}
									if (gridEXColumn.HasValueList && gridEXColumn.ValueList.ReplaceValues)
									{
										jnsde.a(true);
									}
									else if (gridEXColumn.DropDown != null && gridEXColumn.DropDown.ReplaceValues)
									{
										jnsde.a(true);
									}
									jnsde.a(gridEXColumn.ColSpan - 1);
									array[n].a().Add(jnsde);
								}
								else if (gridEXColumn == null || gridEXColumn.ColumnSetRow != n)
								{
									JNSDE jnsde = this.a(global::a.a(""), global::a.a(""));
									jnsde.a().a(gridEXFormatStyle, A_2);
									array[n].a().Add(jnsde);
								}
							}
						}
					}
				}
			}
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				A_1.a().Add(array[num3]);
			}
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x0008EA10 File Offset: 0x0008CC10
		private void d(JNSCE A_1, GridEX A_2, GridEXRow A_3)
		{
			int num;
			if (A_3.Table.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				num = 1;
			}
			else
			{
				num = A_3.Table.ColumnSetRowCount;
			}
			JNSBK[] array = new JNSBK[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = new JNSBK();
				array[i].a = (int)this.a[A_3.Table];
			}
			GridEXFormatStyle gridEXFormatStyle;
			if (A_3.Table.Groups.Count > 0)
			{
				gridEXFormatStyle = A_2.g(A_3.Table);
				for (int j = 0; j < A_3.Table.Groups.Count; j++)
				{
					GridEXFormatStyle a_;
					if (A_3.Table.Groups[j].Column != null)
					{
						a_ = gridEXFormatStyle.a(A_3.Table.Groups[j].Column.GroupRowStyle);
					}
					else
					{
						a_ = gridEXFormatStyle;
					}
					for (int k = 0; k < num; k++)
					{
						JNSDE jnsde = this.a(null, global::a.a(""));
						jnsde.a().a(a_, A_2);
						array[k].a().Add(jnsde);
					}
				}
			}
			gridEXFormatStyle = A_2.f(A_3.Table);
			if (A_3.Table.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				for (int l = 0; l < A_3.Table.Columns.Count; l++)
				{
					GridEXColumn columnInPosition = A_3.Table.Columns.GetColumnInPosition(l);
					if (columnInPosition.Visible)
					{
						GridEXFormatStyle gridEXFormatStyle2 = gridEXFormatStyle.a(columnInPosition.CellStyle);
						GridEXFormatStyle a_2 = gridEXFormatStyle2.a(A_3.Cells[columnInPosition].FormatStyle);
						JNSDE jnsde = this.a(A_3.Cells[columnInPosition].Value, A_3.Cells[columnInPosition].Text);
						switch (columnInPosition.AggregateFunction)
						{
						case AggregateFunction.Count:
						case AggregateFunction.Sum:
						case AggregateFunction.Average:
						case AggregateFunction.StdDeviation:
						case AggregateFunction.ValueCount:
							jnsde.a(TypeCode.Double);
							break;
						case AggregateFunction.Min:
						case AggregateFunction.Max:
							goto IL_1FA;
						default:
							goto IL_1FA;
						}
						IL_208:
						jnsde.a().a(a_2, A_2);
						if (columnInPosition.TotalFormatString.Length > 0)
						{
							if (columnInPosition.TotalFormatMode == FormatMode.UseIFormattable)
							{
								string text = columnInPosition.a(A_3.Cells[columnInPosition].Value, true);
								if (text == A_3.Cells[columnInPosition].Text)
								{
									jnsde.c(columnInPosition.FormatString);
								}
								else
								{
									jnsde.a(true);
								}
							}
							else
							{
								jnsde.a(true);
							}
						}
						if (jnsde.a() == null || jnsde.a() == DBNull.Value)
						{
							jnsde.a(true);
						}
						array[0].a().Add(jnsde);
						goto IL_2B7;
						IL_1FA:
						jnsde.a(columnInPosition.DataTypeCode);
						goto IL_208;
					}
					IL_2B7:;
				}
			}
			else
			{
				for (int m = 0; m < A_3.Table.ColumnSets.Count; m++)
				{
					GridEXColumnSet columnSetInPosition = A_3.Table.ColumnSets.GetColumnSetInPosition(m);
					if (columnSetInPosition.Visible)
					{
						for (int n = 0; n < columnSetInPosition.ColumnCount; n++)
						{
							for (int num2 = 0; num2 < A_3.Table.ColumnSetRowCount; num2++)
							{
								GridEXColumn gridEXColumn = columnSetInPosition[num2, n];
								if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.j == num2 && gridEXColumn.ColumnSetColumn == n)
								{
									GridEXFormatStyle gridEXFormatStyle3 = gridEXFormatStyle.a(gridEXColumn.CellStyle);
									GridEXFormatStyle a_3 = gridEXFormatStyle3.a(A_3.Cells[gridEXColumn].FormatStyle);
									JNSDE jnsde = this.a(A_3.Cells[gridEXColumn].Value, A_3.Cells[gridEXColumn].Text);
									switch (gridEXColumn.AggregateFunction)
									{
									case AggregateFunction.Count:
									case AggregateFunction.Sum:
									case AggregateFunction.Average:
									case AggregateFunction.StdDeviation:
									case AggregateFunction.ValueCount:
										jnsde.a(TypeCode.Double);
										break;
									case AggregateFunction.Min:
									case AggregateFunction.Max:
										goto IL_3DE;
									default:
										goto IL_3DE;
									}
									IL_3EC:
									jnsde.a().a(a_3, A_2);
									if (gridEXColumn.TotalFormatString.Length > 0)
									{
										if (gridEXColumn.TotalFormatMode == FormatMode.UseIFormattable)
										{
											string text2 = gridEXColumn.a(A_3.Cells[gridEXColumn].Value, true);
											if (text2 == A_3.Cells[gridEXColumn].Text)
											{
												jnsde.c(gridEXColumn.FormatString);
											}
											else
											{
												jnsde.a(true);
											}
										}
										else
										{
											jnsde.a(true);
										}
									}
									if (jnsde.a() == null || jnsde.a() == DBNull.Value)
									{
										jnsde.a(true);
									}
									jnsde.a(gridEXColumn.ColSpan - 1);
									array[num2].a().Add(jnsde);
									goto IL_4F7;
									IL_3DE:
									jnsde.a(gridEXColumn.DataTypeCode);
									goto IL_3EC;
								}
								if (gridEXColumn == null || gridEXColumn.ColumnSetRow != num2)
								{
									JNSDE jnsde = this.a(global::a.a(""), global::a.a(""));
									jnsde.a().a(gridEXFormatStyle, A_2);
									array[num2].a().Add(jnsde);
								}
								IL_4F7:;
							}
						}
					}
				}
			}
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				A_1.a().Add(array[num3]);
			}
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x0008EF80 File Offset: 0x0008D180
		public void a(Stream A_1, GridEXExporter A_2, GridEXRow[] A_3)
		{
			this.a = new Hashtable();
			JNSCE jnsce = new JNSCE();
			this.a = this.a(A_2.GridEX);
			GridEXTable[] array;
			if (A_2.IncludeChildTables)
			{
				array = new GridEXTable[A_2.GridEX.Tables.Count];
				for (int i = 0; i < A_2.GridEX.Tables.Count; i++)
				{
					array[i] = A_2.GridEX.Tables[i];
				}
			}
			else
			{
				array = new GridEXTable[]
				{
					A_2.GridEX.RootTable
				};
			}
			this.a(jnsce, A_2, A_3, array);
			XmlTextWriter a_ = new XmlTextWriter(A_1, Encoding.UTF8);
			jnsce.a(a_, A_2);
			A_1.Flush();
		}

		// Token: 0x040008CE RID: 2254
		private string a;

		// Token: 0x040008CF RID: 2255
		private string b;

		// Token: 0x040008D0 RID: 2256
		private float a;

		// Token: 0x040008D1 RID: 2257
		private Hashtable a;
	}
}
