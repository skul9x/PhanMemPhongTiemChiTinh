using System;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x0200018C RID: 396
	public class ImageObjectInstance : ReportObjectInstance
	{
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0001C418 File Offset: 0x0001B418
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x0001C430 File Offset: 0x0001B430
		public Bitmap bitmap
		{
			get
			{
				return this.m_bitmap;
			}
			set
			{
				this.m_bitmap = value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0001C43C File Offset: 0x0001B43C
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x0001C454 File Offset: 0x0001B454
		public object PictureData
		{
			get
			{
				return this.m_PictureData;
			}
			set
			{
				this.m_PictureData = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x0001C460 File Offset: 0x0001B460
		// (set) Token: 0x06000786 RID: 1926 RVA: 0x0001C478 File Offset: 0x0001B478
		public ImageFormat ImageFormatType
		{
			get
			{
				return this.m_ImageFormatType;
			}
			set
			{
				this.m_ImageFormatType = value;
			}
		}

		// Token: 0x04000FD2 RID: 4050
		private Bitmap m_bitmap = null;

		// Token: 0x04000FD3 RID: 4051
		private ImageFormat m_ImageFormatType = ImageFormat.DIBImage;

		// Token: 0x04000FD4 RID: 4052
		private object m_PictureData = null;
	}
}
