using System;
using System.Collections;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200008D RID: 141
	internal class JNSBU : IComparer
	{
		// Token: 0x06000C7A RID: 3194 RVA: 0x00052011 File Offset: 0x00050211
		internal JNSBU(IList commands)
		{
			this.a = commands;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00052020 File Offset: 0x00050220
		public int Compare(object x, object y)
		{
			if (x == null || y == null || x == y)
			{
				return 0;
			}
			CommandBase commandBase = (CommandBase)x;
			CommandBase commandBase2 = (CommandBase)y;
			int num = commandBase.MergeOrder.CompareTo(commandBase2.MergeOrder);
			if (num == 0)
			{
				bool flag = commandBase.g();
				bool value = commandBase2.g();
				num = flag.CompareTo(value);
				if (num == 0)
				{
					int num2 = this.a.IndexOf(commandBase);
					int value2 = this.a.IndexOf(commandBase2);
					num = num2.CompareTo(value2);
				}
			}
			return num;
		}

		// Token: 0x0400065C RID: 1628
		private IList a;
	}
}
