using System;
using Aspose.Words.Fields;
using Aspose.Words.NS055;

namespace Aspose.Words.NS066
{
	// Token: 0x020004FF RID: 1279
	internal abstract class c000576
	{
		// Token: 0x06002ED1 RID: 11985 RVA: 0x0010F0DC File Offset: 0x0010D2DC
		internal void m000cab(Node p0)
		{
			c0004db c0004db = c0004dc.m000ca9(p0);
			for (int i = 0; i < c0004db.Count; i++)
			{
				c0004cc c0004cc = c0004db.get_p000013(i) as c0004cc;
				if (c0004cc != null)
				{
					if (string.Compare(c0004cc.p0001e2, "TableStart", true) == 0)
					{
						this.RegionStart(c0004cc.p00035e, c0004cc);
					}
					else if (string.Compare(c0004cc.p0001e2, "TableEnd", true) == 0)
					{
						this.RegionEnd(c0004cc.p00035e, c0004cc);
					}
					else
					{
						this.MergeField(c0004cc);
					}
				}
			}
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x0010F15C File Offset: 0x0010D35C
		protected virtual void RegionStart(string tableName, Field tableStart)
		{
			if (this.f001a2c)
			{
				throw new NotSupportedException(string.Format(string.Intern("Found mail merge region '{0}' nested in another mail merge region '{1}'. Nested mail merge regions are not yet supported."), tableName, this.f001a2d));
			}
			this.f001a2c = true;
			this.f001a2d = tableName;
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x0010F194 File Offset: 0x0010D394
		protected virtual void RegionEnd(string tableName, Field tableEnd)
		{
			if (!this.f001a2c)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Found end of mail merge region '{0}' without matching start."), tableName));
			}
			if (string.Compare(tableName, this.f001a2d, true) != 0)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Found end of mail merge region '{0}' that does not match start of mail merge region '{1}'."), tableName, this.f001a2d));
			}
			this.f001a2c = false;
		}

		// Token: 0x06002ED4 RID: 11988 RVA: 0x0010F1F8 File Offset: 0x0010D3F8
		protected virtual void MergeField(c0004cc field)
		{
		}

		// Token: 0x04002546 RID: 9542
		private bool f001a2c;

		// Token: 0x04002547 RID: 9543
		private string f001a2d;
	}
}
