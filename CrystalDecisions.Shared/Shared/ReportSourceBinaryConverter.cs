using System;
using System.ComponentModel;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000EA RID: 234
	[CLSCompliant(true)]
	public class ReportSourceBinaryConverter : TypeConverter
	{
		// Token: 0x06000332 RID: 818 RVA: 0x0000FB38 File Offset: 0x0000EB38
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return false;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000FB4C File Offset: 0x0000EB4C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return false;
		}
	}
}
