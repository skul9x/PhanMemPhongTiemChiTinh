using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using GemBox.Spreadsheet;

// Token: 0x020000AA RID: 170
internal class ce : b0
{
	// Token: 0x060005BB RID: 1467 RVA: 0x000287C0 File Offset: 0x000277C0
	public ce(Stream A_0, FileAccess A_1)
	{
		if (A_1 == FileAccess.Read)
		{
			this.a = an.d(A_0);
			this.a();
			return;
		}
		if (A_1 == FileAccess.Write)
		{
			this.b = A_0;
			this.a = new an();
			return;
		}
		throw new NotImplementedException();
	}

	// Token: 0x060005BC RID: 1468 RVA: 0x000287FC File Offset: 0x000277FC
	private new void a()
	{
		using (IEnumerator<p> enumerator = this.a.q())
		{
			while (enumerator.MoveNext())
			{
				p p = enumerator.Current;
				if (!p.s())
				{
					this.a.Add('/' + p.ae(), null);
				}
			}
		}
	}

	// Token: 0x060005BD RID: 1469 RVA: 0x00028868 File Offset: 0x00027868
	public override Stream a(string A_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		p p = this.a.b(A_0.Substring(1));
		if (p == null)
		{
			throw new SpreadsheetException("Part \"" + A_0 + "\" does not exist.");
		}
		p.g(memoryStream);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	// Token: 0x060005BE RID: 1470 RVA: 0x000288B9 File Offset: 0x000278B9
	protected override Stream a(string A_0, string A_1)
	{
		this.a[A_0] = A_1;
		return this.b(A_0);
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x000288D0 File Offset: 0x000278D0
	private MemoryStream b(string A_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		p p = this.a.a(Path.GetFileName(A_0), Path.GetDirectoryName(A_0).Substring(1), memoryStream);
		if (A_0 == "/mimetype")
		{
			p.a(true);
		}
		return memoryStream;
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x00028918 File Offset: 0x00027918
	protected override void b()
	{
		if (!this.c)
		{
			XmlTextWriter xmlTextWriter = null;
			if (this.b != null)
			{
				q q = new q();
				xmlTextWriter = base.a(q, this.b(q.b()));
				this.a.f(this.b);
			}
			this.a.z();
			if (xmlTextWriter != null)
			{
				xmlTextWriter.Close();
			}
			this.c = true;
		}
	}

	// Token: 0x040003F0 RID: 1008
	private new an a;

	// Token: 0x040003F1 RID: 1009
	private new Stream b;

	// Token: 0x040003F2 RID: 1010
	private bool c;
}
