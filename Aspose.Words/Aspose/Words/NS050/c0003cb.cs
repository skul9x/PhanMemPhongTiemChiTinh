using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Aspose.Words.NS050
{
	// Token: 0x02000424 RID: 1060
	internal class c0003cb : c0003c9, ISerializable
	{
		// Token: 0x06002617 RID: 9751 RVA: 0x000D12DC File Offset: 0x000CF4DC
		public c0003cb(TextureBrush textureBrush)
		{
			this.f0014b2 = textureBrush;
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x000D12EC File Offset: 0x000CF4EC
		protected c0003cb(SerializationInfo info, StreamingContext context)
		{
			this.f0014b2 = new TextureBrush((Image)info.GetValue("Image", typeof(Image)), (WrapMode)info.GetValue("WrapMode", typeof(WrapMode)));
			((TextureBrush)this.f0014b2).Transform = ((c0003cc)info.GetValue("Transform", typeof(c0003cc))).p0002a0;
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x000D1370 File Offset: 0x000CF570
		[PermissionSet(SecurityAction.Demand, XML = "<PermissionSet class=\"System.Security.PermissionSet\"\r\nversion=\"1\">\r\n<IPermission class=\"System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089\"\r\nversion=\"1\"\r\nFlags=\"SerializationFormatter\"/>\r\n</PermissionSet>\r\n")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			TextureBrush textureBrush = (TextureBrush)this.f0014b2;
			info.AddValue("WrapMode", textureBrush.WrapMode);
			info.AddValue("Transform", new c0003cc(textureBrush.Transform));
			info.AddValue("Image", textureBrush.Image);
		}

		// Token: 0x04001FA2 RID: 8098
		protected const string f0014b3 = "Image";

		// Token: 0x04001FA3 RID: 8099
		protected const string f0014b4 = "WrapMode";

		// Token: 0x04001FA4 RID: 8100
		protected const string f0014b5 = "Transform";
	}
}
