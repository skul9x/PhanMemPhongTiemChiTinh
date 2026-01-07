using System;
using System.Collections;
using System.Globalization;

namespace Janus.Data.Internal
{
	// Token: 0x02000066 RID: 102
	internal class JNSH : IComparer
	{
		// Token: 0x060007B5 RID: 1973 RVA: 0x0001651E File Offset: 0x0001551E
		internal JNSH(CultureInfo cultureInfo)
		{
			this.a = cultureInfo;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00016530 File Offset: 0x00015530
		int IComparer.Compare(object x, object y)
		{
			object[] array = x as object[];
			if (array == null)
			{
				JanusDataRow janusDataRow = x as JanusDataRow;
				if (janusDataRow != null)
				{
					array = janusDataRow.DataRowKeys;
				}
			}
			object[] array2 = y as object[];
			if (array2 == null)
			{
				JanusDataRow janusDataRow2 = y as JanusDataRow;
				if (janusDataRow2 != null)
				{
					array2 = janusDataRow2.DataRowKeys;
				}
			}
			if (array == null)
			{
				if (array2 == null)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (array2 == null)
				{
					return 1;
				}
				if (array2.Length != array.Length)
				{
					return array.Length.CompareTo(array2.Length);
				}
				for (int i = 0; i < array.Length; i++)
				{
					int num = JNSA.a(this.a, array[i], array2[i], null, true, false);
					if (num != 0)
					{
						return num;
					}
				}
				return 0;
			}
		}

		// Token: 0x040001CC RID: 460
		private CultureInfo a;
	}
}
