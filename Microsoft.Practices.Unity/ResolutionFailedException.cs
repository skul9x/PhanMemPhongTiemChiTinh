using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class ResolutionFailedException : Exception
	{
		// Token: 0x060000EA RID: 234 RVA: 0x00003CB7 File Offset: 0x00002CB7
		public ResolutionFailedException(Type typeRequested, string nameRequested, Exception innerException) : base(ResolutionFailedException.CreateMessage(typeRequested, nameRequested, innerException), innerException)
		{
			if (typeRequested != null)
			{
				this.typeRequested = typeRequested.Name;
			}
			this.nameRequested = nameRequested;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00003CDE File Offset: 0x00002CDE
		public string TypeRequested
		{
			get
			{
				return this.typeRequested;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00003CE6 File Offset: 0x00002CE6
		public string NameRequested
		{
			get
			{
				return this.nameRequested;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00003CEE File Offset: 0x00002CEE
		protected ResolutionFailedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.typeRequested = info.GetString("typeRequested");
			this.nameRequested = info.GetString("nameRequested");
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00003D1C File Offset: 0x00002D1C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			Guard.ArgumentNotNull(info, "info");
			base.GetObjectData(info, context);
			info.AddValue("typeRequested", this.typeRequested, typeof(string));
			info.AddValue("nameRequested", this.nameRequested, typeof(string));
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00003D74 File Offset: 0x00002D74
		private static string CreateMessage(Type typeRequested, string nameRequested, Exception innerException)
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResolutionFailed, new object[]
			{
				typeRequested,
				nameRequested,
				(innerException != null) ? innerException.Message : null
			});
		}

		// Token: 0x0400002F RID: 47
		private readonly string typeRequested;

		// Token: 0x04000030 RID: 48
		private readonly string nameRequested;
	}
}
