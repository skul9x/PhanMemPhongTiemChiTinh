using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x0200007B RID: 123
	internal class TypeConverter : IConvertFrom
	{
		// Token: 0x06000359 RID: 857 RVA: 0x0000ACC8 File Offset: 0x00009CC8
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000ACD8 File Offset: 0x00009CD8
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return SystemInfo.GetTypeFromString(text, true, true);
			}
			throw ConversionNotSupportedException.Create(typeof(Type), source);
		}
	}
}
