using System;
using System.Collections;
using Janus.Data;

namespace Janus.Windows.GridEX.Data
{
	// Token: 0x0200007C RID: 124
	internal class JNSEE
	{
		// Token: 0x0600111C RID: 4380 RVA: 0x0006DD05 File Offset: 0x0006BF05
		internal static JNSBV a(JanusRow A_0)
		{
			if (!(A_0.Tag is JNSBV))
			{
				A_0.Tag = new JNSBV();
			}
			return (JNSBV)A_0.Tag;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0006DD2A File Offset: 0x0006BF2A
		internal static GridEXGroup a(JanusRow A_0)
		{
			return (GridEXGroup)A_0.Group;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0006DD38 File Offset: 0x0006BF38
		internal static bool a(JanusRow A_0)
		{
			if (A_0 is JanusGroupRow)
			{
				return true;
			}
			if (A_0 is JanusTableRow)
			{
				return true;
			}
			if (A_0 is JanusDataRow)
			{
				GridEXTable gridEXTable = (GridEXTable)A_0.Table;
				if (gridEXTable != null)
				{
					return gridEXTable.g();
				}
			}
			return false;
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0006DD78 File Offset: 0x0006BF78
		internal static ArrayList a(JanusRow A_0)
		{
			ArrayList arrayList = new ArrayList();
			JanusRow janusRow;
			if (!(A_0.ParentRow is JanusGroupRow) || JNSEE.a(A_0))
			{
				janusRow = A_0;
			}
			else
			{
				janusRow = A_0.ParentRow;
			}
			while (janusRow != null)
			{
				if (!janusRow.IsVirtualRow())
				{
					arrayList.Add(janusRow);
				}
				janusRow = janusRow.ParentRow;
			}
			arrayList.Reverse();
			return arrayList;
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0006DDD0 File Offset: 0x0006BFD0
		internal static int a(JanusRow A_0)
		{
			int num = 0;
			GridEXTable gridEXTable = (GridEXTable)A_0.Table;
			if (gridEXTable != null && gridEXTable.t())
			{
				for (JanusRow parentRow = A_0.ParentRow; parentRow != null; parentRow = parentRow.ParentRow)
				{
					if (parentRow is JanusDataRow && parentRow.Table == A_0.Table)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0006DE24 File Offset: 0x0006C024
		internal static bool b(JanusRow A_0)
		{
			if (A_0 is JanusDataRow)
			{
				JanusDataRow janusDataRow = (JanusDataRow)A_0;
				GridEXTable gridEXTable = (GridEXTable)janusDataRow.Table;
				if (gridEXTable.t())
				{
					return A_0.Rows.VisibleCount > 0;
				}
			}
			return false;
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0006DE64 File Offset: 0x0006C064
		internal static bool c(JanusRow A_0)
		{
			return A_0.ParentCollection != null && A_0.ParentCollection[0] == A_0;
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0006DE80 File Offset: 0x0006C080
		internal static bool d(JanusRow A_0)
		{
			if (A_0.ParentRow == null)
			{
				return false;
			}
			if (A_0 is JanusTotalRow)
			{
				return true;
			}
			JanusRow janusRow = A_0.ParentRow.LastVisibleChild;
			if (janusRow is JanusTotalRow)
			{
				janusRow = janusRow.PreviousSibling;
			}
			if (janusRow == A_0)
			{
				return true;
			}
			while (janusRow != null && !janusRow.Visible)
			{
				janusRow = janusRow.PreviousSibling;
			}
			return janusRow == A_0;
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x0006DED8 File Offset: 0x0006C0D8
		internal static JanusRow a(JanusRow A_0)
		{
			JNSDG jnsdg = (JNSDG)A_0.DataSourceManager;
			if (jnsdg != null)
			{
				int rowManagerPosition = A_0.RowManagerPosition;
				if (rowManagerPosition >= 0 && rowManagerPosition < jnsdg.RowManager.Count - 1)
				{
					return jnsdg.RowManager[rowManagerPosition + 1];
				}
			}
			return null;
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0006DF20 File Offset: 0x0006C120
		internal static JanusRow b(JanusRow A_0)
		{
			if (A_0.ParentCollection != null)
			{
				int num = A_0.ParentCollection.IndexOf(A_0);
				if (num < A_0.ParentCollection.Count - 1)
				{
					return A_0.ParentCollection[num + 1];
				}
			}
			return null;
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x0006DF64 File Offset: 0x0006C164
		internal static JanusDataRow a(JanusRow A_0)
		{
			if (A_0.Table == null)
			{
				return null;
			}
			JNSDG jnsdg = (JNSDG)A_0.DataSourceManager;
			if (A_0 is JanusTotalRow && A_0.ParentRow is JanusGroupRow)
			{
				A_0 = A_0.ParentRow;
			}
			for (JanusRow janusRow = A_0; janusRow != null; janusRow = janusRow.ParentRow)
			{
				if (janusRow is JanusDataRow && janusRow.Table == jnsdg.RootTable)
				{
					return (JanusDataRow)janusRow;
				}
			}
			if (A_0 is JanusGroupRow && ((GridEXTable)A_0.Table).a())
			{
				JanusRow janusRow = A_0;
				while (janusRow != null)
				{
					if (janusRow.Rows.Count > 0)
					{
						janusRow = janusRow.Rows[0];
					}
					else
					{
						janusRow = null;
					}
					if (janusRow is JanusDataRow && janusRow.Table == jnsdg.RootTable)
					{
						return (JanusDataRow)janusRow;
					}
				}
			}
			return null;
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0006E02D File Offset: 0x0006C22D
		internal static JanusTableRow a(JanusRow A_0)
		{
			while (A_0 != null)
			{
				if (A_0 is JanusTableRow)
				{
					return (JanusTableRow)A_0;
				}
				A_0 = A_0.ParentRow;
			}
			return null;
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0006E04C File Offset: 0x0006C24C
		internal static RowType a(JanusRow A_0)
		{
			if (A_0 is JanusGroupRow)
			{
				return RowType.GroupHeader;
			}
			if (A_0 is JanusDataRow || A_0 is DataHolderRow)
			{
				return RowType.Record;
			}
			if (A_0 is JanusNewDataRow)
			{
				return RowType.NewRecord;
			}
			if (A_0 is JanusTotalRow)
			{
				if (A_0.ParentRow is JanusGroupRow)
				{
					return RowType.GroupFooter;
				}
				return RowType.TotalRow;
			}
			else
			{
				if (A_0 is JNSCB)
				{
					return RowType.FilterRow;
				}
				if (A_0 is JNSCZ)
				{
					return RowType.Record;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0006E0B1 File Offset: 0x0006C2B1
		internal static bool e(JanusRow A_0)
		{
			return A_0.HasChildren();
		}
	}
}
