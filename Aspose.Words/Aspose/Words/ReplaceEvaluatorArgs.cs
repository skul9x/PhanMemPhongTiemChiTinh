using System;
using System.Text.RegularExpressions;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x0200064A RID: 1610
	public class ReplaceEvaluatorArgs : EventArgs
	{
		// Token: 0x06003DCE RID: 15822 RVA: 0x001440AC File Offset: 0x001422AC
		internal ReplaceEvaluatorArgs(Match match, Node matchNode, int matchOffset, string replacement)
		{
			this.f001619 = match;
			this.f00161a = matchNode;
			this.f00161b = matchOffset;
			this.f00004c = replacement;
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06003DCF RID: 15823 RVA: 0x001440DC File Offset: 0x001422DC
		public Match Match
		{
			get
			{
				return this.f001619;
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06003DD0 RID: 15824 RVA: 0x001440E4 File Offset: 0x001422E4
		public Node MatchNode
		{
			get
			{
				return this.f00161a;
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06003DD1 RID: 15825 RVA: 0x001440EC File Offset: 0x001422EC
		public int MatchOffset
		{
			get
			{
				return this.f00161b;
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06003DD2 RID: 15826 RVA: 0x001440F4 File Offset: 0x001422F4
		// (set) Token: 0x06003DD3 RID: 15827 RVA: 0x001440FC File Offset: 0x001422FC
		public string Replacement
		{
			get
			{
				return this.f00004c;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f00004c = value;
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06003DD4 RID: 15828 RVA: 0x00144110 File Offset: 0x00142310
		// (set) Token: 0x06003DD5 RID: 15829 RVA: 0x00144118 File Offset: 0x00142318
		public string GroupName
		{
			get
			{
				return this.f00161c;
			}
			set
			{
				this.f00161c = value;
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06003DD6 RID: 15830 RVA: 0x00144124 File Offset: 0x00142324
		// (set) Token: 0x06003DD7 RID: 15831 RVA: 0x0014412C File Offset: 0x0014232C
		public int GroupIndex
		{
			get
			{
				return this.f00161d;
			}
			set
			{
				this.f00161d = value;
			}
		}

		// Token: 0x04002C70 RID: 11376
		private Match f001619;

		// Token: 0x04002C71 RID: 11377
		private Node f00161a;

		// Token: 0x04002C72 RID: 11378
		private int f00161b;

		// Token: 0x04002C73 RID: 11379
		private string f00004c = "";

		// Token: 0x04002C74 RID: 11380
		private string f00161c;

		// Token: 0x04002C75 RID: 11381
		private int f00161d;
	}
}
