using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Leadtools
{
	// Token: 0x0200033F RID: 831
	public sealed class LeadSizeDConverter : TypeConverter
	{
		// Token: 0x06000DCB RID: 3531 RVA: 0x000239A0 File Offset: 0x00022DA0
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			int num;
			if (sourceType != typeof(string) && !base.CanConvertFrom(context, sourceType))
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x00020440 File Offset: 0x0001F840
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			int num;
			if (destinationType != typeof(string) && !base.CanConvertTo(context, destinationType))
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x000209C8 File Offset: 0x0001FDC8
		public sealed override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return LeadSizeD.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x00020A08 File Offset: 0x0001FE08
		public sealed override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value.GetType() == typeof(LeadSizeD))
			{
				LeadSizeD leadSizeD = (LeadSizeD)value;
				if (destinationType == typeof(string))
				{
					return leadSizeD.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
