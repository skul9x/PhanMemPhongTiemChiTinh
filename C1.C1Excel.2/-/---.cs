using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using C1.C1Excel;
using \u0090\u009F\u0004;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000048 RID: 72
	internal class \u0015\u0003\u0010
	{
		// Token: 0x06000380 RID: 896 RVA: 0x000268B4 File Offset: 0x000230B4
		public \u0015\u0003\u0010(C1XLBook book, \u009F\u008E\u0004 br, bool addInFunction)
		{
			this.Options = br.\u009F\u0097\u0004();
			br.\u0001\u0098\u0004();
			this.Name = br.\u001D\u0005\u0002(true);
			int num = (int)br.\u0002\u0098\u0004();
			this.\u0001 = \u009D\u008E\u0004.\u0013\u0006\u0004(br.\u001D\u001E\u0004(num), book, num);
			this.AddInFunction = addInFunction;
			this.Book = book;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00026910 File Offset: 0x00023110
		public \u0015\u0003\u0010(C1XLBook book, string name, string formula)
		{
			this.\u0001 = \u009D\u008E\u0004.\u0018\u0002\u0005(book, formula, \u0094\u009B\u0010.\u0007);
			this.AddInFunction = true;
			this.Name = name;
			this.Book = book;
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000382 RID: 898 RVA: 0x0002693C File Offset: 0x0002313C
		// (set) Token: 0x06000383 RID: 899 RVA: 0x00026944 File Offset: 0x00023144
		public short Options { get; set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00026950 File Offset: 0x00023150
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00026958 File Offset: 0x00023158
		public string Name { get; private set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00026964 File Offset: 0x00023164
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0002696C File Offset: 0x0002316C
		public bool AddInFunction { get; private set; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00026978 File Offset: 0x00023178
		// (set) Token: 0x06000389 RID: 905 RVA: 0x00026980 File Offset: 0x00023180
		public C1XLBook Book { get; private set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0002698C File Offset: 0x0002318C
		public string Formula
		{
			get
			{
				if (this.\u0001 != null && this.\u0001.Count > 0)
				{
					return \u009D\u008E\u0004.ToString(this.\u0001);
				}
				return string.Empty;
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x000269B8 File Offset: 0x000231B8
		public void Save(\u0001\u008F\u0004 bw)
		{
			bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0006\u0002);
			bw.Write(this.Options);
			bw.Write(0);
			bw.\u0008\u0098\u0004(this.Name);
			byte[] value = \u009D\u008E\u0004.\u0005\u001F(this.\u0001);
			bw.Write(value);
			bw.Close();
		}

		// Token: 0x04000339 RID: 825
		private Stack<\u008F\u009F\u0004> \u0001;

		// Token: 0x0400033A RID: 826
		[CompilerGenerated]
		private short \u0002;

		// Token: 0x0400033B RID: 827
		[CompilerGenerated]
		private string \u0003;

		// Token: 0x0400033C RID: 828
		[CompilerGenerated]
		private bool \u0004;

		// Token: 0x0400033D RID: 829
		[CompilerGenerated]
		private C1XLBook \u0005;
	}
}
