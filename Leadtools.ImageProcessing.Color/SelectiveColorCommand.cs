using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200025E RID: 606
	public class SelectiveColorCommand : RasterCommand
	{
		// Token: 0x06000559 RID: 1369 RVA: 0x0000A6D0 File Offset: 0x00009AD0
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				if (this.ColorsData == null || this.ColorsData.Length != 9)
				{
					throw new InvalidOperationException("ColorsData must be an array of 9 items");
				}
				_SELCLR selclr = 40;
				for (int i = 0; i < 9; i++)
				{
					long num = (long)i * 4L;
					*(num + (ref selclr + 4)) = (byte)this.ColorsData[i].Cyan;
					*(num + (ref selclr + 5)) = (byte)this.ColorsData[i].Magenta;
					*(num + (ref selclr + 6)) = (byte)this.ColorsData[i].Yellow;
					*(num + (ref selclr + 7)) = (byte)this.ColorsData[i].Black;
				}
				result = <Module>.L_SelectiveColorBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), &selclr, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0000A678 File Offset: 0x00009A78
		public SelectiveColorCommand(SelectiveColorCommandData[] colorsData)
		{
			this._colorsData = colorsData;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0000A634 File Offset: 0x00009A34
		public SelectiveColorCommand()
		{
			SelectiveColorCommandData[] array = new SelectiveColorCommandData[9];
			this._colorsData = array;
			int num = 0;
			if (0 < array.Length)
			{
				do
				{
					this._colorsData[num] = new SelectiveColorCommandData();
					num++;
				}
				while (num < this._colorsData.Length);
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0000A6BC File Offset: 0x00009ABC
		public override string ToString()
		{
			return "Selective Color";
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x0000A694 File Offset: 0x00009A94
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x0000A6A8 File Offset: 0x00009AA8
		public SelectiveColorCommandData[] ColorsData
		{
			get
			{
				return this._colorsData;
			}
			set
			{
				this._colorsData = value;
			}
		}

		// Token: 0x04000604 RID: 1540
		private SelectiveColorCommandData[] _colorsData;
	}
}
