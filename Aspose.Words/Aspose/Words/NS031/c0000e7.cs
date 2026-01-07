using System;
using Aspose.Words.BuildingBlocks;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS023;
using Aspose.Words.NS040;
using Aspose.Words.NS041;

namespace Aspose.Words.NS031
{
	// Token: 0x0200031D RID: 797
	internal class c0000e7 : c00010b
	{
		// Token: 0x06001C1D RID: 7197 RVA: 0x00090008 File Offset: 0x0008E208
		internal c0000e7(c0001c8 package, c0001f2 documentPart, Document doc) : base(package, documentPart, doc)
		{
			this.f001fca = doc;
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x0009001C File Offset: 0x0008E21C
		protected override void DoRead()
		{
			this.m000253();
			this.m0002a7();
			this.m001424();
			this.m001425();
			c0000d7.m00001a(this);
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x0009003C File Offset: 0x0008E23C
		private void m000253()
		{
			string p00016a;
			if ((p00016a = base.p0006ba.p00016a) != null && (p00016a == "application/vnd.openxmlformats-officedocument.wordprocessingml.template.main+xml" || p00016a == "application/vnd.ms-word.template.macroEnabledTemplate.main+xml"))
			{
				this.f001fca.p000619.f000a01 = true;
				return;
			}
			this.f001fca.p000619.f000a01 = false;
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x00090098 File Offset: 0x0008E298
		private void m0002a7()
		{
			while (this.p0000a5.m000238("document"))
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null)
				{
					if (p0001e == "background")
					{
						c00019e.m00056a(this);
						continue;
					}
					if (p0001e == "body")
					{
						base.m00007a(this.f001fca);
						continue;
					}
				}
				this.p0000a5.m00087d();
			}
			c00007f.m000146(this.f001fca);
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x00090110 File Offset: 0x0008E310
		private void m001424()
		{
			c0001f2 c0001f = base.p00008a.m00068b(base.p0006ba, "http://schemas.microsoft.com/office/2006/relationships/vbaProject");
			if (c0001f == null)
			{
				return;
			}
			c0001f5 c0001f2 = new c0001f5(c0001f.p0000a4);
			this.f001fca.p0006c1 = c0001f2.p00016e;
			c0001f2 c0001f3 = base.p00008a.m00068b(c0001f, "http://schemas.microsoft.com/office/2006/relationships/vbaProjectSignature");
			if (c0001f3 == null)
			{
				return;
			}
			int num = (int)c0001f3.p0000a4.Length;
			byte[] array = new byte[8 + num];
			c0001c3.m00063a(num, array, 0);
			c0001c3.m00063a(8, array, 4);
			c0001f3.p0000a4.Read(array, 8, num);
			this.f001fca.p0006c3 = array;
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x000901B4 File Offset: 0x0008E3B4
		private void m001425()
		{
			c0001f2 c0001f = base.p00008a.m00068b(base.p0006ba, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/glossaryDocument");
			if (c0001f == null)
			{
				return;
			}
			this.f001fca.GlossaryDocument = new GlossaryDocument();
			c0000df c0000df = new c0000df(base.p00008a, c0001f, this.f001fca.GlossaryDocument);
			c0000df.m00001a();
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x0009020C File Offset: 0x0008E40C
		internal new Document p00001f
		{
			get
			{
				return this.f001fca;
			}
		}

		// Token: 0x04001909 RID: 6409
		private readonly Document f001fca;
	}
}
