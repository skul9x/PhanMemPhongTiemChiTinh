using System;
using System.Drawing;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Aspose.Words.NS050
{
	// Token: 0x02000423 RID: 1059
	internal class c0003ca : c0003c9, ISerializable
	{
		// Token: 0x06002614 RID: 9748 RVA: 0x000D1278 File Offset: 0x000CF478
		public c0003ca(SolidBrush solidBrush)
		{
			this.f0014b2 = solidBrush;
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x000D1288 File Offset: 0x000CF488
		protected c0003ca(SerializationInfo info, StreamingContext context)
		{
			this.f0014b2 = new SolidBrush((Color)info.GetValue("Color", typeof(Color)));
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x000D12B8 File Offset: 0x000CF4B8
		[PermissionSet(SecurityAction.Demand, XML = "<PermissionSet class=\"System.Security.PermissionSet\"\r\nversion=\"1\">\r\n<IPermission class=\"System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089\"\r\nversion=\"1\"\r\nFlags=\"SerializationFormatter\"/>\r\n</PermissionSet>\r\n")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("Color", ((SolidBrush)this.f0014b2).Color);
		}

		// Token: 0x04001FA1 RID: 8097
		protected const string f0014a4 = "Color";
	}
}
