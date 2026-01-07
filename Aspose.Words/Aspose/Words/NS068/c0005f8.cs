using System;
using System.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS068
{
	// Token: 0x0200057F RID: 1407
	internal class c0005f8
	{
		// Token: 0x060035F9 RID: 13817 RVA: 0x00125C44 File Offset: 0x00123E44
		public c0005f8(RectangleF activeRect, string targetUri)
		{
			this.f001b04 = activeRect;
			if (c0001c4.m000675(targetUri))
			{
				this.f001b05 = true;
				this.f00094a = targetUri.Substring(1);
				return;
			}
			this.f001b05 = false;
			this.f00094a = targetUri;
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x060035FA RID: 13818 RVA: 0x00125C80 File Offset: 0x00123E80
		public RectangleF p000493
		{
			get
			{
				return this.f001b04;
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x060035FB RID: 13819 RVA: 0x00125C88 File Offset: 0x00123E88
		public bool p000494
		{
			get
			{
				return this.f001b05;
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x060035FC RID: 13820 RVA: 0x00125C90 File Offset: 0x00123E90
		public string p000138
		{
			get
			{
				return this.f00094a;
			}
		}

		// Token: 0x0400277B RID: 10107
		private readonly RectangleF f001b04;

		// Token: 0x0400277C RID: 10108
		private readonly bool f001b05;

		// Token: 0x0400277D RID: 10109
		private readonly string f00094a;
	}
}
