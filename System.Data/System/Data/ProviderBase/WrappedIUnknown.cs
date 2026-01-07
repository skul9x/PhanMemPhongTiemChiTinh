using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Services;

namespace System.Data.ProviderBase
{
	// Token: 0x020002CE RID: 718
	internal class WrappedIUnknown : SafeHandle
	{
		// Token: 0x06002B4B RID: 11083 RVA: 0x0011D3F4 File Offset: 0x0011C7F4
		internal WrappedIUnknown() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x0011D410 File Offset: 0x0011C810
		internal WrappedIUnknown(object unknown) : this()
		{
			if (unknown != null)
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					this.handle = Marshal.GetIUnknownForObject(unknown);
				}
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06002B4D RID: 11085 RVA: 0x0011D458 File Offset: 0x0011C858
		public override bool IsInvalid
		{
			get
			{
				return IntPtr.Zero == this.handle;
			}
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x0011D478 File Offset: 0x0011C878
		internal object ComWrapper()
		{
			object result = null;
			bool flag = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				base.DangerousAddRef(ref flag);
				IntPtr punk = base.DangerousGetHandle();
				result = EnterpriseServicesHelper.WrapIUnknownWithComObject(punk);
			}
			finally
			{
				if (flag)
				{
					base.DangerousRelease();
				}
			}
			return result;
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x0011D4D0 File Offset: 0x0011C8D0
		protected override bool ReleaseHandle()
		{
			IntPtr handle = this.handle;
			this.handle = IntPtr.Zero;
			if (IntPtr.Zero != handle)
			{
				Marshal.Release(handle);
			}
			return true;
		}
	}
}
