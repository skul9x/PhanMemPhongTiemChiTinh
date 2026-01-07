using System;
using System.IO;
using System.IO.Packaging;

// Token: 0x020000A9 RID: 169
internal class ee : b0
{
	// Token: 0x060005B6 RID: 1462 RVA: 0x0002867C File Offset: 0x0002767C
	public ee(Stream A_0, FileAccess A_1)
	{
		if (A_1 == FileAccess.Read)
		{
			this.a = Package.Open(A_0, FileMode.Open, FileAccess.Read);
			this.a();
			return;
		}
		if (A_1 == FileAccess.Write)
		{
			this.a = Package.Open(A_0, FileMode.Create);
			Uri partUri = new Uri("/EraseMe.xml", UriKind.Relative);
			this.a.CreatePart(partUri, "application/xml");
			this.a.DeletePart(partUri);
			return;
		}
		throw new NotImplementedException();
	}

	// Token: 0x060005B7 RID: 1463 RVA: 0x000286EC File Offset: 0x000276EC
	private new void a()
	{
		foreach (PackagePart packagePart in this.a.GetParts())
		{
			this.a[packagePart.Uri.OriginalString] = packagePart.ContentType;
		}
	}

	// Token: 0x060005B8 RID: 1464 RVA: 0x00028754 File Offset: 0x00027754
	public override Stream a(string A_0)
	{
		Uri partUri = new Uri(A_0, UriKind.Relative);
		PackagePart part = this.a.GetPart(partUri);
		return part.GetStream();
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x0002877C File Offset: 0x0002777C
	protected override Stream a(string A_0, string A_1)
	{
		Uri partUri = new Uri(A_0, UriKind.Relative);
		PackagePart packagePart = this.a.CreatePart(partUri, A_1, CompressionOption.Normal);
		this.a[A_0] = A_1;
		return packagePart.GetStream();
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x000287B3 File Offset: 0x000277B3
	protected override void b()
	{
		this.a.Close();
	}

	// Token: 0x040003EF RID: 1007
	private new Package a;
}
