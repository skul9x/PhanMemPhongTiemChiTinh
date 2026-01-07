using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200020C RID: 524
	public class AddCommand : RasterCommand
	{
		// Token: 0x06000362 RID: 866 RVA: 0x000050C0 File Offset: 0x000044C0
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			this._destinationImage = null;
			int result;
			try
			{
				_BITMAPHANDLE bitmaphandle;
				<Module>.LT_Namespace.L_SetMemory<struct\u0020_BITMAPHANDLE>(&bitmaphandle, 0, 284UL);
				int num = <Module>.L_AddBitmaps(&bitmaphandle, 284U, (HBITMAPLIST__*)image.BitmapList.ToPointer(), (uint)this.Type);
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

		// Token: 0x06000363 RID: 867 RVA: 0x0000504C File Offset: 0x0000444C
		public AddCommand(AddCommandType type)
		{
			this._type = type;
			this._destinationImage = null;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00005028 File Offset: 0x00004428
		public AddCommand()
		{
			this._type = AddCommandType.Average;
			this._destinationImage = null;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00005070 File Offset: 0x00004470
		public override string ToString()
		{
			return "Add";
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00005084 File Offset: 0x00004484
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00005098 File Offset: 0x00004498
		public AddCommandType Type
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000368 RID: 872 RVA: 0x000050AC File Offset: 0x000044AC
		public RasterImage DestinationImage
		{
			get
			{
				return this._destinationImage;
			}
		}

		// Token: 0x040004D4 RID: 1236
		private AddCommandType _type;

		// Token: 0x040004D5 RID: 1237
		private RasterImage _destinationImage;
	}
}
