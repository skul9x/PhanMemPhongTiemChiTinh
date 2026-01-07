using System;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000043 RID: 67
	public class ExportImageSavingEventArgs
	{
		// Token: 0x0600047A RID: 1146 RVA: 0x0000B1B0 File Offset: 0x000093B0
		internal ExportImageSavingEventArgs(Shape shape, bool isImageAvailable, string dstFileName)
		{
			this.f00012c = shape;
			this.f0015bd = isImageAvailable;
			this.f0015be = dstFileName;
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0000B1D0 File Offset: 0x000093D0
		public Shape CurrentShape
		{
			get
			{
				return this.f00012c;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000B1D8 File Offset: 0x000093D8
		public bool IsImageAvailable
		{
			get
			{
				return this.f0015bd;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0000B1E0 File Offset: 0x000093E0
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x0000B1E8 File Offset: 0x000093E8
		public string ImageFileName
		{
			get
			{
				return this.f0015be;
			}
			set
			{
				c0001c3.m000651(value, "ImageFileName");
				if (Path.GetFileName(value) != value)
				{
					throw new ArgumentException("ImageFileName must be a file name without path.");
				}
				this.f0015be = value;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0000B218 File Offset: 0x00009418
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x0000B220 File Offset: 0x00009420
		public Stream ImageStream
		{
			get
			{
				return this.f0015bf;
			}
			set
			{
				this.f0015bf = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000B22C File Offset: 0x0000942C
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x0000B234 File Offset: 0x00009434
		public bool KeepImageStreamOpen
		{
			get
			{
				return this.f0015c0;
			}
			set
			{
				this.f0015c0 = value;
			}
		}

		// Token: 0x040002A0 RID: 672
		private readonly Shape f00012c;

		// Token: 0x040002A1 RID: 673
		private readonly bool f0015bd;

		// Token: 0x040002A2 RID: 674
		private string f0015be;

		// Token: 0x040002A3 RID: 675
		private Stream f0015bf;

		// Token: 0x040002A4 RID: 676
		private bool f0015c0;
	}
}
