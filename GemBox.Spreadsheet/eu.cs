using System;
using System.Collections;
using GemBox.Spreadsheet;

// Token: 0x0200004E RID: 78
internal abstract class eu : ah
{
	// Token: 0x060002E4 RID: 740 RVA: 0x0001B8EF File Offset: 0x0001A8EF
	public eu(b0 A_0, ExcelFile A_1) : base(A_0, A_1)
	{
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x0001B8FC File Offset: 0x0001A8FC
	protected new static string a(b0 A_0)
	{
		string result = "/docProps/core.xml";
		if (A_0 != null)
		{
			foreach (object obj in A_0.a)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if ((string)dictionaryEntry.Value == "application/vnd.openxmlformats-package.core-properties+xml")
				{
					result = (string)dictionaryEntry.Key;
					break;
				}
			}
		}
		return result;
	}

	// Token: 0x04000223 RID: 547
	public new const string a = "/[Content_Types].xml";

	// Token: 0x04000224 RID: 548
	protected new const string b = "http://schemas.openxmlformats.org";

	// Token: 0x04000225 RID: 549
	protected const string c = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

	// Token: 0x04000226 RID: 550
	protected const string d = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

	// Token: 0x04000227 RID: 551
	protected const string e = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet";

	// Token: 0x04000228 RID: 552
	internal const string f = "http://schemas.openxmlformats.org/package/2006/content-types";

	// Token: 0x04000229 RID: 553
	protected const string g = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/drawing";

	// Token: 0x0400022A RID: 554
	protected const string h = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image";

	// Token: 0x0400022B RID: 555
	internal const string i = "http://schemas.openxmlformats.org/package/2006/relationships";

	// Token: 0x0400022C RID: 556
	protected const string j = "http://schemas.openxmlformats.org/drawingml/2006/main";

	// Token: 0x0400022D RID: 557
	protected const string k = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing";

	// Token: 0x0400022E RID: 558
	protected const string l = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/comments";

	// Token: 0x0400022F RID: 559
	protected const string m = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/vmlDrawing";

	// Token: 0x04000230 RID: 560
	protected const string n = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink";

	// Token: 0x04000231 RID: 561
	protected const string o = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings";

	// Token: 0x04000232 RID: 562
	protected const string p = "application/vnd.openxmlformats-";

	// Token: 0x04000233 RID: 563
	protected const string q = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml";

	// Token: 0x04000234 RID: 564
	protected const string r = "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml";

	// Token: 0x04000235 RID: 565
	protected const string s = "application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml";

	// Token: 0x04000236 RID: 566
	protected const string t = "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml";

	// Token: 0x04000237 RID: 567
	internal const string u = "application/vnd.openxmlformats-package.relationships+xml";

	// Token: 0x04000238 RID: 568
	internal const string v = "application/xml";

	// Token: 0x04000239 RID: 569
	internal const string w = "application/vnd.openxmlformats-officedocument.drawing+xml";

	// Token: 0x0400023A RID: 570
	internal const string x = "application/vnd.openxmlformats-officedocument.vmlDrawing";

	// Token: 0x0400023B RID: 571
	internal const string y = "application/vnd.openxmlformats-officedocument.spreadsheetml.comments+xml";

	// Token: 0x0400023C RID: 572
	internal const string z = "application/vnd.openxmlformats-officedocument.spreadsheetml.calcChain+xml";

	// Token: 0x0400023D RID: 573
	internal const string aa = "urn:schemas-microsoft-com:vml";

	// Token: 0x0400023E RID: 574
	internal const string ab = "urn:schemas-microsoft-com:office:office";

	// Token: 0x0400023F RID: 575
	internal const string ac = "urn:schemas-microsoft-com:office:excel";

	// Token: 0x04000240 RID: 576
	protected const string ad = "/xl/sharedStrings.xml";

	// Token: 0x04000241 RID: 577
	protected const string ae = "/xl/styles.xml";

	// Token: 0x04000242 RID: 578
	protected const string af = "/xl/workbook.xml";

	// Token: 0x04000243 RID: 579
	protected const string ag = "/xl/drawings/";

	// Token: 0x04000244 RID: 580
	protected const string ah = "/xl/media/";

	// Token: 0x04000245 RID: 581
	protected const string ai = "/xl/";

	// Token: 0x04000246 RID: 582
	protected const string aj = ".OpenXml.DrawingParts.VmlDrawingBegining.txt";

	// Token: 0x04000247 RID: 583
	protected const string ak = ".OpenXml.DrawingParts.VmlDrawingShape.txt";

	// Token: 0x04000248 RID: 584
	protected const string al = "/docProps/app.xml";

	// Token: 0x04000249 RID: 585
	protected const string am = "/docProps/core.xml";

	// Token: 0x0400024A RID: 586
	protected const string an = "/docProps/custom.xml";

	// Token: 0x0400024B RID: 587
	protected const string ao = "application/vnd.openxmlformats-officedocument.extended-properties+xml";

	// Token: 0x0400024C RID: 588
	protected const string ap = "application/vnd.openxmlformats-package.core-properties+xml";

	// Token: 0x0400024D RID: 589
	protected const string aq = "application/vnd.openxmlformats-officedocument.custom-properties+xml";

	// Token: 0x0400024E RID: 590
	protected const string ar = ".OpenXml.Template.docProps.app.xml";

	// Token: 0x0400024F RID: 591
	protected const string @as = ".OpenXml.Template.docProps.core.xml";

	// Token: 0x04000250 RID: 592
	protected const string at = ".OpenXml.Template.docProps.custom.xml";

	// Token: 0x04000251 RID: 593
	protected const string au = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties";

	// Token: 0x04000252 RID: 594
	protected const string av = "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties";

	// Token: 0x04000253 RID: 595
	protected const string aw = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties";

	// Token: 0x04000254 RID: 596
	protected const int ax = 2340;
}
