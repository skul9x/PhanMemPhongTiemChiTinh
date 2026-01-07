using System;
using System.Collections;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000063 RID: 99
	public class GridEXTableCollection : CollectionBase
	{
		// Token: 0x06000FDB RID: 4059 RVA: 0x00068F6E File Offset: 0x0006716E
		internal GridEXTableCollection()
		{
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x00068F76 File Offset: 0x00067176
		internal void a(GridEXTable A_1)
		{
			base.List.Add(A_1);
			this.a(A_1.ChildTables);
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00068F94 File Offset: 0x00067194
		internal void a(GridEXChildTableCollection A_1)
		{
			if (A_1 != null)
			{
				foreach (object obj in A_1)
				{
					GridEXTable a_ = (GridEXTable)obj;
					this.a(a_);
				}
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x00068FEC File Offset: 0x000671EC
		internal int a(GridEXTable A_1)
		{
			for (int i = 0; i < base.Count; i++)
			{
				if (this[i] == A_1)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x1700035C RID: 860
		public GridEXTable this[int index]
		{
			get
			{
				return (GridEXTable)base.List[index];
			}
		}

		// Token: 0x1700035D RID: 861
		public GridEXTable this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					GridEXTable gridEXTable = (GridEXTable)obj;
					if (string.Compare(gridEXTable.Key, key, true) == 0)
					{
						return gridEXTable;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}
	}
}
