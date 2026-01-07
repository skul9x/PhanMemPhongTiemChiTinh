using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS055;

namespace Aspose.Words.Fields
{
	// Token: 0x0200004C RID: 76
	public class FormField : SpecialChar
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		internal FormField(DocumentBase doc, c0004d2 formFieldPr, c0001fe runPr) : base(doc, '\u0001', runPr)
		{
			this.f0013b2 = formFieldPr;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0000C01C File Offset: 0x0000A21C
		public override Node Clone(bool isCloneChildren)
		{
			FormField formField = (FormField)base.Clone(isCloneChildren);
			formField.f0013b2 = (c0004d2)this.f0013b2.Clone();
			formField.f001fc3 = null;
			return formField;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0000C054 File Offset: 0x0000A254
		public override bool Accept(DocumentVisitor visitor)
		{
			return Node.m000c34(visitor.VisitFormField(this));
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0000C064 File Offset: 0x0000A264
		internal void m001410()
		{
			if (this.p0006d7 == null)
			{
				return;
			}
			BookmarkStart bookmarkStart = this.p0006d7.Start.NextSibling as BookmarkStart;
			if (bookmarkStart != null)
			{
				bookmarkStart.Remove();
				this.p0006d7.Start.ParentNode.InsertBefore(bookmarkStart, this.p0006d7.Start);
			}
			this.p0006d7.Remove();
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0000C0C8 File Offset: 0x0000A2C8
		public void SetTextInputValue(object newValue)
		{
			if (newValue == null)
			{
				throw new ArgumentNullException("newValue");
			}
			if (this.Type != FieldType.FieldFormTextInput)
			{
				throw new InvalidOperationException(string.Intern("The form field is not a text form field."));
			}
			switch (this.TextInputType)
			{
			case TextFormFieldType.RegularText:
			{
				enum0004cd p = FormField.m001411(this.TextInputFormat);
				this.Result = c00007f.m00013f((string)newValue, p);
				return;
			}
			case TextFormFieldType.NumberText:
				this.Result = c00007f.m000141((IFormattable)newValue, this.TextInputFormat);
				return;
			case TextFormFieldType.DateText:
				this.Result = c00007f.m000140((DateTime)newValue, this.TextInputFormat);
				return;
			default:
				throw new InvalidOperationException(string.Intern("Cannot set a value in a text form field of this type."));
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0000C17C File Offset: 0x0000A37C
		private static enum0004cd m001411(string p0)
		{
			p0 = p0.ToLower();
			string a;
			if ((a = p0) != null)
			{
				if (a == "uppercase")
				{
					return enum0004cd.f00172d;
				}
				if (a == "lowercase")
				{
					return enum0004cd.f00172e;
				}
				if (a == "first capital")
				{
					return enum0004cd.f001730;
				}
				if (a == "title case")
				{
					return enum0004cd.f00172f;
				}
			}
			return enum0004cd.f00059c;
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000C1D8 File Offset: 0x0000A3D8
		public override NodeType NodeType
		{
			get
			{
				return NodeType.FormField;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x0000C1EC File Offset: 0x0000A3EC
		public string Name
		{
			get
			{
				return this.f0013b2.p0000a1;
			}
			set
			{
				c0001c3.m000650(value, "value");
				BookmarkStart p0006d = this.p0006d9;
				if (p0006d != null)
				{
					p0006d.Bookmark.Name = value;
				}
				this.f0013b2.p0000a1 = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0000C228 File Offset: 0x0000A428
		public FieldType Type
		{
			get
			{
				if (this.p0006d7 == null)
				{
					return FieldType.FieldNone;
				}
				return this.p0006d7.Type;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x0000C240 File Offset: 0x0000A440
		internal enum0004ce p0006d6
		{
			get
			{
				FieldType type = this.Type;
				switch (type)
				{
				case FieldType.FieldFormTextInput:
					return enum0004ce.f001731;
				case FieldType.FieldFormCheckBox:
					return enum0004ce.f001732;
				default:
					if (type != FieldType.FieldFormDropDown)
					{
						throw new Exception(string.Intern("Unknown form field type."));
					}
					return enum0004ce.f001733;
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x0000C284 File Offset: 0x0000A484
		internal Field p0006d7
		{
			get
			{
				if (this.f001fc3 == null)
				{
					c0004db c0004db = c0004dc.m000ca9(base.ParentNode.ParentNode);
					this.f001fc3 = c0004db.m000ca7(this);
				}
				return this.f001fc3;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0000C2C0 File Offset: 0x0000A4C0
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x0000C348 File Offset: 0x0000A548
		public string Result
		{
			get
			{
				FieldType type = this.Type;
				switch (type)
				{
				case FieldType.FieldFormTextInput:
				{
					if (this.p0006d7 == null)
					{
						return "";
					}
					string result = this.p0006d7.Result;
					if (!(result == FormField.f001fc4))
					{
						return result;
					}
					return "";
				}
				case FieldType.FieldFormCheckBox:
					if (!this.Checked)
					{
						return "0";
					}
					return "1";
				default:
					if (type != FieldType.FieldFormDropDown)
					{
						throw new InvalidOperationException(string.Intern("Unknown form field type."));
					}
					return this.p0006d8;
				}
			}
			set
			{
				c0001c3.m000650(value, "value");
				FieldType type = this.Type;
				switch (type)
				{
				case FieldType.FieldFormTextInput:
					this.p0006d7.Result = value;
					return;
				case FieldType.FieldFormCheckBox:
					this.Checked = (int.Parse(value) != 0);
					return;
				default:
					if (type != FieldType.FieldFormDropDown)
					{
						throw new InvalidOperationException(string.Intern("Unknown form field type."));
					}
					this.p0006d8 = value;
					return;
				}
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0000C3B8 File Offset: 0x0000A5B8
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x0000C3C8 File Offset: 0x0000A5C8
		public string StatusText
		{
			get
			{
				return this.f0013b2.p00036c;
			}
			set
			{
				this.f0013b2.p00036c = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0000C3D8 File Offset: 0x0000A5D8
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0000C3E8 File Offset: 0x0000A5E8
		public bool OwnStatus
		{
			get
			{
				return this.f0013b2.p00036b;
			}
			set
			{
				this.f0013b2.p00036b = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0000C3F8 File Offset: 0x0000A5F8
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0000C408 File Offset: 0x0000A608
		public string HelpText
		{
			get
			{
				return this.f0013b2.p00036a;
			}
			set
			{
				this.f0013b2.p00036a = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0000C418 File Offset: 0x0000A618
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x0000C428 File Offset: 0x0000A628
		public bool OwnHelp
		{
			get
			{
				return this.f0013b2.p000369;
			}
			set
			{
				this.f0013b2.p000369 = value;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0000C438 File Offset: 0x0000A638
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x0000C448 File Offset: 0x0000A648
		public bool CalculateOnExit
		{
			get
			{
				return this.f0013b2.p000366;
			}
			set
			{
				this.f0013b2.p000366 = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0000C458 File Offset: 0x0000A658
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x0000C468 File Offset: 0x0000A668
		public string EntryMacro
		{
			get
			{
				return this.f0013b2.p000367;
			}
			set
			{
				this.f0013b2.p000367 = value;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0000C478 File Offset: 0x0000A678
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x0000C488 File Offset: 0x0000A688
		public string ExitMacro
		{
			get
			{
				return this.f0013b2.p000368;
			}
			set
			{
				this.f0013b2.p000368 = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0000C498 File Offset: 0x0000A698
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x0000C4A8 File Offset: 0x0000A6A8
		public bool Enabled
		{
			get
			{
				return this.f0013b2.p000365;
			}
			set
			{
				this.f0013b2.p000365 = value;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0000C4B8 File Offset: 0x0000A6B8
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x0000C4C8 File Offset: 0x0000A6C8
		public string TextInputFormat
		{
			get
			{
				return this.f0013b2.p000370;
			}
			set
			{
				this.f0013b2.p000370 = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0000C4D8 File Offset: 0x0000A6D8
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x0000C4E8 File Offset: 0x0000A6E8
		public TextFormFieldType TextInputType
		{
			get
			{
				return this.f0013b2.p00036e;
			}
			set
			{
				this.f0013b2.p00036e = value;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0000C4F8 File Offset: 0x0000A6F8
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x0000C508 File Offset: 0x0000A708
		public int MaxLength
		{
			get
			{
				return this.f0013b2.p00036d;
			}
			set
			{
				this.f0013b2.p00036d = value;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0000C518 File Offset: 0x0000A718
		public DropDownItemCollection DropDownItems
		{
			get
			{
				return this.f0013b2.p000379;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0000C528 File Offset: 0x0000A728
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0000C550 File Offset: 0x0000A750
		public int DropDownSelectedIndex
		{
			get
			{
				if (this.f0013b2.p000378)
				{
					return this.f0013b2.p000377;
				}
				return this.f0013b2.p000376;
			}
			set
			{
				this.f0013b2.p000377 = value;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0000C560 File Offset: 0x0000A760
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x0000C598 File Offset: 0x0000A798
		internal string p0006d8
		{
			get
			{
				int dropDownSelectedIndex = this.DropDownSelectedIndex;
				if (dropDownSelectedIndex < 0 || dropDownSelectedIndex >= this.DropDownItems.Count)
				{
					return "";
				}
				return this.DropDownItems[dropDownSelectedIndex];
			}
			set
			{
				for (int i = 0; i < this.DropDownItems.Count; i++)
				{
					if (string.Compare(this.DropDownItems[i], value, true) == 0)
					{
						this.DropDownSelectedIndex = i;
						return;
					}
				}
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x0000C5D8 File Offset: 0x0000A7D8
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x0000C600 File Offset: 0x0000A800
		public bool Checked
		{
			get
			{
				if (this.f0013b2.p000375)
				{
					return this.f0013b2.p000374;
				}
				return this.f0013b2.p000373;
			}
			set
			{
				this.f0013b2.p000374 = value;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x0000C610 File Offset: 0x0000A810
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x0000C620 File Offset: 0x0000A820
		public bool IsCheckBoxExactSize
		{
			get
			{
				return !this.f0013b2.p000371;
			}
			set
			{
				this.f0013b2.p000371 = !value;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0000C634 File Offset: 0x0000A834
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x0000C648 File Offset: 0x0000A848
		public double CheckBoxSize
		{
			get
			{
				return c00026e.m000803(this.f0013b2.p000372);
			}
			set
			{
				this.f0013b2.p000372 = c00026e.m000802(value);
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0000C65C File Offset: 0x0000A85C
		internal BookmarkStart p0006d9
		{
			get
			{
				if (this.p0006d7 == null)
				{
					return null;
				}
				BookmarkStart bookmarkStart = this.p0006d7.Start.NextSibling as BookmarkStart;
				if (bookmarkStart == null)
				{
					bookmarkStart = (this.p0006d7.Start.PreviousSibling as BookmarkStart);
				}
				return bookmarkStart;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0000C6A4 File Offset: 0x0000A8A4
		internal c0004d2 p000358
		{
			get
			{
				return this.f0013b2;
			}
		}

		// Token: 0x04000308 RID: 776
		internal const string f001fbf = "";

		// Token: 0x04000309 RID: 777
		internal const string f001fc0 = "";

		// Token: 0x0400030A RID: 778
		internal const string f001fc1 = "Wingdings 2";

		// Token: 0x0400030B RID: 779
		internal const int f001fc2 = 25;

		// Token: 0x0400030C RID: 780
		private c0004d2 f0013b2;

		// Token: 0x0400030D RID: 781
		private Field f001fc3;

		// Token: 0x0400030E RID: 782
		internal static readonly string f001fc4 = new string('\u2002', 5);
	}
}
