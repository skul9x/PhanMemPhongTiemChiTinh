using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Practices.ObjectBuilder2.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class BuildFailedException : Exception
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002310 File Offset: 0x00001310
		public BuildFailedException(IBuilderStrategy executingStrategy, int executingStrategyIndex, object buildKey, Exception innerException) : base(null, innerException)
		{
			if (executingStrategy != null)
			{
				this.executingStrategyTypeName = executingStrategy.GetType().Name;
			}
			this.executingStrategyIndex = executingStrategyIndex;
			if (buildKey != null)
			{
				this.buildKey = buildKey.ToString();
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002345 File Offset: 0x00001345
		public BuildFailedException()
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000234D File Offset: 0x0000134D
		public BuildFailedException(string message) : base(message)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002356 File Offset: 0x00001356
		public BuildFailedException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002360 File Offset: 0x00001360
		public string ExecutingStrategyTypeName
		{
			get
			{
				return this.executingStrategyTypeName;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002368 File Offset: 0x00001368
		public int ExecutingStrategyIndex
		{
			get
			{
				return this.executingStrategyIndex;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002370 File Offset: 0x00001370
		public string BuildKey
		{
			get
			{
				return this.buildKey;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002378 File Offset: 0x00001378
		public override string Message
		{
			get
			{
				return string.Format(CultureInfo.CurrentCulture, Resources.BuildFailedException, new object[]
				{
					this.ExecutingStrategyTypeName,
					this.ExecutingStrategyIndex,
					this.BuildKey,
					(base.InnerException != null) ? base.InnerException.Message : null
				});
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000023D8 File Offset: 0x000013D8
		protected BuildFailedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			Guard.ArgumentNotNull(info, "info");
			this.executingStrategyTypeName = info.GetString("ExecutingStrategy");
			this.executingStrategyIndex = info.GetInt32("ExecutingStrategyIndex");
			this.buildKey = info.GetString("BuildKey");
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000242C File Offset: 0x0000142C
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("ExecutingStrategy", this.ExecutingStrategyTypeName, typeof(string));
			info.AddValue("ExecutingStrategyIndex", this.ExecutingStrategyIndex, typeof(int));
			info.AddValue("BuildKey", this.BuildKey, typeof(string));
		}

		// Token: 0x0400000B RID: 11
		private readonly string buildKey;

		// Token: 0x0400000C RID: 12
		private readonly int executingStrategyIndex;

		// Token: 0x0400000D RID: 13
		private readonly string executingStrategyTypeName;
	}
}
