using System;
using System.Collections;
using System.Data;
using System.Windows.Forms;
using Janus.Data;

namespace Janus.Windows.GridEX.Data
{
	// Token: 0x0200007E RID: 126
	internal class JNSDG : DataSourceManager
	{
		// Token: 0x0600115D RID: 4445 RVA: 0x0006EDFC File Offset: 0x0006CFFC
		internal JNSDG(GridEX owner)
		{
			this.a = owner;
			this.a = new JNSCB(this);
			this.a = new JNSCZ(this);
			base.HasRowManager = true;
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0006EE2A File Offset: 0x0006D02A
		protected override void OnBeforeReset()
		{
			base.OnBeforeReset();
			if (this.a() != null)
			{
				this.a().UpdateData();
				if (this.a().DataChanged)
				{
					this.a().CancelCurrentEdit();
				}
			}
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x0006EE5E File Offset: 0x0006D05E
		internal GridEX a()
		{
			return this.a;
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x0006EE66 File Offset: 0x0006D066
		protected override JanusTableBase CreateJanusTable()
		{
			return new GridEXTable();
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0006EE70 File Offset: 0x0006D070
		protected override void SetDefaultValues(JanusNewDataRow dataRow)
		{
			base.SetDefaultValues(dataRow);
			if (dataRow != null && dataRow.Table != null)
			{
				GridEXTable gridEXTable = (GridEXTable)dataRow.Table;
				foreach (object obj in gridEXTable.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (gridEXColumn.DefaultValue != null)
					{
						dataRow.SetValue(gridEXColumn, gridEXColumn.DefaultValue);
					}
				}
			}
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0006EEF8 File Offset: 0x0006D0F8
		public override IJanusCondition CreateJanusCondition()
		{
			return new GridEXFilterCondition();
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0006EEFF File Offset: 0x0006D0FF
		protected override JanusFieldBase CreateJanusField()
		{
			return new GridEXColumn();
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x0006EF06 File Offset: 0x0006D106
		internal JNSCB a()
		{
			return this.a;
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0006EF0E File Offset: 0x0006D10E
		internal JNSCZ a()
		{
			return this.a;
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0006EF18 File Offset: 0x0006D118
		private JanusRow a(JanusRow A_1, JanusTableBase A_2, object A_3)
		{
			if (A_1.Rows == null)
			{
				return null;
			}
			foreach (object obj in ((IEnumerable)A_1.Rows))
			{
				JanusRow janusRow = (JanusRow)obj;
				if (janusRow is JanusDataRow)
				{
					if (janusRow.DataRow == A_3)
					{
						return janusRow;
					}
				}
				else
				{
					JanusRow janusRow2 = this.a(A_1, A_2, A_3);
					if (janusRow2 != null)
					{
						return janusRow2;
					}
				}
			}
			return null;
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0006EFA0 File Offset: 0x0006D1A0
		internal int a()
		{
			if (base.RootRow == null)
			{
				return 0;
			}
			return base.RootRow.RecordCount;
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x0006EFB7 File Offset: 0x0006D1B7
		internal JanusNewDataRow a()
		{
			if (base.RootRow == null)
			{
				return null;
			}
			return base.RootRow.NewRow;
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x0006EFCE File Offset: 0x0006D1CE
		protected override bool IncludeTotalRowInRowManager()
		{
			return this.a.View == View.TableView && this.a.TotalRowPosition == TotalRowPosition.BottomScrollable;
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x0006EFED File Offset: 0x0006D1ED
		internal JanusTotalRow a()
		{
			if (base.RootRow == null)
			{
				return null;
			}
			return base.RootRow.TotalRow;
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x0006F004 File Offset: 0x0006D204
		internal ArrayList a(bool A_1, bool A_2)
		{
			ArrayList arrayList = new ArrayList();
			if (base.RootRow != null)
			{
				this.a(arrayList, base.RootRow.GetChildRows(), A_1, (JanusTableBase)base.RootTable, A_2);
			}
			return arrayList;
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x0006F040 File Offset: 0x0006D240
		internal ArrayList b(bool A_1, bool A_2)
		{
			ArrayList arrayList = new ArrayList();
			if (base.RootRow != null)
			{
				this.a(arrayList, base.RootRow.GetChildRows(), A_1, null, A_2);
			}
			return arrayList;
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x0006F074 File Offset: 0x0006D274
		private void a(ArrayList A_1, JanusRow[] A_2, bool A_3, JanusTableBase A_4, bool A_5)
		{
			if (A_2 == null || A_2.Length == 0)
			{
				return;
			}
			foreach (JanusRow janusRow in A_2)
			{
				if (janusRow.Visible && (A_4 == null || janusRow.Table == A_4))
				{
					if ((!A_5 || JNSEE.a(janusRow).a()) && !janusRow.IsVirtualRow() && !(janusRow is JanusNewDataRow) && janusRow.Table is GridEXTable)
					{
						A_1.Add(janusRow);
					}
					if (janusRow.Expanded || A_3)
					{
						this.a(A_1, janusRow.GetChildRows(), A_3, A_4, A_5);
					}
					else
					{
						JanusGroupRow janusGroupRow = janusRow as JanusGroupRow;
						if (janusGroupRow != null)
						{
							GridEXTable gridEXTable = janusGroupRow.Table as GridEXTable;
							if (gridEXTable != null && gridEXTable.a() == GroupTotals.Always)
							{
								A_1.Add(janusGroupRow.TotalRow);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0006F149 File Offset: 0x0006D349
		protected override JanusValueItemCollectionBase CreateValueList()
		{
			return new GridEXValueListItemCollection();
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x0006F150 File Offset: 0x0006D350
		internal ArrayList a()
		{
			if (base.RootRow != null)
			{
				ArrayList arrayList = new ArrayList();
				this.b(arrayList, base.RootRow);
				return arrayList;
			}
			return new ArrayList();
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x0006F180 File Offset: 0x0006D380
		internal ArrayList b()
		{
			if (base.RootRow != null)
			{
				ArrayList arrayList = new ArrayList();
				this.a(arrayList, base.RootRow);
				return arrayList;
			}
			return new ArrayList();
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x0006F1B0 File Offset: 0x0006D3B0
		private void a(ArrayList A_1, JanusRow A_2)
		{
			if (A_2 is JanusDataRow && A_2.CheckedState == CheckedState.Unchecked)
			{
				A_1.Add(A_2);
			}
			if (A_2.ChildrenLoaded)
			{
				foreach (object obj in ((IEnumerable)A_2.Rows))
				{
					JanusRow a_ = (JanusRow)obj;
					this.a(A_1, a_);
				}
			}
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x0006F22C File Offset: 0x0006D42C
		private void b(ArrayList A_1, JanusRow A_2)
		{
			if (A_2.Visible)
			{
				if (A_2 is JanusDataRow && A_2.CheckedState != CheckedState.Unchecked)
				{
					A_1.Add(A_2);
				}
				if (A_2.ChildrenLoaded)
				{
					foreach (object obj in ((IEnumerable)A_2.Rows))
					{
						JanusRow a_ = (JanusRow)obj;
						this.b(A_1, a_);
					}
				}
			}
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x0006F2B0 File Offset: 0x0006D4B0
		protected override void OnRowManagerChange()
		{
			if (this.a != null)
			{
				this.a.aK();
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001174 RID: 4468 RVA: 0x0006F2C5 File Offset: 0x0006D4C5
		public override bool InvokeRequired
		{
			get
			{
				if (this.a != null)
				{
					return this.a.InvokeRequired;
				}
				return base.InvokeRequired;
			}
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x0006F2E1 File Offset: 0x0006D4E1
		public override void Invoke(Delegate method, params object[] methodParams)
		{
			if (this.a != null)
			{
				this.a.Invoke(method, methodParams);
				return;
			}
			base.Invoke(method, methodParams);
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x0006F302 File Offset: 0x0006D502
		protected override void OnRowChange(JanusRow row, RowChangeType change)
		{
			if (this.a != null)
			{
				this.a(row, change);
			}
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x0006F314 File Offset: 0x0006D514
		private void a(JanusRow A_1, RowChangeType A_2)
		{
			switch (A_2)
			{
			case RowChangeType.Change:
				this.a.b(A_1);
				break;
			case RowChangeType.Delete:
				this.a.a(A_1);
				break;
			case RowChangeType.Add:
				this.a.n();
				break;
			case RowChangeType.ChildRowReset:
				this.a.l(false);
				break;
			case RowChangeType.TotalChanged:
				this.a.i(A_1);
				break;
			}
			this.a.a(A_1, A_2);
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x0006F39B File Offset: 0x0006D59B
		protected override void BeforeUpdateDataRowOverride(object dataRow)
		{
			base.BeforeUpdateDataRowOverride(dataRow);
			if (this.a.CurrentRow != null && this.a.CurrentRow.DataRow == dataRow)
			{
				this.a = dataRow;
			}
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x0006F3CB File Offset: 0x0006D5CB
		protected override void OnReinsertDataRowOverride(object dataRow)
		{
			base.OnReinsertDataRowOverride(dataRow);
			if (this.a != null && this.a == dataRow)
			{
				this.a.MoveTo(this.a.GetRow(dataRow));
			}
			this.a = null;
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x0006F403 File Offset: 0x0006D603
		public override void SourceListReset(object parentDataRow, JanusTableBase table)
		{
			base.SourceListReset(parentDataRow, table);
			this.a.l(true);
			if (this.a.Row == -3 && this.a.RowCount > 0)
			{
				this.a.Row = 0;
			}
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x0006F444 File Offset: 0x0006D644
		protected override DataTable GetDataTableCore(IList list)
		{
			BindingSource bindingSource = list as BindingSource;
			if (bindingSource != null)
			{
				DataView dataView = bindingSource.List as DataView;
				if (dataView != null)
				{
					return dataView.Table;
				}
			}
			return base.GetDataTableCore(list);
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x0006F478 File Offset: 0x0006D678
		public void a()
		{
			this.b();
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x0006F480 File Offset: 0x0006D680
		internal void b()
		{
			this.a(base.RootRow.Rows);
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x0006F494 File Offset: 0x0006D694
		private void a(JanusRowCollection A_1)
		{
			foreach (object obj in ((IEnumerable)A_1))
			{
				JanusRow janusRow = (JanusRow)obj;
				JanusDataRow janusDataRow = janusRow as JanusDataRow;
				if (janusDataRow != null)
				{
					JNSBV jnsbv = janusDataRow.DataHolder.Tag as JNSBV;
					if (jnsbv != null)
					{
						jnsbv.a(null);
					}
				}
				if (janusRow.ChildrenLoaded)
				{
					this.a(janusRow.Rows);
				}
			}
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x0006F520 File Offset: 0x0006D720
		protected override object CreateNewRow(JanusNewDataRow row)
		{
			return this.a.a(row);
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x0006F530 File Offset: 0x0006D730
		internal JanusRow a(int A_1)
		{
			if (A_1 == -2)
			{
				return this.a();
			}
			if (A_1 == -1)
			{
				return this.a();
			}
			if (A_1 == base.RowManager.Count)
			{
				if (!this.IncludeTotalRowInRowManager() && (base.RootTable.TotalRow == InheritableBoolean.True || (base.RootTable.TotalRow == InheritableBoolean.Default && base.TableTotalRows)))
				{
					return this.a();
				}
				throw new ArgumentOutOfRangeException();
			}
			else
			{
				if (A_1 >= 0)
				{
					return base.RowManager[A_1];
				}
				return null;
			}
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x0006F5AC File Offset: 0x0006D7AC
		protected override void OnFetchExternalData(JanusRow row)
		{
			if (row.ExternalData == null)
			{
				row.ExternalData = this.a.g(row);
			}
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x0006F5C8 File Offset: 0x0006D7C8
		protected override void OnReleaseExternalData(JanusRow row)
		{
			row.ExternalData = null;
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x0006F5D4 File Offset: 0x0006D7D4
		protected override string GetNameOfOutlookRange(OutlookDateRange range)
		{
			GridEXBuiltInTextList builtInTexts = this.a.BuiltInTexts;
			switch (range)
			{
			case OutlookDateRange.NullDate:
				return builtInTexts[GridEXBuiltInText.OutlookDateEmpty];
			case OutlookDateRange.Older:
				return builtInTexts[GridEXBuiltInText.OutlookDateOlder];
			case OutlookDateRange.LastMonth:
				return builtInTexts[GridEXBuiltInText.OutlookDateLastMonth];
			case OutlookDateRange.EarlierThisMonth:
				return builtInTexts[GridEXBuiltInText.OutlookDateEarlierThisMonth];
			case OutlookDateRange.ThreeWeeksAgo:
				return builtInTexts[GridEXBuiltInText.OutlookDateThreeWeeksAgo];
			case OutlookDateRange.TwoWeeksAgo:
				return builtInTexts[GridEXBuiltInText.OutlookDateTwoWeeksAgo];
			case OutlookDateRange.LastWeek:
				return builtInTexts[GridEXBuiltInText.OutlookDateLastWeek];
			case OutlookDateRange.Yesterday:
				return builtInTexts[GridEXBuiltInText.OutlookDateYesterday];
			case OutlookDateRange.Today:
				return builtInTexts[GridEXBuiltInText.OutlookDateToday];
			case OutlookDateRange.Tomorrow:
				return builtInTexts[GridEXBuiltInText.OutlookDateTomorrow];
			case OutlookDateRange.NextWeek:
				return builtInTexts[GridEXBuiltInText.OutlookDateNextWeek];
			case OutlookDateRange.TwoWeeksAway:
				return builtInTexts[GridEXBuiltInText.OutlookDateTwoWeeksAway];
			case OutlookDateRange.ThreeWeeksAway:
				return builtInTexts[GridEXBuiltInText.OutlookDateThreeWeeksAway];
			case OutlookDateRange.LaterThisMonth:
				return builtInTexts[GridEXBuiltInText.OutlookDateLaterThisMonth];
			case OutlookDateRange.NextMonth:
				return builtInTexts[GridEXBuiltInText.OutlookDateNextMonth];
			case OutlookDateRange.BeyondNextMonth:
				return builtInTexts[GridEXBuiltInText.OutlookDateBeyondNextMonth];
			}
			return global::a.a("");
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x0006F6ED File Offset: 0x0006D8ED
		protected override bool OnCollapsingRow(JanusRow row)
		{
			return this.a.k(row);
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x0006F6FB File Offset: 0x0006D8FB
		protected override bool OnExpandingRow(JanusRow row)
		{
			return this.a.j(row);
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x0006F709 File Offset: 0x0006D909
		protected override IList GetCustomChildList(JanusRow row, JanusTableBase childTable)
		{
			return this.a.a(row, (GridEXTable)childTable);
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x0006F71D File Offset: 0x0006D91D
		protected override void OnRowExpanded(JanusRow row)
		{
			this.a.l(row);
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x0006F72B File Offset: 0x0006D92B
		protected override void OnRowCollapsed(JanusRow row)
		{
			this.a.m(row);
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x0006F739 File Offset: 0x0006D939
		protected override void OnSuspendRowManagerIndex()
		{
			this.a.bx();
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x0006F746 File Offset: 0x0006D946
		protected override void OnResumeRowManagerIndex()
		{
			this.a.by();
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x0006F753 File Offset: 0x0006D953
		protected override void GroupComputeStart()
		{
			this.a.bz();
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x0006F760 File Offset: 0x0006D960
		protected override void GroupComputeEnd()
		{
			this.a.bA();
		}

		// Token: 0x0400061A RID: 1562
		private GridEX a;

		// Token: 0x0400061B RID: 1563
		private JNSCB a;

		// Token: 0x0400061C RID: 1564
		private JNSCZ a;

		// Token: 0x0400061D RID: 1565
		private object a;

		// Token: 0x020001B4 RID: 436
		// (Invoke) Token: 0x06001C41 RID: 7233
		private delegate void a(JanusRow row, RowChangeType change);
	}
}
