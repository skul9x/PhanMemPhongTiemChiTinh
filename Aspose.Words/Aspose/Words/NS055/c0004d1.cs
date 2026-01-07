using System;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000458 RID: 1112
	internal class c0004d1 : Field
	{
		// Token: 0x060027D9 RID: 10201 RVA: 0x000DDC18 File Offset: 0x000DBE18
		internal override void m0001af(FieldStart p0, FieldSeparator p1, FieldEnd p2)
		{
			base.m0001af(p0, p1, p2);
			this.f001739 = c0004d5.m000171(base.GetFieldCode());
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x060027DA RID: 10202 RVA: 0x000DDC34 File Offset: 0x000DBE34
		internal string p000364
		{
			get
			{
				return this.f001739.p000364;
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x060027DB RID: 10203 RVA: 0x000DDC44 File Offset: 0x000DBE44
		internal string p000138
		{
			get
			{
				return this.f001739.p000138;
			}
		}

		// Token: 0x040020C5 RID: 8389
		private c0004d5 f001739;
	}
}
