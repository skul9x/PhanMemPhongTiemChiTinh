using System;
using System.Collections;

namespace Castle.Core.Internal
{
	// Token: 0x02000017 RID: 23
	internal class ColorsSet
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00002348 File Offset: 0x00001348
		public ColorsSet(IVertex[] items)
		{
			foreach (IVertex item in items)
			{
				this.Set(item, VertexColor.White);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002382 File Offset: 0x00001382
		public void Set(IVertex item, VertexColor color)
		{
			this.items[item] = color;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002396 File Offset: 0x00001396
		public VertexColor ColorOf(IVertex item)
		{
			if (!this.items.ContainsKey(item))
			{
				return VertexColor.NotInThisSet;
			}
			return (VertexColor)this.items[item];
		}

		// Token: 0x04000015 RID: 21
		private Hashtable items = new Hashtable();
	}
}
