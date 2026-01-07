using System;
using System.Collections;
using System.Drawing;

namespace Janus.Data
{
	// Token: 0x0200001B RID: 27
	public interface IJanusValueItemCollection : IEnumerable
	{
		// Token: 0x17000094 RID: 148
		IJanusValueItem this[int index]
		{
			get;
		}

		// Token: 0x17000095 RID: 149
		IJanusValueItem this[object value]
		{
			get;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000258 RID: 600
		int Count { get; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000259 RID: 601
		// (set) Token: 0x0600025A RID: 602
		bool ReplaceValues { get; set; }

		// Token: 0x0600025B RID: 603
		IJanusValueItem Add(object value, string text);

		// Token: 0x0600025C RID: 604
		IJanusValueItem Add(object value, string text, int imageIndex);

		// Token: 0x0600025D RID: 605
		IJanusValueItem Add(object value, string text, Image image);

		// Token: 0x0600025E RID: 606
		int Add(IJanusValueItem item);

		// Token: 0x0600025F RID: 607
		void Insert(int index, IJanusValueItem item);

		// Token: 0x06000260 RID: 608
		bool Contains(object value);

		// Token: 0x06000261 RID: 609
		void Remove(IJanusValueItem item);

		// Token: 0x06000262 RID: 610
		void RemoveAt(int index);

		// Token: 0x06000263 RID: 611
		void Clear();

		// Token: 0x06000264 RID: 612
		void Sort();
	}
}
