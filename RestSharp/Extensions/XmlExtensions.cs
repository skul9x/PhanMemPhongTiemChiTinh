using System;
using System.Xml.Linq;

namespace RestSharp.Extensions
{
	// Token: 0x02000030 RID: 48
	public static class XmlExtensions
	{
		// Token: 0x060001A5 RID: 421 RVA: 0x00008A50 File Offset: 0x00006C50
		public static XName AsNamespaced(this string name, string @namespace)
		{
			XName result = name;
			if (@namespace.HasValue())
			{
				result = XName.Get(name, @namespace);
			}
			return result;
		}
	}
}
