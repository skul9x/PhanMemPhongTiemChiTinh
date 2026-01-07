using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000260 RID: 608
	public class SwirlCommand : RasterCommand
	{
		// Token: 0x06000677 RID: 1655 RVA: 0x0000C940 File Offset: 0x0000BD40
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				tagPOINT x = this.CenterPoint.X;
				LeadPoint centerPoint = this.CenterPoint;
				*(ref x + 4) = centerPoint.Y;
				result = <Module>.L_SwirlBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this.Angle, x, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0000C8B4 File Offset: 0x0000BCB4
		public SwirlCommand(int angle, LeadPoint centerPoint)
		{
			this._angle = angle;
			this._centerPoint = centerPoint;
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0000C88C File Offset: 0x0000BC8C
		public SwirlCommand()
		{
			this._angle = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0000C8D8 File Offset: 0x0000BCD8
		public override string ToString()
		{
			return "Swirl";
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0000C8EC File Offset: 0x0000BCEC
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x0000C900 File Offset: 0x0000BD00
		public int Angle
		{
			get
			{
				return this._angle;
			}
			set
			{
				this._angle = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0000C914 File Offset: 0x0000BD14
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x0000C92C File Offset: 0x0000BD2C
		public LeadPoint CenterPoint
		{
			get
			{
				return this._centerPoint;
			}
			set
			{
				this._centerPoint = value;
			}
		}

		// Token: 0x040006F1 RID: 1777
		private int _angle;

		// Token: 0x040006F2 RID: 1778
		private LeadPoint _centerPoint;
	}
}
