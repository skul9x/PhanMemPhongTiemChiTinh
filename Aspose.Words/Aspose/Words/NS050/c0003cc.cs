using System;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Aspose.Words.NS050
{
	// Token: 0x02000425 RID: 1061
	internal class c0003cc : ISerializable
	{
		// Token: 0x0600261A RID: 9754 RVA: 0x000D13C8 File Offset: 0x000CF5C8
		public c0003cc()
		{
			this.f0014b7 = new Matrix();
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x000D13DC File Offset: 0x000CF5DC
		public c0003cc(Matrix matrix)
		{
			if (matrix == null)
			{
				throw new ArgumentNullException("matrix");
			}
			this.f0014b7 = matrix;
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x000D13FC File Offset: 0x000CF5FC
		protected c0003cc(SerializationInfo info, StreamingContext context)
		{
			float[] array = new float[9];
			array = (float[])info.GetValue("Elements", array.GetType());
			this.f0014b7 = new Matrix(array[0], array[1], array[2], array[3], array[4], array[5]);
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x000D144C File Offset: 0x000CF64C
		[PermissionSet(SecurityAction.Demand, XML = "<PermissionSet class=\"System.Security.PermissionSet\"\r\nversion=\"1\">\r\n<IPermission class=\"System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089\"\r\nversion=\"1\"\r\nFlags=\"SerializationFormatter\"/>\r\n</PermissionSet>\r\n")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("Elements", this.f0014b7.Elements);
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x0600261E RID: 9758 RVA: 0x000D1464 File Offset: 0x000CF664
		public Matrix p0002a0
		{
			get
			{
				return this.f0014b7;
			}
		}

		// Token: 0x04001FA5 RID: 8101
		protected const string f0014b6 = "Elements";

		// Token: 0x04001FA6 RID: 8102
		[NonSerialized]
		protected readonly Matrix f0014b7;
	}
}
