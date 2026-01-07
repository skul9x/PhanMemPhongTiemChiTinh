using System;
using System.Collections;
using Aspose.Words.Fields;
using Aspose.Words.NS055;

namespace Aspose.Words.NS062
{
	// Token: 0x020004DC RID: 1244
	internal class c000554
	{
		// Token: 0x06002D3A RID: 11578 RVA: 0x00106274 File Offset: 0x00104474
		internal c000554(c000539 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x00106284 File Offset: 0x00104484
		internal void m0000df()
		{
			c00053c p = this.f0000c2.p000277;
			p.m000708("office:body");
			p.m000708("office:text");
			this.m000e6e();
			this.f0000c2.p0003c2 = enum00054d.f0019d5;
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x001062C8 File Offset: 0x001044C8
		internal VisitorAction m000916()
		{
			c00053c p = this.f0000c2.p000277;
			p.m000709();
			p.m000707();
			return VisitorAction.Continue;
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x001062F0 File Offset: 0x001044F0
		internal void m000e6e()
		{
			ArrayList arrayList = this.m000e6f();
			if (arrayList.Count == 0)
			{
				return;
			}
			c00053c p = this.f0000c2.p000277;
			p.m000708("office:forms");
			p.m000708("form:form");
			p.m000a3a("form:control-implementation", "ooo:com.sun.star.form.component.Form");
			for (int i = 0; i < arrayList.Count; i++)
			{
				FormField formField = (FormField)arrayList[i];
				if (formField.p0006d6 == enum0004ce.f001732)
				{
					p.m000708("form:checkbox");
					p.m000a3a("form:control-implementation", "ooo:com.sun.star.form.component.CheckBox");
					p.m000a3a("form:id", string.Format("control{0}", this.f0000c2.p0003c5++));
					if (formField.Checked)
					{
						p.m000a3a("current-state", "checked");
					}
					p.m000709();
				}
			}
			p.m000709();
			p.m000709();
			this.f0000c2.p0003c5 = 0;
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x001063F0 File Offset: 0x001045F0
		internal ArrayList m000e6f()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.f0000c2.p00001f.Range.FormFields)
			{
				FormField formField = (FormField)obj;
				if (formField.p0006d6 == enum0004ce.f001732)
				{
					arrayList.Add(formField);
				}
			}
			return arrayList;
		}

		// Token: 0x040024AE RID: 9390
		private readonly c000539 f0000c2;
	}
}
