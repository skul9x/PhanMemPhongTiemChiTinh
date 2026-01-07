using System;
using Aspose.Words.Fields;
using Aspose.Words.Markup;
using Aspose.Words.NS013;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004D8 RID: 1240
	internal class c000550
	{
		// Token: 0x06002D0D RID: 11533 RVA: 0x001045A0 File Offset: 0x001027A0
		internal c000550(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f001969 = new c000544(this.f0000c2);
			this.f001999 = new c000545(this.f0000c2);
			this.f001961 = new c000551(this.f0000c2);
		}

		// Token: 0x06002D0E RID: 11534 RVA: 0x001045F0 File Offset: 0x001027F0
		internal VisitorAction m000e4c(FieldChar p0)
		{
			c00053c p = this.f0000c2.p000277;
			this.f0000c2.p0003cf = true;
			if (p0.ParentNode is SmartTag)
			{
				return VisitorAction.Continue;
			}
			if (!c000550.m000e4f(p0))
			{
				return VisitorAction.Continue;
			}
			Paragraph parentParagraph = p0.ParentParagraph;
			if (parentParagraph.p00064f || !this.f0000c2.p0003bf)
			{
				string text = null;
				if (p0.NextSibling != null)
				{
					text = p0.NextSibling.GetText();
				}
				if (this.f0000c2.p0003c0)
				{
					if (p0.FieldType == FieldType.FieldSaveDate || p0.FieldType == FieldType.FieldCreateDate || p0.FieldType == FieldType.FieldDate)
					{
						this.f001969.m000e31(c000158.m0003fb(text));
					}
					if (p0.FieldType == FieldType.FieldFormCheckBox)
					{
						this.f001969.m000e2d(this.f001969.m000e3a(), "graphic");
						c000546 c = new c000546();
						c.f0019a1 = "top";
						c.f000128++;
						this.f001999.p0003d6 = c;
						this.f001999.m000006(false);
						p.m000709();
					}
					if (p0.FieldType != FieldType.FieldMergeField)
					{
						this.f001969.m00079a(p0);
					}
				}
				else
				{
					FieldType fieldType = p0.FieldType;
					if (fieldType <= FieldType.FieldPage)
					{
						if (fieldType <= FieldType.FieldSaveDate)
						{
							if (fieldType == FieldType.FieldSet)
							{
								this.m000e51(text);
								goto IL_333;
							}
							switch (fieldType)
							{
							case FieldType.FieldSequence:
								this.m000e58(text);
								goto IL_333;
							case FieldType.FieldTitle:
								this.m000e53("text:title");
								goto IL_333;
							case FieldType.FieldAuthor:
								this.m000e53("text:initial-creator");
								goto IL_333;
							case FieldType.FieldLastSavedBy:
								this.m000e53("text:creator");
								goto IL_333;
							case FieldType.FieldCreateDate:
								this.m000e56("text:creation-date", text);
								goto IL_333;
							case FieldType.FieldSaveDate:
								this.m000e56("text:modification-date", text);
								goto IL_333;
							}
						}
						else
						{
							if (fieldType == FieldType.FieldNumPages)
							{
								this.m000e5a(text);
								goto IL_333;
							}
							switch (fieldType)
							{
							case FieldType.FieldFileName:
								this.f001961.m000e5c();
								this.f0000c2.p000277.m00070b(string.Format("<{0} text:display=\"{1}\"/>", "text:file-name", c000158.m0003f9(text)));
								this.f001961.m000e5d();
								goto IL_333;
							case FieldType.FieldDate:
								this.m000e56("text:date", text);
								goto IL_333;
							case FieldType.FieldPage:
								this.m000e59(text);
								goto IL_333;
							}
						}
					}
					else if (fieldType <= FieldType.FieldFormCheckBox)
					{
						if (fieldType == FieldType.FieldUserName)
						{
							this.m000e53("text:author-name", false);
							goto IL_333;
						}
						switch (fieldType)
						{
						case FieldType.FieldFormTextInput:
							this.m000e52(p0.m000c38(NodeType.FormField) as FormField);
							goto IL_333;
						case FieldType.FieldFormCheckBox:
							this.m000e55(p0.m000c38(NodeType.FormField) as FormField);
							goto IL_333;
						}
					}
					else
					{
						switch (fieldType)
						{
						case FieldType.FieldFormDropDown:
							this.m000e54(p0.m000c38(NodeType.FormField) as FormField);
							goto IL_333;
						case FieldType.FieldAdvance:
							break;
						case FieldType.FieldDocProperty:
							this.m000e5b(text);
							goto IL_333;
						default:
							if (fieldType == FieldType.FieldHyperlink)
							{
								this.m000e57(text);
								goto IL_333;
							}
							break;
						}
					}
					if (p0.FieldType != FieldType.FieldMergeField)
					{
						this.f001961.m000e5c();
					}
				}
			}
			IL_333:
			this.f0000c2.m000deb(p0, null);
			return VisitorAction.Continue;
		}

		// Token: 0x06002D0F RID: 11535 RVA: 0x00104940 File Offset: 0x00102B40
		internal VisitorAction m000e4d(FieldEnd p0)
		{
			c00053c p = this.f0000c2.p000277;
			this.f0000c2.p0003cf = false;
			if (p0.ParentNode is SmartTag)
			{
				return VisitorAction.Continue;
			}
			if (!c000550.m000e50(p0))
			{
				return VisitorAction.Continue;
			}
			Paragraph parentParagraph = p0.ParentParagraph;
			if ((parentParagraph.p00064f || !this.f0000c2.p0003bf) && !this.f0000c2.p0003c0)
			{
				FieldType fieldType = p0.FieldType;
				if (fieldType == FieldType.FieldHyperlink)
				{
					p.m000df6("text:a");
				}
				if (p0.FieldType != FieldType.FieldMergeField && p0.FieldType != FieldType.FieldFormTextInput && p0.FieldType != FieldType.FieldFormDropDown && p0.FieldType != FieldType.FieldFormCheckBox && p0.FieldType != FieldType.FieldSet && p0.FieldType != FieldType.FieldFileName && p0.FieldType != FieldType.FieldUserName && p0.FieldType != FieldType.FieldTitle && p0.FieldType != FieldType.FieldAuthor && p0.FieldType != FieldType.FieldLastSavedBy && p0.FieldType != FieldType.FieldDate && p0.FieldType != FieldType.FieldSaveDate && p0.FieldType != FieldType.FieldCreateDate && p0.FieldType != FieldType.FieldDocProperty && p0.FieldType != FieldType.FieldPage && p0.FieldType != FieldType.FieldNumPages && p0.FieldType != FieldType.FieldSequence)
				{
					this.f001961.m000e5d();
				}
			}
			this.f0000c2.m000deb(p0, null);
			return VisitorAction.Continue;
		}

		// Token: 0x06002D10 RID: 11536 RVA: 0x00104AA0 File Offset: 0x00102CA0
		internal VisitorAction m000e4e(FieldSeparator p0)
		{
			if (p0.FieldType != FieldType.FieldPrivate && p0.FieldType != FieldType.FieldFileName && p0.FieldType != FieldType.FieldUserName && p0.FieldType != FieldType.FieldTitle && p0.FieldType != FieldType.FieldAuthor && p0.FieldType != FieldType.FieldDate && p0.FieldType != FieldType.FieldSaveDate && p0.FieldType != FieldType.FieldLastSavedBy && p0.FieldType != FieldType.FieldCreateDate && p0.FieldType != FieldType.FieldIf && p0.FieldType != FieldType.FieldSubject && p0.FieldType != FieldType.FieldDDE && p0.FieldType != FieldType.FieldFormTextInput && p0.FieldType != FieldType.FieldFormDropDown && p0.FieldType != FieldType.FieldFormCheckBox && p0.FieldType != FieldType.FieldSet && p0.FieldType != FieldType.FieldRef && p0.FieldType != FieldType.FieldDocProperty && p0.FieldType != FieldType.FieldNumPages && p0.FieldType != FieldType.FieldPage)
			{
				this.f0000c2.p0003cf = false;
			}
			else
			{
				this.f0000c2.p0003cf = true;
			}
			this.f0000c2.m000deb(p0, null);
			return VisitorAction.Continue;
		}

		// Token: 0x06002D11 RID: 11537 RVA: 0x00104BBC File Offset: 0x00102DBC
		private static bool m000e4f(FieldChar p0)
		{
			Paragraph parentParagraph = p0.ParentParagraph;
			bool result = false;
			int num = parentParagraph.ChildNodes.IndexOf(p0);
			for (int i = num + 1; i < parentParagraph.ChildNodes.Count; i++)
			{
				Node node = parentParagraph.ChildNodes[i];
				if (node.NodeType == NodeType.FieldStart)
				{
					return false;
				}
				if (node.NodeType == NodeType.FieldEnd && ((FieldEnd)node).FieldType == p0.FieldType)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x06002D12 RID: 11538 RVA: 0x00104C38 File Offset: 0x00102E38
		private static bool m000e50(FieldEnd p0)
		{
			Paragraph parentParagraph = p0.ParentParagraph;
			bool result = false;
			int num = parentParagraph.ChildNodes.IndexOf(p0);
			for (int i = num - 1; i >= 0; i--)
			{
				Node node = parentParagraph.ChildNodes[i];
				if (node.NodeType == NodeType.FieldEnd)
				{
					return false;
				}
				if (node.NodeType == NodeType.FieldStart && ((FieldStart)node).FieldType == p0.FieldType)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x00104CA8 File Offset: 0x00102EA8
		private void m000e51(string p0)
		{
			c00053c p = this.f0000c2.p000277;
			string text = c000158.m0003f7(p0, "SET", ' ');
			this.f001961.m000e5c();
			p.m000df5("text:variable-set");
			p.m000df7("text:name", text);
			p.m000df8("office:value-type", "string");
			p.m00070f(c000158.m0003f7(p0, string.Format("SET {0} ", text), '"'));
			p.m000df6("text:variable-set");
			this.f001961.m000e5d();
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x00104D30 File Offset: 0x00102F30
		private void m000e52(FormField p0)
		{
			c00053c p = this.f0000c2.p000277;
			this.f001961.m000e5c();
			p.m000df5("text:text-input");
			p.m000df8("text:description", p0.p000358.p0000a1);
			p.m00070f(p0.Result);
			p.m000df6("text:text-input");
			this.f001961.m000e5d();
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x00104D98 File Offset: 0x00102F98
		private void m000e53(string p0)
		{
			this.m000e53(p0, true);
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x00104DA4 File Offset: 0x00102FA4
		private void m000e53(string p0, bool p1)
		{
			this.f001961.m000e5c();
			string arg = (!p1) ? " text:fixed=\"false\"" : "";
			this.f0000c2.p000277.m00070b(string.Format("<{0}{1}/>", p0, arg));
			this.f001961.m000e5d();
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x00104DF4 File Offset: 0x00102FF4
		private void m000e54(FormField p0)
		{
			c00053c p = this.f0000c2.p000277;
			this.f001961.m000e5c();
			p.m00070b("<text:drop-down>");
			foreach (object obj in p0.DropDownItems)
			{
				string p2 = (string)obj;
				p.m000df5("text:label");
				p.m000df8("text:value", p2);
				p.m000df6("text:label");
			}
			p.m00070f(p0.p0006d8);
			p.m000df6("text:drop-down");
			this.f001961.m000e5d();
		}

		// Token: 0x06002D18 RID: 11544 RVA: 0x00104EAC File Offset: 0x001030AC
		private void m000e55(FormField p0)
		{
			c00053c p = this.f0000c2.p000277;
			string p2 = "0.318cm";
			if (p0.IsCheckBoxExactSize)
			{
				p2 = c000158.m000407(p0.CheckBoxSize);
			}
			this.f001961.m000e5c();
			p.m000df5("draw:control");
			p.m000df7("draw:style-name", this.f001969.m000e3a());
			p.m000df7("svg:width", p2);
			p.m000df7("svg:height", p2);
			p.m000df7("text:anchor-type", "as-char");
			p.m000df8("draw:control", string.Format("control{0}", this.f0000c2.p0003c5++));
			p.m000df6("draw:control");
			this.f001961.m000e5d();
		}

		// Token: 0x06002D19 RID: 11545 RVA: 0x00104F7C File Offset: 0x0010317C
		private void m000e56(string p0, string p1)
		{
			c00053c p2 = this.f0000c2.p000277;
			this.f001961.m000e5c();
			p2.m000df5(p0);
			if (c0001c3.m00064e(c000158.m0003fb(p1)))
			{
				p2.m000df8("style:data-style-name", this.f001969.m000e3e());
			}
			else
			{
				p2.m00070b(">");
			}
			p2.m000df6(p0);
			this.f001961.m000e5d();
		}

		// Token: 0x06002D1A RID: 11546 RVA: 0x00104FEC File Offset: 0x001031EC
		private void m000e57(string p0)
		{
			c00053c p = this.f0000c2.p000277;
			string text = c000158.m0003f7(p0, "HYPERLINK", '"');
			if (p0.ToLower().IndexOf(" \\l ") != -1)
			{
				text = string.Format("#{0}", text);
			}
			this.f001961.m000e5c();
			p.m000df5("text:a");
			p.m000df7("xlink:type", "simple");
			p.m000df8("xlink:href", text);
		}

		// Token: 0x06002D1B RID: 11547 RVA: 0x00105064 File Offset: 0x00103264
		private void m000e58(string p0)
		{
			c00053c p = this.f0000c2.p000277;
			string text = c000158.m0003f7(p0, "SEQ", ' ');
			this.f001961.m000e5c();
			p.m000df5("text:sequence");
			if (text != null)
			{
				p.m000df7("text:name", text);
				p.m000df7("text:formula", string.Format("ooow:{0}+1", text));
			}
			p.m000df8("style:num-format", c000158.m0003f8(p0));
			p.m000df6("text:sequence");
			this.f001961.m000e5d();
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x001050F0 File Offset: 0x001032F0
		private void m000e59(string p0)
		{
			c00053c p = this.f0000c2.p000277;
			this.f001961.m000e5c();
			p.m000df5("text:page-number");
			p.m000df7("style:num-format", c000158.m0003f8(p0));
			p.m000df8("text:select-page", "current");
			p.m000df6("text:page-number");
			this.f001961.m000e5d();
		}

		// Token: 0x06002D1D RID: 11549 RVA: 0x00105158 File Offset: 0x00103358
		private void m000e5a(string p0)
		{
			c00053c p = this.f0000c2.p000277;
			this.f001961.m000e5c();
			p.m000df5("text:page-count");
			p.m000df8("style:num-format", c000158.m0003f8(p0));
			p.m000df6("text:page-count");
			this.f001961.m000e5d();
		}

		// Token: 0x06002D1E RID: 11550 RVA: 0x001051B0 File Offset: 0x001033B0
		private void m000e5b(string p0)
		{
			c00053c p = this.f0000c2.p000277;
			this.f001961.m000e5c();
			p.m000df5("text:user-defined");
			p.m000df8("text:name", c000158.m0003f7(p0, "DOCPROPERTY", ' '));
			p.m000df6("text:user-defined");
			this.f001961.m000e5d();
		}

		// Token: 0x040024A0 RID: 9376
		private readonly c000539 f0000c2;

		// Token: 0x040024A1 RID: 9377
		private readonly c000551 f001961;

		// Token: 0x040024A2 RID: 9378
		private readonly c000544 f001969;

		// Token: 0x040024A3 RID: 9379
		private readonly c000545 f001999;
	}
}
