using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200015A RID: 346
	public sealed class ExcelPictureCollection : IEnumerable<ExcelPicture>
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x00043FE7 File Offset: 0x00042FE7
		public int Count
		{
			get
			{
				return this.b.Count;
			}
		}

		// Token: 0x170000E6 RID: 230
		public ExcelPicture this[int index]
		{
			get
			{
				return this.b[index];
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x00044002 File Offset: 0x00043002
		internal ExcelWorksheet Worksheet
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0004400A File Offset: 0x0004300A
		internal ExcelPictureCollection(ExcelWorksheet A_0)
		{
			this.b = new List<ExcelPicture>();
			base..ctor();
			this.a = A_0;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x00044024 File Offset: 0x00043024
		internal ExcelPictureCollection(ExcelWorksheet A_0, ExcelPictureCollection A_1)
		{
			Action<ExcelPicture> action = null;
			this..ctor(A_0);
			List<ExcelPicture> list = A_1.b;
			if (action == null)
			{
				action = new Action<ExcelPicture>(this.a);
			}
			list.ForEach(action);
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00044056 File Offset: 0x00043056
		public void Add(string fileName, Rectangle rect)
		{
			this.Add(cj.d(fileName), rect, ExcelPicture.a(fileName));
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0004406C File Offset: 0x0004306C
		public void Add(MemoryStream imageStream, Rectangle rect, ExcelPictureFormat format)
		{
			ExcelPicture excelPicture = new ExcelPicture(this, this.b.Count, imageStream, rect, format);
			this.b.Add(excelPicture);
			this.Worksheet.Shapes.a(excelPicture.Image, rect);
			excelPicture.b();
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x000440B8 File Offset: 0x000430B8
		public void Add(string fileName, PositioningMode mode, AnchorCell topLeftCell, AnchorCell bottomRightCell)
		{
			this.Add(cj.d(fileName), mode, topLeftCell, bottomRightCell, ExcelPicture.a(fileName));
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x000440D0 File Offset: 0x000430D0
		public void Add(MemoryStream imageStream, PositioningMode mode, AnchorCell topLeftCell, AnchorCell bottomRightCell, ExcelPictureFormat format)
		{
			ExcelPicture excelPicture = new ExcelPicture(this, this.b.Count, imageStream, format);
			this.b.Add(excelPicture);
			this.Worksheet.Shapes.a(excelPicture.Image);
			if (topLeftCell == null || bottomRightCell == null)
			{
				Image image = excelPicture.Image;
				excelPicture.a(new Rectangle(0, 0, image.Width, image.Height));
				excelPicture.b();
				topLeftCell = excelPicture.TopLeftCell;
				bottomRightCell = excelPicture.BottomRightCell;
			}
			excelPicture.a(mode, topLeftCell, bottomRightCell);
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0004415C File Offset: 0x0004315C
		public void Clear()
		{
			this.b.Clear();
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x00044169 File Offset: 0x00043169
		internal void a(int A_0)
		{
			this.b.RemoveAt(A_0);
			this.a(A_0, -1);
			this.a.Shapes.a(A_0);
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00044190 File Offset: 0x00043190
		private void a(int A_0, int A_1)
		{
			for (int i = A_0; i < this.b.Count; i++)
			{
				ExcelPicture excelPicture = this.b[i];
				excelPicture.Index += A_1;
			}
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x000441CE File Offset: 0x000431CE
		public IEnumerator<ExcelPicture> GetEnumerator()
		{
			return this.b.GetEnumerator();
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x000441E0 File Offset: 0x000431E0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x000441E8 File Offset: 0x000431E8
		[CompilerGenerated]
		private void a(ExcelPicture A_0)
		{
			this.Add(A_0.ImageStream, A_0.Positioning, new AnchorCell(A_0.TopLeftCell), new AnchorCell(A_0.BottomRightCell), A_0.PictureFormat);
		}

		// Token: 0x040007B9 RID: 1977
		private readonly ExcelWorksheet a;

		// Token: 0x040007BA RID: 1978
		private readonly List<ExcelPicture> b;
	}
}
