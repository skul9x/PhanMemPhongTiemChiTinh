using System;
using System.Collections;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000EB RID: 235
	internal class JNSBI : IComparer
	{
		// Token: 0x060016FD RID: 5885 RVA: 0x0008CDB9 File Offset: 0x0008AFB9
		internal JNSBI()
		{
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x0008CDC4 File Offset: 0x0008AFC4
		int IComparer.Compare(object x, object y)
		{
			GridEXSelectedItem gridEXSelectedItem = (GridEXSelectedItem)x;
			GridEXSelectedItem gridEXSelectedItem2 = (GridEXSelectedItem)y;
			return gridEXSelectedItem.Position.CompareTo(gridEXSelectedItem2.Position);
		}
	}
}
