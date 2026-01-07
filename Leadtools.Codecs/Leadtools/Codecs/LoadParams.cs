using System;
using System.IO;

namespace Leadtools.Codecs
{
	// Token: 0x02000211 RID: 529
	internal struct LoadParams
	{
		// Token: 0x060005D4 RID: 1492 RVA: 0x00015ECC File Offset: 0x000152CC
		public LoadParams(string fileName, Stream stream, int bitsPerPixel, CodecsLoadByteOrder order, int firstPage, int lastPage, int sizeWidth, int sizeHeight, RasterSizeFlags sizeFlags)
		{
			this.Init(fileName, stream, bitsPerPixel, order, firstPage, lastPage);
			this.UseSize = true;
			this.SizeWidth = sizeWidth;
			this.SizeHeight = sizeHeight;
			this.SizeFlags = sizeFlags;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00015EA0 File Offset: 0x000152A0
		public LoadParams(string fileName, Stream stream, int bitsPerPixel, CodecsLoadByteOrder order, int firstPage, int lastPage, LeadRect tile)
		{
			this.Init(fileName, stream, bitsPerPixel, order, firstPage, lastPage);
			this.UseTile = true;
			this.Tile = tile;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00015E6C File Offset: 0x0001526C
		public LoadParams(string fileName, Stream stream, int bitsPerPixel, CodecsLoadByteOrder order, int firstPage, int lastPage, long offset, long count)
		{
			this.Init(fileName, stream, bitsPerPixel, order, firstPage, lastPage);
			this.UseOffset = true;
			this.Offset = offset;
			this.Count = count;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00015E50 File Offset: 0x00015250
		public LoadParams(string fileName, Stream stream, int bitsPerPixel, CodecsLoadByteOrder order, int firstPage, int lastPage)
		{
			this.Init(fileName, stream, bitsPerPixel, order, firstPage, lastPage);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00015F08 File Offset: 0x00015308
		private void Init(string fileName, Stream stream, int bitsPerPixel, CodecsLoadByteOrder order, int firstPage, int lastPage)
		{
			this.Image = null;
			this.Page = 0;
			this.FileName = fileName;
			this.Stream = stream;
			this.BitsPerPixel = bitsPerPixel;
			this.Order = order;
			this.FirstPage = firstPage;
			this.LastPage = lastPage;
			this.UseOffset = false;
			this.Offset = -1L;
			this.Count = -1L;
			this.UseTile = false;
			LeadRect empty = LeadRect.Empty;
			this.Tile = empty;
			this.UseSize = false;
			this.SizeWidth = 0;
			this.SizeHeight = 0;
			this.SizeFlags = RasterSizeFlags.None;
			this.LoadFlags = 0U;
		}

		// Token: 0x04000751 RID: 1873
		public RasterImage Image;

		// Token: 0x04000752 RID: 1874
		public int Page;

		// Token: 0x04000753 RID: 1875
		public string FileName;

		// Token: 0x04000754 RID: 1876
		public Stream Stream;

		// Token: 0x04000755 RID: 1877
		public int BitsPerPixel;

		// Token: 0x04000756 RID: 1878
		public CodecsLoadByteOrder Order;

		// Token: 0x04000757 RID: 1879
		public int FirstPage;

		// Token: 0x04000758 RID: 1880
		public int LastPage;

		// Token: 0x04000759 RID: 1881
		public bool UseOffset;

		// Token: 0x0400075A RID: 1882
		public long Offset;

		// Token: 0x0400075B RID: 1883
		public long Count;

		// Token: 0x0400075C RID: 1884
		public bool UseTile;

		// Token: 0x0400075D RID: 1885
		public LeadRect Tile;

		// Token: 0x0400075E RID: 1886
		public bool UseSize;

		// Token: 0x0400075F RID: 1887
		public int SizeWidth;

		// Token: 0x04000760 RID: 1888
		public int SizeHeight;

		// Token: 0x04000761 RID: 1889
		public RasterSizeFlags SizeFlags;

		// Token: 0x04000762 RID: 1890
		public uint LoadFlags;
	}
}
