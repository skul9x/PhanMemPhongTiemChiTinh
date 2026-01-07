using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web;
using Aspose.Words.BuildingBlocks;
using Aspose.Words.NS005;
using Aspose.Words.NS007;
using Aspose.Words.NS010;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS015;
using Aspose.Words.NS017;
using Aspose.Words.NS019;
using Aspose.Words.NS021;
using Aspose.Words.NS027;
using Aspose.Words.NS029;
using Aspose.Words.NS031;
using Aspose.Words.NS033;
using Aspose.Words.NS038;
using Aspose.Words.NS041;
using Aspose.Words.NS043;
using Aspose.Words.NS046;
using Aspose.Words.NS049;
using Aspose.Words.NS052;
using Aspose.Words.NS056;
using Aspose.Words.NS057;
using Aspose.Words.NS059;
using Aspose.Words.NS060;
using Aspose.Words.NS061;
using Aspose.Words.NS062;
using Aspose.Words.NS063;
using Aspose.Words.NS064;
using Aspose.Words.NS065;
using Aspose.Words.NS068;
using Aspose.Words.NS070;
using Aspose.Words.NS072;
using Aspose.Words.NS074;
using Aspose.Words.NS075;
using Aspose.Words.Properties;
using Aspose.Words.Rendering;
using Aspose.Words.Reporting;
using Aspose.Words.Tables;

