using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000223 RID: 547
	public class FragmentCommand : RasterCommand
	{
		// Token: 0x06000468 RID: 1128 RVA: 0x000077E4 File Offset: 0x00006BE4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_FragmentBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Offset, (uint)this.Opacity, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0000775C File Offset: 0x00006B5C
		public FragmentCommand(int offset, int opacity)
		{
			this._offset = offset;
			this._opacity = opacity;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00007738 File Offset: 0x00006B38
		public FragmentCommand()
		{
			this._offset = 0;
			this._opacity = 50;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00007780 File Offset: 0x00006B80
		public override string ToString()
		{
			return "Fragment Effect";
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00007794 File Offset: 0x00006B94
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x000077BC File Offset: 0x00006BBC
		public int Offset
		{
			get
			{
				return this._offset;
			}
			set
			{
				this._offset = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x000077A8 File Offset: 0x00006BA8
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x000077D0 File Offset: 0x00006BD0
		public int Opacity
		{
			get
			{
				return this._opacity;
			}
			set
			{
				this._opacity = value;
			}
		}

		// Token: 0x0400058C RID: 1420
		private int _offset;

		// Token: 0x0400058D RID: 1421
		private int _opacity;
	}
}
