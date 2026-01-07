using System;
using System.Text;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS055;
using Aspose.Words.Tables;

namespace Aspose.Words.NS016
{
	// Token: 0x02000258 RID: 600
	internal class c000222
	{
		// Token: 0x06001421 RID: 5153 RVA: 0x0005282C File Offset: 0x00050A2C
		internal c000222(i000219 handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.f000af8 = handler;
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x00052860 File Offset: 0x00050A60
		internal void m00071f(Inline p0)
		{
			this.m000720(p0.GetText(), p0.Font);
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x00052874 File Offset: 0x00050A74
		internal void m000720(string p0, Font p1)
		{
			this.f000af9.Length = 0;
			this.f000afa = p1;
			this.f000afb = this.f000afa.m0006bc(this.f000afc);
			int i = 0;
			while (i < p0.Length)
			{
				char c = p0[i];
				char c2 = c;
				if (c2 <= ' ')
				{
					if (c2 != '\u0002')
					{
						switch (c2)
						{
						case '\t':
							this.m000722();
							this.f000af8.m000700(this.f000afa);
							break;
						case '\n':
							goto IL_1F1;
						case '\v':
							this.m000722();
							this.f000af8.m0006fd(this.f000afa);
							break;
						case '\f':
							this.m000722();
							this.f000af8.m0006fe(this.f000afa);
							break;
						case '\r':
							this.m000722();
							this.f000af8.m0006fd(this.f000afa);
							break;
						case '\u000e':
							this.m000722();
							this.f000af8.m0006ff(this.f000afa);
							break;
						default:
							switch (c2)
							{
							case '\u001e':
								this.m000722();
								this.f000af8.m000702(this.f000afa);
								break;
							case '\u001f':
								this.m000722();
								this.f000af8.m000703(this.f000afa);
								break;
							case ' ':
								this.f000af9.Append(c);
								break;
							default:
								goto IL_1F1;
							}
							break;
						}
					}
				}
				else if (c2 <= '\u00a0')
				{
					if (c2 != '\\')
					{
						if (c2 != '\u00a0')
						{
							goto IL_1F1;
						}
						this.m000722();
						this.f000af8.m000701(this.f000afa);
					}
					else
					{
						enum0001bd p0002ed = this.f000afa.p0002ed;
						if (p0002ed == enum0001bd.f00092e)
						{
							this.m000721('¥');
						}
						else
						{
							this.m000721(c);
						}
					}
				}
				else if (c2 != '\u2002')
				{
					switch (c2)
					{
					case '‎':
					case '‏':
						break;
					default:
						goto IL_1F1;
					}
				}
				else
				{
					this.m000722();
					this.f000af8.m000701(this.f000afa);
				}
				IL_1F8:
				i++;
				continue;
				IL_1F1:
				this.m000721(c);
				goto IL_1F8;
			}
			this.m000722();
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x00052A90 File Offset: 0x00050C90
		private void m000721(char p0)
		{
			enum0001bd enum0001bd = c00007f.m000137(p0);
			if (enum0001bd != this.f000afc)
			{
				string b = this.f000afa.m0006bc(enum0001bd);
				if (this.f000afb != b)
				{
					this.m000722();
				}
				this.f000afc = enum0001bd;
				this.f000afb = b;
			}
			this.f000af9.Append(c000286.m000863(p0));
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x00052AF0 File Offset: 0x00050CF0
		private void m000722()
		{
			if (this.f000af9.Length > 0)
			{
				this.f000af8.m0006fb(this.f000afa, this.f000af9.ToString(), this.f000afc);
				this.f000af9.Length = 0;
			}
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x00052B30 File Offset: 0x00050D30
		internal void m000723(Field p0)
		{
			c0004d4 c0004d = (c0004d4)p0;
			string p00037d = c0004d.p00037d;
			if (p00037d != string.Empty)
			{
				Node end = c0004d.End;
				Node node = end;
				int i = p00037d.Length;
				while (i > 0)
				{
					node = node.PreviousSibling;
					string text = node.GetText();
					int length = text.Length;
					if (length > i)
					{
						string text2 = text.Substring(length - i);
						Run run = (Run)node.Clone(false);
						run.m000c35(node.ParentNode);
						run.Text = text2;
						this.m00071f(run);
						node = node.NextSibling;
						i = 0;
					}
					else
					{
						i -= length;
					}
				}
				while (node != end)
				{
					Run p = (Run)node;
					this.m00071f(p);
					node = node.NextSibling;
				}
			}
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x00052BFC File Offset: 0x00050DFC
		internal void m000724(Field p0)
		{
			c0004c7 c0004c = c0004c7.m000171(p0.GetFieldCode());
			if (c0004c.p000359 != 0)
			{
				Font font = new Font((c0001fe)p0.End.p00017e.Clone(), p0.End.Document.Styles);
				if (c0001c3.m00064e(c0004c.p00035b))
				{
					font.Name = c0004c.p00035b;
				}
				if (c0004c.p00035c > 0.0)
				{
					font.Size = c0004c.p00035c;
				}
				this.m000720(c0004c.p00035a.ToString(), font);
			}
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x00052C94 File Offset: 0x00050E94
		internal void m000725(Paragraph p0)
		{
			bool flag = !p0.p000651;
			if (!flag)
			{
				Run run = p0.m001396();
				flag = (run != null && run.Text.EndsWith(ControlChar.LineBreak));
			}
			if (p0.IsEndOfCell)
			{
				flag = (flag && !(p0.PreviousSibling is Table));
			}
			else if (p0.IsEndOfSection && !p0.IsEndOfDocument)
			{
				flag = (flag && p0.ParentStory.p0001f7);
			}
			if (flag)
			{
				this.f000af8.m0006fc(p0.ParagraphBreakFont);
			}
		}

		// Token: 0x040014E2 RID: 5346
		private readonly i000219 f000af8;

		// Token: 0x040014E3 RID: 5347
		private readonly StringBuilder f000af9 = new StringBuilder(2048);

		// Token: 0x040014E4 RID: 5348
		private Font f000afa;

		// Token: 0x040014E5 RID: 5349
		private string f000afb;

		// Token: 0x040014E6 RID: 5350
		private enum0001bd f000afc = enum0001bd.f000930;
	}
}