namespace Aspose.Words
{
	// Token: 0x02000022 RID: 34
	public class Document : DocumentBase, i000187
	{
		// Token: 0x06000192 RID: 402 RVA: 0x00004D94 File Offset: 0x00002F94
		internal Document(bool isLoadBlank)
		{
			this.f001fa8 = new BuiltInDocumentProperties();
			this.f001fa9 = new CustomDocumentProperties();
			this.f001944 = new SaveOptions();
			this.f001a99 = new c0000ba();
			if (isLoadBlank)
			{
				this.m001407();
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00004DD4 File Offset: 0x00002FD4
		public Document() : this(true)
		{
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00004DE0 File Offset: 0x00002FE0
		public Document(string fileName) : this(fileName, LoadFormat.Auto, null)
		{
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00004DEC File Offset: 0x00002FEC
		public Document(string fileName, LoadFormat loadFormat, string password) : this(false)
		{
			c0001c3.m000651(fileName, "fileName");
			this.f001d80 = fileName;
			this.f00124f = Path.GetDirectoryName(fileName);
			using (Stream stream = File.OpenRead(fileName))
			{
				this.m0006be(stream, loadFormat, password);
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00004E4C File Offset: 0x0000304C
		public Document(Stream stream) : this(stream, "")
		{
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00004E5C File Offset: 0x0000305C
		public Document(Stream stream, string baseUri) : this(stream, baseUri, LoadFormat.Auto, null)
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00004E68 File Offset: 0x00003068
		public Document(Stream stream, string baseUri, LoadFormat loadFormat, string password) : this(false)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.f00124f = baseUri;
			this.m0006be(stream, loadFormat, password);
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00004E90 File Offset: 0x00003090
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00004EA0 File Offset: 0x000030A0
		public string AttachedTemplate
		{
			get
			{
				return base.p000619.f0009ae;
			}
			set
			{
				c0001c3.m000650(value, "value");
				base.p000619.f0009ae = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00004EBC File Offset: 0x000030BC
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00004ECC File Offset: 0x000030CC
		public bool IsTemplate
		{
			get
			{
				return base.p000619.f000a02;
			}
			set
			{
				base.p000619.f000a02 = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00004EDC File Offset: 0x000030DC
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00004EEC File Offset: 0x000030EC
		public bool ShadeFormData
		{
			get
			{
				return !base.p000619.f0009d5;
			}
			set
			{
				base.p000619.f0009d5 = !value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00004F00 File Offset: 0x00003100
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00004F10 File Offset: 0x00003110
		public bool TrackRevisions
		{
			get
			{
				return base.p000619.f0009b8;
			}
			set
			{
				base.p000619.f0009b8 = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00004F20 File Offset: 0x00003120
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Document;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00004F24 File Offset: 0x00003124
		public BuiltInDocumentProperties BuiltInDocumentProperties
		{
			get
			{
				return this.f001fa8;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00004F2C File Offset: 0x0000312C
		public CustomDocumentProperties CustomDocumentProperties
		{
			get
			{
				return this.f001fa9;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00004F34 File Offset: 0x00003134
		public MailMerge MailMerge
		{
			get
			{
				if (this.f001fb3 == null)
				{
					this.f001fb3 = new MailMerge(this);
				}
				return this.f001fb3;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00004F50 File Offset: 0x00003150
		public ProtectionType ProtectionType
		{
			get
			{
				return base.p000619.f0009be.p000152;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00004F64 File Offset: 0x00003164
		public SectionCollection Sections
		{
			get
			{
				if (this.f001fa5 == null)
				{
					this.f001fa5 = new SectionCollection(this);
				}
				return this.f001fa5;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00004F80 File Offset: 0x00003180
		public Section FirstSection
		{
			get
			{
				return (Section)base.GetChild(NodeType.Section, 0, false);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00004F90 File Offset: 0x00003190
		public Section LastSection
		{
			get
			{
				return (Section)base.GetChild(NodeType.Section, -1, false);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00004FA0 File Offset: 0x000031A0
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00004FA8 File Offset: 0x000031A8
		public SaveOptions SaveOptions
		{
			get
			{
				return this.f001944;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.f001944 = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00004FC0 File Offset: 0x000031C0
		public ViewOptions ViewOptions
		{
			get
			{
				return base.p00061a;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00004FC8 File Offset: 0x000031C8
		public WriteProtection WriteProtection
		{
			get
			{
				return base.p000619.f0009bf;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00004FD8 File Offset: 0x000031D8
		public CompatibilityOptions CompatibilityOptions
		{
			get
			{
				return base.p000619.f0009f2;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00004FE8 File Offset: 0x000031E8
		public bool HasRevisions
		{
			get
			{
				c0002f7 c0002f = new c0002f7();
				return c0002f.m00130f(this);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00005004 File Offset: 0x00003204
		public bool HasMacros
		{
			get
			{
				return this.f001faf != null;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00005014 File Offset: 0x00003214
		public int VersionsCount
		{
			get
			{
				return base.p000619.f000a00;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00005024 File Offset: 0x00003224
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00005038 File Offset: 0x00003238
		public double DefaultTabStop
		{
			get
			{
				return c00026e.m000806(base.p000619.f0009c0);
			}
			set
			{
				if (value <= 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.p000619.f0009c0 = c00026e.m00040b(value);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00005064 File Offset: 0x00003264
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000506C File Offset: 0x0000326C
		internal c0001f3 p0006be
		{
			get
			{
				return this.f001fab;
			}
			set
			{
				this.f001fab = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00005078 File Offset: 0x00003278
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x00005080 File Offset: 0x00003280
		internal byte[] p0006bf
		{
			get
			{
				return this.f001fac;
			}
			set
			{
				this.f001fac = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000508C File Offset: 0x0000328C
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00005094 File Offset: 0x00003294
		internal byte[] p0006c0
		{
			get
			{
				return this.f001fad;
			}
			set
			{
				this.f001fad = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x000050A0 File Offset: 0x000032A0
		// (set) Token: 0x060001BA RID: 442 RVA: 0x000050A8 File Offset: 0x000032A8
		internal MemoryStream p000166
		{
			get
			{
				return this.f001fae;
			}
			set
			{
				this.f001fae = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001BB RID: 443 RVA: 0x000050B4 File Offset: 0x000032B4
		// (set) Token: 0x060001BC RID: 444 RVA: 0x000050BC File Offset: 0x000032BC
		internal c0001b9 p0006c1
		{
			get
			{
				return this.f001faf;
			}
			set
			{
				this.f001faf = value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060001BD RID: 445 RVA: 0x000050C8 File Offset: 0x000032C8
		public VariableCollection Variables
		{
			get
			{
				return base.p00061b;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060001BE RID: 446 RVA: 0x000050D0 File Offset: 0x000032D0
		// (set) Token: 0x060001BF RID: 447 RVA: 0x000050D8 File Offset: 0x000032D8
		public GlossaryDocument GlossaryDocument
		{
			get
			{
				return this.f001faa;
			}
			set
			{
				this.f001faa = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x000050E4 File Offset: 0x000032E4
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x000050EC File Offset: 0x000032EC
		internal string p0006c2
		{
			get
			{
				return this.f00124f;
			}
			set
			{
				this.f00124f = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x000050F8 File Offset: 0x000032F8
		public string OriginalFileName
		{
			get
			{
				return this.f001d80;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00005100 File Offset: 0x00003300
		public LoadFormat OriginalLoadFormat
		{
			get
			{
				return this.f001fb2;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00005108 File Offset: 0x00003308
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x00005110 File Offset: 0x00003310
		internal bool p000075
		{
			get
			{
				return this.f001fb1;
			}
			set
			{
				this.f001fb1 = value;
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000511C File Offset: 0x0000331C
		public override Node Clone(bool isCloneChildren)
		{
			Document document = (Document)base.Clone(isCloneChildren);
			document.f001fa8 = (BuiltInDocumentProperties)this.f001fa8.m0000f3();
			document.f001fa9 = (CustomDocumentProperties)this.f001fa9.m0000f3();
			if (this.f001faa != null)
			{
				document.f001faa = (GlossaryDocument)this.f001faa.Clone(true);
			}
			document.f001944 = this.f001944.m0000f3();
			document.f001a99 = this.f001a99.m0000f3();
			document.f001fa5 = null;
			document.f001fb3 = null;
			document.f001fb4 = null;
			document.f0015f9 = null;
			document.f0015fa = null;
			return document;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000051C8 File Offset: 0x000033C8
		public Document Clone()
		{
			return (Document)this.Clone(true);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000051D8 File Offset: 0x000033D8
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitDocumentStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitDocumentEnd(this));
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000521C File Offset: 0x0000341C
		public void AppendDocument(Document srcDoc, ImportFormatMode importFormatMode)
		{
			NodeImporter nodeImporter = new NodeImporter(srcDoc, this, importFormatMode);
			nodeImporter.m000c42(srcDoc, this, true);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000523C File Offset: 0x0000343C
		public static LoadFormat DetectFileFormat(string fileName)
		{
			c0001c3.m000651(fileName, "fileName");
			LoadFormat result;
			using (Stream stream = File.OpenRead(fileName))
			{
				result = Aspose.Words.Document.DetectFileFormat(stream);
			}
			return result;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00005280 File Offset: 0x00003480
		public static LoadFormat DetectFileFormat(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			LoadFormat result;
			try
			{
				c00015f c00015f = new c00015f();
				result = c00015f.m000480(stream);
			}
			catch (Exception p)
			{
				throw Aspose.Words.Document.m001406(p);
			}
			return result;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000052C4 File Offset: 0x000034C4
		public void Save(string fileName)
		{
			c0001c3.m000651(fileName, "fileName");
			this.Save(fileName, c0002ef.m00094c(Path.GetExtension(fileName)));
		}

		// Token: 0x060001CD RID: 461 RVA: 0x000052E4 File Offset: 0x000034E4
		public void Save(string fileName, SaveFormat fileFormat)
		{
			c0001c3.m000651(fileName, "fileName");
			using (Stream stream = File.Create(fileName))
			{
				this.m001408(stream, fileName, fileFormat);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00005328 File Offset: 0x00003528
		public void Save(Stream stream, SaveFormat saveFormat)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.m001408(stream, null, saveFormat);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00005344 File Offset: 0x00003544
		public void Save(object destination, SaveFormat fileFormat)
		{
			if (destination is Stream)
			{
				this.Save((Stream)destination, fileFormat);
				return;
			}
			if (destination is string)
			{
				this.Save((string)destination, fileFormat);
				return;
			}
			throw new ArgumentException(string.Intern("Destination should be a .NET stream or a file name."));
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00005384 File Offset: 0x00003584
		public void Save(string fileName, SaveFormat fileFormat, SaveType saveType, HttpResponse response)
		{
			c0001c3.m000651(fileName, "fileName");
			if (fileName.IndexOf('\\') >= 0)
			{
				throw new ArgumentException(string.Intern("Filename should not contain path."));
			}
			if (response == null)
			{
				throw new ArgumentNullException("response");
			}
			response.ClearContent();
			if (saveType == SaveType.OpenInWord)
			{
				response.AddHeader("content-disposition", "attachment; filename=" + Aspose.Words.Document.m001403(fileName));
			}
			else
			{
				response.AddHeader("content-disposition", "inline; filename=" + Aspose.Words.Document.m001403(fileName));
			}
			switch (fileFormat)
			{
			case SaveFormat.Doc:
				response.ContentType = "application/msword";
				goto IL_1D1;
			case SaveFormat.Text:
				response.ContentType = "text/plain";
				goto IL_1D1;
			case SaveFormat.AsposePdf:
				response.ContentType = "text/xml";
				goto IL_1D1;
			case SaveFormat.Html:
				response.ContentType = "text/html";
				goto IL_1D1;
			case SaveFormat.WordML:
				response.ContentType = "text/xml";
				goto IL_1D1;
			case SaveFormat.Rtf:
				response.ContentType = "application/rtf";
				goto IL_1D1;
			case SaveFormat.Docx:
				response.ContentType = (base.p000619.f000a02 ? "application/vnd.openxmlformats-officedocument.wordprocessingml.template" : "application/vnd.openxmlformats-officedocument.wordprocessingml.document");
				goto IL_1D1;
			case SaveFormat.Docm:
				response.ContentType = (base.p000619.f000a02 ? "application/vnd.ms-word.template.macroEnabled.12" : "application/vnd.ms-word.document.macroEnabled.12");
				goto IL_1D1;
			case SaveFormat.Odt:
				response.ContentType = (base.p000619.f000a02 ? "application/vnd.oasis.opendocument.text-template" : "application/vnd.oasis.opendocument.text");
				goto IL_1D1;
			case SaveFormat.Mhtml:
				response.ContentType = "multipart/related";
				goto IL_1D1;
			case SaveFormat.Epub:
				response.ContentType = "application/epub+zip";
				goto IL_1D1;
			case SaveFormat.Pdf:
				response.ContentType = "application/pdf";
				goto IL_1D1;
			}
			throw new ArgumentException(string.Intern("Invalid file format requested."));
			IL_1D1:
			MemoryStream memoryStream = new MemoryStream();
			this.Save(memoryStream, fileFormat);
			response.OutputStream.Write(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000558C File Offset: 0x0000378C
		private static string m001403(string p0)
		{
			if (c0001c3.m000660(p0))
			{
				return p0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in p0)
			{
				if (c > '\u007f')
				{
					byte[] bytes = Encoding.UTF8.GetBytes(c.ToString());
					foreach (byte b in bytes)
					{
						stringBuilder.AppendFormat("%{0:x2}", b);
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00005620 File Offset: 0x00003820
		public void EnsureMinimum()
		{
			base.Styles.m000c73();
			Section section = this.FirstSection;
			if (section == null)
			{
				section = (Section)base.AppendChild(new Section(this));
			}
			section.EnsureMinimum();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000565C File Offset: 0x0000385C
		public void AcceptAllRevisions()
		{
			c0002fd c0002fd = new c0002fd();
			c0002fd.m001311(this);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00005678 File Offset: 0x00003878
		public void Protect(ProtectionType type)
		{
			base.p000619.f0009be.m0006b0(type);
			this.m001404();
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00005694 File Offset: 0x00003894
		public void Protect(ProtectionType type, string password)
		{
			base.p000619.f0009be.m0006af(type, password);
			this.m001404();
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000056B0 File Offset: 0x000038B0
		public void Unprotect()
		{
			base.p000619.f0009be.m0006b1();
			this.m001404();
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000056C8 File Offset: 0x000038C8
		private void m001404()
		{
			this.TrackRevisions = (this.ProtectionType == ProtectionType.AllowOnlyRevisions);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000056DC File Offset: 0x000038DC
		public void UpdateWordCount()
		{
			c0002fe visitor = new c0002fe();
			this.Accept(visitor);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000056F8 File Offset: 0x000038F8
		public void UpdateTableLayout()
		{
			NodeCollection nodeCollection = new NodeCollection(this, NodeType.Table, true, false);
			foreach (object obj in nodeCollection)
			{
				Table table = (Table)obj;
				if (!table.p000572)
				{
					table.m0013a0();
				}
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00005760 File Offset: 0x00003960
		public void RemoveMacros()
		{
			this.f001faf = null;
			this.f001fad = null;
			this.f001fb0 = null;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00005778 File Offset: 0x00003978
		public void UpdateFields()
		{
			base.Range.UpdateFields();
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00005788 File Offset: 0x00003988
		public int JoinRunsWithSameFormatting()
		{
			NodeCollection childNodes = base.GetChildNodes(NodeType.Paragraph, true, false);
			StringBuilder p = new StringBuilder(1024);
			int num = 0;
			foreach (object obj in childNodes)
			{
				Paragraph paragraph = (Paragraph)obj;
				num += paragraph.m001397(p);
			}
			return num;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000057FC File Offset: 0x000039FC
		public void ExpandTableStylesToDirectFormatting()
		{
			c0002e7 c0002e = new c0002e7();
			foreach (object obj in base.GetChildNodes(NodeType.Table, true, false))
			{
				Table p = (Table)obj;
				c0002e.m000814(p);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00005860 File Offset: 0x00003A60
		internal string m001405(string p0)
		{
			string path = (this.f00124f != null) ? this.f00124f : "";
			return Path.GetFullPath(Path.Combine(path, p0));
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00005890 File Offset: 0x00003A90
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			return newChild.NodeType == NodeType.Section;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000589C File Offset: 0x00003A9C
		private void m0006be(Stream p0, LoadFormat p1, string p2)
		{
			if (p1 != LoadFormat.Auto)
			{
				long position = p0.Position;
				try
				{
					this.m00024c(p0, p1, p2);
					return;
				}
				catch (Exception)
				{
					p1 = LoadFormat.Auto;
					p0.Position = position;
				}
			}
			this.m00024c(p0, p1, p2);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000058E4 File Offset: 0x00003AE4
		private void m00024c(Stream p0, LoadFormat p1, string p2)
		{
			try
			{
				if (p0.Position == p0.Length)
				{
					p0.Position = 0L;
				}
				c00015f c00015f = null;
				if (p1 == LoadFormat.Auto)
				{
					c00015f = new c00015f();
					p1 = c00015f.m000480(p0);
				}
				this.f001fb2 = p1;
				LoadFormat loadFormat = p1;
				switch (loadFormat)
				{
				case LoadFormat.Doc:
					break;
				case LoadFormat.Html:
				{
					c00033c c00033c = new c00033c();
					Encoding p3 = (c00015f != null) ? c00015f.p0000dd : null;
					c00033c.m00001a(p0, p3, this);
					goto IL_198;
				}
				case LoadFormat.Rtf:
				{
					c000396 c = new c000396(p0, this);
					c.m00001a();
					goto IL_198;
				}
				case LoadFormat.WordML:
				{
					c0000ef c0000ef = new c0000ef(p0, this);
					c0000ef.m00001a();
					goto IL_198;
				}
				case LoadFormat.Docx:
				{
					c0000e9 c0000e = new c0000e9(p0, this);
					c0000e.m00001a();
					goto IL_198;
				}
				case LoadFormat.Odt:
				{
					c0000d6 c0000d = new c0000d6(p0, this);
					c0000d.m00001a();
					goto IL_198;
				}
				case LoadFormat.Mhtml:
				{
					c0003e5 c0003e = new c0003e5();
					c0003e.m00001a(p0, null, this);
					goto IL_198;
				}
				default:
					switch (loadFormat)
					{
					case LoadFormat.DocPreWord97:
					case LoadFormat.DocEncrypted:
						break;
					case LoadFormat.OoxmlEncrypted:
					{
						c0001f5 fs = (c00015f != null) ? c00015f.p0000de : new c0001f5(p0);
						c000047 c2 = new c000047(fs);
						if (c2.m00007f())
						{
							MemoryStream p4 = c2.m000080(p2);
							this.m00024c(p4, LoadFormat.Auto, "");
							this.f001fb2 = p1;
							return;
						}
						throw new UnsupportedFileFormatException(string.Intern("Unknown file format."));
					}
					default:
						throw new UnsupportedFileFormatException(string.Intern("Unknown file format."));
					}
					break;
				}
				c0001f5 fs2 = (c00015f != null) ? c00015f.p0000de : new c0001f5(p0);
				c0000b6 c0000b = new c0000b6(fs2, p2, this);
				c0000b.m00001a();
				IL_198:
				c00002a c00002a = new c00002a();
				c00002a.m00124e(this);
			}
			catch (Exception p5)
			{
				throw Aspose.Words.Document.m001406(p5);
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00005AC0 File Offset: 0x00003CC0
		private static Exception m001406(Exception p0)
		{
			if (p0 is InvalidOperationException)
			{
				return new FileCorruptedException(p0);
			}
			if (p0 is EndOfStreamException)
			{
				return new FileCorruptedException(p0);
			}
			if (p0 is IndexOutOfRangeException)
			{
				return new FileCorruptedException(p0);
			}
			if (p0 is ArgumentException)
			{
				return new FileCorruptedException(p0);
			}
			if (p0 is NullReferenceException)
			{
				return new FileCorruptedException(p0);
			}
			if (p0 is FormatException)
			{
				return new FileCorruptedException(p0);
			}
			if (p0 is c00050e)
			{
				return new FileCorruptedException(p0);
			}
			return p0;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00005B38 File Offset: 0x00003D38
		internal void m001407()
		{
			using (Stream stream = c0001c3.m000648(Assembly.GetExecutingAssembly(), "Aspose.Words.Resources.Blank.doc"))
			{
				this.f001fb2 = LoadFormat.Doc;
				c0000b6 c0000b = new c0000b6(new c0001f5(stream), "", this);
				c0000b.m00001a();
			}
			this.BuiltInDocumentProperties.Author = "";
			this.BuiltInDocumentProperties.Company = "";
			this.BuiltInDocumentProperties.CreatedTime = DateTime.MinValue;
			this.BuiltInDocumentProperties.LastSavedBy = "";
			this.BuiltInDocumentProperties.LastSavedTime = DateTime.MinValue;
			this.BuiltInDocumentProperties.NameOfApplication = "Aspose.Words for .NET 6.5.0.0";
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00005BF0 File Offset: 0x00003DF0
		private void m001408(Stream p0, string p1, SaveFormat p2)
		{
			switch (p2)
			{
			case SaveFormat.Pdf:
				this.SaveToPdf(0, this.PageCount, p0, null);
				return;
			case SaveFormat.Xps:
				this.SaveToXps(0, this.PageCount, p0, null);
				return;
			default:
			{
				c0002e5 c0002e = new c0002e5();
				c000216 c = new c000216(this, p0, p1, p2);
				c0002e.m00124e(this, c);
				i000218 i = Aspose.Words.Document.m00140a(p2);
				i.m0006fa(c);
				return;
			}
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00005C58 File Offset: 0x00003E58
		internal static string m001409(Node p0, SaveFormat p1)
		{
			i0001a0 i0001a = Aspose.Words.Document.m00140a(p1) as i0001a0;
			if (i0001a == null)
			{
				throw new InvalidOperationException(string.Intern("Exporting fragments of a document in this format is not supported."));
			}
			return i0001a.m0005ab(p0);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00005C90 File Offset: 0x00003E90
		private static i000218 m00140a(SaveFormat p0)
		{
			switch (p0)
			{
			case SaveFormat.Doc:
				return new c000096();
			case SaveFormat.Text:
				return new c000537();
			case SaveFormat.AsposePdf:
				return new c000564();
			case SaveFormat.Html:
				return new c0003c0();
			case SaveFormat.WordML:
				return new c000528();
			case SaveFormat.Rtf:
				return new c0004f1();
			case SaveFormat.Docx:
			case SaveFormat.Docm:
				return new c00006d();
			case SaveFormat.Odt:
				return new c000539();
			case SaveFormat.Mhtml:
				return new c000534();
			case SaveFormat.Epub:
				return new c00055e();
			case SaveFormat.Xaml:
				return new c000563();
			}
			throw new ArgumentException(string.Intern("Invalid file format requested."));
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00005D4C File Offset: 0x00003F4C
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x00005D54 File Offset: 0x00003F54
		internal byte[] p0006c3
		{
			get
			{
				return this.f001fb0;
			}
			set
			{
				this.f001fb0 = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00005D60 File Offset: 0x00003F60
		internal c0001de p0006c4
		{
			get
			{
				if (this.f001fb4 == null)
				{
					this.UpdatePageLayout();
				}
				return this.f001fb4;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00005D78 File Offset: 0x00003F78
		// (set) Token: 0x060001EB RID: 491 RVA: 0x00005D80 File Offset: 0x00003F80
		internal c0000ba p00043a
		{
			get
			{
				return this.f001a99;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.f001a99 = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00005D98 File Offset: 0x00003F98
		public int PageCount
		{
			get
			{
				return this.p0006c4.p000006;
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00005DA8 File Offset: 0x00003FA8
		public void UpdatePageLayout()
		{
			this.f001fb4 = c0001de.m0012de(this, this.f001a99);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00005DBC File Offset: 0x00003FBC
		public void SaveToPdf(string fileName)
		{
			c0001c3.m000651(fileName, "fileName");
			this.SaveToPdf(0, this.PageCount, fileName, null);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00005DD8 File Offset: 0x00003FD8
		public void SaveToPdf(int pageIndex, int pageCount, string fileName, PdfOptions options)
		{
			c0001c3.m000651(fileName, "fileName");
			using (Stream stream = File.Create(fileName))
			{
				this.SaveToPdf(pageIndex, pageCount, stream, options);
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00005E20 File Offset: 0x00004020
		public void SaveToPdf(int pageIndex, int pageCount, Stream stream, PdfOptions options)
		{
			this.m001105(pageIndex, pageCount);
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			c00061b options2 = (options != null) ? options.m000c4c() : new c00061b();
			c00061f c00061f = new c00061f(stream, options2);
			c000620 p0004db = c00061f.p0004db;
			c000650 p = p0004db.p000264;
			p.p000230 = this.f001fa8.Title;
			p.p0000a8 = this.f001fa8.Author;
			p.p00051a = this.f001fa8.Subject;
			p.p00051b = this.f001fa8.Keywords;
			p.p00051e = this.f001fa8.CreatedTime;
			p.p00051f = this.f001fa8.LastSavedTime;
			p.p00051c = this.f001fa8.NameOfApplication;
			p.p00051d = "Aspose.Words for .NET 6.5.0.0";
			int num = pageIndex + pageCount;
			while (pageIndex < num)
			{
				c00061f.m000931(this.m00140b(pageIndex++));
			}
			c00061f.m000707();
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00005F14 File Offset: 0x00004114
		public void SaveToXps(string fileName)
		{
			c0001c3.m000651(fileName, "fileName");
			this.SaveToXps(0, this.PageCount, fileName, null);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00005F30 File Offset: 0x00004130
		public void SaveToXps(int pageIndex, int pageCount, string fileName, XpsOptions options)
		{
			c0001c3.m000651(fileName, "fileName");
			using (Stream stream = File.Create(fileName))
			{
				this.SaveToXps(pageIndex, pageCount, stream, options);
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00005F78 File Offset: 0x00004178
		public void SaveToXps(int pageIndex, int pageCount, Stream stream, XpsOptions options)
		{
			this.m001105(pageIndex, pageCount);
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			c000680 c = new c000680();
			c000684 p = c.p000264;
			p.p000230 = this.f001fa8.Title;
			p.p00051a = this.f001fa8.Subject;
			p.p00051c = this.f001fa8.Author;
			p.p00051b = this.f001fa8.Keywords;
			p.p00054c = this.f001fa8.Comments;
			p.p00054d = this.f001fa8.LastSavedBy;
			p.p00054e = this.f001fa8.RevisionNumber.ToString();
			p.p00023d = this.f001fa8.Category;
			p.p00054f = this.f001fa8.LastPrinted;
			p.p000550 = this.f001fa8.CreatedTime;
			p.p000551 = this.f001fa8.LastSavedTime;
			p.p00054b = "Aspose.Words for .NET 6.5.0.0";
			int num = pageIndex + pageCount;
			while (pageIndex < num)
			{
				c.m000931(this.m00140b(pageIndex++));
			}
			c.m000707();
			c.p00008a.m00024e(stream);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000060A4 File Offset: 0x000042A4
		public void SaveToImage(int pageIndex, int pageCount, string fileName, ImageOptions options)
		{
			c0001c3.m000651(fileName, "fileName");
			using (Stream stream = File.Create(fileName))
			{
				ImageFormat imageFormat = c0001c1.m000609(Path.GetExtension(fileName).TrimStart(new char[]
				{
					'.'
				}));
				this.SaveToImage(pageIndex, pageCount, stream, imageFormat, options);
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000610C File Offset: 0x0000430C
		public void SaveToImage(int pageIndex, int pageCount, Stream stream, ImageFormat imageFormat, ImageOptions options)
		{
			this.m001105(pageIndex, pageCount);
			c000613 c = new c000613(this.p0006c4, this.f001a99);
			c.m0010ff(pageIndex, pageCount, stream, imageFormat, options);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00006140 File Offset: 0x00004340
		public SizeF RenderToScale(int pageIndex, Graphics graphics, float x, float y, float scale)
		{
			this.m001105(pageIndex, 1);
			c000692 c = new c000692();
			return c.m00122e(this.m00140b(pageIndex), graphics, x, y, scale);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00006170 File Offset: 0x00004370
		public float RenderToSize(int pageIndex, Graphics graphics, float x, float y, float width, float height)
		{
			this.m001105(pageIndex, 1);
			c000692 c = new c000692();
			return c.m00122f(this.m00140b(pageIndex), graphics, x, y, width, height);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x000061A0 File Offset: 0x000043A0
		private c0005ee m00140b(int p0)
		{
			c000612 c = new c000612();
			return c.m000931(this.p0006c4.get_p000013(p0), this.f001a99);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000061CC File Offset: 0x000043CC
		public PageInfo GetPageInfo(int pageIndex)
		{
			this.m001105(pageIndex, 1);
			c0002d1 page = this.p0006c4.get_p000013(pageIndex);
			return new PageInfo(page);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000061F4 File Offset: 0x000043F4
		private void m001105(int p0, int p1)
		{
			if (p0 < 0 || p0 > this.PageCount - 1)
			{
				throw new ArgumentOutOfRangeException("pageIndex");
			}
			if (p1 < 1 || p0 + p1 > this.PageCount)
			{
				throw new ArgumentOutOfRangeException("pageCount");
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000622C File Offset: 0x0000442C
		public void Print()
		{
			this.Print(new PrinterSettings());
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000623C File Offset: 0x0000443C
		public void Print(string printerName)
		{
			c0001c3.m000651(printerName, "printerName");
			this.Print(new PrinterSettings
			{
				PrinterName = printerName
			});
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00006268 File Offset: 0x00004468
		public void Print(PrinterSettings printerSettings)
		{
			if (printerSettings == null)
			{
				throw new ArgumentNullException("printerSettings");
			}
			new AsposeWordsPrintDocument(this)
			{
				PrinterSettings = printerSettings,
				PrintController = new StandardPrintController()
			}.Print();
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001FE RID: 510 RVA: 0x000062A4 File Offset: 0x000044A4
		public FootnoteOptions FootnoteOptions
		{
			get
			{
				if (this.f0015f9 == null)
				{
					this.f0015f9 = new FootnoteOptions(this, FootnoteType.Footnote);
				}
				return this.f0015f9;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001FF RID: 511 RVA: 0x000062C4 File Offset: 0x000044C4
		public FootnoteOptions EndnoteOptions
		{
			get
			{
				if (this.f0015fa == null)
				{
					this.f0015fa = new FootnoteOptions(this, FootnoteType.Endnote);
				}
				return this.f0015fa;
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x000062E4 File Offset: 0x000044E4
		object i000187.m000537(int p0)
		{
			return base.p000619.f0009f1.m000537(p0);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x000062F8 File Offset: 0x000044F8
		object i000187.m000538(int p0)
		{
			return c0001e0.m0012dd(p0);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00006300 File Offset: 0x00004500
		void i000187.m000539(int p0, object p1)
		{
			base.p000619.f0009f1.m000539(p0, p1);
			foreach (object obj in this.Sections)
			{
				Section section = (Section)obj;
				section.m000539(p0, p1);
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000636C File Offset: 0x0000456C
		void i000187.m00053a()
		{
			base.p000619.f0009f1.m00053a();
			foreach (object obj in this.Sections)
			{
				Section section = (Section)obj;
				section.m00053a();
			}
		}

		// Token: 0x04000101 RID: 257
		internal const int f001fa7 = 8;

		// Token: 0x04000102 RID: 258
		private BuiltInDocumentProperties f001fa8;

		// Token: 0x04000103 RID: 259
		private CustomDocumentProperties f001fa9;

		// Token: 0x04000104 RID: 260
		private GlossaryDocument f001faa;

		// Token: 0x04000105 RID: 261
		private c0001f3 f001fab;

		// Token: 0x04000106 RID: 262
		private byte[] f001fac;

		// Token: 0x04000107 RID: 263
		private byte[] f001fad;

		// Token: 0x04000108 RID: 264
		private MemoryStream f001fae;

		// Token: 0x04000109 RID: 265
		private c0001b9 f001faf;

		// Token: 0x0400010A RID: 266
		private byte[] f001fb0;

		// Token: 0x0400010B RID: 267
		private bool f001fb1;

		// Token: 0x0400010C RID: 268
		private readonly string f001d80;

		// Token: 0x0400010D RID: 269
		private LoadFormat f001fb2;

		// Token: 0x0400010E RID: 270
		private string f00124f;

		// Token: 0x0400010F RID: 271
		private SaveOptions f001944;

		// Token: 0x04000110 RID: 272
		private c0000ba f001a99;

		// Token: 0x04000111 RID: 273
		private SectionCollection f001fa5;

		// Token: 0x04000112 RID: 274
		private MailMerge f001fb3;

		// Token: 0x04000113 RID: 275
		private c0001de f001fb4;

		// Token: 0x04000114 RID: 276
		private FootnoteOptions f0015f9;

		// Token: 0x04000115 RID: 277
		private FootnoteOptions f0015fa;
	}
}
