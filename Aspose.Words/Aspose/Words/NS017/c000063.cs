using System;
using System.Collections;
using System.Collections.Specialized;
using Aspose.Words.Drawing;
using Aspose.Words.Fields;
using Aspose.Words.Markup;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS018;
using Aspose.Words.NS019;
using Aspose.Words.NS023;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS038;
using Aspose.Words.NS040;
using Aspose.Words.NS041;
using Aspose.Words.NS045;
using Aspose.Words.NS055;
using Aspose.Words.Tables;

namespace Aspose.Words.NS017
{
	// Token: 0x02000262 RID: 610
	internal abstract class c000063 : DocumentVisitor, i0001a5, i0001a4
	{
		// Token: 0x06001467 RID: 5223 RVA: 0x000542D8 File Offset: 0x000524D8
		protected c000063(c0001c8 package, c000216 saveInfo, DocumentBase doc, i0001a7 imageWriter)
		{
			this.f000542 = package;
			this.f0004d9 = doc;
			this.f0019dd = imageWriter;
			this.f001e25 = saveInfo.f000ae3;
			this.f001e26 = saveInfo.f000ae4;
			this.f001e27 = saveInfo.f000ade.SaveOptions.ExportPrettyFormat;
			this.f0018c9 = new c000368(this.f0004d9.Styles);
			this.f0017ac = new c000060(this);
			this.f001e28 = new c000065(this);
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x00054380 File Offset: 0x00052580
		internal void m000006()
		{
			this.f001e29 = this.DoCreateDocumentPart();
			if (this.f001e25)
			{
				this.f001e2b = new c000087(FootnoteType.Footnote, this);
			}
			if (this.f001e26)
			{
				this.f001e2c = new c000087(FootnoteType.Endnote, this);
			}
			c0002bc.m000006(this);
			c0002ba.m000006(this);
			c0002bb.m000006(this);
			this.p000568 = new c00005f(this.f001e29, this.f001e27);
			this.DoWrite();
			c0002bd.m000006(this);
			c0002ae.m000006(this);
			if (this.f001e2a != null)
			{
				this.f001e2a.m000011();
			}
			if (this.f001e2b != null)
			{
				this.f001e2b.m000011();
			}
			if (this.f001e2c != null)
			{
				this.f001e2c.m000011();
			}
		}

		// Token: 0x06001469 RID: 5225
		protected abstract c0001f2 DoCreateDocumentPart();

		// Token: 0x0600146A RID: 5226
		protected abstract void DoWrite();

		// Token: 0x0600146B RID: 5227 RVA: 0x00054438 File Offset: 0x00052638
		protected void m001284(CompositeNode p0)
		{
			for (Node node = p0.FirstChild; node != null; node = node.NextSibling)
			{
				this.p000569 = (Section)node;
				this.f0018c2 = this.p000569.Body.LastParagraph;
				this.p000569.Body.Accept(this);
			}
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x0005448C File Offset: 0x0005268C
		public override VisitorAction VisitTableStart(Table table)
		{
			this.f000f9d.m000152(new c000082(table));
			this.f00012d.m000708("w:tbl");
			c0002b0.m0008b2(table.FirstRow.p0000ba, this.f000f9d.p000048, this);
			c000369.m000006(this.f000f9d.p000048, this.f00012d);
			return VisitorAction.Continue;
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x000544F0 File Offset: 0x000526F0
		public override VisitorAction VisitTableEnd(Table table)
		{
			this.f00012d.m000709();
			this.f000f9d.Pop();
			return VisitorAction.Continue;
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x0005450C File Offset: 0x0005270C
		public override VisitorAction VisitRowStart(Row row)
		{
			this.f00012d.m000708("w:tr");
			this.f000f9d.p000048.m00014e(row);
			c0002b0.m0008b3(row.p0000ba, this.f000f9d.p000048, this);
			return VisitorAction.Continue;
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x00054548 File Offset: 0x00052748
		public override VisitorAction VisitRowEnd(Row row)
		{
			this.f00012d.m000709();
			return VisitorAction.Continue;
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x00054558 File Offset: 0x00052758
		public override VisitorAction VisitCellStart(Cell cell)
		{
			this.f00012d.m000708("w:tc");
			int p = this.f000f9d.p000048.m000150();
			c0002b4.m000006(cell.p000180, p, this);
			return VisitorAction.Continue;
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x00054594 File Offset: 0x00052794
		public override VisitorAction VisitCellEnd(Cell cell)
		{
			this.f00012d.m000709();
			return VisitorAction.Continue;
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x000545A4 File Offset: 0x000527A4
		public override VisitorAction VisitParagraphStart(Paragraph para)
		{
			this.f00012d.m000708("w:p");
			this.f00012d.p000564 = c0001b6.m0005f5(para.p000642.m0006ed(40));
			this.f00012d.m000a3a("w:rsidR", this.f00012d.p000564);
			this.f00012d.m000a3a("w:rsidRPr", c0001b6.m0005f5(para.p000642.m0006ed(30)));
			this.f00012d.m000a3a("w:rsidP", c0001b6.m0005f5(para.p00017d.m0006ed(1580)));
			this.m00079d(para);
			return VisitorAction.Continue;
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x00054648 File Offset: 0x00052848
		public override VisitorAction VisitParagraphEnd(Paragraph para)
		{
			this.f00012d.m000709();
			return VisitorAction.Continue;
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x00054658 File Offset: 0x00052858
		public override VisitorAction VisitSmartTagStart(SmartTag smartTag)
		{
			c0002b7.m0000df(smartTag, this.f00012d);
			return VisitorAction.Continue;
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x00054668 File Offset: 0x00052868
		public override VisitorAction VisitSmartTagEnd(SmartTag smartTag)
		{
			c0002b7.m000151(smartTag, this.f00012d);
			return VisitorAction.Continue;
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x00054678 File Offset: 0x00052878
		public override VisitorAction VisitRun(Run run)
		{
			this.f0017ac.m0000d5(run);
			return VisitorAction.Continue;
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x00054688 File Offset: 0x00052888
		public override VisitorAction VisitSpecialChar(SpecialChar specialChar)
		{
			this.f0017ac.m0000d5(specialChar);
			return VisitorAction.Continue;
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x00054698 File Offset: 0x00052898
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			this.m000dbb(fieldStart);
			return VisitorAction.Continue;
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x000546A4 File Offset: 0x000528A4
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			this.m000dbb(fieldSeparator);
			return VisitorAction.Continue;
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x000546B0 File Offset: 0x000528B0
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			this.m000dbb(fieldEnd);
			return VisitorAction.Continue;
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x000546BC File Offset: 0x000528BC
		public override VisitorAction VisitBookmarkStart(BookmarkStart bookmarkStart)
		{
			int num = this.m000dc7();
			this.f0018c5.Add(bookmarkStart.Name, num);
			this.f00012d.m000708("w:bookmarkStart");
			this.f00012d.m000a3a("w:id", num);
			this.f00012d.m000710("w:name", bookmarkStart.Name);
			if (bookmarkStart.p000613)
			{
				this.f00012d.m000a3a("w:colFirst", bookmarkStart.p000614);
				this.f00012d.m000a3a("w:colLast", bookmarkStart.p000615 - 1);
			}
			this.f00012d.m000709();
			return VisitorAction.Continue;
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x00054760 File Offset: 0x00052960
		public override VisitorAction VisitBookmarkEnd(BookmarkEnd bookmarkEnd)
		{
			this.f00012d.m000708("w:bookmarkEnd");
			this.f00012d.m000a3a("w:id", (int)this.f0018c5[bookmarkEnd.Name]);
			this.f00012d.m000709();
			return VisitorAction.Continue;
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x000547B0 File Offset: 0x000529B0
		public override VisitorAction VisitCommentStart(Comment comment)
		{
			this.f0017ac.m0000d6(comment.p00017e, comment.p00017e, true);
			if (this.f001e2a == null)
			{
				this.f001e2a = new c000083(this);
			}
			this.f001e2a.m0000df(comment);
			return VisitorAction.Continue;
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x000547EC File Offset: 0x000529EC
		public override VisitorAction VisitCommentEnd(Comment comment)
		{
			int p = this.f001e2a.m000151();
			this.m00128e("w:commentReference", p);
			this.f0017ac.m0000d7(comment.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x00054824 File Offset: 0x00052A24
		public override VisitorAction VisitFootnoteStart(Footnote footnote)
		{
			this.f0017ac.m0000d6(footnote.p00017e, footnote.p00017e, false);
			switch (footnote.FootnoteType)
			{
			case FootnoteType.Footnote:
				this.f0017ac.p000021 = FootnoteType.Footnote;
				this.f001e2b.m00016c(enum0000ad.f00035f);
				break;
			case FootnoteType.Endnote:
				this.f0017ac.p000021 = FootnoteType.Endnote;
				this.f001e2c.m00016c(enum0000ad.f00035f);
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown footnote type."));
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x000548A8 File Offset: 0x00052AA8
		public override VisitorAction VisitFootnoteEnd(Footnote footnote)
		{
			c000087 c;
			string p;
			switch (footnote.FootnoteType)
			{
			case FootnoteType.Footnote:
				c = this.f001e2b;
				p = "w:footnoteReference";
				break;
			case FootnoteType.Endnote:
				c = this.f001e2c;
				p = "w:endnoteReference";
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown footnote type."));
			}
			int p2 = c.m00016d();
			this.m00128e(p, p2);
			this.f0017ac.m0000d7(footnote.p00017e);
			return VisitorAction.Continue;
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x00054920 File Offset: 0x00052B20
		public override VisitorAction VisitGroupShapeStart(GroupShape groupShape)
		{
			if (groupShape.IsTopLevel)
			{
				this.m000dbe(groupShape);
			}
			c0002c1.m000006(groupShape, this.f00012d, this);
			return VisitorAction.Continue;
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x00054940 File Offset: 0x00052B40
		public override VisitorAction VisitGroupShapeEnd(GroupShape groupShape)
		{
			c0002c1.m0008c9(groupShape, this.f00012d);
			this.f00012d.m000709();
			if (groupShape.IsTopLevel)
			{
				this.m000dbf(groupShape);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0005496C File Offset: 0x00052B6C
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			if (c000063.m001285(shape))
			{
				this.m001286(shape);
			}
			else
			{
				this.m001288(shape);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x00054988 File Offset: 0x00052B88
		public override VisitorAction VisitShapeEnd(Shape shape)
		{
			if (c000063.m001285(shape))
			{
				this.m001287(shape);
			}
			else
			{
				this.m001289(shape);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x000549A4 File Offset: 0x00052BA4
		private static bool m001285(Shape p0)
		{
			return p0.p000622 && p0.IsTopLevel;
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x000549B8 File Offset: 0x00052BB8
		private void m001286(Shape p0)
		{
			this.f0017ac.m0000d6(p0.p00017e, p0, true);
			this.f001e28.m0000e2(p0, this.f00012d);
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x000549E0 File Offset: 0x00052BE0
		private void m001287(Shape p0)
		{
			this.f001e28.m0000ec(p0, this.f00012d);
			this.f0017ac.m0000d7(p0.p00017e);
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x00054A08 File Offset: 0x00052C08
		private void m001288(Shape p0)
		{
			bool flag = p0.ShapeType == ShapeType.OleControl;
			if (flag)
			{
				p0.m001378(ShapeType.Image);
			}
			if (c000063.m000dc3(p0))
			{
				this.m000db9(p0);
			}
			if (p0.IsTopLevel)
			{
				this.m000dbe(p0);
			}
			if (!c000063.m000dc4(p0))
			{
				c0002c1.m000006(p0, this.f00012d, this);
			}
			if (flag)
			{
				p0.m001378(ShapeType.OleControl);
			}
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x00054A70 File Offset: 0x00052C70
		private void m001289(Shape p0)
		{
			bool flag = p0.ShapeType == ShapeType.OleControl;
			if (flag)
			{
				p0.m001378(ShapeType.Image);
			}
			if (p0.HasChildNodes)
			{
				this.f00012d.m000709();
				this.f00012d.m000709();
			}
			if (!c000063.m000dc4(p0))
			{
				c0002c1.m0008c9(p0, this.f00012d);
				this.f00012d.m000709();
			}
			if (p0.p0001bb)
			{
				this.m000db6(p0);
			}
			if (p0.IsTopLevel)
			{
				this.m000dbf(p0);
			}
			if (c000063.m000dc3(p0))
			{
				this.m000dba();
			}
			if (flag)
			{
				p0.m001378(ShapeType.OleControl);
			}
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x00054B10 File Offset: 0x00052D10
		private void m000db6(Shape p0)
		{
			ShapeType shapeType = p0.ShapeType;
			if (shapeType != ShapeType.OleObject)
			{
				return;
			}
			this.m000db7(p0);
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x00054B34 File Offset: 0x00052D34
		private void m000db7(Shape p0)
		{
			OleFormat oleFormat = p0.OleFormat;
			this.f00012d.m000708("o:OLEObject");
			this.f00012d.m000a3a("Type", oleFormat.IsLink ? "Link" : "Embed");
			this.f00012d.m000a3a("ProgID", oleFormat.ProgId);
			this.f00012d.m000a3a("ShapeID", c0002a1.m000889(p0));
			this.f00012d.m000a3a("DrawAspect", oleFormat.OleIcon ? "Icon" : "Content");
			if (oleFormat.IsLink)
			{
				string p;
				if (c0001c3.m00064e(oleFormat.SourceItem))
				{
					p = string.Format("{0}!{1}", oleFormat.SourceFullName, oleFormat.SourceItem);
				}
				else
				{
					p = oleFormat.SourceFullName;
				}
				string p2 = this.f00012d.m001283("http://schemas.openxmlformats.org/officeDocument/2006/relationships/oleObject", p, true);
				this.f00012d.m000a3a("r:id", p2);
				this.f00012d.m000a3a("UpdateMode", oleFormat.AutoUpdate ? "Always" : "OnCall");
				this.f00012d.m00070d("o:LinkType", c000185.m0004fc(oleFormat.p0002e9));
				this.f00012d.m000a36("o:LockedField", oleFormat.IsLocked);
				this.f00012d.m00070d("o:FieldCodes", "\\f " + oleFormat.p0002ea);
			}
			else
			{
				this.f00012d.m000a3a("ObjectID", oleFormat.p0002e7.p000168);
				string arg;
				string contentType;
				if (oleFormat.ProgId.IndexOf("Excel.Sheet") >= 0)
				{
					arg = "xls";
					contentType = "application/vnd.ms-excel";
				}
				else if (oleFormat.ProgId.IndexOf("Word.Document") >= 0)
				{
					arg = "doc";
					contentType = "application/msword";
				}
				else
				{
					arg = "bin";
					contentType = "application/vnd.openxmlformats-officedocument.oleObject";
				}
				string text = string.Format("/word/embeddings/oleObject{0}.{1}", this.f0019dd.m0005b1(), arg);
				c0001f2 c0001f = new c0001f2(text, contentType);
				this.f000542.p000089.m000063(c0001f);
				c0001f5 c0001f2 = new c0001f5(oleFormat.p0002e7.p00005d);
				c0001f2.m00024e(c0001f.p0000a4);
				string p3 = this.f00012d.m001283("http://schemas.openxmlformats.org/officeDocument/2006/relationships/oleObject", text, false);
				this.f00012d.m000a3a("r:id", p3);
			}
			this.f00012d.m000709();
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x00054DA0 File Offset: 0x00052FA0
		private void m00079d(Paragraph p0)
		{
			c00028a p00017d = p0.p00017d;
			bool flag = c0002ac.m0000df(p00017d, this);
			bool flag2 = c000064.m0000dc(p0.p000642, p0, !flag, this);
			flag = (flag || flag2);
			if (p0 == this.f0018c2 && !this.f0018c3.p0002fd)
			{
				if (!flag)
				{
					this.f00012d.m000708("w:pPr");
					flag = true;
				}
				c0002b1.m000006(this.f0018c3, this);
			}
			if (flag)
			{
				this.p000568.m000709();
			}
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x00054E1C File Offset: 0x0005301C
		private void m000dbb(FieldChar p0)
		{
			bool p = !Field.m000c04(p0.FieldType);
			this.f0017ac.m0000d6(p0.p00017e, p0, p);
			string text;
			switch (p0.NodeType)
			{
			case NodeType.FieldStart:
				text = "begin";
				this.f001753.Push(text);
				this.f0018c7++;
				break;
			case NodeType.FieldSeparator:
				text = "separate";
				this.f001753.Pop();
				this.f001753.Push(text);
				this.f0018c7--;
				break;
			case NodeType.FieldEnd:
				text = "end";
				if ((string)this.f001753.Pop() == "begin")
				{
					this.f0018c7--;
				}
				break;
			default:
				throw new InvalidOperationException(string.Intern("Field delimiter expected."));
			}
			this.f0018ce = (this.f0018c7 != 0);
			this.f00012d.m000a38("w:fldChar", new object[]
			{
				"w:fldCharType",
				text
			});
			this.m00128a(p0);
			this.f00012d.m000709();
			this.f0017ac.m0000d7(p0.p00017e);
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x00054F60 File Offset: 0x00053160
		private void m00128a(FieldChar p0)
		{
			if (p0.NodeType != NodeType.FieldStart)
			{
				return;
			}
			FormField formField = c000063.m000dbd(p0);
			if (formField == null)
			{
				return;
			}
			if (!Field.m000c05(formField.Type))
			{
				return;
			}
			this.f00012d.m000708("w:ffData");
			this.f00012d.m000a34("w:name", formField.Name);
			this.f00012d.m000a33("w:enabled", formField.Enabled);
			this.f00012d.m000a33("w:calcOnExit", formField.CalculateOnExit);
			this.f00012d.m000a33("w:entryMacro", formField.EntryMacro);
			this.f00012d.m000a33("w:exitMacro", formField.ExitMacro);
			this.m00128b("w:helpText", !formField.OwnHelp, formField.HelpText);
			this.m00128b("w:statusText", !formField.OwnStatus, formField.StatusText);
			FieldType fieldType = p0.FieldType;
			switch (fieldType)
			{
			case FieldType.FieldFormTextInput:
				this.m000e52(formField.p000358);
				break;
			case FieldType.FieldFormCheckBox:
				this.m000e55(formField.p000358);
				break;
			default:
				if (fieldType != FieldType.FieldFormDropDown)
				{
					throw new Exception(string.Intern("Unknown form field type."));
				}
				this.m000e54(formField.p000358);
				break;
			}
			this.f00012d.m000709();
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x000550AC File Offset: 0x000532AC
		private static FormField m000dbd(FieldChar p0)
		{
			for (Node node = p0; node != null; node = node.NextSibling)
			{
				if (node.NodeType == NodeType.FormField)
				{
					return (FormField)node;
				}
			}
			return null;
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x000550DC File Offset: 0x000532DC
		private void m000e52(c0004d2 p0)
		{
			this.f00012d.m000708("w:textInput");
			this.f00012d.m000a35("w:maxLength", p0.p00036d);
			this.f00012d.m000a33("w:type", c0000f3.m0002ea(p0.p00036e));
			this.f00012d.m000a33("w:default", p0.p00036f);
			this.f00012d.m000a33("w:format", p0.p000370);
			this.f00012d.m000709();
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00055164 File Offset: 0x00053364
		private void m000e55(c0004d2 p0)
		{
			this.f00012d.m000708("w:checkBox");
			if (p0.p000371)
			{
				this.f00012d.m00070c("w:sizeAuto");
			}
			else
			{
				this.f00012d.m000a33("w:size", c000239.m00076b(p0.p000372));
			}
			this.f00012d.m001282("w:default", p0.p000373);
			if (p0.p000375)
			{
				this.f00012d.m001282("w:checked", p0.p000374);
			}
			this.f00012d.m000709();
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x000551F8 File Offset: 0x000533F8
		private void m000e54(c0004d2 p0)
		{
			this.f00012d.m000708("w:ddList");
			if (p0.p000376 != 0)
			{
				this.f00012d.m000a33("w:default", p0.p000376);
			}
			if (p0.p000378)
			{
				this.f00012d.m000a33("w:result", p0.p000377);
			}
			foreach (object obj in p0.p000379)
			{
				string p = (string)obj;
				this.f00012d.m000a34("w:listEntry", p);
			}
			this.f00012d.m000709();
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x000552B4 File Offset: 0x000534B4
		private void m00128b(string p0, bool p1, string p2)
		{
			if (c0001c3.m00064e(p2))
			{
				this.f00012d.m000708(p0);
				this.f00012d.m000710("w:type", p1 ? "autoText" : "text");
				this.f00012d.m000710("w:val", p2);
				this.f00012d.m000709();
			}
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x00055310 File Offset: 0x00053510
		private void m000db9(Shape p0)
		{
			this.m000db9(p0.p00062e, p0.p00062f, p0.Target, p0.ScreenTip);
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x00055330 File Offset: 0x00053530
		private void m000db9(string p0, string p1, string p2, string p3)
		{
			this.f00012d.m000708("w:hyperlink");
			if (c0001c3.m00064e(p0))
			{
				string p4 = this.f00012d.m001283("http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink", p0, true);
				this.f00012d.m000a3a("r:id", p4);
			}
			this.f00012d.m000a3a("w:anchor", p1);
			this.f00012d.m000a3a("w:tgtFrame", p2);
			this.f00012d.m000a3a("w:tooltip", p3);
			this.f00012d.m000a3a("w:history", "1");
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x000553C4 File Offset: 0x000535C4
		private void m000dba()
		{
			this.f00012d.m000709();
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x000553D4 File Offset: 0x000535D4
		private void m000dbe(ShapeBase p0)
		{
			this.f0017ac.m0000d6(p0.p00017e, p0, false);
			if (p0.p00061d && p0.IsInline)
			{
				this.f00012d.m000708("w:object");
				return;
			}
			this.f00012d.m000708("w:pict");
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x00055428 File Offset: 0x00053628
		private void m000dbf(ShapeBase p0)
		{
			this.f00012d.m000709();
			this.f0017ac.m0000d7(p0.p00017e);
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x00055448 File Offset: 0x00053648
		private static bool m000dc3(Shape p0)
		{
			return p0.IsInline && p0.IsImage && p0.p00062d;
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x00055464 File Offset: 0x00053664
		private static bool m000dc4(Shape p0)
		{
			return p0.IsInline && p0.p00061e;
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x00055478 File Offset: 0x00053678
		public string m0005ae(byte[] p0)
		{
			string text = this.f0019dd.m0005b3(p0);
			if (!c0001c3.m00064e(text))
			{
				enum0002b8 enum0002b = c0001c1.m000607(p0);
				byte[] array = p0;
				string arg;
				string contentType;
				switch (enum0002b)
				{
				case enum0002b8.f000b99:
					arg = "emf";
					contentType = "image/x-emf";
					break;
				case enum0002b8.f000741:
					arg = "wmf";
					contentType = "image/x-wmf";
					break;
				case enum0002b8.f000b9a:
					arg = "pcz";
					contentType = "image/x-pcz";
					array = c0002a1.m000897(p0);
					break;
				case enum0002b8.f000b9c:
					arg = "jpeg";
					contentType = "image/jpeg";
					break;
				case enum0002b8.f000b9b:
					arg = "png";
					contentType = "image/png";
					break;
				case enum0002b8.f000b9e:
					arg = "bmp";
					contentType = "image/bmp";
					break;
				case enum0002b8.f000eae:
					arg = "gif";
					contentType = "image/gif";
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unrecognized image type encountered during DOCX export."));
				}
				text = string.Format("/word/media/image{0}.{1}", this.f0019dd.m0005b2(), arg);
				c0001f2 c0001f = new c0001f2(text, contentType);
				this.f000542.p000089.m000063(c0001f);
				c0001f.p0000a4.Write(array, 0, array.Length);
				this.f0019dd.m0005b4(p0, text);
			}
			return this.f00012d.m001283("http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", text, false);
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x000555CC File Offset: 0x000537CC
		public string m0005af(string p0)
		{
			return this.f00012d.m001283("http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", p0, true);
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x000555E0 File Offset: 0x000537E0
		string i0001a5.m0005b0(string p0)
		{
			return this.f00012d.m001283("http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink", p0, !c0001c4.m000675(p0));
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x000555FC File Offset: 0x000537FC
		string i0001a4.m0005ad(int p0)
		{
			if (this.f0018cd == null)
			{
				this.f0018cd = new Hashtable();
				foreach (object obj in this.p00001f.GetChildNodes(NodeType.Shape, true))
				{
					ShapeBase shapeBase = (ShapeBase)obj;
					string name = shapeBase.Name;
					if (name.StartsWith("_s"))
					{
						this.f0018cd.Add(c0002a1.m000896(name), name);
					}
				}
			}
			return this.f0018cd[p0] as string;
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x000556B0 File Offset: 0x000538B0
		string i0001a4.p000565
		{
			get
			{
				return "r:id";
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x000556B8 File Offset: 0x000538B8
		string i0001a4.p000566
		{
			get
			{
				return "r:href";
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060014A1 RID: 5281 RVA: 0x000556C0 File Offset: 0x000538C0
		ArrayList i0001a4.p0003b3
		{
			get
			{
				return this.f00012d.p00012a;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060014A2 RID: 5282 RVA: 0x000556D0 File Offset: 0x000538D0
		c000216 i0001a4.p000567
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x000556D4 File Offset: 0x000538D4
		internal void m00128c(string p0, c00026c p1)
		{
			this.f00012d.m000708(p0);
			this.f00012d.m000a3a("w:id", this.m000dc7());
			this.f00012d.m000a3a("w:author", p1.p0000a8);
			this.f00012d.m000a3a("w:date", c000239.m000769(p1.p0003a1));
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x00055734 File Offset: 0x00053934
		internal void m00128c(c0001f9 p0)
		{
			if (p0.p00000a == enum0001fa.f000ab5)
			{
				this.f00012d.m000708("w:ins");
			}
			else
			{
				this.f00012d.m000708("w:del");
			}
			this.f00012d.m000a3a("w:id", this.m000dc7());
			this.f00012d.m000a3a("w:author", p0.p0000a8);
			this.f00012d.m000a3a("w:date", c000239.m000769(p0.p0003a1));
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x000557B4 File Offset: 0x000539B4
		internal void m00128c(c00023b p0)
		{
			if (p0.p0005c0)
			{
				this.f00012d.m000708("w:ins");
			}
			else
			{
				this.f00012d.m000708("w:numberingChange");
			}
			this.f00012d.m000a3a("w:id", this.m000dc7());
			this.f00012d.m000a3a("w:author", p0.p0000a8);
			this.f00012d.m000a3a("w:date", c000239.m000769(p0.p0003a1));
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x00055834 File Offset: 0x00053A34
		internal void m00128d()
		{
			this.f00012d.m000709();
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x00055844 File Offset: 0x00053A44
		internal string m000a47(int p0)
		{
			return this.f0018c9.m000a47(p0);
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x00055854 File Offset: 0x00053A54
		internal void m00128e(string p0, int p1)
		{
			this.f00012d.m000708(p0);
			this.f00012d.m000a3a("w:id", p1);
			this.f00012d.m000709();
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x00055880 File Offset: 0x00053A80
		internal void m00016e(c000212 p0, bool p1)
		{
			if (this.f001e2b != null)
			{
				this.f001e2b.m00016e(p0, p1);
			}
			if (this.f001e2c != null)
			{
				this.f001e2c.m00016e(p0, p1);
			}
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x000558AC File Offset: 0x00053AAC
		internal int m00128f()
		{
			this.f001e2d++;
			return this.f001e2d;
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x000558C4 File Offset: 0x00053AC4
		internal int m001290()
		{
			this.f001e2e++;
			return this.f001e2e;
		}

		// Token: 0x060014AC RID: 5292 RVA: 0x000558DC File Offset: 0x00053ADC
		internal int m000dc7()
		{
			return this.f0018c8++;
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x000558FC File Offset: 0x00053AFC
		internal c0001f2 m00068d(string p0, string p1, string p2)
		{
			return this.f000542.m00068d(this.f001e29, p0, p1, p2);
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x00055914 File Offset: 0x00053B14
		internal c00005f m001291(string p0, string p1, string p2)
		{
			string text;
			return this.m001291(p0, p1, p2, out text);
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x0005592C File Offset: 0x00053B2C
		internal c00005f m001291(string p0, string p1, string p2, out string p3)
		{
			c0001f2 part = this.f000542.m00068d(this.f001e29, p0, p1, p2, out p3);
			return new c00005f(part, this.f001e27);
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x0005595C File Offset: 0x00053B5C
		internal DocumentBase p00001f
		{
			get
			{
				return this.f0004d9;
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x00055964 File Offset: 0x00053B64
		// (set) Token: 0x060014B2 RID: 5298 RVA: 0x0005596C File Offset: 0x00053B6C
		internal c00005f p000568
		{
			get
			{
				return this.f00012d;
			}
			set
			{
				this.f00012d = value;
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060014B3 RID: 5299 RVA: 0x00055978 File Offset: 0x00053B78
		// (set) Token: 0x060014B4 RID: 5300 RVA: 0x00055980 File Offset: 0x00053B80
		internal bool p0003b4
		{
			get
			{
				return this.f0018ce;
			}
			set
			{
				this.f0018ce = value;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x0005598C File Offset: 0x00053B8C
		// (set) Token: 0x060014B6 RID: 5302 RVA: 0x00055994 File Offset: 0x00053B94
		internal Section p000569
		{
			get
			{
				return this.f0018c3;
			}
			set
			{
				this.f0018c3 = value;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x000559A0 File Offset: 0x00053BA0
		// (set) Token: 0x060014B8 RID: 5304 RVA: 0x000559A8 File Offset: 0x00053BA8
		public bool p00012b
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

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x000559B4 File Offset: 0x00053BB4
		internal c0001c8 p00008a
		{
			get
			{
				return this.f000542;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x000559BC File Offset: 0x00053BBC
		protected i0001a7 p00056a
		{
			get
			{
				return this.f0019dd;
			}
		}

		// Token: 0x04001505 RID: 5381
		private readonly c0001c8 f000542;

		// Token: 0x04001506 RID: 5382
		private readonly DocumentBase f0004d9;

		// Token: 0x04001507 RID: 5383
		private readonly i0001a7 f0019dd;

		// Token: 0x04001508 RID: 5384
		private readonly bool f001e25;

		// Token: 0x04001509 RID: 5385
		private readonly bool f001e26;

		// Token: 0x0400150A RID: 5386
		private readonly bool f001e27;

		// Token: 0x0400150B RID: 5387
		private readonly c000368 f0018c9;

		// Token: 0x0400150C RID: 5388
		private readonly c000060 f0017ac;

		// Token: 0x0400150D RID: 5389
		private readonly c000065 f001e28;

		// Token: 0x0400150E RID: 5390
		private readonly c000084 f000f9d = new c000084();

		// Token: 0x0400150F RID: 5391
		private readonly Stack f001753 = new Stack();

		// Token: 0x04001510 RID: 5392
		private int f0018c7;

		// Token: 0x04001511 RID: 5393
		private readonly Hashtable f0018c5 = CollectionsUtil.CreateCaseInsensitiveHashtable();

		// Token: 0x04001512 RID: 5394
		private c00005f f00012d;

		// Token: 0x04001513 RID: 5395
		private c0001f2 f001e29;

		// Token: 0x04001514 RID: 5396
		private c000083 f001e2a;

		// Token: 0x04001515 RID: 5397
		private c000087 f001e2b;

		// Token: 0x04001516 RID: 5398
		private c000087 f001e2c;

		// Token: 0x04001517 RID: 5399
		private int f0018c8;

		// Token: 0x04001518 RID: 5400
		private Paragraph f0018c2;

		// Token: 0x04001519 RID: 5401
		private Section f0018c3;

		// Token: 0x0400151A RID: 5402
		private bool f0018ce;

		// Token: 0x0400151B RID: 5403
		private int f001e2d;

		// Token: 0x0400151C RID: 5404
		private int f001e2e;

		// Token: 0x0400151D RID: 5405
		private bool f00178d;

		// Token: 0x0400151E RID: 5406
		private Hashtable f0018cd;
	}
}
