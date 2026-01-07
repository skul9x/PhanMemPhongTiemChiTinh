using System;
using System.IO;
using System.Text;

namespace log4net.Util
{
	// Token: 0x020000F4 RID: 244
	public class ReusableStringWriter : StringWriter
	{
		// Token: 0x06000703 RID: 1795 RVA: 0x000152C3 File Offset: 0x000142C3
		public ReusableStringWriter(IFormatProvider formatProvider) : base(formatProvider)
		{
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x000152CC File Offset: 0x000142CC
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x000152D0 File Offset: 0x000142D0
		public void Reset(int maxCapacity, int defaultSize)
		{
			StringBuilder stringBuilder = this.GetStringBuilder();
			stringBuilder.Length = 0;
			if (stringBuilder.Capacity > maxCapacity)
			{
				stringBuilder.Capacity = defaultSize;
			}
		}
	}
}
