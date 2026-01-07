using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Leadtools
{
	// Token: 0x02000344 RID: 836
	public sealed class LeadLengthDConverter : TypeConverter
	{
		// Token: 0x06000E35 RID: 3637 RVA: 0x000239A0 File Offset: 0x00022DA0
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

		// Token: 0x06000E36 RID: 3638 RVA: 0x00020440 File Offset: 0x0001F840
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

		// Token: 0x06000E37 RID: 3639 RVA: 0x00022484 File Offset: 0x00021884
		public sealed override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return LeadLengthD.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x000224C4 File Offset: 0x000218C4
		public sealed override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value.GetType() == typeof(LeadLengthD))
			{
				LeadLengthD leadLengthD = (LeadLengthD)value;
				if (destinationType == typeof(string))
				{
					return leadLengthD.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
