using System;
using System.Text.RegularExpressions;

namespace Aspose.Words.NS012
{
	// Token: 0x02000144 RID: 324
	internal class c00002e
	{
		// Token: 0x06000BD2 RID: 3026 RVA: 0x000314A0 File Offset: 0x0002F6A0
		internal c00002e(Node rootNode, Regex pattern, string replacement, ReplaceEvaluator evaluator, bool isForward)
		{
			this.p00000d = rootNode;
			this.p00000e = pattern;
			this.p00000f = replacement;
			this.p000010 = evaluator;
			this.p000011 = isForward;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x000314D0 File Offset: 0x0002F6D0
		internal c00002e(Node rootNode, string oldValue, string newValue, bool isMatchCase, bool isMatchWholeWord) : this(rootNode, c00002e.m000062(oldValue, isMatchCase, isMatchWholeWord), newValue, null, false)
		{
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x00031518 File Offset: 0x0002F718
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x00031520 File Offset: 0x0002F720
		internal Node p00000d
		{
			get
			{
				return this.f00004a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.f00004a = value;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00031538 File Offset: 0x0002F738
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00031540 File Offset: 0x0002F740
		internal Regex p00000e
		{
			get
			{
				return this.f00004b;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.ToString() == "")
				{
					throw new ArgumentException(string.Intern("The search string cannot be empty."));
				}
				this.f00004b = value;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x0003157C File Offset: 0x0002F77C
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00031584 File Offset: 0x0002F784
		internal string p00000f
		{
			get
			{
				return this.f00004c;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.IndexOfAny(c00002e.f000049) != -1)
				{
					throw new ArgumentException(string.Intern("The replace string cannot contain special or break characters."));
				}
				this.f00004c = value;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x000315BC File Offset: 0x0002F7BC
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x000315C4 File Offset: 0x0002F7C4
		internal ReplaceEvaluator p000010
		{
			get
			{
				return this.f00004d;
			}
			set
			{
				this.f00004d = value;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x000315D0 File Offset: 0x0002F7D0
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x000315D8 File Offset: 0x0002F7D8
		internal bool p000011
		{
			get
			{
				return this.f00004e;
			}
			set
			{
				this.f00004e = value;
			}
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x000315E4 File Offset: 0x0002F7E4
		internal int m000060()
		{
			MatchCollection matchCollection = this.f00004b.Matches(this.f00004a.GetText());
			int num = 0;
			int i = matchCollection.Count;
			int num2 = this.f00004e ? 1 : -1;
			int num3 = this.f00004e ? 0 : (matchCollection.Count - 1);
			int num4 = 0;
			while (i > 0)
			{
				Match match = matchCollection[num3];
				if (match.Length > 0)
				{
					int num5 = this.f00004a.m000c31() + match.Index + num4;
					Node node = this.f00004a.m000c33(num5);
					int matchOffset = num5 - node.m000c31();
					ReplaceEvaluatorArgs replaceEvaluatorArgs = new ReplaceEvaluatorArgs(match, node, matchOffset, this.f00004c);
					switch ((this.f00004d != null) ? this.f00004d(this, replaceEvaluatorArgs) : ReplaceAction.Replace)
					{
					case ReplaceAction.Replace:
					{
						int num6 = this.m000061(replaceEvaluatorArgs);
						if (this.f00004e)
						{
							num4 += num6;
						}
						num++;
						break;
					}
					case ReplaceAction.Skip:
						break;
					case ReplaceAction.Stop:
						return num;
					default:
						throw new InvalidOperationException(string.Intern("Unknown replace action."));
					}
				}
				num3 += num2;
				i--;
			}
			return num;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00031714 File Offset: 0x0002F914
		private int m000061(ReplaceEvaluatorArgs p0)
		{
			Group group;
			if (p0.GroupName != null)
			{
				group = p0.Match.Groups[p0.GroupName];
			}
			else
			{
				group = p0.Match.Groups[p0.GroupIndex];
			}
			if (group.Value.IndexOfAny(c00002e.f000048) != -1)
			{
				throw new NotSupportedException(string.Intern("The match includes one or more special or break characters and cannot be replaced."));
			}
			Run run = (Run)p0.MatchNode;
			int i = group.Length;
			int num = p0.MatchOffset;
			Run run2 = run;
			while (i > 0)
			{
				int val = run2.m00075f() - num;
				int num2 = Math.Min(val, i);
				run2.Text = run2.Text.Remove(num, num2);
				i -= num2;
				num = 0;
				Node node = run2;
				do
				{
					node = node.NextPreOrder(this.f00004a);
				}
				while (node != null && node.NodeType != NodeType.Run);
				if (run2 != run && run2.Text == "")
				{
					run2.Remove();
				}
				run2 = (Run)node;
			}
			run.Text = run.Text.Insert(p0.MatchOffset, p0.Replacement);
			if (run.Text == "")
			{
				run.Remove();
			}
			return p0.Replacement.Length - group.Length;
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0003186C File Offset: 0x0002FA6C
		private static Regex m000062(string p0, bool p1, bool p2)
		{
			string text = Regex.Escape(p0);
			if (p2)
			{
				text = "\\b" + text + "\\b";
			}
			RegexOptions options = p1 ? RegexOptions.None : RegexOptions.IgnoreCase;
			return new Regex(text, options);
		}

		// Token: 0x04000A2F RID: 2607
		private static readonly char[] f000048 = new char[]
		{
			'\u0001',
			'\u0002',
			'\u0003',
			'\u0004',
			'\u0005',
			'\a',
			'\f',
			'\r',
			'\u0013',
			'\u0014',
			'\u0015'
		};

		// Token: 0x04000A30 RID: 2608
		private static readonly char[] f000049 = new char[]
		{
			'\u0001',
			'\u0002',
			'\u0003',
			'\u0004',
			'\u0005',
			'\a',
			'\r',
			'\u0013',
			'\u0014',
			'\u0015'
		};

		// Token: 0x04000A31 RID: 2609
		private Node f00004a;

		// Token: 0x04000A32 RID: 2610
		private Regex f00004b;

		// Token: 0x04000A33 RID: 2611
		private string f00004c;

		// Token: 0x04000A34 RID: 2612
		private ReplaceEvaluator f00004d;

		// Token: 0x04000A35 RID: 2613
		private bool f00004e;
	}
}
