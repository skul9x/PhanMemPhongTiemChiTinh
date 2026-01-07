using System;
using System.Globalization;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	// Token: 0x020000E5 RID: 229
	internal sealed class FormatInfoHolder : IFormatProvider
	{
		// Token: 0x060008C3 RID: 2243 RVA: 0x0003ECE4 File Offset: 0x0003DCE4
		internal FormatInfoHolder(NumberFormatInfo nfi)
		{
			this.nfi = nfi;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0003ECF4 File Offset: 0x0003DCF4
		object IFormatProvider.GetFormat(Type service)
		{
			if (service == typeof(NumberFormatInfo))
			{
				return this.nfi;
			}
			throw new ArgumentException(Utils.GetResourceString("InternalError"));
		}

		// Token: 0x04000693 RID: 1683
		private NumberFormatInfo nfi;
	}
}
