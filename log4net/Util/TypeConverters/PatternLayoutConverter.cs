using System;
using log4net.Layout;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000E4 RID: 228
	internal class PatternLayoutConverter : IConvertFrom
	{
		// Token: 0x06000690 RID: 1680 RVA: 0x0001436A File Offset: 0x0001336A
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0001437C File Offset: 0x0001337C
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return new PatternLayout(text);
			}
			throw ConversionNotSupportedException.Create(typeof(PatternLayout), source);
		}
	}
}
