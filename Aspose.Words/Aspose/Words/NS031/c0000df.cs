using System;
using Aspose.Words.BuildingBlocks;
using Aspose.Words.NS023;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS040;

namespace Aspose.Words.NS031
{
	// Token: 0x0200031B RID: 795
	internal class c0000df : c00010b
	{
		// Token: 0x06001C11 RID: 7185 RVA: 0x0008F968 File Offset: 0x0008DB68
		internal c0000df(c0001c8 package, c0001f2 documentPart, GlossaryDocument doc) : base(package, documentPart, doc)
		{
			this.f001fc8 = doc;
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x0008F97C File Offset: 0x0008DB7C
		protected override void DoRead()
		{
			while (this.p0000a5.m000238("glossaryDocument"))
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null)
				{
					if (p0001e == "background")
					{
						c00019e.m00056a(this);
						continue;
					}
					if (p0001e == "docParts")
					{
						this.m00141d();
						continue;
					}
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x0008F9E4 File Offset: 0x0008DBE4
		private void m00141d()
		{
			while (this.p0000a5.m000238("docParts"))
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null && p0001e == "docPart")
				{
					this.m00141e();
				}
				else
				{
					this.p0000a5.m00087d();
				}
			}
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x0008FA34 File Offset: 0x0008DC34
		private void m00141e()
		{
			this.f001fc9 = new BuildingBlock(this.f001fc8);
			base.m000abb(this.f001fc9);
			while (this.p0000a5.m000238("docPart"))
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null)
				{
					if (p0001e == "docPartPr")
					{
						this.m00141f();
						continue;
					}
					if (p0001e == "docPartBody")
					{
						base.m00007a(this.f001fc8);
						continue;
					}
				}
				this.p0000a5.m00087d();
			}
			base.m000abd(NodeType.BuildingBlock);
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x0008FAC8 File Offset: 0x0008DCC8
		private void m00141f()
		{
			while (this.p0000a5.m000238("docPartPr"))
			{
				string p0001e;
				switch (p0001e = this.p0000a5.p0001e3)
				{
				case "behaviors":
					this.m001420();
					continue;
				case "category":
					this.m001421();
					continue;
				case "description":
					this.f001fc9.Description = this.p0000a5.m000c92();
					continue;
				case "guid":
					this.f001fc9.Guid = new Guid(this.p0000a5.m000c92());
					continue;
				case "name":
					this.m001422();
					continue;
				case "style":
					this.f001fc9.p0000ce = this.p0000a5.m000c92();
					continue;
				case "types":
					this.m001423();
					continue;
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x0008FC24 File Offset: 0x0008DE24
		private void m001420()
		{
			while (this.p0000a5.m000238("behaviors"))
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null && p0001e == "behavior")
				{
					this.f001fc9.Behavior = c0000f3.m0002f8(this.p0000a5.m000c92());
				}
				else
				{
					this.p0000a5.m00087d();
				}
			}
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x0008FC8C File Offset: 0x0008DE8C
		private void m001421()
		{
			while (this.p0000a5.m000238("category"))
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null)
				{
					if (p0001e == "gallery")
					{
						this.f001fc9.Gallery = c0000f3.m0002fa(this.p0000a5.m000c92());
						continue;
					}
					if (p0001e == "name")
					{
						this.f001fc9.m001402(this.p0000a5.m000c92());
						continue;
					}
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x0008FD1C File Offset: 0x0008DF1C
		private void m001422()
		{
			while (this.p0000a5.m000881())
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null)
				{
					if (!(p0001e == "decorated"))
					{
						if (p0001e == "val")
						{
							this.f001fc9.m001401(this.p0000a5.p000158);
						}
					}
					else
					{
						this.f001fc9.p0006bd = c0001b6.m0005f1(this.p0000a5.p000158);
					}
				}
			}
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x0008FD98 File Offset: 0x0008DF98
		private void m001423()
		{
			bool flag = false;
			while (this.p0000a5.m000881())
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null && p0001e == "all")
				{
					flag = c0001b6.m0005f1(this.p0000a5.p000158);
				}
			}
			while (this.p0000a5.m000238("types"))
			{
				string p0001e2;
				if ((p0001e2 = this.p0000a5.p0001e3) != null && p0001e2 == "type")
				{
					this.f001fc9.Type = c0000f3.m0002fc(this.p0000a5.m000c92());
				}
				else
				{
					this.p0000a5.m00087d();
				}
			}
			if (flag)
			{
				this.f001fc9.Type = BuildingBlockType.All;
			}
		}

		// Token: 0x04001907 RID: 6407
		private readonly GlossaryDocument f001fc8;

		// Token: 0x04001908 RID: 6408
		private BuildingBlock f001fc9;
	}
}
