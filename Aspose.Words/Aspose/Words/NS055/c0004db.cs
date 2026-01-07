using System;
using System.Collections;
using System.Reflection;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000462 RID: 1122
	[DefaultMember("Item")]
	internal class c0004db : ArrayList
	{
		// Token: 0x0600284F RID: 10319 RVA: 0x000DEB1C File Offset: 0x000DCD1C
		internal Field m000ca7(Node p0)
		{
			for (int i = 0; i < this.Count; i++)
			{
				Field field = this.get_p000013(i);
				if (field.m000c03(p0))
				{
					return field;
				}
			}
			return null;
		}

		// Token: 0x06002850 RID: 10320 RVA: 0x000DEB50 File Offset: 0x000DCD50
		internal Field m000ca8(Node p0)
		{
			Field field = this.m000ca7(p0);
			if (field == null)
			{
				throw new InvalidOperationException(string.Intern("Cannot find a field that contains the specified node."));
			}
			return field;
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x000DEB7C File Offset: 0x000DCD7C
		internal Field p000013
		{
			get
			{
				return base[p0] as Field;
			}
		}
	}
}
