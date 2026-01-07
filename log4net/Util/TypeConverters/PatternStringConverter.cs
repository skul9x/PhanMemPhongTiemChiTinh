using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000BC RID: 188
	internal class PatternStringConverter : IConvertTo, IConvertFrom
	{
		// Token: 0x06000572 RID: 1394 RVA: 0x00010DEE File Offset: 0x0000FDEE
		public bool CanConvertTo(Type targetType)
		{
			return typeof(string).IsAssignableFrom(targetType);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00010E00 File Offset: 0x0000FE00
		public object ConvertTo(object source, Type targetType)
		{
			PatternString patternString = source as PatternString;
			if (patternString != null && this.CanConvertTo(targetType))
			{
				return patternString.Format();
			}
			throw ConversionNotSupportedException.Create(targetType, source);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00010E2E File Offset: 0x0000FE2E
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00010E40 File Offset: 0x0000FE40
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return new PatternString(text);
			}
			throw ConversionNotSupportedException.Create(typeof(PatternString), source);
		}
	}
}
