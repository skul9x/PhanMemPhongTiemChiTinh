using System;
using System.Xml.Linq;

namespace SolrNet.Utils
{
	// Token: 0x02000152 RID: 338
	public static class X
	{
		// Token: 0x06000795 RID: 1941 RVA: 0x000229BC File Offset: 0x00020BBC
		public static string ValueOrNull(this XAttribute attr)
		{
			return (attr == null) ? null : attr.Value;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00022A18 File Offset: 0x00020C18
		public static Func<XElement, bool> AttrEq(string name, string value)
		{
			return (XElement e) => e.Attribute(name).ValueOrNull() == value;
		}
	}
}
