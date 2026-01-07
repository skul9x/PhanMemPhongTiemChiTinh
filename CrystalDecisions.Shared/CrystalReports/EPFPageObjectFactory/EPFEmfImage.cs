using System;
using System.Security.Permissions;
using CrystalDecisions.CrystalReports.TSLV;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001F6 RID: 502
	internal class EPFEmfImage : EPFImage
	{
		// Token: 0x06000AE6 RID: 2790 RVA: 0x00028E97 File Offset: 0x00027E97
		internal EPFEmfImage()
		{
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00028EA4 File Offset: 0x00027EA4
		protected override bool loadImage(TSLVReader tslvReader, int blockSize)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			bool result = false;
			base.PictureData = tslvReader.ReadMetafile(ref result);
			return result;
		}
	}
}
