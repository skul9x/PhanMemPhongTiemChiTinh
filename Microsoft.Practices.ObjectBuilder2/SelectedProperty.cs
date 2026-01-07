using System;
using System.Reflection;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000030 RID: 48
	public class SelectedProperty
	{
		// Token: 0x060000C5 RID: 197 RVA: 0x00004158 File Offset: 0x00003158
		public SelectedProperty(PropertyInfo property, string key)
		{
			this.property = property;
			this.key = key;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000416E File Offset: 0x0000316E
		public PropertyInfo Property
		{
			get
			{
				return this.property;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00004176 File Offset: 0x00003176
		public string Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x04000030 RID: 48
		private PropertyInfo property;

		// Token: 0x04000031 RID: 49
		private string key;
	}
}
