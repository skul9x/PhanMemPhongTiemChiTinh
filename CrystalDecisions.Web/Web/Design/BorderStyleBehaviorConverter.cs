using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI.WebControls;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000027 RID: 39
	public class BorderStyleBehaviorConverter : TypeConverter
	{
		// Token: 0x06000274 RID: 628 RVA: 0x0001014C File Offset: 0x0000F14C
		private bool IsEnabled(ITypeDescriptorContext context)
		{
			if (context != null)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)context.Instance;
				if (!crystalReportViewer.SeparatePages)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00010184 File Offset: 0x0000F184
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return this.IsEnabled(context) && TypeDescriptor.GetConverter(typeof(BorderStyle)).GetStandardValuesSupported(context);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x000101B8 File Offset: 0x0000F1B8
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			return TypeDescriptor.GetConverter(typeof(BorderStyle)).GetStandardValues(context);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x000101E0 File Offset: 0x0000F1E0
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type type)
		{
			return this.IsEnabled(context) && TypeDescriptor.GetConverter(typeof(BorderStyle)).CanConvertFrom(context, type);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00010214 File Offset: 0x0000F214
		public override bool CanConvertTo(ITypeDescriptorContext context, Type type)
		{
			return this.IsEnabled(context) && TypeDescriptor.GetConverter(typeof(BorderStyle)).CanConvertTo(context, type);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00010248 File Offset: 0x0000F248
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo cInfo, object o)
		{
			return TypeDescriptor.GetConverter(typeof(BorderStyle)).ConvertFrom(context, cInfo, o);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00010274 File Offset: 0x0000F274
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo cInfo, object o, Type type)
		{
			return TypeDescriptor.GetConverter(typeof(BorderStyle)).ConvertTo(context, cInfo, o, type);
		}
	}
}
