using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000012 RID: 18
	public class ByteArrayTypeConverter : TypeConverter
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00003274 File Offset: 0x00002274
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return typeof(string) == sourceType;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003283 File Offset: 0x00002283
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return Convert.FromBase64String((string)value);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003290 File Offset: 0x00002290
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return typeof(byte[]) == destinationType;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000329F File Offset: 0x0000229F
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			return Convert.ToBase64String((byte[])value);
		}
	}
}
