using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS023;
using Aspose.Words.NS058;

namespace Aspose.Words.NS054
{
	// Token: 0x0200044A RID: 1098
	internal abstract class c0004c1 : i000178, i0004c5
	{
		// Token: 0x06002766 RID: 10086 RVA: 0x000DCA6C File Offset: 0x000DAC6C
		protected c0004c1(DocumentBase doc)
		{
			this.f0004d9 = doc;
			this.f001e11 = doc;
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x000DCAF0 File Offset: 0x000DACF0
		protected void m0013a3()
		{
			c0004c1.m0013a3(this.f000ae9);
			c0004c1.m0013a3(this.f000ae8);
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x000DCB08 File Offset: 0x000DAD08
		private static void m0013a3(ArrayList p0)
		{
			if (p0.Count == 0)
			{
				return;
			}
			p0.Sort(new c00003e());
			for (int i = 0; i < p0.Count; i++)
			{
				ShapeBase shapeBase = (ShapeBase)p0[i];
				shapeBase.ZOrder = i;
			}
		}

		// Token: 0x06002769 RID: 10089 RVA: 0x000DCB50 File Offset: 0x000DAD50
		protected byte[] m0013a4(byte[] p0)
		{
			Guid guid = c000522.m000d9c(p0);
			if (!this.f000555.ContainsKey(guid))
			{
				this.f000555.Add(guid, p0);
				return p0;
			}
			return (byte[])this.f000555[guid];
		}

		// Token: 0x0600276A RID: 10090 RVA: 0x000DCBA4 File Offset: 0x000DADA4
		internal void m000abb(CompositeNode p0)
		{
			this.f001e11.m001367(p0);
			this.f001e11 = p0;
		}

		// Token: 0x0600276B RID: 10091 RVA: 0x000DCBBC File Offset: 0x000DADBC
		internal void m000abd(NodeType p0)
		{
			if (this.f001e11.NodeType != p0)
			{
				throw new Exception(string.Format(string.Intern("End of node is out of sync. Expected {0} but got {1}."), p0, this.f001e11.NodeType));
			}
			this.f001e11 = this.f001e11.ParentNode;
		}

		// Token: 0x0600276C RID: 10092 RVA: 0x000DCC18 File Offset: 0x000DAE18
		internal void m0010c0(Node p0)
		{
			this.m0013a6(this.f001e11, p0, this.f001e11.LastChild);
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x000DCC34 File Offset: 0x000DAE34
		internal void m0013a5(CompositeNode p0, Node p1, Node p2)
		{
			this.m0013a7(p0, p1, p2, false);
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x000DCC40 File Offset: 0x000DAE40
		internal void m0013a6(CompositeNode p0, Node p1, Node p2)
		{
			this.m0013a7(p0, p1, p2, true);
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x000DCC4C File Offset: 0x000DAE4C
		private void m0013a7(CompositeNode p0, Node p1, Node p2, bool p3)
		{
			bool flag = p1.NodeType == NodeType.BookmarkStart || p1.NodeType == NodeType.BookmarkEnd;
			if (flag && p0.NodeType != NodeType.Paragraph)
			{
				this.f0019f3.Add(p1);
				return;
			}
			if (p3)
			{
				if (p2 == p0.LastChild)
				{
					p0.m001367(p1);
				}
				else
				{
					p0.InsertAfter(p1, p2);
				}
			}
			else
			{
				p0.InsertBefore(p1, p2);
			}
			i000289 i = p1 as i000289;
			if (i != null)
			{
				c0001fe c0001fe = i.m000871();
				if (this.f001f12 != null)
				{
					c0001fe.p000592 = this.f001f12;
				}
				if (this.f001f11 != null)
				{
					c0001fe.p000593 = this.f001f11;
				}
			}
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x000DCCF0 File Offset: 0x000DAEF0
		internal void m000eb1()
		{
			Paragraph paragraph = (Paragraph)this.f001e11;
			foreach (object obj in this.f0019f3)
			{
				Node p = (Node)obj;
				paragraph.m001367(p);
			}
			this.f0019f3.Clear();
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x000DCD64 File Offset: 0x000DAF64
		public int m000c90(object p0, int p1)
		{
			object obj = this.f001ed4[p0];
			if (obj == null)
			{
				return p1;
			}
			return (int)obj;
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x000DCD8C File Offset: 0x000DAF8C
		public void m000c91(object p0, int p1)
		{
			this.f001ed4[p0] = p1;
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06002773 RID: 10099 RVA: 0x000DCDA0 File Offset: 0x000DAFA0
		DocumentBase i000178.p000134
		{
			get
			{
				return this.f0004d9;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06002774 RID: 10100
		public abstract c0004c6 p0000a5 { get; }

		// Token: 0x06002775 RID: 10101
		public abstract c0001b9 m0004a4(string p0);

		// Token: 0x06002776 RID: 10102
		public abstract byte[] m0004a5(string p0);

		// Token: 0x06002777 RID: 10103
		public abstract string m0004a6(string p0);

		// Token: 0x06002778 RID: 10104
		public abstract bool m0004a7(string p0);

		// Token: 0x06002779 RID: 10105 RVA: 0x000DCDA8 File Offset: 0x000DAFA8
		public void m0004a8(ShapeBase p0)
		{
			if (this.f00178d)
			{
				this.f000ae9.Add(p0);
				return;
			}
			this.f000ae8.Add(p0);
		}

		// Token: 0x0600277A RID: 10106 RVA: 0x000DCDD0 File Offset: 0x000DAFD0
		void i000178.m0004a9(string p0, ShapeBase p1)
		{
			this.f0000d2[p0] = p1;
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x000DCDE0 File Offset: 0x000DAFE0
		ShapeBase i000178.m0004aa(string p0)
		{
			return (ShapeBase)this.f0000d2[p0];
		}

		// Token: 0x0600277C RID: 10108
		public abstract void m0004ab();

		// Token: 0x0600277D RID: 10109
		public abstract void m0004ac(ShapeBase p0);

		// Token: 0x0600277E RID: 10110
		internal abstract bool m0013a8(string p0, string p1);

		// Token: 0x0600277F RID: 10111
		internal abstract Footnote m000364(FootnoteType p0, int p1);

		// Token: 0x06002780 RID: 10112
		internal abstract void m0013a9(int p0, Comment p1);

		// Token: 0x06002781 RID: 10113
		internal abstract Comment m0013aa(int p0);

		// Token: 0x06002782 RID: 10114
		internal abstract void m0013ab(string p0);

		// Token: 0x06002783 RID: 10115
		internal abstract void m0013ac();

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06002784 RID: 10116 RVA: 0x000DCDF4 File Offset: 0x000DAFF4
		internal DocumentBase p00001f
		{
			get
			{
				return this.f0004d9;
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06002785 RID: 10117 RVA: 0x000DCDFC File Offset: 0x000DAFFC
		// (set) Token: 0x06002786 RID: 10118 RVA: 0x000DCE04 File Offset: 0x000DB004
		internal CompositeNode p000653
		{
			get
			{
				return this.f001e11;
			}
			set
			{
				this.f001e11 = value;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06002787 RID: 10119 RVA: 0x000DCE10 File Offset: 0x000DB010
		// (set) Token: 0x06002788 RID: 10120 RVA: 0x000DCE18 File Offset: 0x000DB018
		internal bool p00012b
		{
			get
			{
				return this.f00178d;
			}
			set
			{
				this.f00178d = value;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06002789 RID: 10121 RVA: 0x000DCE24 File Offset: 0x000DB024
		internal Hashtable p000654
		{
			get
			{
				return this.f001f13;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x0600278A RID: 10122 RVA: 0x000DCE2C File Offset: 0x000DB02C
		internal Hashtable p000655
		{
			get
			{
				return this.f001f14;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x0600278B RID: 10123 RVA: 0x000DCE34 File Offset: 0x000DB034
		internal Hashtable p000656
		{
			get
			{
				return this.f001f15;
			}
		}

		// Token: 0x04002099 RID: 8345
		private readonly DocumentBase f0004d9;

		// Token: 0x0400209A RID: 8346
		private CompositeNode f001e11;

		// Token: 0x0400209B RID: 8347
		private bool f00178d;

		// Token: 0x0400209C RID: 8348
		private readonly ArrayList f0019f3 = new ArrayList();

		// Token: 0x0400209D RID: 8349
		private readonly ArrayList f000ae9 = new ArrayList();

		// Token: 0x0400209E RID: 8350
		private readonly ArrayList f000ae8 = new ArrayList();

		// Token: 0x0400209F RID: 8351
		private readonly Hashtable f0000d2 = new Hashtable();

		// Token: 0x040020A0 RID: 8352
		internal c0001f9 f001f11;

		// Token: 0x040020A1 RID: 8353
		internal c0001f9 f001f12;

		// Token: 0x040020A2 RID: 8354
		private readonly Hashtable f001ed4 = new Hashtable();

		// Token: 0x040020A3 RID: 8355
		private readonly Hashtable f001f13 = new Hashtable();

		// Token: 0x040020A4 RID: 8356
		private readonly Hashtable f001f14 = new Hashtable();

		// Token: 0x040020A5 RID: 8357
		private readonly Hashtable f001f15 = new Hashtable();

		// Token: 0x040020A6 RID: 8358
		private readonly Hashtable f000555 = new Hashtable();
	}
}
