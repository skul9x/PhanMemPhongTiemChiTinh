using System;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS034;
using Aspose.Words.NS055;

namespace Aspose.Words.NS015
{
	// Token: 0x02000225 RID: 549
	internal class c00013a
	{
		// Token: 0x060012E9 RID: 4841 RVA: 0x0004CB68 File Offset: 0x0004AD68
		private c00013a()
		{
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0004CB70 File Offset: 0x0004AD70
		internal static void m00001a(c0000d6 p0, Paragraph p1, c0001fe p2)
		{
			string p0001e;
			switch (p0001e = p0.p00008b.p0001e3)
			{
			case "file-name":
			{
				string p3 = p0.p00008b.m00087e("display", "name-and-extension");
				c00013a.m0003bc(p0, p1, FieldType.FieldFileName, c000158.m0003fa(p3), p2);
				return;
			}
			case "variable-set":
				c00013a.m0003b8(p0, p1, p2);
				return;
			case "variable-get":
				c00013a.m0003b9(p0, p1, p2);
				return;
			case "page-number":
				c00013a.m0003bc(p0, p1, FieldType.FieldPage, "PAGE", p2);
				return;
			case "author-name":
				c00013a.m0003bc(p0, p1, FieldType.FieldUserName, "USERNAME", p2);
				return;
			case "initial-creator":
				c00013a.m0003bc(p0, p1, FieldType.FieldAuthor, "AUTHOR", p2);
				return;
			case "date":
			case "time":
				c00013a.m0003bb(p0, p1, "DATE", p2);
				return;
			case "creation-date":
			case "creation-time":
				c00013a.m0003bb(p0, p1, "CREATEDATE", p2);
				return;
			case "title":
				c00013a.m0003bc(p0, p1, FieldType.FieldTitle, "TITLE", p2);
				return;
			case "modification-time":
			case "modification-date":
				c00013a.m0003bb(p0, p1, "SAVEDATE", p2);
				return;
			case "creator":
				c00013a.m0003bc(p0, p1, FieldType.FieldLastSavedBy, "LASTSAVEDBY", p2);
				return;
			case "page-count":
				c00013a.m0003bc(p0, p1, FieldType.FieldNumPages, "NUMPAGES", p2);
				return;
			case "word-count":
				c00013a.m0003bc(p0, p1, FieldType.FieldNumWords, "NUMWORDS", p2);
				return;
			case "character-count":
				c00013a.m0003bc(p0, p1, FieldType.FieldNumChars, "NUMCHARS", p2);
				return;
			case "text-input":
				c00013a.m0002e6(p0, p1, p2);
				return;
			case "drop-down":
				c00013a.m0003ba(p0, p1, p2);
				return;
			case "user-defined":
				c00013a.m0003bc(p0, p1, FieldType.FieldDocProperty, string.Format("DOCPROPERTY {0}", p0.p00008b.m00087e("name", "")), p2);
				return;
			}
			p0.p00008b.m00087d();
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0004CE40 File Offset: 0x0004B040
		private static void m0003b8(c0000d6 p0, Paragraph p1, c0001fe p2)
		{
			c0000dc p00008b = p0.p00008b;
			Document p00001f = p0.p00001f;
			string text = p00008b.m00087e("name", null);
			string text2 = p00008b.m00087e("string-value", null);
			if (!c0001c3.m00064e(text2))
			{
				text2 = p00008b.m000545();
			}
			if (c0001c3.m00064e(text))
			{
				if (p00001f.Range.Bookmarks.m000bc6(text) == -1)
				{
					p1.AppendChild(new BookmarkStart(p00001f, text));
					p1.AppendChild(new BookmarkEnd(p00001f, text));
				}
				c00013a.m0003bc(p0, p1, FieldType.FieldSet, string.Format("SET {0} \"{1}\"", text, text2), text2, p2);
				c00013a.m0003bc(p0, p1, FieldType.FieldRef, string.Format("REF \"{0}\"", text), text2, p2);
			}
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0004CEE8 File Offset: 0x0004B0E8
		private static void m0003b9(c0000d6 p0, Paragraph p1, c0001fe p2)
		{
			c0000dc p00008b = p0.p00008b;
			string text = p00008b.m00087e("name", null);
			string p3 = p00008b.m000545();
			if (c0001c3.m00064e(text))
			{
				c00013a.m0003bc(p0, p1, FieldType.FieldRef, string.Format("REF \"{0}\"", text), p3, p2);
			}
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0004CF30 File Offset: 0x0004B130
		private static void m0003ba(c0000d6 p0, Paragraph p1, c0001fe p2)
		{
			if (p2 == null)
			{
				p2 = p1.p000642;
			}
			FormField formField = new FormField(p0.p00001f, new c0004d2(), p2);
			p1.AppendChild(new FieldStart(p0.p00001f, p2, FieldType.FieldFormDropDown));
			p1.AppendChild(new Run(p0.p00001f, "FORMDROPDOWN", p2));
			p1.AppendChild(formField);
			p1.AppendChild(new FieldEnd(p0.p00001f, p2, FieldType.FieldFormDropDown, false));
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m00087c("drop-down", true))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (p0001e == "")
					{
						formField.p0006d8 = string.Format("{0}{1}", formField.p0006d8, p00008b.p000158);
						continue;
					}
					if (p0001e == "label")
					{
						formField.DropDownItems.Add(p00008b.m00087e("value", ""));
						continue;
					}
				}
				p0.p00008b.m00087d();
			}
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0004D02C File Offset: 0x0004B22C
		internal static void m0002e7(c0000d6 p0, CompositeNode p1, c000136 p2)
		{
			c0001fe runPr = (p1 is Paragraph) ? (p1 as Paragraph).p000642 : new c0001fe();
			FormField formField = new FormField(p0.p00001f, new c0004d2(), runPr);
			if (c0001c3.m00064e(p2.p000578) && p2.p000578 == "checked")
			{
				formField.Checked = true;
			}
			formField.CheckBoxSize = Math.Max(p2.p0000e9, p2.p0000b3);
			formField.IsCheckBoxExactSize = true;
			p1.AppendChild(new FieldStart(p0.p00001f, runPr, FieldType.FieldFormCheckBox));
			p1.AppendChild(new Run(p0.p00001f, "FORMCHECKBOX", runPr));
			p1.AppendChild(formField);
			p1.AppendChild(new FieldSeparator(p0.p00001f, runPr, FieldType.FieldFormCheckBox, null));
			p1.AppendChild(new FieldEnd(p0.p00001f, runPr, FieldType.FieldFormCheckBox, true));
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0004D10C File Offset: 0x0004B30C
		private static void m0002e6(c0000d6 p0, Paragraph p1, c0001fe p2)
		{
			if (p2 == null)
			{
				p2 = p1.p000642;
			}
			FormField formField = new FormField(p0.p00001f, new c0004d2(), p2);
			formField.p000358.p00036e = TextFormFieldType.RegularText;
			formField.p000358.p0000a1 = p0.p00008b.m00087e("description", null);
			p1.AppendChild(new FieldStart(p0.p00001f, p2, FieldType.FieldFormTextInput));
			p1.AppendChild(new Run(p0.p00001f, "FORMTEXT", p2));
			p1.AppendChild(formField);
			p1.AppendChild(new FieldSeparator(p0.p00001f, p2, FieldType.FieldFormTextInput, null));
			p1.AppendChild(new Run(p0.p00001f, p0.p00008b.m000545(), p2));
			p1.AppendChild(new FieldEnd(p0.p00001f, p2, FieldType.FieldFormTextInput, true));
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0004D1E0 File Offset: 0x0004B3E0
		private static void m0003bb(c0000d6 p0, Paragraph p1, string p2, c0001fe p3)
		{
			c0000dc p00008b = p0.p00008b;
			string p4 = p00008b.m00087e("data-style-name", null);
			c00011a c00011a = (c00011a)p0.p00008c.get_p000013(p4, null, p0.p000091, true);
			string arg = (c00011a == null) ? "" : string.Format(" \\@ \"{0}\"", c00011a.p000360);
			c00013a.m0003bc(p0, p1, Field.m000c06(p2), string.Format("{0}{1}", p2, arg), p00008b.m000545(), p3);
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0004D258 File Offset: 0x0004B458
		private static void m0003bc(c0000d6 p0, Paragraph p1, FieldType p2, string p3, c0001fe p4)
		{
			string p5 = p0.p00008b.m000545();
			c00013a.m0003bc(p0, p1, p2, p3, p5, p4);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0004D280 File Offset: 0x0004B480
		private static void m0003bc(c0000d6 p0, Paragraph p1, FieldType p2, string p3, string p4, c0001fe p5)
		{
			if (p5 == null)
			{
				p5 = p1.p000642;
			}
			p1.AppendChild(new FieldStart(p0.p00001f, p5, p2));
			if (c0001c3.m00064e(p3))
			{
				p1.AppendChild(new Run(p0.p00001f, p3, p5));
			}
			p1.AppendChild(new FieldSeparator(p0.p00001f, p5, p2, null));
			if (c0001c3.m00064e(p4))
			{
				p1.AppendChild(new Run(p0.p00001f, p4, p5));
			}
			p1.AppendChild(new FieldEnd(p0.p00001f, p5, p2, true));
			p0.p00008b.m00087d();
		}
	}
}
