using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000028 RID: 40
	public interface IJanusFieldCollection : IEnumerable
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600047F RID: 1151
		IJanusTable Table { get; }

		// Token: 0x1700012E RID: 302
		IJanusField this[int index]
		{
			get;
		}

		// Token: 0x1700012F RID: 303
		IJanusField this[string key]
		{
			get;
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000482 RID: 1154
		int Count { get; }

		// Token: 0x06000483 RID: 1155
		int Add(IJanusField field);

		// Token: 0x06000484 RID: 1156
		void Insert(int index, IJanusField field);

		// Token: 0x06000485 RID: 1157
		void Clear();

		// Token: 0x06000486 RID: 1158
		void RemoveAt(int index);

		// Token: 0x06000487 RID: 1159
		void Remove(IJanusField field);

		// Token: 0x06000488 RID: 1160
		void Remove(string key);
	}
}
