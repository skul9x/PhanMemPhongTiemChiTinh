using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Leadtools
{
	// Token: 0x02000341 RID: 833
	public sealed class LeadRectDConverter : TypeConverter
	{
		// Token: 0x06000E10 RID: 3600 RVA: 0x000239A0 File Offset: 0x00022DA0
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

		// Token: 0x06000E11 RID: 3601 RVA: 0x00020440 File Offset: 0x0001F840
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

		// Token: 0x06000E12 RID: 3602 RVA: 0x00021DE8 File Offset: 0x000211E8
		public sealed override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return LeadRectD.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x00021E28 File Offset: 0x00021228
		public sealed override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value.GetType() == typeof(LeadRectD))
			{
				LeadRectD leadRectD = (LeadRectD)value;
				if (destinationType == typeof(string))
				{
					return leadRectD.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
