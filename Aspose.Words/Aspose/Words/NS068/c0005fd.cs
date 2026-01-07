using System;
using System.Drawing;

namespace Aspose.Words.NS068
{
	// Token: 0x02000584 RID: 1412
	internal abstract class c0005fd : c0005eb
	{
		// Token: 0x06003618 RID: 13848 RVA: 0x00125E88 File Offset: 0x00124088
		internal c0005fd(PointF origin, string name)
		{
			this.f000f67 = origin;
			this.f001625 = name;
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06003619 RID: 13849 RVA: 0x00125EA8 File Offset: 0x001240A8
		internal PointF p0001ed
		{
			get
			{
				return this.f000f67;
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x0600361A RID: 13850
		internal abstract RectangleF p000496 { get; }

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x0600361B RID: 13851 RVA: 0x00125EB0 File Offset: 0x001240B0
		internal string p0000a1
		{
			get
			{
				return this.f001625;
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x0600361C RID: 13852 RVA: 0x00125EB8 File Offset: 0x001240B8
		// (set) Token: 0x0600361D RID: 13853 RVA: 0x00125EC0 File Offset: 0x001240C0
		internal bool p000497
		{
			get
			{
				return this.f001b08;
			}
			set
			{
				this.f001b08 = value;
			}
		}

		// Token: 0x0400278A RID: 10122
		private const bool f001b07 = true;

		// Token: 0x0400278B RID: 10123
		private readonly PointF f000f67;

		// Token: 0x0400278C RID: 10124
		private readonly string f001625;

		// Token: 0x0400278D RID: 10125
		private bool f001b08 = true;
	}
}
