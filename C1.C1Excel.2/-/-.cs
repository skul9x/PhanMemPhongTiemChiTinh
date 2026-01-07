using System;
using System.Collections.Generic;
using C1.C1Excel;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000055 RID: 85
	internal class \u009D\u008F\u0004
	{
		// Token: 0x06000454 RID: 1108 RVA: 0x0002A3C8 File Offset: 0x00026BC8
		private \u009D\u008F\u0004()
		{
			this.\u0002 = new Dictionary<string, int>();
			this.\u0003 = new List<string>();
			this.\u0001 = 0;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0002A3F0 File Offset: 0x00026BF0
		public \u009D\u008F\u0004(C1XLBook book) : this()
		{
			this.\u0004 = book;
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0002A400 File Offset: 0x00026C00
		public int Count
		{
			get
			{
				return this.\u0003.Count;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0002A410 File Offset: 0x00026C10
		public int Total
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x17000127 RID: 295
		public string this[int index]
		{
			get
			{
				return this.\u0003[index];
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0002A428 File Offset: 0x00026C28
		public void Clear()
		{
			this.\u0001 = 0;
			this.\u0003.Clear();
			this.\u0002.Clear();
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0002A448 File Offset: 0x00026C48
		public void Add(string value)
		{
			this.\u0001++;
			if (!this.\u0002.ContainsKey(value))
			{
				this.\u0002.Add(value, this.Count);
				this.\u0003.Add(value);
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0002A484 File Offset: 0x00026C84
		public int IndexOf(string value)
		{
			return this.\u0002[value];
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0002A4A0 File Offset: 0x00026CA0
		internal void Load(\u009F\u008E\u0004 br)
		{
			this.Clear();
			this.\u0001 = br.\u0001\u0098\u0004();
			int num = br.\u0001\u0098\u0004();
			for (int i = 0; i < num; i++)
			{
				string text = br.\u001D\u0005\u0002(this.\u0004);
				this.\u0002[text] = this.Count;
				this.\u0003.Add(text);
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0002A500 File Offset: 0x00026D00
		internal void Save(\u0001\u008F\u0004 bw)
		{
			bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0007);
			bw.Write(this.\u0001);
			bw.Write(this.Count);
			for (int i = 0; i < this.Count; i++)
			{
				bw.Write(this.\u0004, this[i]);
			}
			bw.Close();
		}

		// Token: 0x0400039D RID: 925
		internal int \u0001;

		// Token: 0x0400039E RID: 926
		private Dictionary<string, int> \u0002;

		// Token: 0x0400039F RID: 927
		private List<string> \u0003;

		// Token: 0x040003A0 RID: 928
		private C1XLBook \u0004;
	}
}
