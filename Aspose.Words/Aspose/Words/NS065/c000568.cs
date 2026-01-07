using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS026;
using Aspose.Words.Tables;

namespace Aspose.Words.NS065
{
	// Token: 0x020004F1 RID: 1265
	internal class c000568
	{
		// Token: 0x06002E3C RID: 11836 RVA: 0x0010B910 File Offset: 0x00109B10
		internal c000568(c000564 docWriter)
		{
			this.f0004df = docWriter;
			this.f001794 = new c000569(this);
			this.f000f92 = new c000217(this.f0004df.p00001f);
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x0010B944 File Offset: 0x00109B44
		internal VisitorAction m0001bf(GroupShape p0)
		{
			return this.f001794.m0001bf(p0);
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x0010B954 File Offset: 0x00109B54
		internal VisitorAction m0001c0(GroupShape p0)
		{
			return this.f001794.m0001c0(p0);
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x0010B964 File Offset: 0x00109B64
		internal VisitorAction m0001c1(Shape p0)
		{
			return this.f001794.m0001c1(p0);
		}

		// Token: 0x06002E40 RID: 11840 RVA: 0x0010B974 File Offset: 0x00109B74
		internal VisitorAction m0001c2(Shape p0)
		{
			return this.f001794.m0001c2(p0);
		}

		// Token: 0x06002E41 RID: 11841 RVA: 0x0010B984 File Offset: 0x00109B84
		internal VisitorAction m000af1(Paragraph p0)
		{
			if (this.f0004df.p0002da)
			{
				return VisitorAction.Continue;
			}
			this.f0019fb = p0;
			this.f0019fc = p0.m000c26(true);
			this.f0019fd = new ParagraphFormat(this.f0019fc, p0.Document.Styles);
			if (p0.m001393())
			{
				this.m000ef6();
			}
			double p = 0.0;
			if (!this.p0003e1.p00012b && this.f000f92.m000ae7(this.f0019fb))
			{
				p = this.m000ee3();
			}
			else
			{
				this.m000ee2();
			}
			this.p000277.m0009c8("IsSpaced", true);
			this.m000eee(this.f0019fd);
			this.m000eef(this.f0019fd, true);
			this.m000ef0(p0, this.f0019fd);
			this.m000d03();
			this.p000277.m000ebd(this.f0019fd.Shading);
			this.m000ef4();
			this.m000ef5(p);
			return VisitorAction.Continue;
		}

		// Token: 0x06002E42 RID: 11842 RVA: 0x0010BA78 File Offset: 0x00109C78
		internal VisitorAction m000e1a(Paragraph p0)
		{
			if (this.f0004df.p0002da)
			{
				return VisitorAction.Continue;
			}
			this.p000277.m000727(this.f0019fd.Shading);
			this.f0004df.m000725(p0);
			if (this.f001794.p0003e3)
			{
				Font font = p0.ParagraphBreakFont;
				if (font.Hidden)
				{
					font = this.f0004df.p00001f.Styles[StyleIdentifier.DefaultParagraphFont].Font;
				}
				this.f0004df.m000ea8(font, " ");
			}
			bool flag = this.f001794.p0003e3 || this.m000ed9(p0);
			this.f001a00 = this.m000eda(flag);
			this.p000277.m000abd(!flag);
			if (p0.m001394())
			{
				this.m000ef9();
			}
			if (this.f001794.p0003e3)
			{
				this.f001794.m000f06(this.f001a00);
			}
			this.f0019fe = this.f0019fb;
			this.f0019ff = this.f0019fd;
			return VisitorAction.Continue;
		}

		// Token: 0x06002E43 RID: 11843 RVA: 0x0010BB7C File Offset: 0x00109D7C
		private bool m000ed9(Node p0)
		{
			Table table = p0.PreviousSibling as Table;
			return table != null && this.f0004df.m000ea7(table);
		}

		// Token: 0x06002E44 RID: 11844 RVA: 0x0010BBA8 File Offset: 0x00109DA8
		private string m000eda(bool p0)
		{
			string text = this.f0004df.m000ea4(this.f0019fb);
			if (!c0001c3.m00064e(text) && p0)
			{
				text = this.f0004df.m000ea2();
			}
			if (c0001c3.m00064e(text))
			{
				this.p000277.m0009c8("ID", text);
			}
			return text;
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x0010BBF8 File Offset: 0x00109DF8
		private void m000edb(double p0)
		{
			if (p0 != 0.0)
			{
				this.p000277.m0009c8("FirstLineIndent", p0);
			}
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x0010BC18 File Offset: 0x00109E18
		private void m000edc(double p0)
		{
			if (p0 != 0.0)
			{
				this.p000277.m0009c8("LabelWidth", p0);
			}
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x0010BC38 File Offset: 0x00109E38
		private void m000edd(double p0)
		{
			if (p0 != 0.0)
			{
				this.p000277.m0009c8("MarginLeft", p0);
			}
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x0010BC58 File Offset: 0x00109E58
		private void m000ede(double p0)
		{
			if (p0 != 0.0)
			{
				this.p000277.m0009c8("MarginRight", p0);
			}
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x0010BC78 File Offset: 0x00109E78
		private void m000edf(double p0)
		{
			if (p0 != 0.0)
			{
				this.p000277.m0009c8("MarginTop", p0);
			}
		}

		// Token: 0x06002E4A RID: 11850 RVA: 0x0010BC98 File Offset: 0x00109E98
		private void m000ee0(double p0)
		{
			if (p0 != 0.0)
			{
				this.p000277.m0009c8("MarginBottom", p0);
			}
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x0010BCB8 File Offset: 0x00109EB8
		private void m000ee1()
		{
			if (!this.f0019fd.WidowControl)
			{
				this.p000277.m0009c8("IsWidowOrphanControlEnabled", false);
			}
		}

		// Token: 0x06002E4C RID: 11852 RVA: 0x0010BCD8 File Offset: 0x00109ED8
		private void m000ee2()
		{
			if (this.f0019fd.OutlineLevel < OutlineLevel.BodyText && this.f0019fb.p00064f)
			{
				this.m000ee9();
				this.p000277.m0009c8("LabelWidth", 0);
			}
			else
			{
				this.p000277.m000abb("Text");
			}
			this.m000edb(this.f0019fd.FirstLineIndent);
			this.m000edd(this.f0019fd.LeftIndent);
			this.m000ede(this.f0019fd.RightIndent);
			this.m000edf(this.m000eea());
			this.m000ee0(this.m000eeb());
			this.m000ee1();
		}

		// Token: 0x06002E4D RID: 11853 RVA: 0x0010BD7C File Offset: 0x00109F7C
		private double m000ee3()
		{
			this.f000f92.m000a0a(this.f0019fc);
			this.m000ee9();
			ListLevel listLevel = this.f0019fb.ListFormat.ListLevel;
			if (listLevel.NumberStyle == NumberStyle.Bullet)
			{
				if (listLevel.p0002f9)
				{
					this.m000ee5(listLevel);
				}
				else
				{
					this.m000ee4(listLevel);
				}
			}
			else
			{
				this.m000ee6();
			}
			double num = this.f0019fd.LeftIndent + this.f0019fd.FirstLineIndent;
			double num2 = this.m000eec(listLevel, num);
			double leftIndent = this.f0019fd.LeftIndent;
			double num3 = num2 - leftIndent;
			double p = num - num3;
			double num4 = num2 - num;
			this.m000eed(listLevel.Alignment);
			this.m000edc(num4);
			this.m000edb(num3);
			this.m000edd(p);
			this.m000ede(this.f0019fd.RightIndent);
			this.m000edf(this.m000eea());
			this.m000ee0(this.m000eeb());
			this.m000ee1();
			return num4;
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x0010BE70 File Offset: 0x0010A070
		private void m000ee4(ListLevel p0)
		{
			string numberFormat = p0.NumberFormat;
			if (c0001c3.m00064e(numberFormat))
			{
				string p = c000286.m000862(this.f0019fb.p000643);
				this.p000277.m0009c8("LabelFontName", p);
				char p2 = c000286.m000863(numberFormat[0]);
				this.m000ee7(p2);
				this.m000ee8();
			}
		}

		// Token: 0x06002E4F RID: 11855 RVA: 0x0010BEC8 File Offset: 0x0010A0C8
		private void m000ee5(ListLevel p0)
		{
			Shape p0002fa = p0.p0002fa;
			if (p0002fa == null)
			{
				return;
			}
			float num = (float)this.f0019fb.p000644;
			SizeF sizeInPoints = p0002fa.SizeInPoints;
			float num2 = num / sizeInPoints.Height;
			float width = sizeInPoints.Width * num2;
			SizeF p = new SizeF(width, num);
			this.f001794.m000f02(p0002fa, p);
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x0010BF24 File Offset: 0x0010A124
		private void m000ee6()
		{
			string p0005bc = this.f000f92.p0005bc;
			if (p0005bc != "*")
			{
				string p = c000286.m000862(this.f0019fb.p000643);
				this.p000277.m0009c8("LabelFontName", p);
				this.p000277.m0009c8("Label", p0005bc);
			}
			else
			{
				this.p000277.m0009c8("LabelFontName", "Symbol");
				this.m000ee7('·');
			}
			this.m000ee8();
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x0010BFA8 File Offset: 0x0010A1A8
		private void m000ee7(char p0)
		{
			this.p000277.m0009c8("Label", string.Format("#$UNICODE({0})", (int)p0));
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x0010BFCC File Offset: 0x0010A1CC
		private void m000ee8()
		{
			double p = this.f0019fb.p000644;
			Run run = this.f0019fb.GetChild(NodeType.Run, 0, false) as Run;
			if ((run == null && p != this.f0019fb.ParagraphBreakFont.Size) || (run != null && p != run.Font.Size))
			{
				this.p000277.m0009c8("LabelFontSize", p);
			}
			Color p2 = this.p000277.m000729(this.f0019fb.p000645);
			if (p2.ToArgb() != Color.Black.ToArgb())
			{
				this.p000277.m0009c8("LabelColor", p2);
			}
			if (this.f0019fb.p000646 || this.f0019fb.p000647 || this.f0019fb.p000648)
			{
				this.p000277.m0009c8("IsLabelBold", true);
			}
			if (this.f0019fb.p000649)
			{
				this.p000277.m0009c8("IsLabelItalic", true);
			}
			if (this.f0019fb.p00064a != Underline.None)
			{
				this.p000277.m0009c8("IsLabelUnderline", true);
			}
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x0010C0E4 File Offset: 0x0010A2E4
		private void m000ee9()
		{
			this.p000277.m000abb("Heading");
			this.p000277.m0009c8("Level", (int)(this.f0019fd.OutlineLevel + 1));
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x0010C114 File Offset: 0x0010A314
		private double m000eea()
		{
			bool flag = this.f0019fe != null && this.f0019fe.NextSibling == this.f0019fb;
			if (this.f0019fd.NoSpaceBetweenParagraphsOfSameStyle && flag && this.f0019fd.p0002ee == this.f0019ff.p0002ee)
			{
				return 0.0;
			}
			double val = 0.0;
			if (flag)
			{
				val = (this.f0019ff.SpaceAfterAuto ? 14.0 : this.f0019ff.SpaceAfter);
			}
			double val2 = this.f0019fd.SpaceBeforeAuto ? 14.0 : this.f0019fd.SpaceBefore;
			return Math.Max(val, val2);
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x0010C1D0 File Offset: 0x0010A3D0
		private double m000eeb()
		{
			if (this.f0019fb.NextSibling is Paragraph)
			{
				return 0.0;
			}
			if (this.f0019fd.SpaceAfterAuto)
			{
				return 14.0;
			}
			return this.f0019fd.SpaceAfter;
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x0010C210 File Offset: 0x0010A410
		private double m000eec(ListLevel p0, double p1)
		{
			double num;
			if (p0.TrailingCharacter == ListTrailingCharacter.Tab)
			{
				if (!p0.f0015da)
				{
					TabStop tabStop = this.f0019fd.TabStops.After(p1);
					num = ((tabStop != null) ? tabStop.Position : 0.0);
				}
				else
				{
					num = c00026e.m000806(p0.f0015de + p0.f0015dd);
				}
			}
			else
			{
				num = p1 + 10.0;
			}
			if (num <= p1)
			{
				num = this.f0019fd.LeftIndent;
			}
			return num;
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x0010C288 File Offset: 0x0010A488
		private void m000eed(ListLevelAlignment p0)
		{
			if (p0 != ListLevelAlignment.Left)
			{
				this.p000277.m0009c8("LabelAlignment", p0);
			}
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x0010C2A0 File Offset: 0x0010A4A0
		private void m000eee(ParagraphFormat p0)
		{
			if (p0.Bidi)
			{
				this.p000277.m0009c8("IsRightToLeft", true);
			}
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x0010C2BC File Offset: 0x0010A4BC
		internal void m000eef(ParagraphFormat p0, bool p1)
		{
			if (p0.Alignment != ParagraphAlignment.Left && (!this.f0004df.p0003df || this.f0004df.p00012b))
			{
				ParagraphAlignment paragraphAlignment = p0.Alignment;
				if (paragraphAlignment == ParagraphAlignment.Justify && !p1)
				{
					paragraphAlignment = ParagraphAlignment.Left;
				}
				this.p000277.m0009c8("Alignment", paragraphAlignment);
			}
		}

		// Token: 0x06002E5A RID: 11866 RVA: 0x0010C30C File Offset: 0x0010A50C
		private void m000ef0(Paragraph p0, ParagraphFormat p1)
		{
			if (!this.f0004df.p00012b)
			{
				if (p1.PageBreakBefore && (!this.f0004df.p00028b || c000568.m000ef1(p0)))
				{
					this.p000277.m0009c8("IsFirstParagraph", true);
				}
				if (p1.KeepTogether)
				{
					this.p000277.m0009c8("IsKeptTogether", true);
				}
				if (p1.KeepWithNext)
				{
					this.p000277.m0009c8("IsKeptWithNext", true);
				}
			}
		}

		// Token: 0x06002E5B RID: 11867 RVA: 0x0010C388 File Offset: 0x0010A588
		private static bool m000ef1(Paragraph p0)
		{
			Node node = p0;
			CompositeNode parentNode;
			NodeType nodeType;
			while ((parentNode = node.ParentNode) != null && (nodeType = parentNode.NodeType) != NodeType.Body)
			{
				if (nodeType != NodeType.Table && parentNode.FirstChild != node)
				{
					return false;
				}
				node = parentNode;
			}
			return true;
		}

		// Token: 0x06002E5C RID: 11868 RVA: 0x0010C3C0 File Offset: 0x0010A5C0
		private void m000d03()
		{
			double num = c000568.m000ef2(this.f0019fb);
			if (num != 0.0)
			{
				this.p000277.m0009c8("LineSpacing", num);
			}
		}

		// Token: 0x06002E5D RID: 11869 RVA: 0x0010C3F8 File Offset: 0x0010A5F8
		private static double m000ef2(Paragraph p0)
		{
			double num;
			double num2;
			bool flag;
			p0.m00138c(out num, out num2, out flag);
			double num3;
			switch (p0.ParagraphFormat.LineSpacingRule)
			{
			case LineSpacingRule.Exactly:
				num3 = p0.ParagraphFormat.LineSpacing;
				goto IL_6D;
			case LineSpacingRule.Multiple:
				num3 = p0.ParagraphFormat.p00031c * c000568.m000ef3(num2);
				goto IL_6D;
			}
			double val = c000568.m000ef3(num2);
			num3 = Math.Max(p0.ParagraphFormat.LineSpacing, val);
			IL_6D:
			double num4 = num3 - num2;
			if (num4 < 0.0)
			{
				double val2 = -(num / 3.5);
				num4 = Math.Max(num4, val2);
			}
			return num4;
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x0010C4A0 File Offset: 0x0010A6A0
		private static double m000ef3(double p0)
		{
			return p0 * 1.15;
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x0010C4B0 File Offset: 0x0010A6B0
		private void m000ef4()
		{
			Border border = this.f0019fd.Borders.Top;
			if (border.IsVisible)
			{
				border = (this.f0019fb.m001390() ? null : border);
			}
			Border border2 = this.f0019fd.Borders.Bottom;
			Border horizontal = this.f0019fd.Borders.Horizontal;
			if (border2.IsVisible || horizontal.IsVisible)
			{
				border2 = (this.f0019fb.m00138f() ? horizontal : border2);
			}
			this.p000277.m000ec2("TextBorder", border, this.f0019fd.Borders.Left, border2, this.f0019fd.Borders.Right);
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x0010C560 File Offset: 0x0010A760
		private void m000ef5(double p0)
		{
			double val = double.MaxValue;
			if (this.f0019fb.ParentSection != null)
			{
				val = (double)this.f0019fb.ParentSection.PageSetup.p000239 - this.f0019fd.RightIndent - 1.0;
			}
			TabStopCollection tabStops = this.f0019fd.TabStops;
			if (tabStops.Count == 0)
			{
				return;
			}
			this.p000277.m000abb("TabStops");
			for (int i = 0; i < tabStops.Count; i++)
			{
				TabStop tabStop = tabStops[i];
				if (tabStop.IsClear)
				{
					throw new InvalidOperationException(string.Intern("Got an unexpected delete tab stop command."));
				}
				if (tabStop.Alignment != TabAlignment.List)
				{
					this.p000277.m000abb("TabStop");
					double num = c00026e.m000806(tabStops.GetPositionTwipsByIndex(i));
					num -= p0;
					num = Math.Min(num, val);
					this.p000277.m0009c8("Position", num);
					if (tabStop.Leader != TabLeader.None)
					{
						this.p000277.m0009c8("LeaderType", tabStop.Leader);
					}
					if (tabStop.Alignment != TabAlignment.Left)
					{
						this.p000277.m0009c8("AlignmentType", tabStop.Alignment);
					}
					this.p000277.m000abd();
				}
			}
			this.p000277.m000abd(true);
		}

		// Token: 0x06002E61 RID: 11873 RVA: 0x0010C6B0 File Offset: 0x0010A8B0
		private void m000ef6()
		{
			string text = c000568.m000ef8(this.f0019fd.p000325) ? this.m000ef7() : null;
			this.p000277.m000abb("FloatingBox");
			if (this.f0019fd.p00031d != 0.0)
			{
				this.p000277.m0009c8("Width", this.f0019fd.p00031d);
			}
			switch (this.f0019fd.p000321)
			{
			case HeightRule.AtLeast:
			case HeightRule.Exactly:
				this.p000277.m0009c8("Height", this.f0019fd.p00031e);
				break;
			}
			switch (this.f0019fd.p000329)
			{
			case TextOrientation.Downward:
			case TextOrientation.VerticalFarEast:
				this.p000277.m0009c8("RotationAngle", "ClockWise");
				break;
			case TextOrientation.Upward:
				this.p000277.m0009c8("RotationAngle", "AntiClockWise");
				break;
			}
			this.p000277.m0009c8("BoxHorizontalAlignment", c000565.m000ecb(this.f0019fd.p000322));
			this.p000277.m0009c8("BoxHorizontalPositioning", c000565.m000eca(this.f0019fd.p000324));
			this.p000277.m0009c8("BoxVerticalAlignment", c000565.m000ecc(this.f0019fd.p0002ef));
			this.p000277.m0009c8("BoxVerticalPositioning", c000565.m000ec9(this.f0019fd.p000325));
			if (this.f0019fd.p000322 == HorizontalAlignment.None)
			{
				this.p000277.m0009c8("Left", this.f0019fd.p00031f);
			}
			if (this.f0019fd.p0002ef == VerticalAlignment.None)
			{
				this.p000277.m0009c8("Top", this.f0019fd.p000320);
			}
			if (text != null)
			{
				this.p000277.m0009c8("ReferenceParagraphID", text);
			}
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x0010C890 File Offset: 0x0010AA90
		private string m000ef7()
		{
			this.p000277.m000abb("Text");
			string text = this.f0004df.m000ea2();
			this.p000277.m0009c8("ID", text);
			this.p000277.m0009c8("IsKeptWithNext", true);
			this.p000277.m000abb("Segment");
			this.p000277.m0009c8("FontSize", 1.0);
			this.p000277.m0003d1(" ");
			this.p000277.m000abd();
			this.p000277.m000abd();
			return text;
		}

		// Token: 0x06002E63 RID: 11875 RVA: 0x0010C92C File Offset: 0x0010AB2C
		internal static bool m000ef8(RelativeVerticalPosition p0)
		{
			return p0 != RelativeVerticalPosition.Margin && p0 != RelativeVerticalPosition.Page;
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x0010C93C File Offset: 0x0010AB3C
		private void m000ef9()
		{
			this.p000277.m000abd();
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06002E65 RID: 11877 RVA: 0x0010C94C File Offset: 0x0010AB4C
		internal c000564 p0003e1
		{
			get
			{
				return this.f0004df;
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06002E66 RID: 11878 RVA: 0x0010C954 File Offset: 0x0010AB54
		internal c000565 p000277
		{
			get
			{
				return this.f0004df.p000277;
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x0010C964 File Offset: 0x0010AB64
		internal Paragraph p000257
		{
			get
			{
				return this.f0019fb;
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06002E68 RID: 11880 RVA: 0x0010C96C File Offset: 0x0010AB6C
		internal string p0003e2
		{
			get
			{
				return this.f001a00;
			}
		}

		// Token: 0x04002506 RID: 9478
		private readonly c000564 f0004df;

		// Token: 0x04002507 RID: 9479
		private readonly c000569 f001794;

		// Token: 0x04002508 RID: 9480
		private readonly c000217 f000f92;

		// Token: 0x04002509 RID: 9481
		private Paragraph f0019fb;

		// Token: 0x0400250A RID: 9482
		private c00028a f0019fc;

		// Token: 0x0400250B RID: 9483
		private ParagraphFormat f0019fd;

		// Token: 0x0400250C RID: 9484
		private Paragraph f0019fe;

		// Token: 0x0400250D RID: 9485
		private ParagraphFormat f0019ff;

		// Token: 0x0400250E RID: 9486
		private string f001a00;
	}
}
