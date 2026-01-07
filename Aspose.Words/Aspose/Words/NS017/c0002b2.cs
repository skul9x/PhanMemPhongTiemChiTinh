using System;
using Aspose.Words.BuildingBlocks;
using Aspose.Words.NS012;
using Aspose.Words.NS030;
using Aspose.Words.NS040;

namespace Aspose.Words.NS017
{
	// Token: 0x0200026C RID: 620
	internal class c0002b2 : c000063
	{
		// Token: 0x060014F2 RID: 5362 RVA: 0x00059ECC File Offset: 0x000580CC
		internal c0002b2(c0001c8 package, c000216 saveInfo, i0001a7 imageWriter) : base(package, saveInfo, saveInfo.f000ade.GlossaryDocument, imageWriter)
		{
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x00059EE4 File Offset: 0x000580E4
		protected override c0001f2 DoCreateDocumentPart()
		{
			c0001f2 p = base.p00008a.m00068c(null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument");
			return base.p00008a.m00068d(p, "glossary/document.xml", "application/vnd.openxmlformats-officedocument.wordprocessingml.document.glossary+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/glossaryDocument");
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x00059F20 File Offset: 0x00058120
		protected override void DoWrite()
		{
			c00005f p = base.p000568;
			p.m001281("w:glossaryDocument");
			p.m000708("w:docParts");
			base.p00001f.Accept(this);
			p.m000709();
			p.m000707();
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x00059F64 File Offset: 0x00058164
		public override VisitorAction VisitBuildingBlockStart(BuildingBlock block)
		{
			base.p000568.m000708("w:docPart");
			this.m001300(block);
			base.p000568.m000708("w:docPartBody");
			base.m001284(block);
			base.p000568.m000709();
			base.p000568.m000709();
			return VisitorAction.SkipThisNode;
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x00059FB8 File Offset: 0x000581B8
		private void m001300(BuildingBlock p0)
		{
			c00005f p = base.p000568;
			p.m000708("w:docPartPr");
			p.m000708("w:name");
			p.m000a3b("w:decorated", p0.p0006bd);
			p.m000a3a("w:val", p0.Name);
			p.m000709();
			p.m000a33("w:style", p0.p0000ce);
			p.m000708("w:category");
			p.m000a33("w:name", p0.Category);
			p.m000a33("w:gallery", c0000f3.m0002f9(p0.Gallery));
			p.m000709();
			if (p0.Type != BuildingBlockType.None)
			{
				p.m000708("w:types");
				if (p0.Type == BuildingBlockType.All)
				{
					p.m000a3a("all", true);
				}
				else
				{
					p.m000a33("w:type", c0000f3.m0002fb(p0.Type));
				}
				p.m000709();
			}
			p.m000708("w:behaviors");
			p.m000a33("w:behavior", c0000f3.m0002f7(p0.Behavior));
			p.m000709();
			p.m000a33("w:description", p0.Description);
			if (!p0.Guid.Equals(Guid.Empty))
			{
				p.m000a33("w:guid", p0.Guid.ToString("B").ToUpper());
			}
			p.m000709();
		}
	}
}
