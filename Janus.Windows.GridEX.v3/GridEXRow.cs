using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Janus.Data;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000043 RID: 67
	public class GridEXRow
	{
		// Token: 0x06000CA7 RID: 3239 RVA: 0x0005A1D0 File Offset: 0x000583D0
		internal GridEXRow(JanusRow logicalRow, GridEX grid)
		{
			if (grid.KeepRowSettings)
			{
				JNSBV jnsbv;
				if (logicalRow is JanusDataRow)
				{
					jnsbv = JNSEE.a(((JanusDataRow)logicalRow).DataHolder);
				}
				else
				{
					jnsbv = JNSEE.a(logicalRow);
				}
				if (jnsbv.a() != null)
				{
					this.a = jnsbv.a();
				}
				else
				{
					this.a = new JNSCH();
					jnsbv.a(this.a);
				}
			}
			else
			{
				this.a = new JNSCH();
			}
			this.a = grid;
			this.a = logicalRow;
			this.a = logicalRow.DataRow;
			this.a = new GridEXCellCollection(this);
			this.a = JNSEE.a(logicalRow);
			if (this.Table.c() && this.a == RowType.Record && logicalRow is JanusDataRow)
			{
				object obj = null;
				try
				{
					obj = logicalRow.GetValue(this.Table.PreviewRowMember);
				}
				catch
				{
				}
				if (obj == null)
				{
					this.a.d = string.Empty;
				}
				else
				{
					this.a.d = JNSDI.a(obj);
				}
			}
			if (this.RowType == RowType.Record)
			{
				this.b = this.Table.c();
			}
			if (this.a == RowType.GroupHeader)
			{
				GridEXColumn column = JNSEE.a(logicalRow).Column;
				object groupValue = ((JanusGroupRow)logicalRow).GroupValue;
				GridEXGroup gridEXGroup = JNSEE.a(logicalRow);
				if (column != null && gridEXGroup.GroupInterval == GroupInterval.Value)
				{
					column.a(groupValue);
				}
				this.a = ((JanusGroupRow)logicalRow).GroupText;
				if (this.a.Length == 0 && gridEXGroup.Column != null)
				{
					this.a = gridEXGroup.Column.GroupEmptyString;
				}
				foreach (object obj2 in this.Table.GroupHeaderTotals)
				{
					GridEXGroupHeaderTotal gridEXGroupHeaderTotal = (GridEXGroupHeaderTotal)obj2;
					if (gridEXGroupHeaderTotal.ColumnAlign != null)
					{
						this.a[gridEXGroupHeaderTotal.ColumnAlign].a(this.GetSubTotal(gridEXGroupHeaderTotal.Column, gridEXGroupHeaderTotal.AggregateFunction, gridEXGroupHeaderTotal.FilterCondition), false);
						this.a[gridEXGroupHeaderTotal.ColumnAlign].Text = gridEXGroupHeaderTotal.a(this);
						this.a[gridEXGroupHeaderTotal.ColumnAlign].c = gridEXGroupHeaderTotal;
					}
				}
				this.a += this.a();
				if (groupValue is GridEXCustomGroupRow)
				{
					GridEXCustomGroupRow gridEXCustomGroupRow = groupValue as GridEXCustomGroupRow;
					if (gridEXCustomGroupRow.GroupImage != null)
					{
						this.a = gridEXCustomGroupRow.GroupImage;
						return;
					}
					this.b = gridEXCustomGroupRow.GroupImageKey;
					this.b = gridEXCustomGroupRow.GroupImageIndex;
					return;
				}
				else if (column != null && (column.ColumnType == ColumnType.Image || column.ColumnType == ColumnType.ImageAndText))
				{
					if (column.Image != null)
					{
						this.a = column.Image;
					}
					else
					{
						this.b = column.ImageKey;
						this.b = column.ImageIndex;
					}
					if (column.ValueList != null && column.ValueList.ReplaceValues)
					{
						GridEXValueListItem gridEXValueListItem = column.ValueList[((JanusGroupRow)logicalRow).OriginalGroupValue];
						if (gridEXValueListItem != null)
						{
							if (gridEXValueListItem.Image != null)
							{
								this.a = gridEXValueListItem.Image;
								return;
							}
							this.b = gridEXValueListItem.ImageIndex;
							this.b = gridEXValueListItem.ImageKey;
							if (this.b != -1 || this.b.Length > 0)
							{
								this.a = null;
								return;
							}
						}
					}
					else if (column.DropDown != null && column.DropDown.ReplaceValues)
					{
						this.a = column.DropDown.a(((JanusGroupRow)logicalRow).OriginalGroupValue);
						return;
					}
				}
			}
			else if (logicalRow is JanusTotalRow)
			{
				this.c();
			}
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0005A5C0 File Offset: 0x000587C0
		private string a()
		{
			string text = global::a.a("");
			if (this.Table.GroupHeaderTotals.Count > 0)
			{
				foreach (object obj in this.Table.GroupHeaderTotals)
				{
					GridEXGroupHeaderTotal gridEXGroupHeaderTotal = (GridEXGroupHeaderTotal)obj;
					if (gridEXGroupHeaderTotal.ColumnAlign == null)
					{
						GridEXColumn gridEXColumn = gridEXGroupHeaderTotal.Column;
						if (gridEXColumn == null && this.Table.Columns.Count > 0)
						{
							gridEXColumn = this.Table.Columns[0];
						}
						if (gridEXColumn != null)
						{
							object subTotal = this.GetSubTotal(gridEXColumn, gridEXGroupHeaderTotal.AggregateFunction, gridEXGroupHeaderTotal.FilterCondition);
							string text2;
							if (!JNSDI.a(subTotal))
							{
								if (gridEXGroupHeaderTotal.TotalFormatMode == FormatMode.UseIFormattable)
								{
									if (subTotal is IFormattable && gridEXGroupHeaderTotal.TotalFormatString.Length > 0)
									{
										text2 = ((IFormattable)subTotal).ToString(gridEXGroupHeaderTotal.TotalFormatString, JNSDI.a());
									}
									else
									{
										text2 = JNSDI.a(subTotal);
									}
								}
								else if (gridEXGroupHeaderTotal.TotalFormatString.Length > 0)
								{
									text2 = string.Format(gridEXGroupHeaderTotal.TotalFormatString, subTotal);
								}
								else
								{
									text2 = JNSDI.a(subTotal);
								}
							}
							else
							{
								text2 = global::a.a("");
							}
							if (text2.Length > 0)
							{
								text2 = gridEXGroupHeaderTotal.TotalPrefix + text2;
								text2 += gridEXGroupHeaderTotal.TotalSuffix;
								text = text + global::a.a("ᒉ") + text2;
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0005A760 File Offset: 0x00058960
		internal void a()
		{
			if (!this.a)
			{
				this.b();
				this.a = true;
				this.a = null;
				this.a = global::a.a("");
				this.a(null);
				this.a.a();
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0005A7A0 File Offset: 0x000589A0
		private void b()
		{
			if (this.a != null)
			{
				this.a.b(this);
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0005A7B6 File Offset: 0x000589B6
		public bool Selected
		{
			get
			{
				return this.a != null && JNSEE.a(this.a).a();
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x0005A7D2 File Offset: 0x000589D2
		public bool ChildrenLoaded
		{
			get
			{
				return this.a.ChildrenLoaded;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0005A7E0 File Offset: 0x000589E0
		public GridEXRow Parent
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				JanusRow parentRow = this.a.ParentRow;
				if (parentRow == null || parentRow is JanusRootRow)
				{
					return null;
				}
				while (parentRow != null && parentRow.IsVirtualRow())
				{
					parentRow = parentRow.ParentRow;
				}
				return this.GridEX.g(parentRow);
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x0005A82E File Offset: 0x00058A2E
		public bool IsVisible
		{
			get
			{
				return this.a != null && this.a.IsRowVisible();
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x0005A845 File Offset: 0x00058A45
		public int Children
		{
			get
			{
				if (this.a == null || this.a.Rows == null)
				{
					return 0;
				}
				return this.a.Rows.VisibleCount;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x0005A86E File Offset: 0x00058A6E
		public object DataRow
		{
			get
			{
				if (this.a != null)
				{
					if (this.a == RowType.Record)
					{
						return this.a.DataRow;
					}
					if (this.a == RowType.NewRecord)
					{
						return this.a.DataRow;
					}
				}
				return null;
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0005A8A4 File Offset: 0x00058AA4
		public int GetRecordCount()
		{
			if (this.a is JanusGroupRow || this.a is JanusTableRow)
			{
				JanusRow[] dataRows = this.a.GetDataRows(this.Table);
				return dataRows.Length;
			}
			if (this.a is JanusDataRow)
			{
				int num = 0;
				foreach (object obj in this.Table.ChildTables)
				{
					GridEXTable table = (GridEXTable)obj;
					num += this.GetRecordCount(table);
				}
				return num;
			}
			if (this.a is JanusTotalRow)
			{
				JanusRow[] dataRows2 = this.a.ParentRow.GetDataRows(this.Table);
				return dataRows2.Length;
			}
			return 0;
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0005A978 File Offset: 0x00058B78
		public int GetRecordCount(GridEXTable table)
		{
			if (this.a is JanusTotalRow)
			{
				JanusRow parentRow = this.a.ParentRow;
			}
			JanusRow[] dataRows = this.a.GetDataRows(table);
			return dataRows.Length;
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0005A9B0 File Offset: 0x00058BB0
		public GridEXRow[] GetChildRecords()
		{
			ArrayList arrayList = new ArrayList();
			if (this.a is JanusGroupRow || this.a is JanusTableRow)
			{
				JanusRow[] dataRows = this.a.GetDataRows(this.Table);
				foreach (JanusRow value in dataRows)
				{
					arrayList.Add(value);
				}
			}
			else if (this.a is JanusTotalRow)
			{
				JanusRow[] dataRows2 = this.a.ParentRow.GetDataRows(this.Table);
				foreach (JanusRow value2 in dataRows2)
				{
					arrayList.Add(value2);
				}
			}
			else if (this.a is JanusDataRow)
			{
				if (this.Table.t())
				{
					JanusRow[] dataRows3 = this.a.GetDataRows(this.Table);
					foreach (JanusRow value3 in dataRows3)
					{
						arrayList.Add(value3);
					}
				}
				else
				{
					foreach (object obj in this.Table.ChildTables)
					{
						GridEXTable table = (GridEXTable)obj;
						JanusRow[] dataRows4 = this.a.GetDataRows(table);
						foreach (JanusRow value4 in dataRows4)
						{
							arrayList.Add(value4);
						}
					}
				}
			}
			int count = arrayList.Count;
			GridEXRow[] array5 = new GridEXRow[count];
			for (int m = 0; m < count; m++)
			{
				array5[m] = this.GridEX.g((JanusRow)arrayList[m]);
			}
			return array5;
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0005AB8C File Offset: 0x00058D8C
		public GridEXRow[] GetChildRecords(GridEXTable table)
		{
			JanusRow parentRow = this.a;
			if (this.a is JanusTotalRow)
			{
				parentRow = this.a.ParentRow;
			}
			JanusRow[] dataRows = parentRow.GetDataRows(table);
			GridEXRow[] array = new GridEXRow[dataRows.Length];
			for (int i = 0; i < dataRows.Length; i++)
			{
				array[i] = this.GridEX.g(dataRows[i]);
			}
			return array;
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0005ABEC File Offset: 0x00058DEC
		public GridEXRow[] GetChildRows()
		{
			JanusRow parentRow = this.a;
			if (this.a is JanusTotalRow)
			{
				parentRow = this.a.ParentRow;
			}
			JanusRow[] childRows = parentRow.GetChildRows();
			if (childRows != null && childRows.Length > 0)
			{
				ArrayList arrayList = new ArrayList();
				foreach (JanusRow janusRow in childRows)
				{
					if (janusRow.IsVirtualRow())
					{
						if (!((IJanusTable)janusRow.Table).IsAuxiliaryTable)
						{
							foreach (JanusRow janusRow2 in janusRow.GetChildRows())
							{
								if (janusRow2.Visible)
								{
									arrayList.Add(janusRow2);
								}
							}
						}
					}
					else if (janusRow.Visible)
					{
						arrayList.Add(janusRow);
					}
				}
				GridEXRow[] array2 = new GridEXRow[arrayList.Count];
				for (int k = 0; k < arrayList.Count; k++)
				{
					JanusRow a_ = arrayList[k] as JanusRow;
					array2[k] = this.GridEX.g(a_);
				}
				return array2;
			}
			return new GridEXRow[0];
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0005ACF8 File Offset: 0x00058EF8
		public GridEXRow[] GetChildRows(GridEXTable table)
		{
			JanusRow parentRow = this.a;
			if (this.a is JanusTotalRow)
			{
				parentRow = this.a.ParentRow;
			}
			JanusRowCollection rows = parentRow.Rows;
			GridEXRow[] result;
			if (rows == null)
			{
				result = new GridEXRow[0];
			}
			else
			{
				JanusRow janusRow = this.a;
				if (this.a is JanusDataRow)
				{
					using (IEnumerator enumerator = ((IEnumerable)rows).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							JanusRow janusRow2 = (JanusRow)obj;
							if (janusRow2.IsVirtualRow() && janusRow2.Table == table)
							{
								janusRow = janusRow2;
								break;
							}
						}
						goto IL_AA;
					}
				}
				if (this.Table != table)
				{
					return new GridEXRow[0];
				}
				IL_AA:
				List<GridEXRow> list = new List<GridEXRow>();
				JanusRow[] childRows = janusRow.GetChildRows();
				foreach (JanusRow janusRow3 in childRows)
				{
					if (janusRow3.Visible)
					{
						list.Add(this.GridEX.g(janusRow3));
					}
				}
				result = list.ToArray();
			}
			return result;
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0005AE14 File Offset: 0x00059014
		public object GetSubTotal(GridEXColumn column, AggregateFunction aggregateFunction)
		{
			return this.GetSubTotal(column, aggregateFunction, null);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0005AE20 File Offset: 0x00059020
		public object GetSubTotal(GridEXColumn column, AggregateFunction aggregateFunction, GridEXFilterCondition filterCondition)
		{
			if (column == null && this.Table.Columns.Count > 0)
			{
				column = this.Table.Columns[0];
			}
			JanusRow parentRow = this.a;
			if (parentRow is JanusTotalRow)
			{
				parentRow = parentRow.ParentRow;
			}
			return parentRow.GetTotal(column, JNSDA.a(aggregateFunction), filterCondition);
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0005AE7C File Offset: 0x0005907C
		internal void c()
		{
			foreach (object obj in this.Table.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.AggregateFunction != AggregateFunction.None)
				{
					object total = this.a.ParentRow.GetTotal(gridEXColumn, JNSDA.a(gridEXColumn.AggregateFunction));
					this.a[gridEXColumn.Index].a(total, false);
				}
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x0005AF10 File Offset: 0x00059110
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x0005AF1D File Offset: 0x0005911D
		public string PreviewRowText
		{
			get
			{
				return this.a.d;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.a.d != value)
				{
					this.a.d = value;
					this.d(true);
				}
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x0005AF54 File Offset: 0x00059154
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x0005AF80 File Offset: 0x00059180
		public bool PreviewRowVisible
		{
			get
			{
				return !string.IsNullOrEmpty(this.PreviewRowText) && this.a.a.GetValueOrDefault(this.b);
			}
			set
			{
				if (this.a != RowType.Record)
				{
					throw new InvalidOperationException();
				}
				if (this.PreviewRowVisible != value)
				{
					this.a.a = new bool?(value);
					this.d(true);
					return;
				}
				this.a.a = new bool?(value);
			}
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0005AFCE File Offset: 0x000591CE
		internal JanusRow a()
		{
			return this.a;
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0005AFD6 File Offset: 0x000591D6
		internal void a(JanusRow A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (this.a == null)
				{
					this.a = null;
					return;
				}
				this.a = this.a.DataRow;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0005B009 File Offset: 0x00059209
		public GridEXTable Table
		{
			get
			{
				if (this.a == RowType.FilterRow)
				{
					return this.a.RootTable;
				}
				if (this.a != null)
				{
					return (GridEXTable)this.a.Table;
				}
				return null;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x0005B03C File Offset: 0x0005923C
		public int RowIndex
		{
			get
			{
				JanusDataRow janusDataRow = this.a as JanusDataRow;
				if (janusDataRow != null)
				{
					return janusDataRow.DataRowIndex;
				}
				DataHolderRow dataHolderRow = this.a as DataHolderRow;
				if (dataHolderRow != null)
				{
					return dataHolderRow.DataRowIndex;
				}
				return -1;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0005B076 File Offset: 0x00059276
		public int AbsolutePosition
		{
			get
			{
				return this.a.RecordPosition + 1;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x0005B088 File Offset: 0x00059288
		public int Position
		{
			get
			{
				if (this.a == null)
				{
					return -3;
				}
				if (this.IsVisible)
				{
					if (this.RowType == RowType.TotalRow && this.Table.a() && this.GridEX.TotalRowPosition == TotalRowPosition.BottomFixed)
					{
						return this.GridEX.RowCount;
					}
					return this.a.RowManagerPosition;
				}
				else
				{
					if (this.a is JNSCZ)
					{
						return -3;
					}
					return -1;
				}
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0005B0F5 File Offset: 0x000592F5
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x0005B102 File Offset: 0x00059302
		public int RowHeaderImageIndex
		{
			get
			{
				return this.a.b;
			}
			set
			{
				if (this.a.b != value)
				{
					this.a.b = value;
					if (value != -1)
					{
						this.a.e = global::a.a("");
					}
					this.d(true);
				}
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0005B13E File Offset: 0x0005933E
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x0005B14C File Offset: 0x0005934C
		public string RowHeaderImageKey
		{
			get
			{
				return this.a.e;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.RowHeaderImageKey != value)
				{
					this.a.e = value;
					if (value.Length > 0)
					{
						this.a.b = -1;
					}
					this.d(true);
				}
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0005B1A0 File Offset: 0x000593A0
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x0005B28F File Offset: 0x0005948F
		public string RowHeaderText
		{
			get
			{
				if (this.a.f != null)
				{
					return this.a.f;
				}
				if (this.RowType == RowType.FilterRow)
				{
					return global::a.a("");
				}
				if (this.Table != null)
				{
					switch (this.Table.a())
					{
					case RowHeaderContent.RowPosition:
						if ((this.RowType == RowType.NewRecord || this.RowType == RowType.TotalRow) && this.Table.a())
						{
							return global::a.a("");
						}
						return string.Concat(this.Position + 1);
					case RowHeaderContent.RowIndex:
						if (this.RowType == RowType.NewRecord || this.RowType == RowType.TotalRow || this.a is JNSCZ)
						{
							return global::a.a("");
						}
						return string.Concat(this.a.RecordPosition + 1);
					}
				}
				return global::a.a("");
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.a.f != value)
				{
					this.a.f = value;
					this.d(true);
				}
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0005B2C6 File Offset: 0x000594C6
		public GridEXCellCollection Cells
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x0005B2CE File Offset: 0x000594CE
		public RowType RowType
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x0005B2D6 File Offset: 0x000594D6
		// (set) Token: 0x06000CCD RID: 3277 RVA: 0x0005B309 File Offset: 0x00059509
		public bool Expanded
		{
			get
			{
				if (this.GridEX != null && this.GridEX.View != View.TableView)
				{
					return JNSEE.a(this.a).b();
				}
				return this.a.Expanded;
			}
			set
			{
				this.GridEX.a(this.a, value);
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x0005B31D File Offset: 0x0005951D
		public GridEX GridEX
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0005B328 File Offset: 0x00059528
		internal object a(GridEXColumn A_1)
		{
			if (A_1.ActAsSelector)
			{
				return this.IsChecked;
			}
			if (this.RowType == RowType.NewRecord)
			{
				if (this.DataRow == null)
				{
					return A_1.DefaultValue;
				}
				GridEXCell gridEXCell = this.Cells[A_1];
				if (gridEXCell != null && !this.Cells[A_1].DataChanged && A_1.DefaultValue != null)
				{
					return A_1.DefaultValue;
				}
				return A_1.a(this.a);
			}
			else
			{
				if (this.a.DataRow == null || A_1 == null)
				{
					return null;
				}
				return A_1.a(this.a);
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0005B3BE File Offset: 0x000595BE
		internal void a(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0005B3C7 File Offset: 0x000595C7
		internal bool a()
		{
			return this.d;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0005B3D0 File Offset: 0x000595D0
		internal void b(bool A_1)
		{
			if (A_1 != this.d)
			{
				this.d = A_1;
				if (!this.d)
				{
					foreach (object obj in ((IEnumerable)this.a))
					{
						GridEXCell gridEXCell = (GridEXCell)obj;
						gridEXCell.DataChanged = false;
					}
				}
			}
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0005B444 File Offset: 0x00059644
		internal bool b()
		{
			return this.d;
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0005B44C File Offset: 0x0005964C
		internal void c(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0005B458 File Offset: 0x00059658
		internal void d()
		{
			bool flag = false;
			foreach (object obj in ((IEnumerable)this.a))
			{
				GridEXCell gridEXCell = (GridEXCell)obj;
				if (gridEXCell.DataChanged)
				{
					flag = true;
					break;
				}
			}
			this.d = flag;
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x0005B4C0 File Offset: 0x000596C0
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x0005B593 File Offset: 0x00059793
		public string CardCaptionText
		{
			get
			{
				if (this.a.a == null)
				{
					string result = global::a.a("");
					GridEXColumn gridEXColumn = this.Table.Columns.a;
					if (gridEXColumn != null)
					{
						if (this.GridEX.CardCaptionPrefix.Length > 0)
						{
							result = this.GridEX.CardCaptionPrefix + global::a.a("ᒉ") + this.a[gridEXColumn.Index].Text;
						}
						else
						{
							result = this.a[gridEXColumn.Index].Text;
						}
					}
					else if (this.GridEX.CardCaptionPrefix.Length == 0)
					{
						result = global::a.a("");
					}
					else
					{
						result = this.GridEX.CardCaptionPrefix;
					}
					return result;
				}
				return this.a.a;
			}
			set
			{
				if (value != this.CardCaptionText)
				{
					this.a.a = value;
					this.d(false);
				}
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x0005B5B6 File Offset: 0x000597B6
		// (set) Token: 0x06000CD9 RID: 3289 RVA: 0x0005B5C3 File Offset: 0x000597C3
		public GridEXFormatStyle RowStyle
		{
			get
			{
				return this.a.a;
			}
			set
			{
				if (this.a.a != value)
				{
					this.a.a = value;
					this.d(true);
				}
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0005B5E6 File Offset: 0x000597E6
		internal GridEXFormatStyle a()
		{
			return this.a;
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0005B5EE File Offset: 0x000597EE
		internal GridEXFormatStyle b()
		{
			return this.b;
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0005B5F8 File Offset: 0x000597F8
		internal void e()
		{
			this.b = null;
			this.a = null;
			foreach (object obj in ((IEnumerable)this.a))
			{
				GridEXCell gridEXCell = (GridEXCell)obj;
				gridEXCell.e();
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0005B660 File Offset: 0x00059860
		internal void a(GridEXFormatStyle A_1, bool A_2)
		{
			if (this.a == null || !A_2)
			{
				this.a = new GridEXFormatStyle(A_1);
				return;
			}
			GridEXFormatStyle gridEXFormatStyle = this.a;
			this.a = this.a.a(A_1);
			gridEXFormatStyle.d();
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0005B6A4 File Offset: 0x000598A4
		internal void b(GridEXFormatStyle A_1, bool A_2)
		{
			if (this.b == null || !A_2)
			{
				this.b = new GridEXFormatStyle(A_1);
				return;
			}
			GridEXFormatStyle gridEXFormatStyle = this.b;
			this.b = this.b.a(A_1);
			gridEXFormatStyle.d();
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x0005B6E8 File Offset: 0x000598E8
		public int GroupConditionCount
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x0005B6F0 File Offset: 0x000598F0
		public GridEXGroup Group
		{
			get
			{
				if (this.a != null)
				{
					return (GridEXGroup)this.a.Group;
				}
				return null;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x0005B70C File Offset: 0x0005990C
		// (set) Token: 0x06000CE2 RID: 3298 RVA: 0x0005B72D File Offset: 0x0005992D
		public string GroupCaption
		{
			get
			{
				if (this.a.b == null)
				{
					return this.a;
				}
				return this.a.b;
			}
			set
			{
				if (value != this.GroupCaption || this.a.b == null)
				{
					this.a.b = value;
					this.d(false);
				}
			}
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0005B75D File Offset: 0x0005995D
		internal void d(bool A_1)
		{
			if (!this.g && this.a != null)
			{
				if (A_1)
				{
					this.a.n();
					return;
				}
				this.a.f(this);
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0005B78A File Offset: 0x0005998A
		public void Delete()
		{
			if (this.a != RowType.Record)
			{
				throw new InvalidOperationException(global::a.a("ᒭᓎᓕᓎᓝᓎᒉᓌᓊᓗᒉᓋᓎᒉᓌᓊᓕᓕᓎᓍᒉᓘᓗᓕᓢᒉᓒᓗᒉᒻᓘᓠᒽᓢᓙᓎᒗᒻᓎᓌᓘᓛᓍᒉᓛᓘᓠᓜᒗ"));
			}
			this.a.Delete();
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x0005B7AF File Offset: 0x000599AF
		public object GroupValue
		{
			get
			{
				if (this.RowType == RowType.GroupHeader && this.a != null)
				{
					return ((JanusGroupRow)this.a).GroupValue;
				}
				return null;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0005B7D4 File Offset: 0x000599D4
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x0005B7F8 File Offset: 0x000599F8
		public int GroupImageIndex
		{
			get
			{
				if (this.a.b())
				{
					return this.a.a();
				}
				return this.b;
			}
			set
			{
				if (this.a.a() != value)
				{
					this.a.a(value);
					this.a.c = global::a.a("");
					this.d(false);
					return;
				}
				this.a.a(value);
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x0005B848 File Offset: 0x00059A48
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x0005B86C File Offset: 0x00059A6C
		public string GroupImageKey
		{
			get
			{
				if (this.a.c == null)
				{
					return this.b;
				}
				return this.a.c;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.a.c != value)
				{
					this.a.c = value;
					if (value.Length > 0)
					{
						this.a.a(-1);
					}
					this.d(false);
					return;
				}
				this.a.c = value;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x0005B8D0 File Offset: 0x00059AD0
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x0005B8F1 File Offset: 0x00059AF1
		public Image GroupImage
		{
			get
			{
				if (this.a.a())
				{
					return this.a.a();
				}
				return this.a;
			}
			set
			{
				if (this.a.a() != value)
				{
					this.a.a(value);
					this.d(true);
					return;
				}
				this.a.a(value);
			}
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0005B921 File Offset: 0x00059B21
		public string GetClipString()
		{
			return this.GetClipString(true);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0005B92A File Offset: 0x00059B2A
		public string GetClipString(bool includeHeaders)
		{
			return this.GetClipString(includeHeaders, '\t', '\r');
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0005B938 File Offset: 0x00059B38
		public string GetClipString(bool includeHeaders, char columnDelimeter, char rowDelimeter)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (includeHeaders && this.Table.a(stringBuilder, columnDelimeter, rowDelimeter))
			{
				stringBuilder.Append(rowDelimeter);
			}
			this.a(stringBuilder, columnDelimeter, rowDelimeter);
			return stringBuilder.ToString();
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0005B978 File Offset: 0x00059B78
		internal void a(StringBuilder A_1, char A_2, char A_3)
		{
			switch (this.a)
			{
			case RowType.Record:
			case RowType.GroupFooter:
			case RowType.TotalRow:
				this.b(A_1, A_2, A_3);
				return;
			case RowType.NewRecord:
				break;
			case RowType.GroupHeader:
				this.a(A_1, A_2);
				break;
			default:
				return;
			}
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0005B9BC File Offset: 0x00059BBC
		private string a(string A_1)
		{
			if (A_1.Length <= 0)
			{
				return A_1;
			}
			if (A_1.IndexOf(global::a.a("ᒋ")) != -1)
			{
				return A_1.Replace(global::a.a("ᒋ"), global::a.a("ᒋᒋ"));
			}
			return A_1;
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0005BA08 File Offset: 0x00059C08
		private void a(StringBuilder A_1, char A_2)
		{
			A_1.Append('"');
			A_1.Append(this.a(this.Group.GroupPrefix));
			A_1.Append(global::a.a("ᒉ"));
			A_1.Append(this.a(this.GroupCaption));
			A_1.Append('"');
			if (this.Table.GroupHeaderTotals.Count > 0)
			{
				string[] array = new string[this.Table.Columns.Count];
				foreach (object obj in this.Table.GroupHeaderTotals)
				{
					GridEXGroupHeaderTotal gridEXGroupHeaderTotal = (GridEXGroupHeaderTotal)obj;
					if (gridEXGroupHeaderTotal.ColumnAlign != null)
					{
						array[gridEXGroupHeaderTotal.ColumnAlign.b] = this.Cells[gridEXGroupHeaderTotal.ColumnAlign].Text;
					}
				}
				for (int i = 1; i < array.Length; i++)
				{
					A_1.Append(A_2);
					if (!string.IsNullOrEmpty(array[i]))
					{
						A_1.Append('"');
						A_1.Append(array[i]);
						A_1.Append('"');
					}
				}
			}
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0005BB44 File Offset: 0x00059D44
		private void b(StringBuilder A_1, char A_2, char A_3)
		{
			if (this.Table.CellLayoutMode == CellLayoutMode.UseColumns)
			{
				this.c(A_1, A_2, A_3);
				return;
			}
			this.d(A_1, A_2, A_3);
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0005BB68 File Offset: 0x00059D68
		private void c(StringBuilder A_1, char A_2, char A_3)
		{
			GridEXColumn[] array = new GridEXColumn[this.Table.Columns.Count];
			foreach (object obj in this.Table.Columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				array[gridEXColumn.Position] = gridEXColumn;
			}
			bool flag = true;
			foreach (GridEXColumn gridEXColumn2 in array)
			{
				if (gridEXColumn2.Visible)
				{
					if (!flag)
					{
						A_1.Append(A_2);
					}
					else
					{
						flag = false;
					}
					if (gridEXColumn2.Type == typeof(string))
					{
						A_1.Append('"');
						A_1.Append(this.a(this.Cells[gridEXColumn2.Index].Text));
						A_1.Append('"');
					}
					else
					{
						A_1.Append(this.Cells[gridEXColumn2.Index].Text);
					}
				}
			}
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0005BC84 File Offset: 0x00059E84
		private void d(StringBuilder A_1, char A_2, char A_3)
		{
			GridEXColumnSet[] array = new GridEXColumnSet[this.Table.ColumnSets.Count];
			foreach (object obj in this.Table.ColumnSets)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
				array[gridEXColumnSet.d] = gridEXColumnSet;
			}
			bool flag = true;
			for (int i = 0; i < this.Table.ColumnSetRowCount; i++)
			{
				if (!flag)
				{
					A_1.Append(A_3);
				}
				else
				{
					flag = false;
				}
				bool flag2 = true;
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].Visible)
					{
						for (int k = 0; k < array[j].ColumnCount; k++)
						{
							if (!flag2)
							{
								A_1.Append(A_2);
							}
							else
							{
								flag2 = false;
							}
							GridEXColumn gridEXColumn = array[j][i, k];
							if (gridEXColumn != null && gridEXColumn.Visible && gridEXColumn.ColumnSetRow == i && gridEXColumn.ColumnSetColumn == k)
							{
								if (gridEXColumn.Type == typeof(string))
								{
									A_1.Append('"');
									A_1.Append(this.a(this.Cells[gridEXColumn.Index].Text));
									A_1.Append('"');
								}
								else
								{
									A_1.Append(this.Cells[gridEXColumn.Index].Text);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x0005BE24 File Offset: 0x0005A024
		// (set) Token: 0x06000CF6 RID: 3318 RVA: 0x0005BE3C File Offset: 0x0005A03C
		public bool IsChecked
		{
			get
			{
				return this.a != null && this.a.IsChecked;
			}
			set
			{
				if (this.a != null && (this.a == RowType.Record || this.RowType == RowType.NewRecord || this.a == RowType.GroupHeader))
				{
					this.a.IsChecked = value;
					if (this.GridEX != null)
					{
						this.GridEX.i(this);
						return;
					}
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x0005BE91 File Offset: 0x0005A091
		// (set) Token: 0x06000CF8 RID: 3320 RVA: 0x0005BEAD File Offset: 0x0005A0AD
		public RowCheckState CheckState
		{
			get
			{
				if (this.a != null)
				{
					return JNSDA.a(this.a.CheckedState);
				}
				return RowCheckState.Unchecked;
			}
			set
			{
				if (this.a != null)
				{
					this.a.CheckedState = JNSDA.a(value);
					return;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0005BECE File Offset: 0x0005A0CE
		private JNSBV a()
		{
			return JNSEE.a(this.a);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0005BEDC File Offset: 0x0005A0DC
		private void f()
		{
			if (this.a != null)
			{
				foreach (object obj in ((IEnumerable)this.a))
				{
					GridEXCell gridEXCell = (GridEXCell)obj;
					gridEXCell.b();
				}
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0005BF3C File Offset: 0x0005A13C
		public void BeginEdit()
		{
			if (this.h)
			{
				return;
			}
			if (this.a != RowType.Record && this.a != RowType.NewRecord)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓛᓘᓠᓜᒉᓝᓑᓊᓝᒉᓛᓎᓙᓛᓎᓜᓎᓗᓝᒉᓊᒉᓛᓎᓌᓘᓛᓍᒉᓌᓊᓗᒉᓋᓎᒉᓎᓍᓒᓝᓎᓍᒗ"));
			}
			this.a.BeginEdit();
			this.h = true;
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0005BF7C File Offset: 0x0005A17C
		internal void g()
		{
			if (this.a == RowType.NewRecord)
			{
				this.f();
				foreach (object obj in ((IEnumerable)this.a))
				{
					GridEXCell gridEXCell = (GridEXCell)obj;
					if (gridEXCell.Column.DefaultValue != null)
					{
						gridEXCell.Value = gridEXCell.Column.DefaultValue;
					}
				}
			}
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0005BFFC File Offset: 0x0005A1FC
		public void EndEdit()
		{
			if (!this.h)
			{
				return;
			}
			bool flag = this.d;
			this.d = false;
			try
			{
				this.h = false;
				object dataRow = this.a.DataRow;
				this.a.EndEdit();
				if (this.a == RowType.Record)
				{
					if (this.a.DataRow == null && this.a != null)
					{
						this.a = this.a.aQ().FindDataRow(dataRow);
					}
					this.f();
					if (this.a != null)
					{
						this.a.a(this, true);
					}
				}
			}
			catch (Exception ex)
			{
				this.h = true;
				this.d = flag;
				this.h();
				throw ex;
			}
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0005C0B8 File Offset: 0x0005A2B8
		internal int a()
		{
			if (this.a != null)
			{
				return this.a.RowManagerPosition;
			}
			return -1;
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0005C0CF File Offset: 0x0005A2CF
		public void CancelEdit()
		{
			this.a.CancelEdit();
			this.h = false;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0005C0E3 File Offset: 0x0005A2E3
		internal string b()
		{
			if (this.c == null)
			{
				return global::a.a("");
			}
			return this.c;
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0005C0FE File Offset: 0x0005A2FE
		internal void a(string A_1)
		{
			this.c = A_1;
			this.j = true;
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0005C110 File Offset: 0x0005A310
		public void Format()
		{
			if (this.a != null)
			{
				foreach (object obj in ((IEnumerable)this.a))
				{
					GridEXCell gridEXCell = (GridEXCell)obj;
					if (!gridEXCell.DataChanged)
					{
						gridEXCell.c();
					}
				}
				this.a.a(this, true);
				this.a.n();
				return;
			}
			throw new InvalidOperationException(global::a.a("ᒻᓘᓠᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓏᓘᓛᓖᓊᓝᓝᓎᓍᒉᓒᓏᒉᓒᓝᒉᓍᓘᓎᓜᓗᒐᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓊᒉᒰᓛᓒᓍᒮᓁᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0005C1A0 File Offset: 0x0005A3A0
		internal void h()
		{
			foreach (object obj in ((IEnumerable)this.a))
			{
				GridEXCell gridEXCell = (GridEXCell)obj;
				gridEXCell.d();
			}
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0005C1F8 File Offset: 0x0005A3F8
		internal bool c()
		{
			return this.a == RowType.GroupHeader && ((JanusGroupRow)this.a).TotalRow != null;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0005C21B File Offset: 0x0005A41B
		internal JNSCI a(GridEXColumn A_1, bool A_2)
		{
			return this.a.a(A_1, A_2);
		}

		// Token: 0x0400046E RID: 1134
		private JNSCH a;

		// Token: 0x0400046F RID: 1135
		private GridEX a;

		// Token: 0x04000470 RID: 1136
		private bool a;

		// Token: 0x04000471 RID: 1137
		private object a;

		// Token: 0x04000472 RID: 1138
		private bool b;

		// Token: 0x04000473 RID: 1139
		private JanusRow a;

		// Token: 0x04000474 RID: 1140
		private GridEXCellCollection a;

		// Token: 0x04000475 RID: 1141
		private RowType a;

		// Token: 0x04000476 RID: 1142
		internal bool c;

		// Token: 0x04000477 RID: 1143
		private bool d;

		// Token: 0x04000478 RID: 1144
		internal bool e;

		// Token: 0x04000479 RID: 1145
		internal bool f;

		// Token: 0x0400047A RID: 1146
		internal bool g;

		// Token: 0x0400047B RID: 1147
		private GridEXFormatStyle a;

		// Token: 0x0400047C RID: 1148
		private GridEXFormatStyle b;

		// Token: 0x0400047D RID: 1149
		internal int a;

		// Token: 0x0400047E RID: 1150
		private string a;

		// Token: 0x0400047F RID: 1151
		private int b = -1;

		// Token: 0x04000480 RID: 1152
		private string b = global::a.a("");

		// Token: 0x04000481 RID: 1153
		private Image a;

		// Token: 0x04000482 RID: 1154
		internal bool h;

		// Token: 0x04000483 RID: 1155
		internal bool i;

		// Token: 0x04000484 RID: 1156
		private string c;

		// Token: 0x04000485 RID: 1157
		internal bool j;
	}
}
