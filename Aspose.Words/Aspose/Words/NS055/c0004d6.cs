using System;
using System.Text.RegularExpressions;

namespace Aspose.Words.NS055
{
	// Token: 0x0200045D RID: 1117
	internal class c0004d6
	{
		// Token: 0x0600282A RID: 10282 RVA: 0x000DE69C File Offset: 0x000DC89C
		internal c0004d6(string fieldCode)
		{
			this.f001748 = c0004d6.f00174d.Matches(fieldCode);
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x000DE6CC File Offset: 0x000DC8CC
		internal bool m000ca3()
		{
			if (this.p000381)
			{
				throw new InvalidOperationException(string.Intern("Unexpected end of field code."));
			}
			this.f001749++;
			if (this.p000381)
			{
				return false;
			}
			string value = this.f001748[this.f001749].Value;
			this.f00174a = (value.Length == 2 && value.StartsWith("\\"));
			if (this.f00174a)
			{
				this.f00174b = char.ToLower(value[1]);
			}
			else
			{
				this.f00174c = value;
			}
			return true;
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x000DE764 File Offset: 0x000DC964
		internal string m000ca4()
		{
			if (this.p000381)
			{
				throw new InvalidOperationException(string.Intern("Cannot get field part because at end of field code."));
			}
			if (!this.f00174a)
			{
				return this.f00174c;
			}
			return "";
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x000DE794 File Offset: 0x000DC994
		internal string m000ca5()
		{
			if (!this.m000ca3())
			{
				return string.Empty;
			}
			return this.m000ca4();
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x000DE7AC File Offset: 0x000DC9AC
		internal char m000ca6()
		{
			if (this.p000381)
			{
				throw new InvalidOperationException(string.Intern("Cannot get field part because at end of field code."));
			}
			if (this.f00174a)
			{
				return this.f00174b;
			}
			return '\0';
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06002830 RID: 10288 RVA: 0x000DE7D8 File Offset: 0x000DC9D8
		internal bool p000381
		{
			get
			{
				return this.f001749 >= this.f001748.Count;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06002831 RID: 10289 RVA: 0x000DE7F0 File Offset: 0x000DC9F0
		internal bool p000382
		{
			get
			{
				return this.f00174a;
			}
		}

		// Token: 0x040020D8 RID: 8408
		private MatchCollection f001748;

		// Token: 0x040020D9 RID: 8409
		private int f001749;

		// Token: 0x040020DA RID: 8410
		private bool f00174a;

		// Token: 0x040020DB RID: 8411
		private char f00174b;

		// Token: 0x040020DC RID: 8412
		private string f00174c;

		// Token: 0x040020DD RID: 8413
		private static readonly Regex f00174d = new Regex("\"[^\"]*\"|\\S+");
	}
}
