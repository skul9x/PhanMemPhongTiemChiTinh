using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200020E RID: 526
	public class AddWeightedCommand : RasterCommand
	{
		// Token: 0x06000369 RID: 873 RVA: 0x00005208 File Offset: 0x00004608
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			this._destinationImage = null;
			ref int int32& = (this.Factor == null) ? 0L : ref this.Factor[0];
			int result;
			try
			{
				_BITMAPHANDLE bitmaphandle;
				<Module>.LT_Namespace.L_SetMemory<struct\u0020_BITMAPHANDLE>(&bitmaphandle, 0, 284UL);
				int num = <Module>.L_AddWeightedBitmaps(&bitmaphandle, 284U, (HBITMAPLIST__*)image.BitmapList.ToPointer(), ref int32&, (uint)this.Type);
				if (num == 1)
				{
					IntPtr bitmapHandle = new IntPtr((void*)(&bitmaphandle));
					this._destinationImage = RasterImage.CreateFromBitmapHandle(bitmapHandle);
				}
				result = num;
			}
			finally
			{
			}
			return result;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00005168 File Offset: 0x00004568
		public AddWeightedCommand(AddWeightedCommandType type, int[] factor)
		{
			this._type = type;
			this._destinationImage = null;
			this._factor = factor;
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00005140 File Offset: 0x00004540
		public AddWeightedCommand()
		{
			this._type = AddWeightedCommandType.Average;
			this._destinationImage = null;
			this._factor = null;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00005190 File Offset: 0x00004590
		public override string ToString()
		{
			return "Add Weighted";
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600036D RID: 877 RVA: 0x000051E0 File Offset: 0x000045E0
		// (set) Token: 0x0600036E RID: 878 RVA: 0x000051F4 File Offset: 0x000045F4
		public int[] Factor
		{
			get
			{
				return this._factor;
			}
			set
			{
				this._factor = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600036F RID: 879 RVA: 0x000051A4 File Offset: 0x000045A4
		// (set) Token: 0x06000370 RID: 880 RVA: 0x000051B8 File Offset: 0x000045B8
		public AddWeightedCommandType Type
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000371 RID: 881 RVA: 0x000051CC File Offset: 0x000045CC
		public RasterImage DestinationImage
		{
			get
			{
				return this._destinationImage;
			}
		}

		// Token: 0x040004D9 RID: 1241
		private AddWeightedCommandType _type;

		// Token: 0x040004DA RID: 1242
		private RasterImage _destinationImage;

		// Token: 0x040004DB RID: 1243
		private int[] _factor;
	}
}
