using System;
using System.Collections.Generic;
using System.Globalization;

namespace SolrNet.Impl.FieldSerializers
{
	// Token: 0x020000C3 RID: 195
	public class FormattableFieldSerializer : ISolrFieldSerializer
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x0000E898 File Offset: 0x0000CA98
		public bool CanHandleType(Type t)
		{
			return typeof(IFormattable).IsAssignableFrom(t);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000EA38 File Offset: 0x0000CC38
		public IEnumerable<PropertyNode> Serialize(object obj)
		{
			if (obj != null)
			{
				IFormattable v = (IFormattable)obj;
				yield return new PropertyNode
				{
					FieldValue = v.ToString(null, CultureInfo.InvariantCulture)
				};
			}
			yield break;
		}
	}
}
