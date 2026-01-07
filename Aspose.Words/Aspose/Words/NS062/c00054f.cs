using System;

namespace Aspose.Words.NS062
{
	// Token: 0x020004D7 RID: 1239
	internal class c00054f
	{
		// Token: 0x06002D08 RID: 11528 RVA: 0x0010427C File Offset: 0x0010247C
		internal c00054f(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f00012d = writer.m000de7("/settings.xml");
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x0010429C File Offset: 0x0010249C
		internal void m000006()
		{
			this.f00012d.m000df0();
			this.f00012d.m000708("office:settings");
			this.m000e49();
			this.m000e4a();
			this.f00012d.m000709();
			this.f00012d.m000707();
		}

		// Token: 0x06002D0A RID: 11530 RVA: 0x001042DC File Offset: 0x001024DC
		private void m000e49()
		{
			Document p00001f = this.f0000c2.p00001f;
			this.f00012d.m000a38("config:config-item-set", new object[]
			{
				"config:name",
				"ooo:view-settings"
			});
			if (p00001f.p000619.p00013b)
			{
				this.m000e4b("ShowRedlineChanges", "boolean", p00001f.p000619.p00013b.ToString().ToLower());
			}
			this.f00012d.m000a38("config:config-item-map-indexed", new object[]
			{
				"config:name",
				"Views"
			});
			this.f00012d.m000708("config:config-item-map-entry");
			this.m000e4b("ZoomType", "short", ((int)p00001f.ViewOptions.ZoomType).ToString());
			this.m000e4b("ZoomFactor", "short", p00001f.ViewOptions.ZoomPercent.ToString());
			this.f00012d.m000709();
			this.f00012d.m000709();
			this.f00012d.m000709();
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x001043F8 File Offset: 0x001025F8
		private void m000e4a()
		{
			CompatibilityOptions f0009f = this.f0000c2.p00001f.p000619.f0009f2;
			this.f00012d.m000a38("config:config-item-set", new object[]
			{
				"config:name",
				"ooo:configuration-settings"
			});
			this.m000e4b("UseFormerObjectPositioning", "boolean", "false");
			this.m000e4b("UseFormerTextWrapping", "boolean", "false");
			this.m000e4b("PrinterIndependentLayout", "string", "high-resolution");
			this.m000e4b("DoNotJustifyLinesWithManualBreak", "boolean", "false");
			this.m000e4b("IgnoreTabsAndBlanksForLineCalculation", "boolean", "true");
			this.m000e4b("AddExternalLeading", "boolean", (!f0009f.NoLeading).ToString().ToLower());
			this.m000e4b("PrinterIndependentLayout", "string", "high-resolution");
			this.m000e4b("IgnoreFirstLineIndentInNumbering", "boolean", "false");
			this.m000e4b("UseFormerLineSpacing", "boolean", f0009f.ApplyBreakingRules ? null : "false");
			if (!f0009f.DoNotUseHTMLParagraphAutoSpacing)
			{
				this.m000e4b("AddParaTableSpacing", "boolean", "false");
			}
			this.f00012d.m000709();
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x00104548 File Offset: 0x00102748
		private void m000e4b(string p0, string p1, string p2)
		{
			this.f00012d.m000a38("config:config-item", new object[]
			{
				"config:name",
				p0,
				"config:type",
				p1
			});
			this.f00012d.m00070f(p2);
			this.f00012d.m000709();
		}

		// Token: 0x0400249E RID: 9374
		private readonly c00053c f00012d;

		// Token: 0x0400249F RID: 9375
		private readonly c000539 f0000c2;
	}
}
