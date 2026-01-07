using System;
using Aspose.Words.NS013;
using Aspose.Words.NS048;
using Aspose.Words.Properties;

namespace Aspose.Words.NS046
{
	// Token: 0x020003EA RID: 1002
	internal class c000391 : c00036c
	{
		// Token: 0x0600238C RID: 9100 RVA: 0x000C0968 File Offset: 0x000BEB68
		internal c000391(c000395 context) : base(context)
		{
		}

		// Token: 0x0600238D RID: 9101 RVA: 0x000C0974 File Offset: 0x000BEB74
		internal override void m000a4a()
		{
			if (base.p000276.p00000a == enum00039f.f0013fa)
			{
				this.m000a96();
			}
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x000C098C File Offset: 0x000BEB8C
		internal override void m000a4c()
		{
			if (base.p000276.p00000a == enum00039f.f0013f8)
			{
				this.m000a96();
			}
		}

		// Token: 0x0600238F RID: 9103 RVA: 0x000C09A4 File Offset: 0x000BEBA4
		internal override void m000a4d(c000389 p0)
		{
			if (p0.m000a76() == "\\proptype")
			{
				object obj = c0003a7.m000ad3(p0.m000a81().ToString());
				if (obj != null)
				{
					this.f0013d9 = (PropertyType)obj;
				}
			}
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x000C09E8 File Offset: 0x000BEBE8
		internal override void m000a4e(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f0013f9:
				this.m000a96();
				this.f001392 = p0.m000a80();
				return;
			case enum00039f.f0013fa:
				this.f001393 = p0.m000a80();
				return;
			case enum00039f.f0013fb:
				this.f0013d8 = p0.m000a80();
				return;
			default:
				return;
			}
		}

		// Token: 0x06002391 RID: 9105 RVA: 0x000C0A44 File Offset: 0x000BEC44
		private void m000a96()
		{
			if (!c0001c3.m00064e(this.f001392))
			{
				return;
			}
			CustomDocumentProperties customDocumentProperties = base.p000275.p00001f.CustomDocumentProperties;
			switch (this.f0013d9)
			{
			case PropertyType.Boolean:
				customDocumentProperties.Add(this.f001392, this.f001393 != "0");
				break;
			case PropertyType.DateTime:
			{
				DateTime dateTime;
				if (c0001c3.m00065a(this.f001393, out dateTime))
				{
					dateTime += TimeSpan.FromHours(12.0);
					customDocumentProperties.Add(this.f001392, dateTime);
				}
				break;
			}
			case PropertyType.Double:
			{
				double value;
				if (c0001c3.m000655(this.f001393, out value))
				{
					customDocumentProperties.Add(this.f001392, value);
				}
				break;
			}
			case PropertyType.Number:
			{
				int value2;
				if (c0001c3.m000657(this.f001393, out value2))
				{
					customDocumentProperties.Add(this.f001392, value2);
				}
				break;
			}
			case PropertyType.String:
				if (this.f001393 != null)
				{
					DocumentProperty documentProperty = customDocumentProperties.Add(this.f001392, this.f001393);
					if (c0001c3.m00064e(this.f0013d8))
					{
						documentProperty.p00032c = this.f0013d8;
					}
				}
				break;
			}
			this.f001392 = null;
			this.f001393 = null;
			this.f0013d8 = null;
			this.f0013d9 = PropertyType.Other;
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x000C0B8C File Offset: 0x000BED8C
		internal override c00036c m000a4f(c00039e p0)
		{
			switch (p0.p00000a)
			{
			case enum00039f.f0013f9:
			case enum00039f.f0013fa:
			case enum00039f.f0013fb:
				return this;
			default:
				return null;
			}
		}

		// Token: 0x04001E0B RID: 7691
		private string f001392;

		// Token: 0x04001E0C RID: 7692
		private string f001393;

		// Token: 0x04001E0D RID: 7693
		private string f0013d8;

		// Token: 0x04001E0E RID: 7694
		private PropertyType f0013d9;
	}
}
