using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Design
{
	// Token: 0x02000031 RID: 49
	public class ClientTargetBehaviorConverter : StringConverter
	{
		// Token: 0x06000323 RID: 803 RVA: 0x00014EB0 File Offset: 0x00013EB0
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (this.values == null)
			{
				this.values = new TypeConverter.StandardValuesCollection(ClientTargetBehaviorConverter.clientTargetValues);
			}
			return this.values;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00014EEC File Offset: 0x00013EEC
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00014F00 File Offset: 0x00013F00
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0400022A RID: 554
		private static string[] clientTargetValues = new string[]
		{
			"Auto",
			"Downlevel",
			"Uplevel"
		};

		// Token: 0x0400022B RID: 555
		private TypeConverter.StandardValuesCollection values;
	}
}
