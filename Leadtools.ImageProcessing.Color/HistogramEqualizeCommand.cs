using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000249 RID: 585
	public class HistogramEqualizeCommand : RasterCommand
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x00008F80 File Offset: 0x00008380
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_HistoEqualizeBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Type);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00008F58 File Offset: 0x00008358
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x00008F44 File Offset: 0x00008344
		public HistogramEqualizeType Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00008F28 File Offset: 0x00008328
		public HistogramEqualizeCommand(HistogramEqualizeType type)
		{
			this._type = type;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00008F0C File Offset: 0x0000830C
		public HistogramEqualizeCommand()
		{
			this._type = HistogramEqualizeType.Yuv;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00008F6C File Offset: 0x0000836C
		public override string ToString()
		{
			return "Histogram Equalize";
		}

		// Token: 0x040005B1 RID: 1457
		private HistogramEqualizeType _type;
	}
}
