using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Aspose.Words.NS050
{
	// Token: 0x02000426 RID: 1062
	internal class c0003cd : c0003c9, ISerializable
	{
		// Token: 0x0600261F RID: 9759 RVA: 0x000D146C File Offset: 0x000CF66C
		public c0003cd(HatchBrush hatchBrush)
		{
			this.f0014b2 = hatchBrush;
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x000D147C File Offset: 0x000CF67C
		protected c0003cd(SerializationInfo info, StreamingContext context)
		{
			this.f0014b2 = new HatchBrush((HatchStyle)info.GetValue("Style", typeof(HatchStyle)), (Color)info.GetValue("ForegroundColor", typeof(Color)), (Color)info.GetValue("BackgroundColor", typeof(Color)));
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x000D14E8 File Offset: 0x000CF6E8
		[PermissionSet(SecurityAction.Demand, XML = "<PermissionSet class=\"System.Security.PermissionSet\"\r\nversion=\"1\">\r\n<IPermission class=\"System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089\"\r\nversion=\"1\"\r\nFlags=\"SerializationFormatter\"/>\r\n</PermissionSet>\r\n")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("Style", ((HatchBrush)this.f0014b2).HatchStyle);
			info.AddValue("ForegroundColor", ((HatchBrush)this.f0014b2).ForegroundColor);
			info.AddValue("BackgroundColor", ((HatchBrush)this.f0014b2).BackgroundColor);
		}

		// Token: 0x04001FA7 RID: 8103
		protected const string f0014b8 = "Style";

		// Token: 0x04001FA8 RID: 8104
		protected const string f0014b9 = "ForegroundColor";

		// Token: 0x04001FA9 RID: 8105
		protected const string f0014ba = "BackgroundColor";
	}
}
