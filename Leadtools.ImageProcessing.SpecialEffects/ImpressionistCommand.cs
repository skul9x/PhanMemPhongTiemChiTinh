using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000231 RID: 561
	public class ImpressionistCommand : RasterCommand
	{
		// Token: 0x060004D2 RID: 1234 RVA: 0x00008780 File Offset: 0x00007B80
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ImpressionistBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.HorizontalDimension, (uint)this.VerticalDimension, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000086F8 File Offset: 0x00007AF8
		public ImpressionistCommand(int horizontalDimension, int verticalDimension)
		{
			this._horizontalDimension = horizontalDimension;
			this._verticalDimension = verticalDimension;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x000086D4 File Offset: 0x00007AD4
		public ImpressionistCommand()
		{
			this._horizontalDimension = 3;
			this._verticalDimension = 3;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0000871C File Offset: 0x00007B1C
		public override string ToString()
		{
			return "Impressionist";
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00008730 File Offset: 0x00007B30
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00008744 File Offset: 0x00007B44
		public int HorizontalDimension
		{
			get
			{
				return this._horizontalDimension;
			}
			set
			{
				this._horizontalDimension = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00008758 File Offset: 0x00007B58
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0000876C File Offset: 0x00007B6C
		public int VerticalDimension
		{
			get
			{
				return this._verticalDimension;
			}
			set
			{
				this._verticalDimension = value;
			}
		}

		// Token: 0x040005DC RID: 1500
		private int _horizontalDimension;

		// Token: 0x040005DD RID: 1501
		private int _verticalDimension;
	}
}
