using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200005E RID: 94
	internal class CharacterSet
	{
		// Token: 0x06000492 RID: 1170 RVA: 0x0001BCE6 File Offset: 0x0001ACE6
		public CharacterSet(string name, int byteCount)
		{
			this.name = name;
			this.byteCount = byteCount;
		}

		// Token: 0x04000302 RID: 770
		public string name;

		// Token: 0x04000303 RID: 771
		public int byteCount;
	}
}
