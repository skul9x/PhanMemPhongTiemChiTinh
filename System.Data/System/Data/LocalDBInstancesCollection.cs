using System;
using System.Collections;
using System.Configuration;

namespace System.Data
{
	// Token: 0x0200012C RID: 300
	internal sealed class LocalDBInstancesCollection : ConfigurationElementCollection
	{
		// Token: 0x060011F4 RID: 4596 RVA: 0x00089DAC File Offset: 0x000891AC
		internal LocalDBInstancesCollection() : base(LocalDBInstancesCollection.s_comparer)
		{
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x00089DC4 File Offset: 0x000891C4
		protected override ConfigurationElement CreateNewElement()
		{
			return new LocalDBInstanceElement();
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x00089DD8 File Offset: 0x000891D8
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((LocalDBInstanceElement)element).Name;
		}

		// Token: 0x0400061C RID: 1564
		private static readonly LocalDBInstancesCollection.TrimOrdinalIgnoreCaseStringComparer s_comparer = new LocalDBInstancesCollection.TrimOrdinalIgnoreCaseStringComparer();

		// Token: 0x02000361 RID: 865
		private class TrimOrdinalIgnoreCaseStringComparer : IComparer
		{
			// Token: 0x06003436 RID: 13366 RVA: 0x00140138 File Offset: 0x0013F538
			public int Compare(object x, object y)
			{
				string text = x as string;
				if (text != null)
				{
					x = text.Trim();
				}
				string text2 = y as string;
				if (text2 != null)
				{
					y = text2.Trim();
				}
				return StringComparer.OrdinalIgnoreCase.Compare(x, y);
			}
		}
	}
}
