using System;

namespace Castle.Core.Internal
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	internal class LinkNode
	{
		// Token: 0x06000060 RID: 96 RVA: 0x000028CA File Offset: 0x000018CA
		public LinkNode(object value) : this(value, null, null)
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000028D5 File Offset: 0x000018D5
		public LinkNode(object value, LinkNode next, LinkNode prev)
		{
			this._value = value;
			this._next = next;
			this._prev = prev;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000028F2 File Offset: 0x000018F2
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000028FA File Offset: 0x000018FA
		public LinkNode Next
		{
			get
			{
				return this._next;
			}
			set
			{
				this._next = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002903 File Offset: 0x00001903
		// (set) Token: 0x06000065 RID: 101 RVA: 0x0000290B File Offset: 0x0000190B
		public LinkNode Previous
		{
			get
			{
				return this._prev;
			}
			set
			{
				this._prev = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002914 File Offset: 0x00001914
		// (set) Token: 0x06000067 RID: 103 RVA: 0x0000291C File Offset: 0x0000191C
		public object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x0400001A RID: 26
		private object _value;

		// Token: 0x0400001B RID: 27
		private LinkNode _next;

		// Token: 0x0400001C RID: 28
		private LinkNode _prev;
	}
}
