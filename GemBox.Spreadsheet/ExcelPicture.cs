using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace GemBox.Spreadsheet
{
	// Token: 0x020000B1 RID: 177
	public class ExcelPicture
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0002C5AA File Offset: 0x0002B5AA
		public Image Image
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0002C5B4 File Offset: 0x0002B5B4
		public Rectangle BoundingRectangle
		{
			get
			{
				if (!object.Equals(this.m, this.TopLeftCell) || !object.Equals(this.n, this.BottomRightCell))
				{
					this.g = this.a();
					this.m = new AnchorCell(this.TopLeftCell);
					this.n = new AnchorCell(this.BottomRightCell);
				}
				return this.g;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0002C61B File Offset: 0x0002B61B
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x0002C623 File Offset: 0x0002B623
		internal int Index
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0002C62C File Offset: 0x0002B62C
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x0002C634 File Offset: 0x0002B634
		public PositioningMode Positioning
		{
			get
			{
				return this.j;
			}
			set
			{
				this.j = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0002C63D File Offset: 0x0002B63D
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x0002C645 File Offset: 0x0002B645
		public AnchorCell TopLeftCell
		{
			get
			{
				return this.k;
			}
			set
			{
				this.k = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0002C64E File Offset: 0x0002B64E
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x0002C656 File Offset: 0x0002B656
		public AnchorCell BottomRightCell
		{
			get
			{
				return this.l;
			}
			set
			{
				this.l = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0002C65F File Offset: 0x0002B65F
		public ExcelPictureFormat PictureFormat
		{
			get
			{
				return this.i;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0002C667 File Offset: 0x0002B667
		public MemoryStream ImageStream
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0002C670 File Offset: 0x0002B670
		internal ExcelPicture(ExcelPictureCollection A_0, int A_1, Image A_2, Rectangle A_3)
		{
			this.e = A_0;
			this.f = A_1;
			this.d = A_2;
			this.g = A_3;
			this.h = new MemoryStream();
			A_2.Save(this.h, ImageFormat.Png);
			this.b();
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0002C6C2 File Offset: 0x0002B6C2
		internal ExcelPicture(ExcelPictureCollection A_0, int A_1, MemoryStream A_2, Rectangle A_3, ExcelPictureFormat A_4)
		{
			this.e = A_0;
			this.f = A_1;
			this.h = A_2;
			this.g = A_3;
			this.d = Image.FromStream(A_2);
			this.i = A_4;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0002C6FB File Offset: 0x0002B6FB
		internal ExcelPicture(ExcelPictureCollection A_0, int A_1, MemoryStream A_2, ExcelPictureFormat A_3)
		{
			this.e = A_0;
			this.f = A_1;
			this.h = A_2;
			this.d = Image.FromStream(A_2);
			this.i = A_3;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0002C72C File Offset: 0x0002B72C
		public void Delete()
		{
			this.e.a(this.f);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0002C73F File Offset: 0x0002B73F
		internal void a(Rectangle A_0)
		{
			this.g = A_0;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0002C748 File Offset: 0x0002B748
		internal static ExcelPictureFormat a(string A_0)
		{
			string text = Path.GetExtension(A_0).Substring(1).ToLower();
			string key;
			switch (key = text)
			{
			case "jpg":
			case "jpeg":
				return ExcelPictureFormat.Jpeg;
			case "gif":
				return ExcelPictureFormat.Gif;
			case "tif":
			case "tiff":
				return ExcelPictureFormat.Tiff;
			case "emf":
				return ExcelPictureFormat.Emf;
			case "exif":
				return ExcelPictureFormat.Exif;
			case "ico":
				return ExcelPictureFormat.Ico;
			case "wmf":
				return ExcelPictureFormat.Wmf;
			case "bmp":
				return ExcelPictureFormat.Bmp;
			}
			return ExcelPictureFormat.Png;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0002C854 File Offset: 0x0002B854
		internal void a(PositioningMode A_0, AnchorCell A_1, AnchorCell A_2)
		{
			string str = "Anchor cells are not valid. ";
			if (A_1.Column.Index > A_2.Column.Index || A_1.Row.Index > A_2.Row.Index)
			{
				throw new SpreadsheetException(str + "Top left cell can't have smaller column or row index then bottom right cell.");
			}
			if (A_1.Column.Index == A_2.Column.Index && A_1.ColumnOffset > A_2.ColumnOffset)
			{
				throw new SpreadsheetException(str + "If both cells are in the same column, top left cell can't have smaller column offset then bottom right cell.");
			}
			if (A_1.Row.Index == A_2.Row.Index && A_1.RowOffset > A_2.RowOffset)
			{
				throw new SpreadsheetException(str + "If both cells are in the same row, top left cell can't have smaller row offset then bottom right cell.");
			}
			this.Positioning = A_0;
			this.TopLeftCell = A_1;
			this.BottomRightCell = A_2;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0002C92C File Offset: 0x0002B92C
		private static void a(ExcelRowColumnCollectionBase A_0, int A_1, int A_2, int A_3, double A_4, out int A_5, out int A_6, out long A_7, out long A_8)
		{
			int i = 0;
			double num = 0.0;
			double num2 = (double)A_2 * 9520.5;
			double num3 = (double)A_3 * 9520.5;
			A_5 = (A_6 = 0);
			A_7 = (A_8 = 0L);
			while (i < A_1)
			{
				double num4 = (double)A_0.GetItem(i).Extent * A_4;
				if (num2 - num < num4)
				{
					A_5 = i;
					A_7 = Convert.ToInt64(num2 - num);
					IL_B4:
					while (i < A_1)
					{
						num4 = (double)A_0.GetItem(i).Extent * A_4;
						if (num3 - num < num4)
						{
							A_6 = i;
							A_8 = Convert.ToInt64(num3 - num);
							break;
						}
						i++;
						num += num4;
					}
					if (i == A_1)
					{
						throw new SpreadsheetException("Rectangle isn't valid.");
					}
					return;
				}
				else
				{
					i++;
					num += num4;
				}
			}
			goto IL_B4;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0002CA00 File Offset: 0x0002BA00
		internal void b()
		{
			Rectangle rectangle = new Rectangle(this.BoundingRectangle.Location, this.BoundingRectangle.Size);
			this.TopLeftCell = new AnchorCell();
			this.BottomRightCell = new AnchorCell();
			ExcelWorksheet excelWorksheet = this.e.Worksheet;
			int index;
			int index2;
			long num;
			long num2;
			ExcelPicture.a(excelWorksheet.Columns, 16384, rectangle.Left, rectangle.Right, 260.044922, out index, out index2, out num, out num2);
			this.TopLeftCell.Column = excelWorksheet.Columns[index];
			this.BottomRightCell.Column = excelWorksheet.Columns[index2];
			this.TopLeftCell.ColumnOffset = num;
			this.BottomRightCell.ColumnOffset = num2;
			ExcelPicture.a(excelWorksheet.Rows, 1048576, rectangle.Top, rectangle.Bottom, 630.5, out index, out index2, out num, out num2);
			this.TopLeftCell.Row = excelWorksheet.Rows[index];
			this.BottomRightCell.Row = excelWorksheet.Rows[index2];
			this.TopLeftCell.RowOffset = num;
			this.BottomRightCell.RowOffset = num2;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0002CB44 File Offset: 0x0002BB44
		private Rectangle a()
		{
			ExcelWorksheet excelWorksheet = this.e.Worksheet;
			int x;
			int width;
			ExcelPicture.a(excelWorksheet.Columns, this.TopLeftCell.Column.Index, this.BottomRightCell.Column.Index, this.TopLeftCell.ColumnOffset, this.BottomRightCell.ColumnOffset, out x, out width, 260.044922);
			int y;
			int height;
			ExcelPicture.a(excelWorksheet.Rows, this.TopLeftCell.Row.Index, this.BottomRightCell.Row.Index, this.TopLeftCell.RowOffset, this.BottomRightCell.RowOffset, out y, out height, 630.5);
			return new Rectangle(x, y, width, height);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0002CC08 File Offset: 0x0002BC08
		private static void a(ExcelRowColumnCollectionBase A_0, int A_1, int A_2, long A_3, long A_4, out int A_5, out int A_6, double A_7)
		{
			int i = 0;
			int num = 0;
			while (i < A_1)
			{
				num += A_0.GetItem(i).Extent;
				i++;
			}
			A_5 = Convert.ToInt32(((double)num * A_7 + (double)A_3) / 9520.5);
			while (i < A_2)
			{
				num += A_0.GetItem(i).Extent;
				i++;
			}
			int num2 = Convert.ToInt32(((double)num * A_7 + (double)A_4) / 9520.5);
			A_6 = num2 - A_5;
		}

		// Token: 0x0400040C RID: 1036
		internal const double a = 9520.5;

		// Token: 0x0400040D RID: 1037
		internal const double b = 260.044922;

		// Token: 0x0400040E RID: 1038
		internal const double c = 630.5;

		// Token: 0x0400040F RID: 1039
		private Image d;

		// Token: 0x04000410 RID: 1040
		private ExcelPictureCollection e;

		// Token: 0x04000411 RID: 1041
		private int f;

		// Token: 0x04000412 RID: 1042
		private Rectangle g;

		// Token: 0x04000413 RID: 1043
		private MemoryStream h;

		// Token: 0x04000414 RID: 1044
		private ExcelPictureFormat i;

		// Token: 0x04000415 RID: 1045
		private PositioningMode j;

		// Token: 0x04000416 RID: 1046
		private AnchorCell k;

		// Token: 0x04000417 RID: 1047
		private AnchorCell l;

		// Token: 0x04000418 RID: 1048
		private AnchorCell m;

		// Token: 0x04000419 RID: 1049
		private AnchorCell n;
	}
}
