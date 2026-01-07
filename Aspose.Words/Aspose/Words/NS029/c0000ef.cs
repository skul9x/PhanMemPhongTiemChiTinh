using System;
using System.Collections;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS023;
using Aspose.Words.NS041;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x02000307 RID: 775
	internal class c0000ef : c0004c1
	{
		// Token: 0x06001B5F RID: 7007 RVA: 0x000871C0 File Offset: 0x000853C0
		internal c0000ef(Stream stream, Document doc) : base(doc)
		{
			this.f00093a = new c0000ff(stream);
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x00087218 File Offset: 0x00085418
		internal void m00001a()
		{
			while (this.f00093a.m000238("wordDocument"))
			{
				string p0001e;
				switch (p0001e = this.f00093a.p0001e3)
				{
				case "SmartTagType":
					this.m0013fb();
					continue;
				case "DocumentProperties":
					c000100.m000344(this);
					continue;
				case "CustomDocumentProperties":
					c000100.m000345(this);
					continue;
				case "fonts":
					c000102.m00001a(this);
					continue;
				case "lists":
					c000101.m00001a(this);
					continue;
				case "styles":
					c0000e1.m00001a(this);
					c000101.m00034d(this);
					continue;
				case "docOleData":
					this.m0013fc();
					continue;
				case "docSuppData":
					this.m0013fe();
					continue;
				case "shapeDefaults":
					this.f00093a.m00087d();
					continue;
				case "bgPict":
					c00019e.m00056b(this);
					continue;
				case "docPr":
					c0000e2.m00001a(this);
					continue;
				case "body":
					c0000e5.m00001a(this);
					continue;
				}
				this.f00093a.m00087d();
			}
			base.m0013a3();
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x000873D0 File Offset: 0x000855D0
		private void m0013fb()
		{
			string str = "";
			string str2 = "";
			while (this.f00093a.m000881())
			{
				string p0001e;
				if ((p0001e = this.f00093a.p0001e3) != null)
				{
					if (!(p0001e == "namespaceuri"))
					{
						if (p0001e == "name")
						{
							str2 = this.f00093a.p000158;
						}
					}
					else
					{
						str = this.f00093a.p000158;
					}
				}
			}
			string text = str + str2;
			this.f001f9c[text] = text;
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x00087454 File Offset: 0x00085654
		private void m0013fc()
		{
			this.m0013ff();
			byte[] buffer = this.m0004a5("oledata.mso");
			MemoryStream stream = new MemoryStream(buffer);
			c0001f5 c0001f = new c0001f5(stream);
			foreach (object obj in c0001f.p00016e)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				c0001b9 value = c0000ef.m0013fd((MemoryStream)dictionaryEntry.Value);
				this.f001f99[dictionaryEntry.Key] = value;
			}
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x000874F4 File Offset: 0x000856F4
		private static c0001b9 m0013fd(Stream p0)
		{
			p0.Position = 4L;
			byte[] buffer = c0002c0.m0008c6(p0, 0);
			c0001f5 c0001f = new c0001f5(new MemoryStream(buffer));
			return c0001f.p00016e;
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x00087524 File Offset: 0x00085724
		private void m0013fe()
		{
			Document document = (Document)base.p00001f;
			this.m0013ff();
			byte[] buffer = this.m0004a5("editdata.mso");
			MemoryStream input = new MemoryStream(buffer);
			BinaryReader binaryReader = new BinaryReader(input);
			binaryReader.ReadBytes(22);
			uint num = binaryReader.ReadUInt32();
			if (num == 4026990592U)
			{
				int num2 = binaryReader.ReadInt32();
				binaryReader.ReadBytes(8);
				int num3 = binaryReader.ReadInt32();
				binaryReader.ReadUInt32();
				if (num3 > 0)
				{
					document.p0006c3 = binaryReader.ReadBytes(num3);
				}
				int p = binaryReader.ReadInt32();
				int num4 = num2 - num3 - 20;
				if (num4 > 0)
				{
					byte[] p2 = binaryReader.ReadBytes(num4);
					byte[] buffer2 = c0002c0.m0008c6(p2, p);
					MemoryStream stream = new MemoryStream(buffer2);
					c0001f5 c0001f = new c0001f5(stream);
					document.p0006c1 = c0001f.p00016e;
				}
				num = binaryReader.ReadUInt32();
			}
			if (num == 4027383808U)
			{
				binaryReader.ReadBytes(8);
				int count = binaryReader.ReadInt32();
				binaryReader.ReadBytes(8);
				document.p0006c0 = binaryReader.ReadBytes(count);
			}
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x00087630 File Offset: 0x00085830
		private void m0013ff()
		{
			this.f00093a.m000880();
			string p0001e = this.f00093a.p0001e3;
			while (this.f00093a.m000238(p0001e))
			{
				string p0001e2;
				if ((p0001e2 = this.f00093a.p0001e3) != null && p0001e2 == "binData")
				{
					this.m0004ab();
				}
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001B66 RID: 7014 RVA: 0x00087688 File Offset: 0x00085888
		public override c0004c6 p0000a5
		{
			get
			{
				return this.f00093a;
			}
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x00087690 File Offset: 0x00085890
		public override c0001b9 m0004a4(string p0)
		{
			return (c0001b9)this.f001f99[p0];
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x000876A4 File Offset: 0x000858A4
		public override byte[] m0004a5(string p0)
		{
			return (byte[])this.f001de5[p0];
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x000876B8 File Offset: 0x000858B8
		public override string m0004a6(string p0)
		{
			return p0;
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x000876BC File Offset: 0x000858BC
		public override bool m0004a7(string p0)
		{
			return !p0.StartsWith("wordml://");
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x000876CC File Offset: 0x000858CC
		public override void m0004ab()
		{
			string text = this.f00093a.m00087e("name", "");
			if (!c0001c3.m00064e(text))
			{
				return;
			}
			string s = this.f00093a.m000545();
			byte[] p = Convert.FromBase64String(s);
			string a;
			if ((a = Path.GetExtension(text).ToLower()) != null)
			{
				if (!(a == ".emz") && !(a == ".wmz"))
				{
					if (a == ".pcz")
					{
						p = c0002a1.m000898(p);
					}
				}
				else
				{
					p = c0002a1.m00089a(p);
				}
			}
			this.f001de5[text] = base.m0013a4(p);
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x00087768 File Offset: 0x00085968
		public override void m0004ac(ShapeBase p0)
		{
			c0000d1.m00001a(this, p0);
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x00087774 File Offset: 0x00085974
		internal override bool m0013a8(string p0, string p1)
		{
			return this.f001f9c.Contains(p0 + p1);
		}

		// Token: 0x06001B6E RID: 7022 RVA: 0x00087788 File Offset: 0x00085988
		internal override Footnote m000364(FootnoteType p0, int p1)
		{
			throw new InvalidOperationException("Not supposed to call this.");
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x00087794 File Offset: 0x00085994
		internal override void m0013a9(int p0, Comment p1)
		{
			throw new InvalidOperationException("Not supposed to call this.");
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x000877A0 File Offset: 0x000859A0
		internal override Comment m0013aa(int p0)
		{
			throw new InvalidOperationException("Not supposed to call this.");
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x000877AC File Offset: 0x000859AC
		internal override void m0013ab(string p0)
		{
			throw new InvalidOperationException("Not supposed to call this.");
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x000877B8 File Offset: 0x000859B8
		internal override void m0013ac()
		{
			throw new InvalidOperationException("Not supposed to call this.");
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06001B73 RID: 7027 RVA: 0x000877C4 File Offset: 0x000859C4
		internal ArrayList p0006b8
		{
			get
			{
				return this.f001f9a;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x000877CC File Offset: 0x000859CC
		internal ArrayList p0006b9
		{
			get
			{
				return this.f001f9b;
			}
		}

		// Token: 0x04001872 RID: 6258
		private readonly c0004c6 f00093a;

		// Token: 0x04001873 RID: 6259
		private readonly Hashtable f001de5 = new Hashtable();

		// Token: 0x04001874 RID: 6260
		private readonly Hashtable f001f99 = new Hashtable();

		// Token: 0x04001875 RID: 6261
		private readonly ArrayList f001f9a = new ArrayList();

		// Token: 0x04001876 RID: 6262
		private readonly ArrayList f001f9b = new ArrayList();

		// Token: 0x04001877 RID: 6263
		private readonly Hashtable f001f9c = new Hashtable();
	}
}
