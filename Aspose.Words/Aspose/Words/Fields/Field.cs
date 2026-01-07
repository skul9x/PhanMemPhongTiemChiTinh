using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS055;

namespace Aspose.Words.Fields
{
	// Token: 0x02000046 RID: 70
	public class Field
	{
		// Token: 0x0600048F RID: 1167 RVA: 0x0000B324 File Offset: 0x00009524
		internal Field()
		{
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000B32C File Offset: 0x0000952C
		static Field()
		{
			Field.f0015c2.Add("=", FieldType.FieldFormula);
			Field.f0015c2.Add("ADDIN", FieldType.FieldAddin);
			Field.f0015c2.Add("ADDRESSBLOCK", FieldType.FieldAddressBlock);
			Field.f0015c2.Add("ADVANCE", FieldType.FieldAdvance);
			Field.f0015c2.Add("ASK", FieldType.FieldAsk);
			Field.f0015c2.Add("AUTHOR", FieldType.FieldAuthor);
			Field.f0015c2.Add("AUTONUM", FieldType.FieldAutoNum);
			Field.f0015c2.Add("AUTONUMLGL", FieldType.FieldAutoNumLegal);
			Field.f0015c2.Add("AUTONUMOUT", FieldType.FieldAutoNumOutline);
			Field.f0015c2.Add("AUTOTEXT", FieldType.FieldAutoText);
			Field.f0015c2.Add("AUTOTEXTLIST", FieldType.FieldAutoTextList);
			Field.f0015c2.Add("BARCODE", FieldType.FieldBarCode);
			Field.f0015c2.Add("BIDIOUTLINE", FieldType.FieldBidiOutline);
			Field.f0015c2.Add("COMMENTS", FieldType.FieldComments);
			Field.f0015c2.Add("COMPARE", FieldType.FieldCompare);
			Field.f0015c2.Add("CREATEDATE", FieldType.FieldCreateDate);
			Field.f0015c2.Add("DATA", FieldType.FieldData);
			Field.f0015c2.Add("DATABASE", FieldType.FieldDatabase);
			Field.f0015c2.Add("DATE", FieldType.FieldDate);
			Field.f0015c2.Add("DDE", FieldType.FieldDDE);
			Field.f0015c2.Add("DDEAUTO", FieldType.FieldDDEAuto);
			Field.f0015c2.Add("DOCPROPERTY", FieldType.FieldDocProperty);
			Field.f0015c2.Add("DOCVARIABLE", FieldType.FieldDocVariable);
			Field.f0015c2.Add("EDITTIME", FieldType.FieldEditTime);
			Field.f0015c2.Add("EMBED", FieldType.FieldEmbed);
			Field.f0015c2.Add("EQ", FieldType.FieldEquation);
			Field.f0015c2.Add("FILENAME", FieldType.FieldFileName);
			Field.f0015c2.Add("FILESIZE", FieldType.FieldFileSize);
			Field.f0015c2.Add("FILLIN", FieldType.FieldFillIn);
			Field.f0015c2.Add("FOOTNOTEREF", FieldType.FieldFootnoteRef);
			Field.f0015c2.Add("FORMTEXT", FieldType.FieldFormTextInput);
			Field.f0015c2.Add("FORMCHECKBOX", FieldType.FieldFormCheckBox);
			Field.f0015c2.Add("FORMDROPDOWN", FieldType.FieldFormDropDown);
			Field.f0015c2.Add("GOTOBUTTON", FieldType.FieldGoToButton);
			Field.f0015c2.Add("GREETINGLINE", FieldType.FieldGreetingLine);
			Field.f0015c2.Add("HYPERLINK", FieldType.FieldHyperlink);
			Field.f0015c2.Add("IF", FieldType.FieldIf);
			Field.f0015c2.Add("INCLUDE", FieldType.FieldInclude);
			Field.f0015c2.Add("INCLUDEPICTURE", FieldType.FieldIncludePicture);
			Field.f0015c2.Add("INCLUDETEXT", FieldType.FieldIncludeText);
			Field.f0015c2.Add("INDEX", FieldType.FieldIndex);
			Field.f0015c2.Add("INFO", FieldType.FieldInfo);
			Field.f0015c2.Add("KEYWORDS", FieldType.FieldKeyword);
			Field.f0015c2.Add("LASTSAVEDBY", FieldType.FieldLastSavedBy);
			Field.f0015c2.Add("LINK", FieldType.FieldLink);
			Field.f0015c2.Add("LISTNUM", FieldType.FieldListNum);
			Field.f0015c2.Add("MACROBUTTON", FieldType.FieldMacroButton);
			Field.f0015c2.Add("MERGEFIELD", FieldType.FieldMergeField);
			Field.f0015c2.Add("MERGEREC", FieldType.FieldMergeRec);
			Field.f0015c2.Add("MERGESEQ", FieldType.FieldMergeSeq);
			Field.f0015c2.Add("NEXT", FieldType.FieldNext);
			Field.f0015c2.Add("NEXTIF", FieldType.FieldNextIf);
			Field.f0015c2.Add("NOTEREF", FieldType.FieldNoteRef);
			Field.f0015c2.Add("NUMCHARS", FieldType.FieldNumChars);
			Field.f0015c2.Add("NUMPAGES", FieldType.FieldNumPages);
			Field.f0015c2.Add("NUMWORDS", FieldType.FieldNumWords);
			Field.f0015c2.Add("OCX", FieldType.FieldOCX);
			Field.f0015c2.Add("PAGE", FieldType.FieldPage);
			Field.f0015c2.Add("PAGEREF", FieldType.FieldPageRef);
			Field.f0015c2.Add("PRINT", FieldType.FieldPrint);
			Field.f0015c2.Add("PRINTDATE", FieldType.FieldPrintDate);
			Field.f0015c2.Add("PRIVATE", FieldType.FieldPrivate);
			Field.f0015c2.Add("PRIVE", FieldType.FieldPrivate);
			Field.f0015c2.Add("PRIVATESPAN", FieldType.FieldPrivate);
			Field.f0015c2.Add("QUOTE", FieldType.FieldQuote);
			Field.f0015c2.Add("RD", FieldType.FieldRefDoc);
			Field.f0015c2.Add("REF", FieldType.FieldRef);
			Field.f0015c2.Add("REVNUM", FieldType.FieldRevisionNum);
			Field.f0015c2.Add("SAVEDATE", FieldType.FieldSaveDate);
			Field.f0015c2.Add("SECTION", FieldType.FieldSection);
			Field.f0015c2.Add("SECTIONPAGES", FieldType.FieldSectionPages);
			Field.f0015c2.Add("SEQ", FieldType.FieldSequence);
			Field.f0015c2.Add("SET", FieldType.FieldSet);
			Field.f0015c2.Add("SHAPE", FieldType.FieldShape);
			Field.f0015c2.Add("SKIPIF", FieldType.FieldSkipIf);
			Field.f0015c2.Add("STYLEREF", FieldType.FieldStyleRef);
			Field.f0015c2.Add("SUBJECT", FieldType.FieldSubject);
			Field.f0015c2.Add("SYMBOL", FieldType.FieldSymbol);
			Field.f0015c2.Add("TA", FieldType.FieldTOAEntry);
			Field.f0015c2.Add("TC", FieldType.FieldTOCEntry);
			Field.f0015c2.Add("TE", FieldType.FieldTOCEntry);
			Field.f0015c2.Add("INHALT", FieldType.FieldTOCEntry);
			Field.f0015c2.Add("TEMPLATE", FieldType.FieldTemplate);
			Field.f0015c2.Add("TIME", FieldType.FieldTime);
			Field.f0015c2.Add("TITLE", FieldType.FieldTitle);
			Field.f0015c2.Add("TOA", FieldType.FieldTOA);
			Field.f0015c2.Add("TOC", FieldType.FieldTOC);
			Field.f0015c2.Add("USERADDRESS", FieldType.FieldUserAddress);
			Field.f0015c2.Add("USERINITIALS", FieldType.FieldUserInitials);
			Field.f0015c2.Add("USERNAME", FieldType.FieldUserName);
			Field.f0015c2.Add("XE", FieldType.FieldIndexEntry);
			Field.f0015c2.Add("EX", FieldType.FieldIndexEntry);
			Field.f0015c2.Add("E", FieldType.FieldIndexEntry);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000BB3C File Offset: 0x00009D3C
		internal virtual void m0001af(FieldStart p0, FieldSeparator p1, FieldEnd p2)
		{
			this.f0015c1 = new c0004d3(p0, p1, p2);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000BB4C File Offset: 0x00009D4C
		public string GetFieldCode()
		{
			return this.f0015c1.m000c9f();
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000BB5C File Offset: 0x00009D5C
		public void Remove()
		{
			CompositeNode.m00136b(this.Start, this.Start.ParentNode, this.End.NextSibling, this.End.ParentNode, true);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0000BB8C File Offset: 0x00009D8C
		internal Inline m000c02()
		{
			return Field.m000c02(this.Start, this.Separator, this.End);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0000BBA8 File Offset: 0x00009DA8
		internal static Inline m000c02(FieldStart p0, FieldSeparator p1, FieldEnd p2)
		{
			if (p1 != null)
			{
				Node nextSibling = p1.NextSibling;
				while (nextSibling != p2 && nextSibling != null)
				{
					if (nextSibling.NodeType == NodeType.Run && (p0.FieldType != FieldType.FieldMergeField || !(nextSibling.GetText() == "«")))
					{
						return (Inline)nextSibling;
					}
					nextSibling = nextSibling.NextSibling;
				}
			}
			Inline inline = p0.PreviousSibling as Inline;
			if (inline != null)
			{
				return inline;
			}
			return p2;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0000BC14 File Offset: 0x00009E14
		internal bool m000c03(Node p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("nodeToFind");
			}
			Node node = this.Start;
			Node nextSibling = this.End.NextSibling;
			while (node != null && node != nextSibling)
			{
				if (node == p0)
				{
					return true;
				}
				node = node.NextSibling;
			}
			return p0 == this.End;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0000BC64 File Offset: 0x00009E64
		internal virtual void m000024()
		{
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0000BC68 File Offset: 0x00009E68
		public FieldStart Start
		{
			get
			{
				return this.f0015c1.f000cde;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0000BC78 File Offset: 0x00009E78
		public FieldSeparator Separator
		{
			get
			{
				return this.f0015c1.f001740;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0000BC88 File Offset: 0x00009E88
		public FieldEnd End
		{
			get
			{
				return this.f0015c1.f000794;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0000BC98 File Offset: 0x00009E98
		public FieldType Type
		{
			get
			{
				return this.Start.FieldType;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0000BCA8 File Offset: 0x00009EA8
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0000BCE4 File Offset: 0x00009EE4
		public string Result
		{
			get
			{
				if (this.Separator == null)
				{
					return string.Empty;
				}
				return CompositeNode.m001368(this.Separator.NextSibling, this.Separator.ParentNode, this.End, this.End.ParentNode);
			}
			set
			{
				c0001c3.m000650(value, "value");
				if (this.Separator == null)
				{
					if (this.Type != FieldType.FieldDocProperty)
					{
						throw new InvalidOperationException(string.Intern("Cannot set result of a field that does not have a separator."));
					}
					this.f0015c1.f001740 = new FieldSeparator(this.End.Document, new c0001fe(), this.Type, null);
					this.End.ParentNode.InsertBefore(this.Separator, this.End);
				}
				Node nextSibling = this.Separator.NextSibling;
				DocumentBuilder documentBuilder = new DocumentBuilder(nextSibling.m000c30());
				documentBuilder.MoveTo(nextSibling);
				documentBuilder.Write(value);
				CompositeNode.m00136b(nextSibling, nextSibling.ParentNode, this.End, this.End.ParentNode, true);
			}
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0000BDAC File Offset: 0x00009FAC
		internal static bool m000c04(FieldType p0)
		{
			return p0 == FieldType.FieldIndexEntry || p0 == FieldType.FieldTOCEntry || p0 == FieldType.FieldRefDoc || p0 == FieldType.FieldTOAEntry || p0 == FieldType.FieldPrivate;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0000BDC8 File Offset: 0x00009FC8
		internal static bool m000c05(FieldType p0)
		{
			switch (p0)
			{
			case FieldType.FieldFormTextInput:
			case FieldType.FieldFormCheckBox:
				break;
			default:
				if (p0 != FieldType.FieldFormDropDown)
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0000BDF0 File Offset: 0x00009FF0
		internal static FieldType m000c06(string p0)
		{
			p0 = p0.TrimStart(new char[0]);
			if (!c0001c3.m00064e(p0))
			{
				return FieldType.FieldNone;
			}
			if (p0[0] == '=')
			{
				return FieldType.FieldFormula;
			}
			string[] array = p0.Split(new char[]
			{
				' '
			});
			if (array.Length == 0)
			{
				return FieldType.FieldNone;
			}
			string key = array[0].ToUpper();
			object obj = Field.f0015c2[key];
			if (obj == null)
			{
				return FieldType.FieldNone;
			}
			return (FieldType)obj;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0000BE60 File Offset: 0x0000A060
		internal static FieldType m000c07(string p0)
		{
			FieldType fieldType = Field.m000c06(p0);
			if (fieldType != FieldType.FieldNone)
			{
				return fieldType;
			}
			throw new InvalidOperationException(string.Format(string.Intern("Field code '{0}' is invalid or not supported."), p0));
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0000BE90 File Offset: 0x0000A090
		internal static bool m000c08(FieldType p0)
		{
			if (p0 <= FieldType.FieldSymbol)
			{
				if (p0 != FieldType.FieldNone)
				{
					switch (p0)
					{
					case FieldType.FieldNext:
					case FieldType.FieldNextIf:
					case FieldType.FieldSkipIf:
					case FieldType.FieldPrint:
					case FieldType.FieldGoToButton:
					case FieldType.FieldMacroButton:
					case FieldType.FieldAutoNumOutline:
					case FieldType.FieldAutoNumLegal:
					case FieldType.FieldAutoNum:
					case FieldType.FieldSymbol:
						break;
					case FieldType.FieldMergeRec:
					case FieldType.FieldDDE:
					case FieldType.FieldDDEAuto:
					case FieldType.FieldGlossary:
					case FieldType.FieldEquation:
					case FieldType.FieldImport:
					case FieldType.FieldLink:
						goto IL_8C;
					default:
						goto IL_8C;
					}
				}
			}
			else if (p0 != FieldType.FieldFormCheckBox)
			{
				switch (p0)
				{
				case FieldType.FieldFormDropDown:
				case FieldType.FieldAdvance:
					break;
				default:
					switch (p0)
					{
					case FieldType.FieldListNum:
					case FieldType.FieldBidiOutline:
						break;
					case FieldType.FieldHTMLActiveX:
						goto IL_8C;
					default:
						goto IL_8C;
					}
					break;
				}
			}
			return false;
			IL_8C:
			return !Field.m000c04(p0);
		}

		// Token: 0x040002A5 RID: 677
		private c0004d3 f0015c1;

		// Token: 0x040002A6 RID: 678
		private static readonly Hashtable f0015c2 = new Hashtable();
	}
}
