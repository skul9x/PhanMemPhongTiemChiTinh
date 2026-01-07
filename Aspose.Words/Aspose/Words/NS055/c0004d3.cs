using System;
using System.Text;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x0200045A RID: 1114
	internal struct c0004d3
	{
		// Token: 0x06002809 RID: 10249 RVA: 0x000DE1D0 File Offset: 0x000DC3D0
		internal c0004d3(FieldStart start, FieldSeparator separator, FieldEnd end)
		{
			this.f000cde = start;
			this.f001740 = separator;
			this.f000794 = end;
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x000DE1E8 File Offset: 0x000DC3E8
		internal string m000c9f()
		{
			Node p00037a = this.p00037a;
			CompositeNode parentNode = p00037a.ParentNode;
			return CompositeNode.m001368(this.f000cde.NextSibling, this.f000cde.ParentNode, p00037a, parentNode);
		}

		// Token: 0x0600280B RID: 10251 RVA: 0x000DE220 File Offset: 0x000DC420
		internal string m000ca0()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Node nextSibling = this.f000cde.NextSibling;
			Node p00037a = this.p00037a;
			while (nextSibling != null && nextSibling != p00037a)
			{
				if (nextSibling.NodeType == NodeType.Run)
				{
					stringBuilder.Append(nextSibling.GetText());
				}
				nextSibling = nextSibling.NextSibling;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600280C RID: 10252 RVA: 0x000DE274 File Offset: 0x000DC474
		internal void m000ca1(FieldType p0)
		{
			this.f000cde.m000ca1(p0);
			this.f000794.m000ca1(p0);
			if (this.f001740 != null)
			{
				this.f001740.m000ca1(p0);
			}
		}

		// Token: 0x0600280D RID: 10253 RVA: 0x000DE2A4 File Offset: 0x000DC4A4
		internal void m000ca2()
		{
			if (this.f000cde != null)
			{
				this.f000cde.Remove();
			}
			if (this.f001740 != null)
			{
				this.f001740.Remove();
			}
			if (this.f000794 != null)
			{
				this.f000794.Remove();
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x0600280E RID: 10254 RVA: 0x000DE2E0 File Offset: 0x000DC4E0
		internal Node p00037a
		{
			get
			{
				if (this.f001740 == null)
				{
					return this.f000794;
				}
				return this.f001740;
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x000DE2F8 File Offset: 0x000DC4F8
		internal FieldType p00037b
		{
			get
			{
				return this.f000cde.FieldType;
			}
		}

		// Token: 0x040020CC RID: 8396
		internal FieldStart f000cde;

		// Token: 0x040020CD RID: 8397
		internal FieldSeparator f001740;

		// Token: 0x040020CE RID: 8398
		internal FieldEnd f000794;
	}
}
