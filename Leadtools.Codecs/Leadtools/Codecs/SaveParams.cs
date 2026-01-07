using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	// Token: 0x02000212 RID: 530
	internal struct SaveParams
	{
		// Token: 0x060005D9 RID: 1497 RVA: 0x00016004 File Offset: 0x00015404
		public SaveParams(RasterImage image, string fileName, Stream stream, RasterImageFormat format, int bitsPerPixel, int firstPage, int lastPage, int firstSavePageNumber, CodecsSavePageMode pageMode, [MarshalAs(UnmanagedType.U1)] bool useStamp)
		{
			this.Init(image, fileName, stream, format, bitsPerPixel, firstPage, lastPage, firstSavePageNumber, pageMode);
			this.UseStamp = useStamp;
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00015FD0 File Offset: 0x000153D0
		public SaveParams(RasterImage image, string fileName, Stream stream, RasterImageFormat format, int bitsPerPixel, int firstPage, int lastPage, int firstSavePageNumber, CodecsSavePageMode pageMode, long offset)
		{
			this.Init(image, fileName, stream, format, bitsPerPixel, firstPage, lastPage, firstSavePageNumber, pageMode);
			this.UseOffset = true;
			this.Offset = offset;
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00015FAC File Offset: 0x000153AC
		public SaveParams(RasterImage image, string fileName, Stream stream, RasterImageFormat format, int bitsPerPixel, int firstPage, int lastPage, int firstSavePageNumber, CodecsSavePageMode pageMode)
		{
			this.Init(image, fileName, stream, format, bitsPerPixel, firstPage, lastPage, firstSavePageNumber, pageMode);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00016030 File Offset: 0x00015430
		public void Init(RasterImage image, string fileName, Stream stream, RasterImageFormat format, int bitsPerPixel, int firstPage, int lastPage, int firstSavePageNumber, CodecsSavePageMode pageMode)
		{
			this.Image = image;
			this.FileName = fileName;
			this.Stream = stream;
			this.Format = format;
			this.BitsPerPixel = bitsPerPixel;
			this.FirstPage = firstPage;
			this.LastPage = lastPage;
			this.FirstSavePageNumber = firstSavePageNumber;
			this.OriginalFirstSavePageNumber = firstSavePageNumber;
			this.PageMode = pageMode;
			this.UseOffset = false;
			this.Offset = -1L;
			this.UseStamp = false;
		}

		// Token: 0x04000763 RID: 1891
		public RasterImage Image;

		// Token: 0x04000764 RID: 1892
		public string FileName;

		// Token: 0x04000765 RID: 1893
		public Stream Stream;

		// Token: 0x04000766 RID: 1894
		public RasterImageFormat Format;

		// Token: 0x04000767 RID: 1895
		public int BitsPerPixel;

		// Token: 0x04000768 RID: 1896
		public int FirstPage;

		// Token: 0x04000769 RID: 1897
		public int LastPage;

		// Token: 0x0400076A RID: 1898
		public int FirstSavePageNumber;

		// Token: 0x0400076B RID: 1899
		public int OriginalFirstSavePageNumber;

		// Token: 0x0400076C RID: 1900
		public CodecsSavePageMode PageMode;

		// Token: 0x0400076D RID: 1901
		public bool UseOffset;

		// Token: 0x0400076E RID: 1902
		public long Offset;

		// Token: 0x0400076F RID: 1903
		public bool UseStamp;
	}
}
