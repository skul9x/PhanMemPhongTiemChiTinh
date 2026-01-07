using System;
using System.Data.Common;
using System.Runtime.Serialization;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public sealed class MySqlException : DbException
	{
		// Token: 0x06000392 RID: 914 RVA: 0x000166E5 File Offset: 0x000156E5
		internal MySqlException()
		{
		}

		// Token: 0x06000393 RID: 915 RVA: 0x000166ED File Offset: 0x000156ED
		internal MySqlException(string msg) : base(msg)
		{
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000166F6 File Offset: 0x000156F6
		internal MySqlException(string msg, Exception ex) : base(msg, ex)
		{
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00016700 File Offset: 0x00015700
		internal MySqlException(string msg, bool isFatal, Exception inner) : base(msg, inner)
		{
			this.isFatal = isFatal;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00016711 File Offset: 0x00015711
		internal MySqlException(string msg, int errno, Exception inner) : this(msg, inner)
		{
			this.errorCode = errno;
			this.Data.Add("Server Error Code", errno);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00016738 File Offset: 0x00015738
		internal MySqlException(string msg, int errno) : this(msg, errno, null)
		{
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00016743 File Offset: 0x00015743
		private MySqlException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000399 RID: 921 RVA: 0x0001674D File Offset: 0x0001574D
		public int Number
		{
			get
			{
				return this.errorCode;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00016755 File Offset: 0x00015755
		internal bool IsFatal
		{
			get
			{
				return this.isFatal;
			}
		}

		// Token: 0x0400027A RID: 634
		private int errorCode;

		// Token: 0x0400027B RID: 635
		private bool isFatal;
	}
}
